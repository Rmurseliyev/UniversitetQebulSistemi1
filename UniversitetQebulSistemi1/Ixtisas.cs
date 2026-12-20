namespace UniversitetQebulSistemi1
{
    public class Ixtisas
    {
        public string Kod { get; set; }
        public string Ad { get; set; }
        public int KecidBali { get; set; }
        public int YerSayi { get; set; }

        public Ixtisas(string kod, string ad, int kecidBali, int yerSayi)
        {
            Kod = kod;
            Ad = ad;
            KecidBali = kecidBali;
            YerSayi = yerSayi;
        }

        public override string ToString()
        {
            return $"{Kod} - {Ad} (Keçid: {KecidBali}, Yer: {YerSayi})";
        }
    }
}