using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using NUnit.Framework;
using System.Threading.Tasks;

namespace ZaposleniManagement.PlaywrightTests.Tests;

[Parallelizable(ParallelScope.None)]
[TestFixture]
public class PozicijaTests : TestBase
{
    private async Task CreatePozicijaAsync(IPage page, string jmbgZaposlenog, string suffix = "")
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-pozicija-btn").ClickAsync();
        await Expect(page.GetByTestId("pozicija-form")).ToBeVisibleAsync();
        var dropdown = page.GetByTestId("pozicija-zaposleni");
        await Expect(dropdown.Locator($"option[value='{jmbgZaposlenog}']")).ToHaveCountAsync(1, new() { Timeout = 10_000 });
        await dropdown.SelectOptionAsync(jmbgZaposlenog);
        await page.GetByTestId("pozicija-naziv").FillAsync($"Inženjer_{suffix}");
        await page.GetByTestId("pozicija-datum-od").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-pozicija-btn").ClickAsync();
        var form = page.GetByTestId("pozicija-form");
        var notification = page.GetByTestId("notification");
        await Expect(notification).ToBeVisibleAsync(new() { Timeout = 10_000 });
        var notifText = await notification.TextContentAsync();

#pragma warning disable CS8602
        if (notifText.Contains("uspešno"))
        {
            await Task.Delay(500);
            return;
        }
        else
        {
            Assert.Fail($"Greška: {notifText}");
        }
    }
    private async Task DeletePozicijaAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-pozicija").FillAsync(imeZaposlenog);
        var row = page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = imeZaposlenog });
        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        var notification = page.Locator(".notification").First;
        await Expect(notification).ToBeVisibleAsync();
        var text = await notification.TextContentAsync();
        Assert.That(text, Does.Contain("uspešno"));
    }

    [Test]
    public async Task AddPozicija_ValidData_CreatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PozAdd");
        await CreatePozicijaAsync(page, jmbg, "Add");
        await Expect(page.GetByTestId("tbody-pozicija")).ToContainTextAsync(ime, new() { Timeout = 10_000 });
        await DeletePozicijaAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task EditPozicija_ValidData_UpdatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PozEdit");
        await CreatePozicijaAsync(page, jmbg, "Edit");
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-pozicija").FillAsync(ime);
        var row = page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = ime });
        await row.GetByRole(AriaRole.Button, new() { Name = "Izmeni" }).ClickAsync();
        await Expect(page.GetByTestId("pozicija-form")).ToBeVisibleAsync();
        var noviNaziv = $"Inženjer_Edit_{DateTime.UtcNow:HHmmssfff}";
        await page.GetByTestId("pozicija-naziv").ClearAsync();
        await page.GetByTestId("pozicija-naziv").FillAsync(noviNaziv);
        await page.GetByTestId("save-pozicija-btn").ClickAsync();
        await Expect(page.GetByTestId("pozicija-form")).Not.ToBeVisibleAsync(new() { Timeout = 10_000 });
        var notification = page.Locator(".notification").First;
        await Expect(notification).ToBeVisibleAsync();
        var text = await notification.TextContentAsync();
        Assert.That(text, Does.Contain("uspešno"));
        await Expect(page.GetByTestId("tbody-pozicija")).ToContainTextAsync(noviNaziv, new() { Timeout = 10_000 });
        await DeletePozicijaAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeletePozicija_ConfirmButton_DeletesRecord()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PozDel");
        await CreatePozicijaAsync(page, jmbg, "Del");
        await DeletePozicijaAsync(page, ime);
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-pozicija").FillAsync(ime);
        await Expect(page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = ime })).ToHaveCountAsync(0, new() { Timeout = 5_000 });
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task SearchPozicija_FiltersTable()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime1, jmbg1) = await CreateZaposleniAsync(page, "PozSearch1");
        var (ime2, jmbg2) = await CreateZaposleniAsync(page, "PozSearch2");
        await CreatePozicijaAsync(page, jmbg1, "Search1");
        await CreatePozicijaAsync(page, jmbg2, "Search2");
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-pozicija").FillAsync(ime1);
        await Expect(page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = ime1 })).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await Expect(page.GetByTestId("tbody-pozicija")).ToContainTextAsync(ime1);
        await Expect(page.GetByTestId("tbody-pozicija")).Not.ToContainTextAsync(ime2);
        await DeletePozicijaAsync(page, ime1);
        await DeletePozicijaAsync(page, ime2);
        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
        await page.Context.CloseAsync();
    }
}
