using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace ZaposleniManagement.PlaywrightTests.Tests;

[Parallelizable(ParallelScope.None)]
[TestFixture]
public class PlataTests : TestBase
{
    private async Task CreatePlataAsync(IPage page, string jmbgZaposlenog, string suffix = "")
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Plate" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-plata-btn").ClickAsync();
        await Expect(page.GetByTestId("plata-form")).ToBeVisibleAsync();
        var dropdown = page.GetByTestId("plata-zaposleni");
        await Expect(dropdown.Locator($"option[value='{jmbgZaposlenog}']")).ToHaveCountAsync(1, new() { Timeout = 10_000 });
        await dropdown.SelectOptionAsync(jmbgZaposlenog);
        await page.GetByTestId("plata-iznos").FillAsync("75000");
        await page.GetByTestId("plata-datum-isplate").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-plata-btn").ClickAsync();
        var notification = page.GetByTestId("notification");
        await Expect(notification).ToBeVisibleAsync(new() { Timeout = 10_000 });
        var notifText = await notification.TextContentAsync();

        if (!notifText?.Contains("uspešno") ?? true)
        {
            Assert.Fail($"Greška: {notifText}");
        }
        await Task.Delay(500);
    }

    private async Task DeletePlataAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Plate" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-plata").FillAsync(imeZaposlenog);
        var row = page.GetByTestId("tbody-plata").GetByRole(AriaRole.Row).Filter(new() { HasText = imeZaposlenog });
        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
    }

    [Test]
    public async Task AddPlata_ValidData_CreatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PlataAdd");
        await CreatePlataAsync(page, jmbg, "Add");
        await Expect(page.GetByTestId("tbody-plata")).ToContainTextAsync(ime, new() { Timeout = 10_000 });
        await DeletePlataAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task EditPlata_ValidData_UpdatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PlataEdit");
        await CreatePlataAsync(page, jmbg, "Edit");
        await page.GetByRole(AriaRole.Button, new() { Name = "Plate" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-plata").FillAsync(ime);
        var row = page.GetByTestId("tbody-plata").GetByRole(AriaRole.Row).Filter(new() { HasText = ime });
        await row.GetByRole(AriaRole.Button, new() { Name = "Izmeni" }).ClickAsync();
        await Expect(page.GetByTestId("plata-form")).ToBeVisibleAsync();
        var noviIznos = "82000";
        await page.GetByTestId("plata-iznos").ClearAsync();
        await page.GetByTestId("plata-iznos").FillAsync(noviIznos);
        await page.GetByTestId("save-plata-btn").ClickAsync();
        await Expect(page.GetByTestId("plata-form")).Not.ToBeVisibleAsync(new() { Timeout = 10_000 });
        await WaitForNotificationAsync(page);
        await Expect(page.GetByTestId("tbody-plata")).ToContainTextAsync(noviIznos, new() { Timeout = 10_000 });
        await DeletePlataAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeletePlata_ConfirmButton_DeletesRecord()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateZaposleniAsync(page, "PlataDel");
        await CreatePlataAsync(page, jmbg, "Del");
        await DeletePlataAsync(page, ime);
        await page.GetByRole(AriaRole.Button, new() { Name = "Plate" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-plata").FillAsync(ime);
        await Expect(page.GetByTestId("tbody-plata").GetByRole(AriaRole.Row).Filter(new() { HasText = ime })).ToHaveCountAsync(0, new() { Timeout = 5_000 });
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task SearchPlata_FiltersTable()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime1, jmbg1) = await CreateZaposleniAsync(page, "PlataSearch1");
        var (ime2, jmbg2) = await CreateZaposleniAsync(page, "PlataSearch2");
        await CreatePlataAsync(page, jmbg1, "Search1");
        await CreatePlataAsync(page, jmbg2, "Search2");
        await page.GetByRole(AriaRole.Button, new() { Name = "Plate" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-plata").FillAsync(ime1);
        await Expect(page.GetByTestId("tbody-plata").GetByRole(AriaRole.Row).Filter(new() { HasText = ime1 })).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await Expect(page.GetByTestId("tbody-plata")).ToContainTextAsync(ime1);
        await Expect(page.GetByTestId("tbody-plata")).Not.ToContainTextAsync(ime2);
        await DeletePlataAsync(page, ime1);
        await DeletePlataAsync(page, ime2);
        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
        await page.Context.CloseAsync();
    }
}