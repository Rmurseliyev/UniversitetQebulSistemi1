using System.Collections.Generic;

namespace UniversitetQebulSistemi1
{
    public static class VerilenlerBazasi
    {
        public static List<Abituriyent> Abituriyentler { get; set; } = new List<Abituriyent>();

        public static List<Ixtisas> Ixtisaslar { get; set; } = new List<Ixtisas>()
        {
            new Ixtisas("101", "Kompüter elmləri", 550, 2),
            new Ixtisas("102", "İnformasiya texnologiyaları", 520, 3),
            new Ixtisas("103", "Proqram mühəndisliyi", 580, 2),
            new Ixtisas("104", "Kibertəhlükəsizlik", 540, 2),
            new Ixtisas("105", "Data analitikası", 500, 3)
        };

        public static Abituriyent? CariAbituriyent { get; set; } = null;
    }
}
