namespace YMH219_Ek_Uygulama_Odevleri
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlenmeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            string gosterilecekBaslik = string.IsNullOrWhiteSpace(Baslik)
                ? "(Başlıksız Not)"
                : Baslik.Trim();

            return $"{gosterilecekBaslik}  [{DuzenlenmeTarihi:dd.MM.yyyy HH:mm}]";
        }
    }
}