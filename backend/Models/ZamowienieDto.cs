namespace SerwisKwiatowy.Models
{
    public class ZamowienieDto
    {
        public int Id { get; set; }
        public DateTime DataZamowienia { get; set; }
        public int Ilosc { get; set; }
        public decimal CenaBrutto { get; set; }
        public int RabatProcent { get; set; }
        public decimal CenaPoRabacie { get; set; }
        public string Status { get; set; } = string.Empty;
        public string AdresDostawy { get; set; } = string.Empty;
        public string WiadomoscEmail { get; set; } = string.Empty;
        public int KlientId { get; set; }
        public string KlientNazwa { get; set; } = string.Empty;
        public int KwiatId { get; set; }
        public string KwiatNazwa { get; set; } = string.Empty;
        public string KwiatKolor { get; set; } = string.Empty;
    }
}
