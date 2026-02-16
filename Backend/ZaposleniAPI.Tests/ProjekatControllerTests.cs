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
    public class ProjekatControllerTests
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
        public async Task Create_ValidProjekat_ReturnsCreatedAtAction()
        {
            var controller = new ProjekatController(GetContext());
            var p = new Projekat { Id = 1, MenadzerJmbg = "1234567890123", DatumOd = DateTime.Now };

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
            context.Projekti.Add(new Projekat { Id = 10, MenadzerJmbg = "123" });
            await context.SaveChangesAsync();

            var controller = new ProjekatController(context);
            var response = await controller.Create(new Projekat { Id = 10, MenadzerJmbg = "456" });

            Assert.That(response.Result, Is.TypeOf<ConflictResult>().Or.TypeOf<ConflictObjectResult>());
        }

        [Test]
        public async Task Create_NullObject_ReturnsBadRequest()
        {
            var controller = new ProjekatController(GetContext());
            var response = await controller.Create(null!);

            Assert.That(response.Result, Is.TypeOf<BadRequestResult>().Or.TypeOf<BadRequestObjectResult>());
        }

        #endregion

        #region GET

        [Test]
        public async Task GetAll_ReturnsProjektiList()
        {
            var context = GetContext();
            var m = new Zaposleni { Jmbg = "999", Ime = "Glavni" };
            context.Zaposleni.Add(m);
            context.Projekti.Add(new Projekat { Id = 1, MenadzerJmbg = "999" });
            context.Projekti.Add(new Projekat { Id = 2, MenadzerJmbg = "999" });
            await context.SaveChangesAsync();

            var controller = new ProjekatController(context);
            var result = await controller.GetAll();

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.Not.Null);
                Assert.That(result.Value!.Count(), Is.EqualTo(2));
            });
        }

        [Test]
        public async Task GetById_ExistingId_ReturnsProjekat()
        {
            var context = GetContext();
            var m = new Zaposleni { Jmbg = "888", Ime = "Boss" };
            context.Zaposleni.Add(m);
            context.Projekti.Add(new Projekat { Id = 10, MenadzerJmbg = "888" });
            await context.SaveChangesAsync();

            var controller = new ProjekatController(context);
            var result = await controller.GetById(10);

            Assert.That(result.Value?.Id, Is.EqualTo(10));
        }

        [Test]
        public async Task GetById_NonExisting_ReturnsNotFound()
        {
            var controller = new ProjekatController(GetContext());
            var result = await controller.GetById(999);

            Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region UPDATE

        [Test]
        public async Task Update_ValidProjekat_ReturnsNoContent()
        {
            var context = GetContext();
            var p = new Projekat { Id = 1, MenadzerJmbg = "777" };
            context.Projekti.Add(p);
            await context.SaveChangesAsync();
            context.Entry(p).State = EntityState.Detached;

            var controller = new ProjekatController(context);
            var result = await controller.Update(1, new Projekat { Id = 1, MenadzerJmbg = "777" });

            Assert.That(result, Is.TypeOf<NoContentResult>());
        }

        [Test]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var controller = new ProjekatController(GetContext());
            var result = await controller.Update(1, new Projekat { Id = 2 });

            Assert.That(result, Is.TypeOf<BadRequestResult>());
        }

        [Test]
        public async Task Update_NonExisting_ReturnsNotFound()
        {
            var controller = new ProjekatController(GetContext());
            var result = await controller.Update(99, new Projekat { Id = 99 });

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        #endregion

        #region DELETE

        [Test]
        public async Task Delete_ExistingId_ReturnsNoContent()
        {
            var context = GetContext();
            context.Projekti.Add(new Projekat { Id = 7, MenadzerJmbg = "444" });
            await context.SaveChangesAsync();

            var controller = new ProjekatController(context);
            var result = await controller.Delete(7);

            Assert.That(result, Is.TypeOf<NoContentResult>());
        }

        [Test]
        public async Task Delete_ProjekatInUse_ReturnsBadRequest()
        {
            var context = GetContext();
            context.Projekti.Add(new Projekat { Id = 5, MenadzerJmbg = "555" });
            context.RadioNaVeze.Add(new RadioNa { Id = 1, ProjekatId = 5, PozicijaId = 1 });
            await context.SaveChangesAsync();

            var controller = new ProjekatController(context);
            var result = await controller.Delete(5);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
                var badRequest = result as BadRequestObjectResult;
                Assert.That(badRequest!.Value!.ToString(), Does.Contain("Projekat se koristi"));
            });
        }

        [Test]
        public async Task Delete_NonExisting_ReturnsNotFound()
        {
            var controller = new ProjekatController(GetContext());
            var result = await controller.Delete(999);

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        #endregion
    }
}
