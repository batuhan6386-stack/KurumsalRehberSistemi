using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Rehber.Data
{
    public class KisiVeriTabani
    {
        // 1. LİSTELEME METODU (SELECT SORGUSU)
        public List<Kisi> TumKisileriGetir(string aramaKelimesi = "")
        {
            List<Kisi> liste = new List<Kisi>();

            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                string sorgu = @"SELECT k.KisiID, k.Ad, k.Soyad, k.TCNo, 
                                        s.SirketAdi, d.DepartmanAdi, u.UnvanAdi, se.SehirAdi,
                                        i.TelefonNo, i.Eposta
                                 FROM Kisiler k
                                 INNER JOIN Sirketler s ON k.SirketID = s.SirketID
                                 INNER JOIN Departmanlar d ON k.DepartmanID = d.DepartmanID
                                 INNER JOIN Unvanlar u ON k.UnvanID = u.UnvanID
                                 INNER JOIN Sehirler se ON k.SehirID = se.SehirID
                                 LEFT JOIN IletisimBilgileri i ON k.KisiID = i.KisiID";

                // Eğer arama kelimesi dolu geldiyse SQL sorgusuna WHERE koşulu ekliyoruz
                if (!string.IsNullOrEmpty(aramaKelimesi))
                {
                    sorgu += " WHERE k.Ad LIKE @ara OR k.Soyad LIKE @ara OR se.SehirAdi LIKE @ara OR s.SirketAdi LIKE @ara";
                }

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    if (!string.IsNullOrEmpty(aramaKelimesi))
                    {
                        komut.Parameters.AddWithValue("@ara", "%" + aramaKelimesi + "%");
                    }

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            Kisi k = new Kisi
                            {
                                KisiID = (int)okuyucu["KisiID"],
                                Ad = okuyucu["Ad"].ToString(),
                                Soyad = okuyucu["Soyad"].ToString(),
                                TCNo = okuyucu["TCNo"].ToString(),
                                SirketAdi = okuyucu["SirketAdi"].ToString(),
                                DepartmanAdi = okuyucu["DepartmanAdi"].ToString(),
                                UnvanAdi = okuyucu["UnvanAdi"].ToString(),
                                SehirAdi = okuyucu["SehirAdi"].ToString(),
                                TelefonNo = okuyucu["TelefonNo"] != System.DBNull.Value ? okuyucu["TelefonNo"].ToString() : "",
                                Eposta = okuyucu["Eposta"] != System.DBNull.Value ? okuyucu["Eposta"].ToString() : ""
                            };
                            liste.Add(k);
                        }
                    }
                }
            } // using bloğu bittiğinde bağlantı otomatik olarak güvenli bir şekilde kapatılır.

            return liste;
        }
        // 2. SİLME METODU (DELETE SORGUSU)
        public bool KisiSil(int id)
        {
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                // Hocanın istediği ham SQL DELETE sorgusu
                string sorgu = "DELETE FROM Kisiler WHERE KisiID = @id";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    // SQL Injection saldırılarını engellemek için parametre kullanıyoruz
                    // Hoca sorarsa: "Güvenlik için sorguya dışarıdan gelen id'yi parametre olarak geçtim hocam" dersin.
                    komut.Parameters.AddWithValue("@id", id);

                    // Sorguyu çalıştırıyoruz. Eğer en az 1 satır silindiyse true dönecek.
                    int etkilenenSatir = komut.ExecuteNonQuery();
                    if (etkilenenSatir > 0) { LogEkle($"ID'si {id} olan personel sistemden silindi."); }
                    return etkilenenSatir > 0;
                }
            }
        }
        // 3. YENİ KİŞİ EKLEME METODU (INSERT SORGULARI)
        public bool KisiEkle(Kisi yeniKisi)
        {
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                // A) Önce Kisiler tablosuna ana bilgileri ekliyoruz ve eklenen kişinin yeni ID'sini (SCOPE_IDENTITY) geri alıyoruz
                string kisiSorgu = @"INSERT INTO Kisiler (Ad, Soyad, TCNo, SirketID, DepartmanID, UnvanID, SehirID) 
                                     VALUES (@Ad, @Soyad, @TCNo, @SirketID, @DepartmanID, @UnvanID, @SehirID);
                                     SELECT SCOPE_IDENTITY();";

                int yeniKisiID = 0;

                using (SqlCommand komut = new SqlCommand(kisiSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Ad", yeniKisi.Ad);
                    komut.Parameters.AddWithValue("@Soyad", yeniKisi.Soyad);
                    komut.Parameters.AddWithValue("@TCNo", yeniKisi.TCNo);
                    komut.Parameters.AddWithValue("@SirketID", yeniKisi.SirketID);
                    komut.Parameters.AddWithValue("@DepartmanID", yeniKisi.DepartmanID);
                    komut.Parameters.AddWithValue("@UnvanID", yeniKisi.UnvanID);
                    komut.Parameters.AddWithValue("@SehirID", yeniKisi.SehirID);

                    // ExecuteScalar kullanarak dönen ID'yi alıyoruz
                    yeniKisiID = Convert.ToInt32(komut.ExecuteScalar());
                }

                // B) Eğer kişi başarıyla eklendiyse, o kişinin iletişim bilgilerini (Telefon ve Eposta) IletisimBilgileri tablosuna ekliyoruz
                if (yeniKisiID > 0)
                {
                    string iletisimSorgu = @"INSERT INTO IletisimBilgileri (KisiID, TelefonNo, Eposta) 
                                             VALUES (@KisiID, @TelefonNo, @Eposta)";

                    using (SqlCommand komutIletisim = new SqlCommand(iletisimSorgu, baglanti))
                    {
                        komutIletisim.Parameters.AddWithValue("@KisiID", yeniKisiID);
                        komutIletisim.Parameters.AddWithValue("@TelefonNo", yeniKisi.TelefonNo ?? "");
                        komutIletisim.Parameters.AddWithValue("@Eposta", yeniKisi.Eposta ?? "");

                        komutIletisim.ExecuteNonQuery();
                    }
                    LogEkle($"{yeniKisi.Ad} {yeniKisi.Soyad} isimli yeni personel sisteme eklendi.");

                    return true;
                }
            }
            return false;
        }

        // C) Ekranda Şirketleri listelemek için ham SQL
        public Dictionary<int, string> SirketleriGetir()
        {
            var dic = new Dictionary<int, string>();
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                using (SqlCommand komut = new SqlCommand("SELECT SirketID, SirketAdi FROM Sirketler", baglanti))
                using (SqlDataReader rdr = komut.ExecuteReader())
                {
                    while (rdr.Read()) { dic.Add((int)rdr["SirketID"], rdr["SirketAdi"].ToString()); }
                }
            }
            return dic;
        }

        // D) Ekranda Departmanları listelemek için ham SQL
        public Dictionary<int, string> DepartmanlariGetir()
        {
            var dic = new Dictionary<int, string>();
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                using (SqlCommand komut = new SqlCommand("SELECT DepartmanID, DepartmanAdi FROM Departmanlar", baglanti))
                using (SqlDataReader rdr = komut.ExecuteReader())
                {
                    while (rdr.Read()) { dic.Add((int)rdr["DepartmanID"], rdr["DepartmanAdi"].ToString()); }
                }
            }
            return dic;
        }

        // E) Ekranda Unvanları listelemek için ham SQL
        public Dictionary<int, string> UnvanlariGetir()
        {
            var dic = new Dictionary<int, string>();
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                using (SqlCommand komut = new SqlCommand("SELECT UnvanID, UnvanAdi FROM Unvanlar", baglanti))
                using (SqlDataReader rdr = komut.ExecuteReader())
                {
                    while (rdr.Read()) { dic.Add((int)rdr["UnvanID"], rdr["UnvanAdi"].ToString()); }
                }
            }
            return dic;
        }

        // F) Ekranda Şehirleri listelemek için ham SQL
        public Dictionary<int, string> SehirleriGetir()
        {
            var dic = new Dictionary<int, string>();
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                using (SqlCommand komut = new SqlCommand("SELECT SehirID, SehirAdi FROM Sehirler", baglanti))
                using (SqlDataReader rdr = komut.ExecuteReader())
                {
                    while (rdr.Read()) { dic.Add((int)rdr["SehirID"], rdr["SehirAdi"].ToString()); }
                }
            }
            return dic;
        }
        // 4. DÜZENLEME İÇİN TEK BİR KİŞİYİ ID'SİNE GÖRE GETİRME
        public Kisi TekBirKisiGetir(int id)
        {
            Kisi k = null;
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                string sorgu = @"SELECT k.KisiID, k.Ad, k.Soyad, k.TCNo, k.SirketID, k.DepartmanID, k.UnvanID, k.SehirID, i.TelefonNo, i.Eposta 
                                 FROM Kisiler k
                                 LEFT JOIN IletisimBilgileri i ON k.KisiID = i.KisiID 
                                 WHERE k.KisiID = @id";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            k = new Kisi
                            {
                                KisiID = (int)okuyucu["KisiID"],
                                Ad = okuyucu["Ad"].ToString(),
                                Soyad = okuyucu["Soyad"].ToString(),
                                TCNo = okuyucu["TCNo"].ToString(),
                                SirketID = (int)okuyucu["SirketID"],
                                DepartmanID = (int)okuyucu["DepartmanID"],
                                UnvanID = (int)okuyucu["UnvanID"],
                                SehirID = (int)okuyucu["SehirID"],
                                TelefonNo = okuyucu["TelefonNo"] != System.DBNull.Value ? okuyucu["TelefonNo"].ToString() : "",
                                Eposta = okuyucu["Eposta"] != System.DBNull.Value ? okuyucu["Eposta"].ToString() : ""
                            };
                        }
                    }
                }
            }
            return k;
        }

        // 5. GÜNCELLEME METODU (UPDATE SORGULARI)
        public bool KisiGuncelle(Kisi guncelKisi)
        {
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                // A) Kisiler tablosunu güncelleyen ham SQL
                string kisiUpdate = @"UPDATE Kisiler 
                                      SET Ad=@Ad, Soyad=@Soyad, TCNo=@TCNo, SirketID=@SirketID, DepartmanID=@DepartmanID, UnvanID=@UnvanID, SehirID=@SehirID 
                                      WHERE KisiID=@KisiID";

                using (SqlCommand komut = new SqlCommand(kisiUpdate, baglanti))
                {
                    komut.Parameters.AddWithValue("@KisiID", guncelKisi.KisiID);
                    komut.Parameters.AddWithValue("@Ad", guncelKisi.Ad);
                    komut.Parameters.AddWithValue("@Soyad", guncelKisi.Soyad);
                    komut.Parameters.AddWithValue("@TCNo", guncelKisi.TCNo);
                    komut.Parameters.AddWithValue("@SirketID", guncelKisi.SirketID);
                    komut.Parameters.AddWithValue("@DepartmanID", guncelKisi.DepartmanID);
                    komut.Parameters.AddWithValue("@UnvanID", guncelKisi.UnvanID);
                    komut.Parameters.AddWithValue("@SehirID", guncelKisi.SehirID);

                    komut.ExecuteNonQuery();
                }

                // B) IletisimBilgileri tablosunu güncelleyen ham SQL
                string iletisimUpdate = @"UPDATE IletisimBilgileri 
                                          SET TelefonNo=@TelefonNo, Eposta=@Eposta 
                                          WHERE KisiID=@KisiID";

                using (SqlCommand komutIletisim = new SqlCommand(iletisimUpdate, baglanti))
                {
                    komutIletisim.Parameters.AddWithValue("@KisiID", guncelKisi.KisiID);
                    komutIletisim.Parameters.AddWithValue("@TelefonNo", guncelKisi.TelefonNo ?? "");
                    komutIletisim.Parameters.AddWithValue("@Eposta", guncelKisi.Eposta ?? "");

                    komutIletisim.ExecuteNonQuery();
                }
                LogEkle($"{guncelKisi.Ad} {guncelKisi.Soyad} isimli personelin bilgileri güncellendi.");

                return true;
            }
        }
        // 6. SİSTEME LOG KAYDI ATMA METODU
        public void LogEkle(string aciklama)
        {
            using (SqlConnection baglanti = SqlBaglantisi.BaglantiAl())
            {
                string sorgu = "INSERT INTO IslemLoglari (Aciklama, IslemYapanKullanici) VALUES (@Aciklama, 'Web_Arayuzu')";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Aciklama", aciklama);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}