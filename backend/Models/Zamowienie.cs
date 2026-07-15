using System.Text.Json.Serialization;

namespace SerwisKwiatowy.Models
{
    public class Zamowienie
    {
        public int Id { get; set; }
        public DateTime DataZamowienia { get; set; } = DateTime.Now;
        public int Ilosc { get; set; } = 1;
        public decimal CenaBrutto { get; set; }
        public int RabatProcent { get; set; }
        public decimal CenaPoRabacie { get; set; }
        public string Status { get; set; } = "nowe"; // nowe / w_realizacji / dostarczone / anulowane
        public string AdresDostawy { get; set; } = string.Empty;
        public string WiadomoscEmail { get; set; } = string.Empty;

        public int KlientId { get; set; }
        [JsonIgnore]
        public Klient? Klient { get; set; }

        public int KwiatId { get; set; }
        [JsonIgnore]
        public Kwiat? Kwiat { get; set; }
    }
}
