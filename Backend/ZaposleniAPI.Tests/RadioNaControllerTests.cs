using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using ZaposleniAPI.Data;
using ZaposleniAPI.Models;
using ZaposleniAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ZaposleniAPI.Tests
{
    [TestFixture]
    public class RadioNaControllerTests
    {
        private ZaposleniDbContext _context;
        private RadioNaController _controller;

        [SetUp]
        public void Init()
        {
            var options = new DbContextOptionsBuilder<ZaposleniDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ZaposleniDbContext(options);
            _controller = new RadioNaController(_context);
        }

        [TearDown]
        public void Cleanup()
        {
            _context.Dispose();
        }

        #region CREATE
        [Test]
        [Retry(2)]
        public async Task Create_ValidRadioNa_ReturnsCreatedAtAction()
        {
            var rn = new RadioNa { ProjekatId = 1, PozicijaId = 1, Opis = "Novi zadatak" };
            var response = await _controller.Create(rn);
            Assert.That(response.Result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public async Task Create_IgnoreSentId_AlwaysCreatesNewRecord()
        {
            _context.RadioNaVeze.Add(new RadioNa { Id = 10, Opis = "Postojeci" });
            await _context.SaveChangesAsync();

            var novi = new RadioNa { Id = 10, Opis = "Ignorisi ovaj ID" };
            var response = await _controller.Create(novi);

            var result = response.Result as CreatedAtActionResult;
            var kreiraniObjekat = result?.Value as RadioNa;

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(kreiraniObjekat?.Id, Is.Not.EqualTo(10));
            });
        }

        [Test]
        public async Task Create_NullObject_ReturnsBadRequest()
        {
            var response = await _controller.Create(null!);
            Assert.That(response.Result, Is.InstanceOf<BadRequestResult>()
                .Or.InstanceOf<BadRequestObjectResult>());
        }
        #endregion

        #region GET
        [Test]
        public async Task GetAll_ReturnsRadioNaList()
        {
            var zapa = new Zaposleni { Jmbg = "1234567890123", Ime = "Test" };
            var proj = new Projekat { Id = 101, MenadzerJmbg = "1234567890123", DatumOd = DateTime.Now };
            var poz = new Pozicija { Id = 101, ZaposleniJmbg = "1234567890123" };

            _context.Zaposleni.Add(zapa);
            _context.Projekti.Add(proj);
            _context.Pozicije.Add(poz);
            _context.RadioNaVeze.Add(new RadioNa { Id = 1, Opis = "Prvi", ProjekatId = 101, PozicijaId = 101 });
            await _context.SaveChangesAsync();

            var result = await _controller.GetAll();

            var objectResult = result.Result as OkObjectResult;
            var finalData = (result.Value ?? objectResult?.Value) as IEnumerable<RadioNa>;

            Assert.Multiple(() =>
            {
                Assert.That(finalData, Is.Not.Null, "Kontroler je vratio null.");
                Assert.That(finalData!.Count(), Is.AtLeast(1), "Lista je prazna.");
            });
        }

        [Test]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            var zapa = new Zaposleni { Jmbg = "123", Ime = "Marko" };
            _context.Zaposleni.Add(zapa);
            _context.Projekti.Add(new Projekat { Id = 1, MenadzerJmbg = "123", DatumOd = DateTime.Now });
            _context.Pozicije.Add(new Pozicija { Id = 1, ZaposleniJmbg = "123" });
            _context.RadioNaVeze.Add(new RadioNa { Id = 5, ProjekatId = 1, PozicijaId = 1, Opis = "Test" });
            await _context.SaveChangesAsync();

            var result = await _controller.GetById(5);
            var obj = result.Value ?? (result.Result as OkObjectResult)?.Value as RadioNa;

            Assert.That(obj, Is.Not.Null);
        }

        [Test]
        public async Task GetById_NonExisting_ReturnsNotFound()
        {
            var result = await _controller.GetById(999);
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>()
                .Or.InstanceOf<NotFoundResult>());
        }
        #endregion

        #region UPDATE
        [Test]
        public async Task Update_Valid_ReturnsNoContent()
        {
            var rn = new RadioNa { Id = 1, Opis = "Staro" };
            _context.RadioNaVeze.Add(rn);
            await _context.SaveChangesAsync();
            _context.Entry(rn).State = EntityState.Detached;

            var result = await _controller.Update(1, new RadioNa { Id = 1, Opis = "Novo" });
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task Update_MismatchedId_ReturnsBadRequest()
        {
            var result = await _controller.Update(1, new RadioNa { Id = 2 });
            Assert.That(result, Is.InstanceOf<BadRequestResult>()
                .Or.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Update_NonExisting_ReturnsNotFound()
        {
            var result = await _controller.Update(88, new RadioNa { Id = 88 });
            Assert.That(result, Is.InstanceOf<NotFoundResult>()
                .Or.InstanceOf<NotFoundObjectResult>());
        }
        #endregion

        #region DELETE
        [Test]
        public async Task Delete_Valid_ReturnsNoContent()
        {
            _context.RadioNaVeze.Add(new RadioNa { Id = 1 });
            await _context.SaveChangesAsync();

            var result = await _controller.Delete(1);
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task Delete_NonExisting_ReturnsNotFound()
        {
            var result = await _controller.Delete(999);
            Assert.That(result, Is.InstanceOf<NotFoundResult>()
                .Or.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        [Repeat(2)]
        public async Task Delete_DoubleCall_ReturnsNotFoundOnSecond()
        {
            _context.RadioNaVeze.Add(new RadioNa { Id = 50 });
            await _context.SaveChangesAsync();

            await _controller.Delete(50);
            var result = await _controller.Delete(50);

            Assert.That(result, Is.InstanceOf<NotFoundResult>()
                .Or.InstanceOf<NotFoundObjectResult>());
        }
        #endregion
    }
}
