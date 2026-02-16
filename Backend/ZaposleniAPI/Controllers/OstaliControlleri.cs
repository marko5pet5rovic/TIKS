using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZaposleniAPI.Data;
using ZaposleniAPI.Models;

namespace ZaposleniAPI.Controllers
{
    // POZICIJA CONTROLLER
    [ApiController]
    [Route("api/[controller]")]
    public class PozicijaController : ControllerBase
    {
        private readonly ZaposleniDbContext _context;
        public PozicijaController(ZaposleniDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pozicija>>> GetAll() =>
            await _context.Pozicije.Include(p => p.Zaposleni).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Pozicija>> GetById(int id)
        {
            var pozicija = await _context.Pozicije.Include(p => p.Zaposleni).FirstOrDefaultAsync(p => p.Id == id);
            return pozicija == null ? NotFound() : pozicija;
        }

        [HttpPost]
        public async Task<ActionResult<Pozicija>> Create(Pozicija pozicija)
        {
            if (pozicija == null) return BadRequest("Podaci su null.");
            if (await _context.Pozicije.AnyAsync(p => p.Id == pozicija.Id)) return Conflict("Pozicija sa tim ID već postoji.");

            _context.Pozicije.Add(pozicija);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = pozicija.Id }, pozicija);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Pozicija pozicija)
        {
            if (pozicija == null || id != pozicija.Id) return BadRequest();
            _context.Entry(pozicija).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.Pozicije.Any(p => p.Id == id)) return NotFound(); throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pozicija = await _context.Pozicije.FindAsync(id);
            if (pozicija == null) return NotFound();
            if (_context.RadioNaVeze.Any(r => r.PozicijaId == id)) return BadRequest("Pozicija se koristi u Radio Na");
            _context.Pozicije.Remove(pozicija);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // PLATA CONTROLLER (Iste izmene dodaj i ovde za stabilnost)
    [ApiController]
    [Route("api/[controller]")]
    public class PlataController : ControllerBase
    {
        private readonly ZaposleniDbContext _context;
        public PlataController(ZaposleniDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Plata>>> GetAll() =>
            await _context.Plate.Include(p => p.Zaposleni).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Plata>> GetById(int id)
        {
            var plata = await _context.Plate.Include(p => p.Zaposleni).FirstOrDefaultAsync(p => p.Id == id);
            return plata == null ? NotFound() : plata;
        }

        [HttpPost]
        public async Task<ActionResult<Plata>> Create(Plata plata)
        {
            if (plata == null) return BadRequest();
            if (await _context.Plate.AnyAsync(p => p.Id == plata.Id)) return Conflict();
            _context.Plate.Add(plata);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = plata.Id }, plata);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Plata plata)
        {
            if (plata == null || id != plata.Id) return BadRequest();
            _context.Entry(plata).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.Plate.Any(p => p.Id == id)) return NotFound(); throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plata = await _context.Plate.FindAsync(id);
            if (plata == null) return NotFound();
            _context.Plate.Remove(plata);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // PROJEKAT CONTROLLER
    [ApiController]
    [Route("api/[controller]")]
    public class ProjekatController : ControllerBase
    {
        private readonly ZaposleniDbContext _context;
        public ProjekatController(ZaposleniDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Projekat>>> GetAll() =>
            await _context.Projekti.Include(p => p.Menadzer).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Projekat>> GetById(int id)
        {
            var projekat = await _context.Projekti.Include(p => p.Menadzer).FirstOrDefaultAsync(p => p.Id == id);
            return projekat == null ? NotFound() : projekat;
        }

        [HttpPost]
        public async Task<ActionResult<Projekat>> Create(Projekat projekat)
        {
            if (projekat == null) return BadRequest();
            if (await _context.Projekti.AnyAsync(p => p.Id == projekat.Id)) return Conflict();
            _context.Projekti.Add(projekat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = projekat.Id }, projekat);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Projekat projekat)
        {
            if (projekat == null || id != projekat.Id) return BadRequest();
            _context.Entry(projekat).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.Projekti.Any(p => p.Id == id)) return NotFound(); throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var projekat = await _context.Projekti.FindAsync(id);
            if (projekat == null) return NotFound();
            if (_context.RadioNaVeze.Any(r => r.ProjekatId == id)) return BadRequest("Projekat se koristi u Radio Na");
            _context.Projekti.Remove(projekat);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // RADIO NA CONTROLLER
    [ApiController]
    [Route("api/[controller]")]
    public class RadioNaController : ControllerBase
    {
        private readonly ZaposleniDbContext _context;
        public RadioNaController(ZaposleniDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RadioNa>>> GetAll()
        {
            var lista = await _context.RadioNaVeze
                .AsNoTracking()
                .Include(r => r.Projekat)
                    .ThenInclude(p => p != null ? p.Menadzer : null)
                .Include(r => r.Pozicija)
                    .ThenInclude(p => p != null ? p.Zaposleni : null)
                .ToListAsync();

            if (lista == null)
            {
                return Ok(new List<RadioNa>());
            }

            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RadioNa>> GetById(int id)
        {
            var radioNa = await _context.RadioNaVeze
                .AsNoTracking()
                .Include(r => r.Projekat)
                    .ThenInclude(p => p != null ? p.Menadzer : null)
                .Include(r => r.Pozicija)
                    .ThenInclude(p => p != null ? p.Zaposleni : null)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (radioNa == null)
            {
                return NotFound($"Veza 'RadioNa' sa ID-em {id} nije pronađena.");
            }

            return Ok(radioNa);
        }

        [HttpPost]
        public async Task<ActionResult<RadioNa>> Create([FromBody] RadioNa radioNa)
        {
            if (radioNa == null)
                return BadRequest("Objekat ne sme biti null.");

            radioNa.Id = 0;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.RadioNaVeze.Add(radioNa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = radioNa.Id }, radioNa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RadioNa radioNa)
        {
            if (radioNa == null || id != radioNa.Id) return BadRequest();
            _context.Entry(radioNa).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { if (!_context.RadioNaVeze.Any(r => r.Id == id)) return NotFound(); throw; }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var radioNa = await _context.RadioNaVeze.FindAsync(id);
            if (radioNa == null) return NotFound();
            _context.RadioNaVeze.Remove(radioNa);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
