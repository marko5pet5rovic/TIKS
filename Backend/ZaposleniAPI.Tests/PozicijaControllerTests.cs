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
    public class PozicijaControllerTests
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
        public async Task Create_ValidPozicija_ReturnsCreatedAtAction()
        {
            var controller = new PozicijaController(GetContext());
            var p = new Pozicija { Id = 1, NazivPozicije = "Software Engineer" };

            var response = await controller.Create(p);
            var result = response.Result as CreatedAtActionResult;

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.StatusCode, Is.EqualTo(StatusCodes.Status201Created));
            });
        }

        [Test]
        public async Task Create_DuplicateId_ReturnsConflict()
        {
            var context = GetContext();
            context.Pozicije.Add(new Pozicija { Id = 10, NazivPozicije = "Original" });
            await context.SaveChangesAsync();
            
            var controller = new PozicijaController(context);
            var response = await controller.Create(new Pozicija { Id = 10, NazivPozicije = "Duplikat" });

            Assert.That(response.Result, Is.TypeOf<ConflictObjectResult>().Or.TypeOf<ConflictResult>());
        }

        [Test]
        public async Task Create_NullObject_ReturnsBadRequest()
        {
            var controller = new PozicijaController(GetContext());
            var response = await controller.Create(null!);

            Assert.That(response.Result, Is.TypeOf<BadRequestObjectResult>().Or.TypeOf<BadRequestResult>());
        }

        #endregion

        #region GET

        [Test]
        public async Task GetAll_ReturnsPositionsList()
        {
            var context = GetContext();
            var z = new Zaposleni { Jmbg = "123", Ime = "Test" };
            context.Zaposleni.Add(z);
            context.Pozicije.Add(new Pozicija { Id = 10, NazivPozicije = "Dev", ZaposleniJmbg = "123" });
            context.Pozicije.Add(new Pozicija { Id = 20, NazivPozicije = "QA", ZaposleniJmbg = "123" });
            await context.SaveChangesAsync();

            var controller = new PozicijaController(context);
            var result = await controller.GetAll();

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.Not.Null);
                Assert.That(result.Value!.Count(), Is.EqualTo(2));
            });
        }

        [Test]
        public async Task GetById_ExistingId_ReturnsPozicija()
        {
            var context = GetContext();
            var z = new Zaposleni { Jmbg = "456", Ime = "Test2" };
            context.Zaposleni.Add(z);
            context.Pozicije.Add(new Pozicija { Id = 5, NazivPozicije = "Manager", ZaposleniJmbg = "456" });
            await context.SaveChangesAsync();

            var controller = new PozicijaController(context);
            var result = await controller.GetById(5);

            Assert.That(result.Value?.ZaposleniJmbg, Is.EqualTo("456"));
        }

        [Test]
        public async Task GetById_NonExisting_ReturnsNotFound()
        {
            var controller = new PozicijaController(GetContext());
            var result = await controller.GetById(999);

            Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region UPDATE
        [Test]
        public async Task Update_ValidPozicija_PersistsChangesInDatabase()
        {
            var context = GetContext();
            var p = new Pozicija { Id = 1, NazivPozicije = "Old Name" };
            context.Pozicije.Add(p);
            await context.SaveChangesAsync();
            
            context.Entry(p).State = EntityState.Detached;

            var controller = new PozicijaController(context);
            var noviPodaci = new Pozicija { Id = 1, NazivPozicije = "New Name" };
            var result = await controller.Update(1, noviPodaci);

            Assert.Multiple(async () =>
            {
                Assert.That(result, Is.TypeOf<NoContentResult>());

                var pozicijaIzBaze = await context.Pozicije.FindAsync(1);

                Assert.That(pozicijaIzBaze, Is.Not.Null);
                Assert.That(pozicijaIzBaze!.NazivPozicije, Is.EqualTo("New Name"), 
                    "Ime u bazi nije ažurirano na 'New Name'!");
                    
                Assert.That(pozicijaIzBaze.NazivPozicije, Is.Not.EqualTo("Old Name"));
            });
        }

        [Test]
        public async Task Update_MismatchedId_ReturnsBadRequest()
        {
            var controller = new PozicijaController(GetContext());
            var result = await controller.Update(1, new Pozicija { Id = 2 });

            Assert.That(result, Is.TypeOf<BadRequestResult>());
        }

        [Test]
        public async Task Update_NonExisting_ReturnsNotFound()
        {
            var controller = new PozicijaController(GetContext());
            var result = await controller.Update(99, new Pozicija { Id = 99 });

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region DELETE

        [Test]
        public async Task Delete_ValidId_ReturnsNoContent()
        {
            var context = GetContext();
            context.Pozicije.Add(new Pozicija { Id = 7 });
            await context.SaveChangesAsync();

            var controller = new PozicijaController(context);
            var result = await controller.Delete(7);

            Assert.That(result, Is.TypeOf<NoContentResult>());
        }

        [Test]
        public async Task Delete_PozicijaInUseInRadioNa_ReturnsBadRequest()
        {
            var context = GetContext();
            context.Pozicije.Add(new Pozicija { Id = 50 });
            context.RadioNaVeze.Add(new RadioNa { Id = 1, PozicijaId = 50, ProjekatId = 1 });
            await context.SaveChangesAsync();

            var controller = new PozicijaController(context);
            var result = await controller.Delete(50);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
                var badRequest = result as BadRequestObjectResult;
                Assert.That(badRequest!.Value!.ToString(), Does.Contain("Radio Na"));
            });
        }

        [Test]
        public async Task Delete_NonExisting_ReturnsNotFound()
        {
            var controller = new PozicijaController(GetContext());
            var result = await controller.Delete(999);

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        #endregion
    }
}
