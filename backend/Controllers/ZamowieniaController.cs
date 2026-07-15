using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerwisKwiatowy.Data;
using SerwisKwiatowy.Models;

namespace SerwisKwiatowy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZamowieniaController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ZamowieniaController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ZamowienieDto>>> GetAll()
        {
            return await _db.Zamowienia
                .Include(z => z.Klient)
                .Include(z => z.Kwiat)
                .OrderByDescending(z => z.DataZamowienia)
                .Select(z => new ZamowienieDto
                {
                    Id = z.Id,
                    DataZamowienia = z.DataZamowienia,
                    Ilosc = z.Ilosc,
                    CenaBrutto = z.CenaBrutto,
                    RabatProcent = z.RabatProcent,
                    CenaPoRabacie = z.CenaPoRabacie,
                    Status = z.Status,
                    AdresDostawy = z.AdresDostawy,
                    WiadomoscEmail = z.WiadomoscEmail,
                    KlientId = z.KlientId,
                    KlientNazwa = z.Klient == null ? "" : z.Klient.Imie + " " + z.Klient.Nazwisko,
                    KwiatId = z.KwiatId,
                    KwiatNazwa = z.Kwiat == null ? "" : z.Kwiat.Nazwa,
                    KwiatKolor = z.Kwiat == null ? "" : z.Kwiat.Kolor
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ZamowienieDto>> GetOne(int id)
        {
            var dto = await ToDto(id);
            if (dto == null) return NotFound();
            return dto;
        }

        [HttpPost]
        public async Task<ActionResult<ZamowienieDto>> Create(Zamowienie zamowienie)
        {
            var klient = await _db.Klienci.FindAsync(zamowienie.KlientId);
            if (klient == null) return BadRequest("Nie znaleziono klienta o podanym Id.");

            var kwiat = await _db.Kwiaty.FindAsync(zamowienie.KwiatId);
            if (kwiat == null) return BadRequest("Nie znaleziono kwiatu o podanym Id.");

            if (zamowienie.Ilosc <= 0) return BadRequest("Ilosc musi byc wieksza od 0.");
            if (kwiat.IloscNaStanie < zamowienie.Ilosc) return BadRequest("Brak wystarczajacej liczby kwiatow na stanie.");

            var liczbaPoprzednichZamowien = await _db.Zamowienia
                .CountAsync(z => z.KlientId == zamowienie.KlientId && z.Status != "anulowane");

            var rabat = liczbaPoprzednichZamowien >= 3 ? 10 : 0;
            var cenaBrutto = kwiat.Cena * zamowienie.Ilosc;
            var cenaPoRabacie = cenaBrutto * (100 - rabat) / 100;

            zamowienie.Id = 0;
            zamowienie.DataZamowienia = DateTime.Now;
            zamowienie.Status = string.IsNullOrWhiteSpace(zamowienie.Status) ? "nowe" : zamowienie.Status;
            zamowienie.CenaBrutto = cenaBrutto;
            zamowienie.RabatProcent = rabat;
            zamowienie.CenaPoRabacie = cenaPoRabacie;
            zamowienie.WiadomoscEmail = $"Symulacja email: wyslano potwierdzenie zamowienia do {klient.Email}. Kwiat: {kwiat.Nazwa}, ilosc: {zamowienie.Ilosc}, kwota: {cenaPoRabacie:0.00} zl.";

            kwiat.IloscNaStanie -= zamowienie.Ilosc;
            kwiat.Dostepny = kwiat.IloscNaStanie > 0;

            _db.Zamowienia.Add(zamowienie);
            await _db.SaveChangesAsync();

            Console.WriteLine(zamowienie.WiadomoscEmail);

            var dto = await ToDto(zamowienie.Id);
            return CreatedAtAction(nameof(GetOne), new { id = zamowienie.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Zamowienie zamowienie)
        {
            if (id != zamowienie.Id) return BadRequest("Id w adresie i w obiekcie musi byc takie samo.");
            if (zamowienie.Ilosc <= 0) return BadRequest("Ilosc musi byc wieksza od 0.");

            var existing = await _db.Zamowienia.FindAsync(id);
            if (existing == null) return NotFound();

            var oldKwiat = await _db.Kwiaty.FindAsync(existing.KwiatId);
            if (oldKwiat != null && existing.Status != "anulowane")
            {
                oldKwiat.IloscNaStanie += existing.Ilosc;
                oldKwiat.Dostepny = oldKwiat.IloscNaStanie > 0;
            }

            var klient = await _db.Klienci.FindAsync(zamowienie.KlientId);
            if (klient == null) return BadRequest("Nie znaleziono klienta o podanym Id.");

            var newKwiat = await _db.Kwiaty.FindAsync(zamowienie.KwiatId);
            if (newKwiat == null) return BadRequest("Nie znaleziono kwiatu o podanym Id.");

            var newStatus = string.IsNullOrWhiteSpace(zamowienie.Status) ? "nowe" : zamowienie.Status;
            if (newStatus != "anulowane" && newKwiat.IloscNaStanie < zamowienie.Ilosc)
            {
                return BadRequest("Brak wystarczajacej liczby kwiatow na stanie.");
            }

            var rabat = await _db.Zamowienia
                .CountAsync(z => z.KlientId == zamowienie.KlientId && z.Status != "anulowane" && z.Id != id) >= 3 ? 10 : 0;

            var cenaBrutto = newKwiat.Cena * zamowienie.Ilosc;
            var cenaPoRabacie = cenaBrutto * (100 - rabat) / 100;

            if (newStatus != "anulowane")
            {
                newKwiat.IloscNaStanie -= zamowienie.Ilosc;
                newKwiat.Dostepny = newKwiat.IloscNaStanie > 0;
            }

            existing.KlientId = zamowienie.KlientId;
            existing.KwiatId = zamowienie.KwiatId;
            existing.Ilosc = zamowienie.Ilosc;
            existing.AdresDostawy = zamowienie.AdresDostawy;
            existing.Status = newStatus;
            existing.CenaBrutto = cenaBrutto;
            existing.RabatProcent = rabat;
            existing.CenaPoRabacie = cenaPoRabacie;
            existing.WiadomoscEmail = $"Symulacja email: zaktualizowano zamowienie nr {existing.Id}. Aktualna kwota: {cenaPoRabacie:0.00} zl.";

            await _db.SaveChangesAsync();
            Console.WriteLine(existing.WiadomoscEmail);
            return NoContent();
        }

        [HttpPost("{id}/anuluj")]
        public async Task<IActionResult> Cancel(int id)
        {
            var zamowienie = await _db.Zamowienia.FindAsync(id);
            if (zamowienie == null) return NotFound();
            if (zamowienie.Status == "anulowane") return BadRequest("Zamowienie jest juz anulowane.");

            var kwiat = await _db.Kwiaty.FindAsync(zamowienie.KwiatId);
            if (kwiat != null)
            {
                kwiat.IloscNaStanie += zamowienie.Ilosc;
                kwiat.Dostepny = kwiat.IloscNaStanie > 0;
            }

            zamowienie.Status = "anulowane";
            zamowienie.WiadomoscEmail = $"Symulacja email: wyslano informacje o anulowaniu zamowienia nr {zamowienie.Id}.";

            await _db.SaveChangesAsync();
            Console.WriteLine(zamowienie.WiadomoscEmail);

            return Ok(await ToDto(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var zamowienie = await _db.Zamowienia.FindAsync(id);
            if (zamowienie == null) return NotFound();

            if (zamowienie.Status != "anulowane")
            {
                var kwiat = await _db.Kwiaty.FindAsync(zamowienie.KwiatId);
                if (kwiat != null)
                {
                    kwiat.IloscNaStanie += zamowienie.Ilosc;
                    kwiat.Dostepny = kwiat.IloscNaStanie > 0;
                }
            }

            _db.Zamowienia.Remove(zamowienie);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        private async Task<ZamowienieDto?> ToDto(int id)
        {
            return await _db.Zamowienia
                .Include(z => z.Klient)
                .Include(z => z.Kwiat)
                .Where(z => z.Id == id)
                .Select(z => new ZamowienieDto
                {
                    Id = z.Id,
                    DataZamowienia = z.DataZamowienia,
                    Ilosc = z.Ilosc,
                    CenaBrutto = z.CenaBrutto,
                    RabatProcent = z.RabatProcent,
                    CenaPoRabacie = z.CenaPoRabacie,
                    Status = z.Status,
                    AdresDostawy = z.AdresDostawy,
                    WiadomoscEmail = z.WiadomoscEmail,
                    KlientId = z.KlientId,
                    KlientNazwa = z.Klient == null ? "" : z.Klient.Imie + " " + z.Klient.Nazwisko,
                    KwiatId = z.KwiatId,
                    KwiatNazwa = z.Kwiat == null ? "" : z.Kwiat.Nazwa,
                    KwiatKolor = z.Kwiat == null ? "" : z.Kwiat.Kolor
                })
                .FirstOrDefaultAsync();
        }
    }
}
