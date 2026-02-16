using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace ZaposleniManagement.PlaywrightTests.Tests;

[Parallelizable(ParallelScope.None)]
[TestFixture]
public class ProjekatTests : TestBase
{
    #region Pomocne metode

    private async Task<(string ime, string jmbg)> CreateMenadzerAsync(IPage page, string suffix)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Zaposleni" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var (ime, jmbg) = await CreateZaposleniAsync(page, suffix);
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.WaitForTimeoutAsync(1000);
        await page.GetByTestId("add-pozicija-btn").ClickAsync();
        var dropdown = page.GetByTestId("pozicija-zaposleni");
        await Expect(dropdown.Locator($"option[value='{jmbg}']")).ToHaveCountAsync(1, new() { Timeout = 10_000 });
        await dropdown.SelectOptionAsync(jmbg);
        await page.GetByTestId("pozicija-naziv").FillAsync("Manager");
        await page.GetByTestId("pozicija-datum-od").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-pozicija-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        return (ime, jmbg);
    }

    private async Task CreateProjekatAsync(IPage page, string jmbgMenadzera, string suffix = "")
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-projekat-btn").ClickAsync();
        await Expect(page.GetByTestId("projekat-form")).ToBeVisibleAsync();
        var dropdown = page.GetByTestId("projekat-menadzer");
        await Expect(dropdown.Locator($"option[value='{jmbgMenadzera}']")).ToHaveCountAsync(1, new() { Timeout = 10_000 });
        await dropdown.SelectOptionAsync(jmbgMenadzera);
        var selectedValue = await dropdown.InputValueAsync();
        Assert.That(selectedValue, Is.EqualTo(jmbgMenadzera), "Menadžer nije pravilno selektovan.");
        var datumOd = DateTime.Today.ToString("yyyy-MM-dd");
        var datumDo = DateTime.Today.AddMonths(6).ToString("yyyy-MM-dd");
        await page.GetByTestId("projekat-datum-od").FillAsync(datumOd);
        await page.GetByTestId("projekat-datum-do").FillAsync(datumDo);
        await page.GetByTestId("save-projekat-btn").ClickAsync();
        var form = page.GetByTestId("projekat-form");
        var notification = page.GetByTestId("notification");
        var task = await Task.WhenAny(
            Expect(form).Not.ToBeVisibleAsync(new() { Timeout = 10_000 }),
            Expect(notification).ToBeVisibleAsync(new() { Timeout = 5_000 })
        );

        if (await form.IsVisibleAsync())
        {
            string errorText = "";
            if (await notification.IsVisibleAsync())
                errorText = await notification.TextContentAsync() ?? "Unknown error";
            else
                errorText = "Forma nije zatvorena i nema notifikacije o grešci.";
            throw new Exception($"Kreiranje projekta nije uspelo: {errorText}");
        }

        await WaitForNotificationAsync(page);
    }
    private new async Task DeletePozicijuPoImenuAsync(IPage page, string imeZaposlenog)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Pozicije" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-pozicija").FillAsync(imeZaposlenog);
        await page.WaitForTimeoutAsync(500);
        var row = page.GetByTestId("tbody-pozicija").GetByRole(AriaRole.Row).Filter(new() { HasText = imeZaposlenog });

        if (await row.CountAsync() > 0)
        {
            await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
            await page.GetByTestId("confirm-delete-btn").ClickAsync();
            await WaitForNotificationAsync(page);
        }
        else
        {
            throw new Exception($"Nije pronađena pozicija za {imeZaposlenog} - brisanje zaposlenog će failovati!");
        }
    }

    private async Task<ILocator> FindProjekatRowAsync(IPage page, string imeMenadzera)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.WaitForTimeoutAsync(1000);

        await page.GetByTestId("search-projekat").FillAsync(imeMenadzera);
        await page.WaitForTimeoutAsync(1000);

        var row = page.GetByTestId("tbody-projekat")
                      .GetByRole(AriaRole.Row)
                      .Filter(new() { HasText = imeMenadzera });

        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 10_000 });
        return row;
    }

    private async Task DeleteProjekatAsync(IPage page, string imeMenadzera)
    {
        var row = await FindProjekatRowAsync(page, imeMenadzera);
        await page.WaitForTimeoutAsync(500);
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("confirm-delete-btn").ClickAsync();
        await WaitForNotificationAsync(page);
        await Expect(row).ToHaveCountAsync(0, new() { Timeout = 5_000 });
    }

    #endregion

    #region CREATE tests

    [Test]
    public async Task AddProjekat_ValidData_CreatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateMenadzerAsync(page, "Add");
        await CreateProjekatAsync(page, jmbg, "Add");
        await Expect(page.GetByTestId("tbody-projekat")).ToContainTextAsync(ime, new() { Timeout = 10_000 });
        await DeleteProjekatAsync(page, ime);
        await DeletePozicijuPoImenuAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task AddProjekat_DuplicateMenadzer_CreatesMultipleProjects()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateMenadzerAsync(page, "Multi");
        await CreateProjekatAsync(page, jmbg, "Multi1");
        await CreateProjekatAsync(page, jmbg, "Multi2");
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.GetByTestId("search-projekat").FillAsync(ime);
        var rows = page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row).Filter(new() { HasText = ime });
        while (await rows.CountAsync() > 0)
        {
            await rows.First.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
            await page.GetByTestId("confirm-delete-btn").ClickAsync();
            await WaitForNotificationAsync(page);
            await page.WaitForTimeoutAsync(500);
        }
        await DeletePozicijuPoImenuAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task AddProjekat_WithoutMenadzer_ShowsValidationError()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("add-projekat-btn").ClickAsync();
        await Expect(page.GetByTestId("projekat-form")).ToBeVisibleAsync();
        await page.GetByTestId("projekat-datum-od").FillAsync(DateTime.Today.ToString("yyyy-MM-dd"));
        await page.GetByTestId("projekat-datum-do").FillAsync(DateTime.Today.AddMonths(6).ToString("yyyy-MM-dd"));
        await page.GetByTestId("save-projekat-btn").ClickAsync();
        await Expect(page.GetByTestId("projekat-form")).ToBeVisibleAsync();
        var menadzerDropdown = page.GetByTestId("projekat-menadzer");
        await Expect(menadzerDropdown).ToBeVisibleAsync();
        var selectedValue = await menadzerDropdown.InputValueAsync();
        Assert.That(selectedValue, Is.EqualTo(""), "Dropdown treba da bude prazan");
        await page.Context.CloseAsync();
    }
    #endregion

    #region GET tests

    [Test]
    public async Task GetAllProjekti_DisplaysAllProjects()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        string suffix1 = $"G1_{DateTime.Now:HHmmssfff}";
        string suffix2 = $"G2_{DateTime.Now:HHmmssfff}";
        var (ime1, jmbg1) = await CreateMenadzerAsync(page, suffix1);
        var (ime2, jmbg2) = await CreateMenadzerAsync(page, suffix2);
        await CreateProjekatAsync(page, jmbg1, suffix1);
        await CreateProjekatAsync(page, jmbg2, suffix2);
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-projekat").ClearAsync();
        await Task.Delay(500);
        var tabela = page.GetByTestId("tbody-projekat");
        await Expect(tabela).ToContainTextAsync(ime1);
        await Expect(tabela).ToContainTextAsync(ime2);
        var rows = page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row);
        int count = await rows.CountAsync();
        Assert.That(count, Is.AtLeast(2), "Tabela bi trebala imati barem 2 projekta.");

        await DeleteProjekatAsync(page, ime1);
        await DeleteProjekatAsync(page, ime2);
        await DeletePozicijuPoImenuAsync(page, ime1);
        await DeletePozicijuPoImenuAsync(page, ime2);
        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
        await page.Context.CloseAsync();
    }


    [Test]
    public async Task SearchProjekat_FiltersTable()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime1, jmbg1) = await CreateMenadzerAsync(page, "S1");
        var (ime2, jmbg2) = await CreateMenadzerAsync(page, "S2");
        await CreateProjekatAsync(page, jmbg1, "P1");
        await CreateProjekatAsync(page, jmbg2, "P2");
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.GetByTestId("search-projekat").FillAsync(ime1);
        await Expect(page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row).Filter(new() { HasText = ime1 })).ToHaveCountAsync(1);

        await DeleteProjekatAsync(page, ime1);
        await DeleteProjekatAsync(page, ime2);
        await DeletePozicijuPoImenuAsync(page, ime1);
        await DeletePozicijuPoImenuAsync(page, ime2);
        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
        await page.Context.CloseAsync();
    }

    #endregion

    #region UPDATE tests

    [Test]
    public async Task EditProjekat_ValidData_UpdatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateMenadzerAsync(page, "Edit");
        await CreateProjekatAsync(page, jmbg, "Edit");
        var row = await FindProjekatRowAsync(page, ime);
        await row.GetByRole(AriaRole.Button, new() { Name = "Izmeni" }).ClickAsync();
        await Expect(page.GetByTestId("projekat-form")).ToBeVisibleAsync();
        var noviDatumDo = DateTime.Today.AddMonths(12).ToString("yyyy-MM-dd");
        await page.GetByTestId("projekat-datum-do").ClearAsync();
        await page.GetByTestId("projekat-datum-do").FillAsync(noviDatumDo);
        await page.GetByTestId("save-projekat-btn").ClickAsync();
        await Expect(page.GetByTestId("projekat-form")).Not.ToBeVisibleAsync(new() { Timeout = 10_000 });
        await WaitForNotificationAsync(page);
        await Expect(page.GetByTestId("tbody-projekat")).ToContainTextAsync(noviDatumDo, new() { Timeout = 10_000 });

        await DeleteProjekatAsync(page, ime);
        await DeletePozicijuPoImenuAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    #endregion

    #region DELETE tests

    [Test]
    public async Task DeleteProjekat_ConfirmButton_DeletesRecord()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateMenadzerAsync(page, "Del");
        await CreateProjekatAsync(page, jmbg, "Del");
        await DeleteProjekatAsync(page, ime);
        await page.GetByRole(AriaRole.Button, new() { Name = "Projekti" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByTestId("search-projekat").FillAsync(ime);
        await Expect(page.GetByTestId("tbody-projekat").GetByRole(AriaRole.Row).Filter(new() { HasText = ime })).ToHaveCountAsync(0, new() { Timeout = 5_000 });

        await DeletePozicijuPoImenuAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeleteProjekat_CancelButton_DoesNotDelete()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, jmbg) = await CreateMenadzerAsync(page, "Cancel");
        await CreateProjekatAsync(page, jmbg, "Cancel");
        var row = await FindProjekatRowAsync(page, ime);
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("cancel-modal-btn").ClickAsync();
        await page.WaitForTimeoutAsync(500);
        await Expect(page.GetByTestId("confirm-modal")).Not.ToBeVisibleAsync(new() { Timeout = 5000 });
        await Expect(row).ToBeVisibleAsync();

        await DeleteProjekatAsync(page, ime);
        await DeletePozicijuPoImenuAsync(page, ime);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    #endregion
}