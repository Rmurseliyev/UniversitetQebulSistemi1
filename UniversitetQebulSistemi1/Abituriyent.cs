using System.Collections.Generic;

namespace UniversitetQebulSistemi1
{
    public class Abituriyent
    {
        public string AdSoyad { get; set; }
        public string FinKod { get; set; }
        public string Sifre { get; set; }
        public int Bal { get; set; }
        public List<Ixtisas> SecilenIxtisaslar { get; set; } = new List<Ixtisas>();
        public Ixtisas? QebulOlduguIxtisas { get; set; } = null;

        public Abituriyent(string adSoyad, string finKod, string sifre, int bal)
        {
            AdSoyad = adSoyad;
            FinKod = finKod;
            Sifre = sifre;
            Bal = bal;
        }
    }
}