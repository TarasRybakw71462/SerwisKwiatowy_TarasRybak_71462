using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerwisKwiatowy.Data;
using SerwisKwiatowy.Models;

namespace SerwisKwiatowy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KwiatyController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KwiatyController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kwiat>>> GetAll()
        {
            return await _db.Kwiaty.AsNoTracking().ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Kwiat>> GetOne(int id)
        {
            var kwiat = await _db.Kwiaty.FindAsync(id);
            if (kwiat == null) return NotFound();
            return kwiat;
        }

        [HttpPost]
        public async Task<ActionResult<Kwiat>> Create(Kwiat kwiat)
        {
            kwiat.Dostepny = kwiat.IloscNaStanie > 0;
            _db.Kwiaty.Add(kwiat);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOne), new { id = kwiat.Id }, kwiat);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Kwiat kwiat)
        {
            if (id != kwiat.Id) return BadRequest("Id w adresie i w obiekcie musi byc takie samo.");

            kwiat.Dostepny = kwiat.IloscNaStanie > 0;
            _db.Entry(kwiat).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kwiat = await _db.Kwiaty.FindAsync(id);
            if (kwiat == null) return NotFound();

            _db.Kwiaty.Remove(kwiat);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
