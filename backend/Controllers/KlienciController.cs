using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerwisKwiatowy.Data;
using SerwisKwiatowy.Models;

namespace SerwisKwiatowy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KlienciController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KlienciController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Klient>>> GetAll()
        {
            return await _db.Klienci.AsNoTracking().ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Klient>> GetOne(int id)
        {
            var klient = await _db.Klienci
                .Include(k => k.Zamowienia)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (klient == null) return NotFound();
            return klient;
        }

        [HttpPost]
        public async Task<ActionResult<Klient>> Create(Klient klient)
        {
            _db.Klienci.Add(klient);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOne), new { id = klient.Id }, klient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Klient klient)
        {
            if (id != klient.Id) return BadRequest("Id w adresie i w obiekcie musi byc takie samo.");

            _db.Entry(klient).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var klient = await _db.Klienci.FindAsync(id);
            if (klient == null) return NotFound();

            _db.Klienci.Remove(klient);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
