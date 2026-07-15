namespace SerwisKwiatowy.Models
{
    public class Kwiat
    {
        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string Kolor { get; set; } = string.Empty;
        public decimal Cena { get; set; }
        public int IloscNaStanie { get; set; }
        public bool Dostepny { get; set; } = true;

        public List<Zamowienie> Zamowienia { get; set; } = new();
    }
}
