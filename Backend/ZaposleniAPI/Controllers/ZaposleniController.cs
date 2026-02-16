using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZaposleniAPI.Data;
using ZaposleniAPI.Models;

namespace ZaposleniAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZaposleniController : ControllerBase
    {
        private readonly ZaposleniDbContext _context;

        public ZaposleniController(ZaposleniDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zaposleni>>> GetAll()
        {
            return await _context.Zaposleni
                .Include(z => z.Pozicije)
                .Include(z => z.Plate)
                .ToListAsync();
        }

        [HttpGet("{jmbg}")]
        public async Task<ActionResult<Zaposleni>> GetByJmbg(string jmbg)
        {
            var zaposleni = await _context.Zaposleni
                .Include(z => z.Pozicije)
                .Include(z => z.Plate)
                .FirstOrDefaultAsync(z => z.Jmbg == jmbg);

            if (zaposleni == null)
                return NotFound();

            return zaposleni;
        }

        [HttpPost]
        public async Task<ActionResult<Zaposleni>> Create(Zaposleni zaposleni)
        {
            if (_context.Zaposleni.Any(z => z.Jmbg == zaposleni.Jmbg))
                return Conflict("JMBG već postoji");

            _context.Zaposleni.Add(zaposleni);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByJmbg), new { jmbg = zaposleni.Jmbg }, zaposleni);
        }

        [HttpPut("{jmbg}")]
        public async Task<IActionResult> Update(string jmbg, Zaposleni zaposleni)
        {
            if (jmbg != zaposleni.Jmbg)
                return BadRequest();

            _context.Entry(zaposleni).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Zaposleni.Any(z => z.Jmbg == jmbg))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{jmbg}")]
        public async Task<IActionResult> Delete(string jmbg)
        {
            var zaposleni = await _context.Zaposleni.FindAsync(jmbg);
            if (zaposleni == null)
                return NotFound();

            if (_context.Pozicije.Any(p => p.ZaposleniJmbg == jmbg))
                return BadRequest("Ne možete obrisati zaposlenog koji ima pozicije");

            _context.Zaposleni.Remove(zaposleni);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
