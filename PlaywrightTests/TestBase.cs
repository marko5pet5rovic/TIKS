using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

namespace ZaposleniManagement.PlaywrightTests;

public class TestBase
{
    protected IPlaywright? Playwright;
    protected IBrowser? Browser;
    protected string BaseUrl = "http://localhost:5500/Frontend";

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
    }

    protected async Task<IPage> OpenNewPageAsync()
    {
        if (Browser == null) throw new Exception("Browser nije inicijalizovan");
        return await Browser.NewPageAsync();
    }

    protected async Task WaitForNotificationAsync(IPage page)
    {
        await page.Locator(".notification").First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        var notification = page.Locator(".notification").First;
        var text = await notification.TextContentAsync();
        Assert.That(text, Does.Contain("uspešno").IgnoreCase);
        await Task.Delay(500);
    }
    protected async Task DeletePozicijuPoImenuAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.WaitForTimeoutAsync(1000);
        await page.GetByTestId("search-pozicija").FillAsync(imeZaposlenog);
        await page.WaitForTimeoutAsync(1000);

        var row = page.GetByTestId("tbody-pozicija")
                      .GetByRole(AriaRole.Row)
                      .Filter(new() { HasText = imeZaposlenog });

        var count = await row.CountAsync();
        if (count > 0)
        {
            var firstRow = row.First;
            await firstRow.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
            await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
            await page.GetByTestId("confirm-delete-btn").ClickAsync();
            await WaitForNotificationAsync(page);
        }
    }

    protected async Task<(string ime, string jmbg)> CreateZaposleniAsync(IPage page, string suffix = "")
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Zaposleni" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-zaposleni-btn").ClickAsync();
        await Expect(page.GetByTestId("zaposleni-form")).ToBeVisibleAsync();

        var jmbg = DateTime.UtcNow.Ticks.ToString()[^13..];
        var uniqueId = Guid.NewGuid().ToString("N")[..8];
        var timestamp = DateTime.UtcNow.ToString("HHmmssfff");
        var ime = $"Test_{suffix}_{timestamp}_{uniqueId[..4]}";
        var email = $"test.{uniqueId}@example.com";

        await page.GetByTestId("zaposleni-jmbg").FillAsync(jmbg);
        await page.GetByTestId("zaposleni-ime").FillAsync(ime);
        await page.GetByTestId("zaposleni-prezime").FillAsync("Prezime");
        await page.GetByTestId("zaposleni-datum-rodjenja").FillAsync("1990-01-01");
        await page.GetByTestId("zaposleni-email").FillAsync(email);
        await page.GetByTestId("save-zaposleni-btn").ClickAsync();

        var form = page.GetByTestId("zaposleni-form");
        var errorNotification = page.GetByTestId("notification");

        await Task.WhenAny(
            Expect(form).Not.ToBeVisibleAsync(new() { Timeout = 10_000 }),
            Expect(errorNotification).ToBeVisibleAsync(new() { Timeout = 5_000 })
        );

        if (await form.IsVisibleAsync())
        {
            string errorText = "";
            if (await errorNotification.IsVisibleAsync())
                errorText = await errorNotification.TextContentAsync() ?? "Unknown error";
            else
                errorText = "Forma nije zatvorena i nema notifikacije o grešci.";
            throw new Exception($"Kreiranje zaposlenog nije uspelo: {errorText}");
        }
        await WaitForNotificationAsync(page);
        await Expect(page.GetByTestId("tbody-zaposleni")).ToContainTextAsync(ime, new() { Timeout = 10_000 });
        return (ime, jmbg);
    }

    protected async Task DeleteZaposleniAsync(IPage page, string ime)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Zaposleni" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.GetByTestId("search-zaposleni").FillAsync(ime);
        var row = page.GetByTestId("tbody-zaposleni")
                      .GetByRole(AriaRole.Row)
                      .Filter(new() { HasText = ime });
        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });

        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        await Expect(row).ToHaveCountAsync(0, new() { Timeout = 5_000 });
    }
    protected async Task DeletePozicijaByZaposleniAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.WaitForTimeoutAsync(1000);
        await page.GetByTestId("search-pozicija").FillAsync(imeZaposlenog);
        var row = page.GetByTestId("tbody-pozicija")
                      .GetByRole(AriaRole.Row)
                      .Filter(new() { HasText = imeZaposlenog });
        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
    }

    [OneTimeTearDown]
    public async Task GlobalTeardown()
    {
        if (Browser != null) await Browser.CloseAsync();
        Playwright?.Dispose();
    }
}