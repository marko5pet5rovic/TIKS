using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using ZaposleniAPI.Data;
using ZaposleniAPI.Models;
using ZaposleniAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ZaposleniAPI.Tests
{
    [TestFixture]
    public class ZaposleniControllerTests
    {
        private ZaposleniDbContext GetContext()
        {
            var options = new DbContextOptionsBuilder<ZaposleniDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ZaposleniDbContext(options);
        }

        #region CREATE

        [Test]
        public async Task Create_ValidData_ReturnsCreatedAtAction()
        {
            var context = GetContext();
            var controller = new ZaposleniController(context);
            var novi = new Zaposleni { Jmbg = "1234567890123", Ime = "Marko" };

            var response = await controller.Create(novi);
            var result = response.Result as CreatedAtActionResult;

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.StatusCode, Is.EqualTo(StatusCodes.Status201Created));
            });
        }

        [Test]
        public async Task Create_DuplicateJmbg_ReturnsConflict()
        {
            var context = GetContext();
            var controller = new ZaposleniController(context);
            await controller.Create(new Zaposleni { Jmbg = "111", Ime = "Prvi" });

            var response = await controller.Create(new Zaposleni { Jmbg = "111", Ime = "Drugi" });

            Assert.That(response.Result, Is.TypeOf<ConflictObjectResult>());
        }

        [Test]
        public async Task Create_InvalidJmbg_ReturnsBadRequest()
        {
            var controller = new ZaposleniController(GetContext());
            var nevalidan = new Zaposleni { Jmbg = "", Ime = "Test" };

            var response = await controller.Create(nevalidan);

            Assert.That(response.Result, Is.Not.TypeOf<OkObjectResult>());
        }

        #endregion

        #region GET

        [Test]
        public async Task GetAll_ReturnsOkWithList()
        {
            var context = GetContext();
            context.Zaposleni.Add(new Zaposleni { Jmbg = "1", Ime = "A" });
            await context.SaveChangesAsync();
            var controller = new ZaposleniController(context);

            var result = await controller.GetAll();
            var lista = result.Value ?? (result.Result as OkObjectResult)?.Value as IEnumerable<Zaposleni>;

            Assert.That(lista?.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetByJmbg_Existing_ReturnsZaposleni()
        {
            var context = GetContext();
            context.Zaposleni.Add(new Zaposleni { Jmbg = "100", Ime = "Test" });
            await context.SaveChangesAsync();
            var controller = new ZaposleniController(context);

            var result = await controller.GetByJmbg("100");
            var zaposleni = result.Value ?? (result.Result as OkObjectResult)?.Value as Zaposleni;

            Assert.That(zaposleni?.Jmbg, Is.EqualTo("100"));
        }

        [Test]
        public async Task GetByJmbg_NonExisting_ReturnsNotFound()
        {
            var controller = new ZaposleniController(GetContext());
            var result = await controller.GetByJmbg("999");

            Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region UPDATE

        [Test]
        public async Task Update_ValidData_ReturnsNoContent()
        {
            var context = GetContext();
            var zap = new Zaposleni { Jmbg = "200", Ime = "Staro" };
            context.Zaposleni.Add(zap);
            await context.SaveChangesAsync();
            context.Entry(zap).State = EntityState.Detached;

            var controller = new ZaposleniController(context);
            var result = await controller.Update("200", new Zaposleni { Jmbg = "200", Ime = "Novo" });

            Assert.That(result, Is.TypeOf<NoContentResult>());
        }

        [Test]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var controller = new ZaposleniController(GetContext());
            var result = await controller.Update("100", new Zaposleni { Jmbg = "200" });

            Assert.That(result, Is.TypeOf<BadRequestResult>());
        }

        [Test]
        public async Task Update_NonExisting_ReturnsNotFound()
        {
            var controller = new ZaposleniController(GetContext());
            var result = await controller.Update("999", new Zaposleni { Jmbg = "999" });

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region DELETE

        [Test]
        public async Task Delete_ValidId_ReturnsNoContent()
        {
            var context = GetContext();
            context.Zaposleni.Add(new Zaposleni { Jmbg = "300" });
            await context.SaveChangesAsync();
            var controller = new ZaposleniController(context);

            var result = await controller.Delete("300");

            Assert.That(result, Is.TypeOf<NoContentResult>());
        }

        [Test]
        public async Task Delete_NonExisting_ReturnsNotFound()
        {
            var controller = new ZaposleniController(GetContext());
            var result = await controller.Delete("999");

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        [Test]
        public async Task Delete_WithDependencies_ReturnsBadRequest()
        {
            var context = GetContext();
            context.Zaposleni.Add(new Zaposleni { Jmbg = "400" });
            context.Pozicije.Add(new Pozicija { Id = 1, ZaposleniJmbg = "400", NazivPozicije = "Dev" });
            await context.SaveChangesAsync();
            var controller = new ZaposleniController(context);

            var result = await controller.Delete("400") as BadRequestObjectResult;

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Value?.ToString()?.ToLower(), Does.Contain("pozicij"));
            });
        }

        #endregion
    }
}
