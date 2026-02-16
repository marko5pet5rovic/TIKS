using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using NUnit.Framework;
using System.Threading.Tasks;

namespace ZaposleniManagement.PlaywrightTests.Tests;

[Parallelizable(ParallelScope.None)]
[TestFixture]
public class ZaposleniTests : TestBase
{
    [Test]
    public async Task HomePage_LoadsSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        await Expect(page.GetByTestId("page-title")).ToContainTextAsync("Sistem za upravljanje zaposlenima");
        await Expect(page.GetByTestId("table-zaposleni")).ToBeVisibleAsync();
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task AddZaposleni_ShowsForm_WhenButtonClicked()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        await page.GetByTestId("add-zaposleni-btn").ClickAsync();
        await Expect(page.GetByTestId("zaposleni-form")).ToBeVisibleAsync();
        await page.Context.CloseAsync();
    }

    [TestCase("QA")]
    [TestCase("DevOps")]
    [TestCase("Admin")]
    public async Task AddZaposleni_ValidData_CreatesSuccessfully(string suffix)
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, _) = await CreateZaposleniAsync(page, suffix);
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task AddZaposleni_DuplicateJMBG_ShowsError()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime1, jmbg) = await CreateZaposleniAsync(page, "dup");
        await page.GetByTestId("add-zaposleni-btn").ClickAsync();
        await page.GetByTestId("zaposleni-jmbg").FillAsync(jmbg);
        await page.GetByTestId("zaposleni-ime").FillAsync("Drugi");
        await page.GetByTestId("zaposleni-prezime").FillAsync("Test");
        await page.GetByTestId("zaposleni-datum-rodjenja").FillAsync("1990-01-01");
        await page.GetByTestId("zaposleni-email").FillAsync("drugi@example.com");
        await page.GetByTestId("save-zaposleni-btn").ClickAsync();
        var notification = page.GetByTestId("notification");
        await Expect(notification).ToBeVisibleAsync(new() { Timeout = 5_000 });
        var text = await notification.TextContentAsync();
        Assert.That(text, Does.Contain("JMBG"), $"Očekivana greška sadrži 'JMBG', ali je dobijeno: {text}");

        await DeleteZaposleniAsync(page, ime1);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task AddZaposleni_EmptyRequiredFields_ShowsValidation()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        await page.GetByTestId("add-zaposleni-btn").ClickAsync();
        await page.GetByTestId("save-zaposleni-btn").ClickAsync();
        await Expect(page.GetByTestId("zaposleni-form")).ToBeVisibleAsync();
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task EditZaposleni_ValidData_UpdatesSuccessfully()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (originalIme, _) = await CreateZaposleniAsync(page, "edit");
        await page.GetByTestId("search-zaposleni").FillAsync(originalIme);
        var row = page.GetByTestId("tbody-zaposleni").GetByRole(AriaRole.Row).Filter(new() { HasText = originalIme });
        await Expect(row).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await row.GetByRole(AriaRole.Button, new() { Name = "Izmeni" }).ClickAsync();
        await Expect(page.GetByTestId("zaposleni-form")).ToBeVisibleAsync();
        await WaitForNotificationAsync(page);
        var novoIme = $"Izmenjeno_{DateTime.UtcNow:HHmmssfff}";
        await page.GetByTestId("zaposleni-ime").ClearAsync();
        await page.GetByTestId("zaposleni-ime").FillAsync(novoIme);
        await page.GetByTestId("save-zaposleni-btn").ClickAsync();
        await Expect(page.GetByTestId("zaposleni-form")).Not.ToBeVisibleAsync(new() { Timeout = 10_000 });
        await WaitForNotificationAsync(page);
        await page.GetByTestId("search-zaposleni").ClearAsync();
        await Expect(page.GetByTestId("tbody-zaposleni")).ToContainTextAsync(novoIme, new() { Timeout = 10_000 });

        await DeleteZaposleniAsync(page, novoIme);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeleteZaposleni_CancelButton_ClosesModal()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, _) = await CreateZaposleniAsync(page, "cancel");
        await page.GetByTestId("search-zaposleni").FillAsync(ime);
        var row = page.GetByTestId("tbody-zaposleni").GetByRole(AriaRole.Row).Filter(new() { HasText = ime });
        await row.GetByRole(AriaRole.Button, new() { Name = "Obriši" }).ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).ToBeVisibleAsync();
        await page.GetByTestId("cancel-modal-btn").ClickAsync();
        await Expect(page.GetByTestId("confirm-modal")).Not.ToBeVisibleAsync();

        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task DeleteZaposleni_ConfirmButton_DeletesRecord()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime, _) = await CreateZaposleniAsync(page, "delete");
        await DeleteZaposleniAsync(page, ime);
        await page.Context.CloseAsync();
    }

    [Test]
    public async Task SearchZaposleni_FiltersTable()
    {
        var page = await OpenNewPageAsync();
        await page.GotoAsync(BaseUrl);
        var (ime1, _) = await CreateZaposleniAsync(page, "search1");
        var (ime2, _) = await CreateZaposleniAsync(page, "search2");
        await page.GetByTestId("search-zaposleni").FillAsync(ime1);
        await Expect(page.GetByTestId("tbody-zaposleni").GetByRole(AriaRole.Row).Filter(new() { HasText = ime1 })).ToHaveCountAsync(1, new() { Timeout = 5_000 });
        await Expect(page.GetByTestId("tbody-zaposleni")).ToContainTextAsync(ime1);
        await Expect(page.GetByTestId("tbody-zaposleni")).Not.ToContainTextAsync(ime2);

        await DeleteZaposleniAsync(page, ime1);
        await DeleteZaposleniAsync(page, ime2);
        await page.Context.CloseAsync();
    }
}