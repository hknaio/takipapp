using WinFormsApp1.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using YatirimTakip.Helpers;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    internal record FaaliyetRapor(string ilce, double isAdet,double kat1, double kat2, double bsk, double asfaltOnarim ,double kilitliParke, double stabilize,
        double yolOnarim ,double menfez, double istinat, double kopru, double reglaj, double kar,double beton, double yeniYol,
         double spiral, double icme, double tarim, double kaya, double diger, double miktar);

    public partial class FaaliyetRaporu : Form
    {
        private AppDbContext _dbContext;
        public FaaliyetRaporu()
        {
            InitializeComponent();
        }

        private void FaaliyetRaporu_Load(object sender, EventArgs e)
        {
            _dbContext = new AppDbContext();
            _dbContext.AsfaltDokums.Load();

            for (int i = 1; i < dataGridView1.Columns.Count; i++)
                dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            var yil = Convert.ToInt32(cmbYil.Text);

            var projeler = _dbContext.Projes.Include(p => p.Programis).Where(p => p.Programis.Any(p => p.Yil == yil)).ToList();

            var purEmanets = _dbContext.PurEmanets
                .Include(p => p.Imalat)
                .Include(p => p.Ilce)
                .Include(p => p.Koy).Where(p => p.Tarih.Year == yil && p.Imalat.Mudurluk == "Yol ve Ulaşım Hizmetleri").ToList();

            List<ToplamUygulama> _toplamUygulamaList = [];

            foreach (var item in projeler)
            {
                var list = item.Programis.Select(s => new ToplamUygulama
                 (
                    s.ID,
                     s.Ilce,
                     s.Imalat,
                     item.HakedisToplamTahakkuk,
                     item.Programis.Sum(p => p.Uygulama),
                     s.Imalat.Contains("1.") || s.Imalat.Contains("2.") || s.Imalat.Contains("BSK") ? 0 : s.Uygulama,
                    double.IsNaN( (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)) ? 0
                    : (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                    + AsfaltDokumBedel(s.ID)
                 )).ToList();

                _toplamUygulamaList.AddRange(list);
            }

            var puremanetsGrouped = purEmanets.GroupBy(p => p.Ilce).Select(t => new FaaliyetRapor
               (
                    t.Key.Adi,
                    t.Where(c => c.Ilce.Adi == t.Key.Adi).Count(),
                    t.Where(t => t.Imalat.Isim.Contains("1.")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("2.")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("BSK")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Asfalt Bakım Onarım")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Kilitli Parke")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Stabilize")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Yol Onarım")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Menfez")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("İstinat Duvarı")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Köprü")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Reglaj")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Karla Mücadele")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Beton Yol")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Yeni Yol")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Spiral Boru")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("İçme Suyu, Kanalizasyon Hattı Yapım-Onarım Kazı Çalışması")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Tarımsal Sulama Hattı Yapım-Onarım Kazı Çalışması")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Kaya Tahkimat")).Sum(t => t.Miktar),
                    t.Where(t => t.Imalat.Isim.Contains("Çevre Düzenleme İşleri")).Sum(t => t.Miktar),
                    double.IsNaN(t.Sum(t => t.Tutar)) ? 0 :
                    t.Sum(t => t.Tutar)
                ));

            var toplamUygulamaGrouped = _toplamUygulamaList.GroupBy(t => t.ilce).Select(t => new FaaliyetRapor
                 (
                    t.Key,
                    t.Where(c => c.ilce == t.Key).Count(),
                    t.Where(t => t.imalat.Contains("1.")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("2.")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("BSK")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Asfalt Bakım Onarım")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Kilitli Parke")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Stabilize")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Yol Onarım")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Menfez")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("İstinat Duvarı")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Köprü")).Sum(t => t.uygulama),
             
                    t.Where(t => t.imalat.Contains("Reglaj")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Karla Mücadele")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Beton Yol")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Yeni Yol")).Sum(t => t.uygulama),

                    t.Where(t => t.imalat.Contains("Spiral Boru")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("İçme Suyu, Kanalizasyon Hattı Yapım-Onarım Kazı Çalışması")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Tarımsal Sulama Hattı Yapım-Onarım Kazı Çalışması")).Sum(t => t.uygulama),
                    t.Where(t => t.imalat.Contains("Kaya Tahkimat")).Sum(t => t.uygulama),

                    t.Where(t => t.imalat.Contains("Çevre Düzenleme İşleri")).Sum(t => t.uygulama),
                    double.IsNaN(t.Sum(t => t.oransalTahakkuk)) ? 0 : 
                    t.Sum(t => t.oransalTahakkuk)
                 )).ToList();

            toplamUygulamaGrouped = toplamUygulamaGrouped.Concat(puremanetsGrouped).ToList();

            var onarimVeBsk = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                      p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım")
                                                   || p.YatirimProgrami.Imalat.Contains("1.") || p.YatirimProgrami.Imalat.Contains("2.")))
                      .GroupBy(p => new { ilce = p.YatirimProgrami.Ilce })                      
                      .Select(t => new FaaliyetRapor
                      (
                          t.Key.ilce,
                    t.Where(c => c.YatirimProgrami.Ilce == t.Key.ilce).Count(),
                    t.Where(t => t.YatirimProgrami.Imalat.Contains("1.")).Sum(t => t.DokumMesafesi),
                    t.Where(t => t.YatirimProgrami.Imalat.Contains("2.")).Sum(t => t.DokumMesafesi),
                    t.Where(t => t.YatirimProgrami.Imalat.Contains("BSK")).Sum(t => t.DokumMesafesi),
                    t.Where(t => t.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım")).Sum(t => t.DokumMesafesi),
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,

                    0,
                    
                    0,
                    0,
                    0,

                    0,
                    0,
                    0,
                    0,

                    0,
                    
                    t.Sum(t => t.DokumBedeli)
                      )).ToList();

            toplamUygulamaGrouped = toplamUygulamaGrouped.Concat(onarimVeBsk).ToList();

            var finalList = toplamUygulamaGrouped.GroupBy(f => f.ilce).Select(f => new FaaliyetRapor(
                f.Key,
                f.Sum(i => i.isAdet),
                f.Sum(i => i.kat1),
                f.Sum(i => i.kat2),
                f.Sum(i => i.bsk),
                f.Sum(i => i.asfaltOnarim),
                f.Sum(i => i.kilitliParke),
                f.Sum(i => i.stabilize),
                f.Sum(i => i.yolOnarim),
                f.Sum(i => i.menfez),
                f.Sum(i => i.istinat),
                f.Sum(i => i.kopru),
                f.Sum(i => i.reglaj),
                f.Sum(i => i.kar),
                f.Sum(i => i.beton),
                f.Sum(i => i.yeniYol),
                f.Sum(i => i.spiral),
                f.Sum(i => i.icme),
                f.Sum(i => i.tarim),
                f.Sum(i => i.kaya),
                f.Sum(i => i.diger),
                f.Sum(i => i.miktar)
                )).ToList();

            var butunIl = finalList.GroupBy(f => 1).Select(f => new FaaliyetRapor(
                "Tümü",
                f.Sum(i => i.isAdet),
                f.Sum(i => i.kat1),
                f.Sum(i => i.kat2),
                f.Sum(i => i.bsk),
                f.Sum(i => i.asfaltOnarim),
                f.Sum(i => i.kilitliParke),
                f.Sum(i => i.stabilize),
                f.Sum(i => i.yolOnarim),
                f.Sum(i => i.menfez),
                f.Sum(i => i.istinat),
                f.Sum(i => i.kopru),
                f.Sum(i => i.reglaj),
                f.Sum(i => i.kar),
                f.Sum(i => i.beton),
                f.Sum(i => i.yeniYol),               
                f.Sum(i => i.spiral),
                f.Sum(i => i.icme),
                f.Sum(i => i.tarim),
                f.Sum(i => i.kaya),
                f.Sum(i => i.diger),
                f.Sum(i => i.miktar)
                )).ToList();

            // En alta tek satır: her imalat için bütün ilçelerde yapılan toplam iş sayısı
            var isSayilari = IsSayilariniHesapla(yil, projeler, purEmanets);
            var isSayisiSatiri = new FaaliyetRapor(
                "Yapılan İş Sayısı",
                butunIl.Sum(i => i.isAdet),
                isSayilari[0], isSayilari[1], isSayilari[2], isSayilari[3], isSayilari[4], isSayilari[5],
                isSayilari[6], isSayilari[7], isSayilari[8], isSayilari[9], isSayilari[10], isSayilari[11],
                isSayilari[12], isSayilari[13], isSayilari[14], isSayilari[15], isSayilari[16], isSayilari[17],
                isSayilari[18],
                0);

            finalList = finalList.Concat(butunIl).Append(isSayisiSatiri).ToList();

            dataGridView1.DataSource = finalList;

            // Son satır tam sayı biçiminde, kalın ve vurgulu görünür
            var sonSatir = dataGridView1.Rows[dataGridView1.Rows.Count - 1];
            for (int i = 1; i < sonSatir.Cells.Count; i++)
                sonSatir.Cells[i].Style.Format = "N0";
            sonSatir.Cells["Miktar"].Style.Format = ";;"; // bu satırda tutar yok, boş görünsün
            sonSatir.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            sonSatir.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
        }

        private static string KoyAnahtari(string ilce, string koy, string yedek)
        {
            if (string.IsNullOrWhiteSpace(koy))
                return yedek; // köy bilgisi girilmemişse kayıt tek başına sayılır
            var tr = new System.Globalization.CultureInfo("tr-TR");
            return (ilce ?? string.Empty).Trim().ToLower(tr) + "|" + koy.Trim().ToLower(tr);
        }

        /// <summary>
        /// Sütun sırasıyla (1. Kat ... Çevre Düzenleme) her imalat için yapılan iş sayısı:
        /// projeye eklenmiş ve durumu Uygulanıyor/Uygulandı olan yatırım programları ile püremanet kayıtlarının
        /// iş yaptığı köyler (her köy bir kez).
        /// </summary>
        private double[] IsSayilariniHesapla(int yil, List<Proje> projeler, List<PurEmanet> purEmanets)
        {
            string[] imalatlar =
            {
                "1.", "2.", "BSK", "Asfalt Bakım Onarım", "Kilitli Parke", "Stabilize", "Yol Onarım", "Menfez",
                "İstinat Duvarı", "Köprü", "Reglaj", "Karla Mücadele", "Beton Yol", "Yeni Yol", "Spiral Boru",
                "İçme Suyu, Kanalizasyon Hattı Yapım-Onarım Kazı Çalışması",
                "Tarımsal Sulama Hattı Yapım-Onarım Kazı Çalışması", "Kaya Tahkimat", "Çevre Düzenleme İşleri"
            };

            // Projeye eklenmiş, seçili yıla ait ve durumu Uygulanıyor veya Uygulandı olan programlar
            var programlar = projeler.SelectMany(p => p.Programis).Distinct()
                .Where(p => p.Yil == yil
                    && (p.YatirimDurumu == YatirimDurumu.Uygulaniyor || p.YatirimDurumu == YatirimDurumu.Uygulandi))
                .ToList();

            var sonuc = new double[imalatlar.Length];
            for (int i = 0; i < imalatlar.Length; i++)
            {
                var ad = imalatlar[i];

                // Her köy 1 kayıt: aynı ilçedeki aynı köy, kaç program/püremanet olursa olsun bir kez sayılır
                var koyler = programlar.Where(p => p.Imalat != null && p.Imalat.Contains(ad))
                    .Select(p => KoyAnahtari(p.Ilce, p.Koy, "program" + p.ID))
                    .Concat(purEmanets.Where(p => p.Imalat.Isim.Contains(ad))
                        .Select(p => KoyAnahtari(p.Ilce?.Adi, p.Koy?.Adi, "puremanet" + p.ID)))
                    .Distinct()
                    .Count();

                sonuc[i] = koyler;
            }
            return sonuc;
        }
        private double AsfaltDokumBedel(int id)
        {
            var asfaltBedel = _dbContext.Database.SqlQuery<double>($"SELECT DokumBedeli as [VALUE] FROM AsfaltDokum WHERE YatirimProgramiID = {id}")
                           .FirstOrDefault();

            return asfaltBedel;
        }
        private double AsfaltDokumMesafe(int id)
        {
            var asfaltMesafe = _dbContext.AsfaltDokums.Where(a => a.YatirimProgrami.ID == id)
                .Select(a => a.DokumMesafesi).FirstOrDefault();

          
                return asfaltMesafe;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ExceleAktar exceleAktar = new ExceleAktar();
            exceleAktar.DataGridViewToExcel(dataGridView1);
        }

        private void FaaliyetRaporu_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }









        //private void DynamicImalat()
        //{
        //    var imalats = _dbContext.Imalats.Select(i => i.Isim).ToList();
        //    dataGridView1.ColumnCount = imalats.Count + 1;
        //    dataGridView1.Columns[0].Name = "Ilce"; dataGridView1.Columns[0].DataPropertyName = "Ilce";
        //    dynamic imalatResult = new ExpandoObject();

        //    for (int i = 0; i < imalats.Count; i++)
        //    {
        //        dataGridView1.Columns[i + 1].Name = imalats[i];
        //        dataGridView1.Columns[i + 1].DataPropertyName = imalats[i];

        //        AddProperty(imalatResult, imalats[i], 7.2);
        //    }

        //    foreach (var imalat in imalatResult)
        //    {
        //        var val = imalat;
        //    }

        //    var imalatMiktar = _dbContext.PurEmanets.Include(p => p.Imalat)
        //                                       .Include(p => p.Ilce).GroupBy(p => new { p.Imalat.Isim, p.Ilce.Adi })
        //                                       .Select(p => new
        //                                       {
        //                                           Imalat = p.Key.Isim,
        //                                           Ilce = p.Key.Adi,
        //                                           Miktar = p.Sum(p => p.Miktar)
        //                                       }).ToList();

        //    var programImalatMiktar = _dbContext.YatirimProgramis.GroupBy(y => new { y.Imalat, y.Ilce })
        //        .Select(p => new
        //        {
        //            Imalat = p.Key.Imalat,
        //            Ilce = p.Key.Ilce,
        //            Miktar = p.Sum(p => p.Uygulama)
        //        }).ToList();

        //    programImalatMiktar = programImalatMiktar.Concat(imalatMiktar).ToList();
        //}

        ////program miktarlar + püremanet miktarlar (asfalt döküm istinası)
        ////bütçedeki gibi ihale pay edilmiş maliyet
        ////köy için de aynı detaylar.
        ////datagridview.Datasource = list of property imalats 

        //public static void AddProperty(ExpandoObject expando, string propertyName, object propertyValue)
        //{
        //    // ExpandoObject supports IDictionary so we can extend it like this
        //    var expandoDict = expando as IDictionary<string, object>;
        //    if (expandoDict.ContainsKey(propertyName))
        //        expandoDict[propertyName] = propertyValue;
        //    else
        //        expandoDict.Add(propertyName, propertyValue);
        //}
    }
}
