namespace Rehber.Data
{
    public class Kisi
    {
        public int KisiID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TCNo { get; set; }
        public int SirketID { get; set; }
        public int DepartmanID { get; set; }
        public int UnvanID { get; set; }
        public int SehirID { get; set; }

        // Sözlüde hoca "ilişkileri nasıl bağladın" derse:
        // Bunlar join işlemlerinde isimleri ekranda kolayca göstermek için yardımcı özellikler.
        public string SirketAdi { get; set; }
        public string DepartmanAdi { get; set; }
        public string UnvanAdi { get; set; }
        public string SehirAdi { get; set; }

        // Kişinin telefon ve mailini de hızlıca listelemek için buraya ekliyoruz
        public string TelefonNo { get; set; }
        public string Eposta { get; set; }
    }
}
