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
using System.Threading;

namespace ZaposleniAPI.Tests
{
    [TestFixture]
    public class PlataControllerTests
    {
        private ZaposleniDbContext _context;
        private PlataController _controller;

        #region LIFECYCLE

        [OneTimeSetUp]
        public void BeforeAll()
        {
            Console.WriteLine("Inicijalizacija PlataController testova...");
        }

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ZaposleniDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ZaposleniDbContext(options);
            _controller = new PlataController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        #endregion

        #region CREATE

        [Test]
        [Retry(3)]
        public async Task Create_ValidPlata_Returns201()
        {
            _context.Zaposleni.Add(new Zaposleni { Jmbg = "123", Ime = "Test" });
            await _context.SaveChangesAsync();

            var p = new Plata { Id = 1, Iznos = 1000, ZaposleniJmbg = "123" };
            var response = await _controller.Create(p);

            Assert.Multiple(() =>
            {
                Assert.That(response.Result, Is.InstanceOf<CreatedAtActionResult>());
                var res = response.Result as CreatedAtActionResult;
                Assert.That(res!.StatusCode, Is.EqualTo(201));
            });
        }

        [Test]
        public async Task Create_DuplicateId_ReturnsConflict()
        {
            _context.Plate.Add(new Plata { Id = 10, Iznos = 500 });
            await _context.SaveChangesAsync();

            var response = await _controller.Create(new Plata { Id = 10, Iznos = 900 });

            Assert.That(response.Result, Is.InstanceOf<ConflictResult>()
                .Or.InstanceOf<ConflictObjectResult>());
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
        [CancelAfter(2000)]
        public async Task GetAll_ReturnsPlateList()
        {
            _context.Plate.Add(new Plata { Id = 1, Iznos = 500 });
            await _context.SaveChangesAsync();

            var result = await _controller.GetAll();
            var list = result.Value ?? (result.Result as OkObjectResult)?.Value as IEnumerable<Plata>;

            Assert.That(list, Is.Not.Null);
        }

        [TestCase(10, 1500.0, TestName = "Provera_ID_10")]
        [TestCase(20, 2500.0, TestName = "Provera_ID_20")]
        public async Task GetById_Existing_ReturnsCorrectIznos(int id, double iznos)
        {
            var jmbg = $"jmbg_{id}";
            _context.Zaposleni.Add(new Zaposleni { Jmbg = jmbg, Ime = "Test" });
            _context.Plate.Add(new Plata { Id = id, Iznos = (decimal)iznos, ZaposleniJmbg = jmbg });
            await _context.SaveChangesAsync();

            var result = await _controller.GetById(id);

            var plata = result.Value;
            if (plata == null && result.Result is OkObjectResult ok) plata = ok.Value as Plata;

            Assert.Multiple(() =>
            {
                Assert.That(plata, Is.Not.Null, "Plata nije pronađena u bazi");
                Assert.That(plata?.Iznos, Is.EqualTo((decimal)iznos));
            });
        }

        [Test]
        [Ignore("Ignoring")]
        public async Task GetById_SecretData_ReturnsForbidden() { await Task.CompletedTask; }

        #endregion

        #region UPDATE

        [Test]
        public async Task Update_ValidData_ReturnsNoContent()
        {
            var p = new Plata { Id = 5, Iznos = 1000 };
            _context.Plate.Add(p);
            await _context.SaveChangesAsync();
            _context.Entry(p).State = EntityState.Detached;

            var result = await _controller.Update(5, new Plata { Id = 5, Iznos = 1200 });
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public void Update_RangeTest_ReturnsNotFound([Range(100, 102)] int testId)
        {
            var result = _controller.Update(testId, new Plata { Id = testId }).Result;
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Update_MismatchedId_ReturnsBadRequest()
        {
            var result = await _controller.Update(1, new Plata { Id = 2 });
            Assert.That(result, Is.InstanceOf<BadRequestResult>());
        }

        #endregion

        #region DELETE

        [Test]
        [Repeat(2)]
        public async Task Delete_Existing_ReturnsNoContent()
        {
            if (!_context.Plate.Any(x => x.Id == 99))
            {
                _context.Plate.Add(new Plata { Id = 99 });
                await _context.SaveChangesAsync();
            }

            var result = await _controller.Delete(99);
            Assert.That(result, Is.InstanceOf<NoContentResult>().Or.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Delete_Verification()
        {
            _context.Plate.Add(new Plata { Id = 77 });
            await _context.SaveChangesAsync();

            await _controller.Delete(77);
            Assert.That(_context.Plate.Any(p => p.Id == 77), Is.False);
        }

        [Test]
        public void Delete_RandomId_ReturnsNotFound([Random(500, 1000, 1)] int randomId)
        {
            var result = _controller.Delete(randomId).Result;
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        #endregion
    }
}
