namespace SerwisKwiatowy.Models
{
    public class Klient
    {
        public int Id { get; set; }
        public string Imie { get; set; } = string.Empty;
        public string Nazwisko { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;

        public List<Zamowienie> Zamowienia { get; set; } = new();
    }
}
