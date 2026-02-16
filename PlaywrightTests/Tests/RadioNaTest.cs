using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace ZaposleniManagement.PlaywrightTests.Tests;

[Parallelizable(ParallelScope.None)]
[TestFixture]
public class RadioNaTests : TestBase
{
    private async Task<(int projekatId, int pozicijaId, string imeZaposlenog, string jmbgZaposlenog)> CreatePrerequisitesAsync(IPage page, string suffix)
    {
        var (ime, jmbg) = await CreateZaposleniAsync(page, suffix);
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.GetByTestId("add-pozicija-btn").ClickAsync();
        await page.GetByTestId("pozicija-zaposleni").SelectOptionAsync(jmbg);
        await page.GetByTestId("pozicija-naziv").FillAsync($"Inženjer_{suffix}");
        await page.GetByTestId("pozicija-datum-od").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-pozicija-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        var pozIdCell = page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).First.Locator("td").First;
        int pozicijaId = int.Parse(await pozIdCell.TextContentAsync() ?? "0");
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.GetByTestId("add-projekat-btn").ClickAsync();
        await page.GetByTestId("projekat-menadzer").SelectOptionAsync(jmbg);
        await page.GetByTestId("projekat-datum-od").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("projekat-datum-do").FillAsync(DateTime.Today.AddMonths(6).ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-projekat-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        var projIdCell = page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row).First.Locator("td").First;
        int projekatId = int.Parse(await projIdCell.TextContentAsync() ?? "0");
        return (projekatId, pozicijaId, ime, jmbg);
    }

    private async Task<int> CreateRadioNaAsync(IPage page, int projekatId, int pozicijaId, string suffix = "")
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Radio Na" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-radioNa-btn").ClickAsync();
        await Expect(page.GetByTestId("radioNa-form")).ToBeVisibleAsync();
        await page.GetByTestId("radioNa-projekat").SelectOptionAsync(projekatId.ToString());
        await page.GetByTestId("radioNa-pozicija").SelectOptionAsync(pozicijaId.ToString());
        string opis = $"Opis RadioNa {suffix}";
        await page.GetByTestId("radioNa-opis").FillAsync(opis);
        await page.GetByTestId("save-radioNa-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        await page.GetByTestId("search-radioNa").ClearAsync();
        await page.GetByTestId("search-radioNa").FillAsync(opis);
        var radioNaIdCell = page.GetByTestId("tbody-radioNa").GetByRole(AriaRole.Row).Filter(new() { HasText = opis }).Locator("td").First;
        string idRaw = await radioNaIdCell.TextContentAsync() ?? "0";
        return int.Parse(idRaw);
    }

    private async Task DeleteRadioNaAsync(IPage page, int radioNaId)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Radio Na" }).ClickAsync();
        await page.GetByTestId("search-radioNa").ClearAsync();
        await Task.Delay(500);

        var row = page.GetByTestId("tbody-radioNa").GetByRole(AriaRole.Row).Filter(new()
        {
            Has = page.Locator("td").First.GetByText(radioNaId.ToString(), new() { Exact = true })
        });

        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
    }

    private async Task DeleteProjekatAsync(IPage page, string imeMenadzera)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.GetByTestId("search-projekat").FillAsync(imeMenadzera);
        var row = page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row).Filter(new() { HasText = imeMenadzera });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
    }

    private async Task DeletePozicijaAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.GetByTestId("search-pozicija").FillAsync(imeZaposlenog);
        var row = page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = imeZaposlenog });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
    }

    [Test]
    public async Task AddRadioNa_ValidData_CreatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (projekatId, pozicijaId, ime, jmbg) = await CreatePrerequisitesAsync(page, "Add");
        int radioNaId = await CreateRadioNaAsync(page, projekatId, pozicijaId, "Add");
        await page.GetByRole(AriaRole.Button, new() { Name = "Radio Na" }).ClickAsync();
        await Expect(page.GetByTestId("tbody-radioNa")).ToContainTextAsync(radioNaId.ToString());

        await DeleteRadioNaAsync(page, radioNaId);
        await DeleteProjekatAsync(page, ime);
        await DeletePozicijaAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
    }

    [Test]
    public async Task EditRadioNa_ValidData_UpdatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (projekatId, pozicijaId, ime, jmbg) = await CreatePrerequisitesAsync(page, "Edit");
        int radioNaId = await CreateRadioNaAsync(page, projekatId, pozicijaId, "Edit");
        await page.GetByRole(AriaRole.Button, new() { Name = "Radio Na" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-radioNa").ClearAsync();
        var row = page.GetByTestId("tbody-radioNa").GetByRole(AriaRole.Row).Filter(new()
        {
            Has = page.Locator("td").First.GetByText(radioNaId.ToString(), new() { Exact = true })
        });

        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await row.GetByRole(AriaRole.Button, new() { Name = "Izmeni" }).ClickAsync();
        await Expect(page.GetByTestId("radioNa-form")).ToBeVisibleAsync();
        string unikatniSufiks = DateTime.Now.ToString("HHmmssfff");
        string noviOpis = $"Izmenjen opis {unikatniSufiks}";
        await page.GetByTestId("radioNa-opis").ClearAsync();
        await page.GetByTestId("radioNa-opis").FillAsync(noviOpis);
        await page.GetByTestId("save-radioNa-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        await Expect(page.GetByTestId("radioNa-form")).Not.ToBeVisibleAsync(new() { Timeout = 10_000 });
        await page.GetByTestId("search-radioNa").ClearAsync();
        await Task.Delay(1000);
        await Expect(page.GetByTestId("tbody-radioNa")).ToContainTextAsync(noviOpis, new() { Timeout = 15_000 });

        await DeleteRadioNaAsync(page, radioNaId);
        await DeleteProjekatAsync(page, ime);
        await DeletePozicijaAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeleteRadioNa_ConfirmButton_DeletesRecord()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (projekatId, pozicijaId, ime, jmbg) = await CreatePrerequisitesAsync(page, "Del");
        int radioNaId = await CreateRadioNaAsync(page, projekatId, pozicijaId, "Del");
        await DeleteRadioNaAsync(page, radioNaId);
        await Expect(page.GetByTestId("tbody-radioNa").GetByText(radioNaId.ToString(), new() { Exact = true })).ToHaveCountAsync(0);

        await DeleteProjekatAsync(page, ime);
        await DeletePozicijaAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
    }

    [Test]
    public async Task SearchRadioNa_FiltersTable()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        string ts = DateTime.Now.ToString("HHmmssfff");
        string sufiks1 = $"S1_{ts}";
        string sufiks2 = $"S2_{ts}";
        string ocekivaniOpis1 = $"Opis RadioNa {sufiks1}";
        string ocekivaniOpis2 = $"Opis RadioNa {sufiks2}";
        var (projId1, pozId1, ime1, jmbg1) = await CreatePrerequisitesAsync(page, sufiks1);
        int radioId1 = await CreateRadioNaAsync(page, projId1, pozId1, sufiks1);
        var (projId2, pozId2, ime2, jmbg2) = await CreatePrerequisitesAsync(page, sufiks2);
        int radioId2 = await CreateRadioNaAsync(page, projId2, pozId2, sufiks2);
        await page.GetByRole(AriaRole.Button, new() { Name = "Radio Na" }).ClickAsync();
        var searchInput = page.GetByTestId("search-radioNa");
        await searchInput.FillAsync(ocekivaniOpis1);
        await Task.Delay(500);
        await Expect(page.GetByTestId("tbody-radioNa")).ToContainTextAsync(ocekivaniOpis1);
        await Expect(page.GetByTestId("tbody-radioNa")).Not.ToContainTextAsync(ocekivaniOpis2);
        await searchInput.ClearAsync();
        await searchInput.FillAsync(ocekivaniOpis2);
        await Task.Delay(500);
        await Expect(page.GetByTestId("tbody-radioNa")).ToContainTextAsync(ocekivaniOpis2);
        await Expect(page.GetByTestId("tbody-radioNa")).Not.ToContainTextAsync(ocekivaniOpis1);

        await searchInput.ClearAsync();
        await DeleteRadioNaAsync(page, radioId1);
        await DeleteRadioNaAsync(page, radioId2);
        await DeleteProjekatAsync(page, ime1);
        await DeleteProjekatAsync(page, ime2);
        await DeletePozicijaAsync(page, ime1);
        await DeletePozicijaAsync(page, ime2);
        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
    }
}