using WinFormsApp1.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using YatirimTakip.Helpers;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class FaaliyetRaporu : Form
    {
        private AppDbContext _dbContext;
        public FaaliyetRaporu()
        {
            InitializeComponent();
            YatirimTakip.Helpers.ExcelButonu.Stil(button1);
            YatirimTakip.Helpers.ProjeYilFiltresi.Doldur(cmbYil);
            YatirimTakip.Helpers.GetirButonu.Stil(btnGetir);
        }

        private void FaaliyetRaporu_Load(object sender, EventArgs e)
        {
            _dbContext = new AppDbContext();
            _dbContext.AsfaltDokums.Load();

            // Sütunlar rapor getirilince veritabanındaki imalatlara göre oluşturulur; açılışta boş görünür
            dataGridView1.Columns.Clear();
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            try
            {
                RaporuHazirla();
            }
            catch (Exception ex)
            {
                HataMesaji.Goster(ex);
            }
        }

        /// <summary>
        /// Yol şubesi faaliyet raporu. İmalat sütunları sabit değildir: seçili yılda püremanet veya
        /// yatırım programında geçen Yol imalatlarına göre veritabanından dinamik oluşur.
        /// Asfalt istisnaları korunur: 1. Kat, 2. Kat ve BSK'da projedeki uygulama sayılmaz,
        /// miktar asfalt döküm mesafesinden gelir; Asfalt Bakım Onarım'a döküm mesafesi eklenir.
        /// </summary>
        private void RaporuHazirla()
        {
            var yil = Convert.ToInt32(cmbYil.Text);

            var projeler = _dbContext.Projes.Include(p => p.Programis).Where(p => p.Programis.Any(p => p.Yil == yil)).ToList();

            var purEmanets = _dbContext.PurEmanets
                .Include(p => p.Imalat)
                .Include(p => p.Ilce).Where(p => p.Tarih.Year == yil && p.Imalat.Mudurluk == YolRapor.Mudurluk).ToList();

            var dokumler = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                      p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım")
                                                   || p.YatirimProgrami.Imalat.Contains("1.") || p.YatirimProgrami.Imalat.Contains("2.")))
                      .ToList();

            var miktarlar = new Dictionary<(string Ilce, string Imalat), double>(); // ilçe + imalat -> miktar
            var tutarlar = new Dictionary<string, double>();                         // ilçe -> Miktar (tl)
            var adetler = new Dictionary<string, double>();                          // ilçe -> kayıt adedi

            // Yatırım programları
            foreach (var item in projeler)
            {
                var projeToplamUygulama = item.Programis.Sum(p => p.Uygulama);

                foreach (var s in item.Programis)
                {
                    var ilce = s.Ilce;
                    if (string.IsNullOrWhiteSpace(ilce))
                        continue;

                    // Programın hakediş payı (+ varsa asfalt döküm bedeli)
                    var pay = s.Uygulama / projeToplamUygulama * item.HakedisToplamTahakkuk;
                    var tutar = double.IsNaN(pay) ? 0 : pay + AsfaltDokumBedel(s.ID);

                    YolRapor.Ekle(tutarlar, ilce, tutar);
                    YolRapor.Ekle(adetler, ilce, 1);

                    if (s.Birim == YolRapor.Mudurluk && !string.IsNullOrWhiteSpace(s.Imalat))
                    {
                        // 1. Kat, 2. Kat ve BSK'da projedeki uygulama sayılmaz (yalnızca döküm mesafesi)
                        var uygulama = DetayliProgramRaporu.AsfaltKatMi(s.Imalat) ? 0 : s.Uygulama;
                        YolRapor.Ekle(miktarlar, (ilce, s.Imalat), uygulama);
                    }
                }
            }

            // Püremanet
            foreach (var p in purEmanets)
            {
                var ilce = p.Ilce?.Adi;
                if (string.IsNullOrWhiteSpace(ilce))
                    continue;

                YolRapor.Ekle(miktarlar, (ilce, p.Imalat.Isim), p.Miktar);
                YolRapor.Ekle(tutarlar, ilce, YolRapor.Temiz(p.Tutar));
                YolRapor.Ekle(adetler, ilce, 1);
            }

            // Asfalt döküm: mesafe imalat sütununa, bedel Miktar (tl) sütununa eklenir
            foreach (var d in dokumler)
            {
                var ilce = d.YatirimProgrami?.Ilce;
                if (string.IsNullOrWhiteSpace(ilce))
                    continue;

                YolRapor.Ekle(miktarlar, (ilce, d.YatirimProgrami.Imalat), d.DokumMesafesi);
                YolRapor.Ekle(tutarlar, ilce, d.DokumBedeli);
                YolRapor.Ekle(adetler, ilce, 1);
            }

            var imalatlar = YolRapor.SutunlariSirala(_dbContext, miktarlar.Keys.Select(k => k.Imalat));
            var birimler = YolRapor.Birimler(_dbContext);
            var ilceAdlari = adetler.Keys.OrderBy(a => a).ToList();

            // Sütunlar: İlçe | Adet | imalatlar... | Miktar (tl)
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("Ilce", "İlçe");
            dataGridView1.Columns.Add("IsAdet", "Adet");
            foreach (var imalat in imalatlar)
            {
                string baslik = birimler.TryGetValue(imalat, out var birim) ? $"{imalat} ({birim})" : imalat;
                dataGridView1.Columns.Add(imalat, baslik);
            }
            dataGridView1.Columns.Add("Miktar", "Miktar (tl)");
            for (int i = 1; i < dataGridView1.Columns.Count; i++)
                dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";

            // İlçe satırları
            foreach (var ilce in ilceAdlari)
            {
                var degerler = new object[dataGridView1.Columns.Count];
                degerler[0] = ilce;
                degerler[1] = adetler[ilce];
                for (int i = 0; i < imalatlar.Count; i++)
                    degerler[i + 2] = miktarlar.TryGetValue((ilce, imalatlar[i]), out var m) ? m : 0;
                degerler[^1] = tutarlar.TryGetValue(ilce, out var t) ? YolRapor.Temiz(t) : 0;
                dataGridView1.Rows.Add(degerler);
            }

            // "Tümü" satırı: bütün ilçelerin toplamı
            var toplamlar = new object[dataGridView1.Columns.Count];
            toplamlar[0] = "Tümü";
            for (int c = 1; c < toplamlar.Length; c++)
                toplamlar[c] = dataGridView1.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).Sum(r => Convert.ToDouble(r.Cells[c].Value ?? 0));
            int tumuIndex = dataGridView1.Rows.Add(toplamlar);
            dataGridView1.Rows[tumuIndex].DefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.Rows[tumuIndex].DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);

            // En alta "Yapılan İş Sayısı": her imalat için iş yapılan köy sayısı (aynı köy 1 kayıt)
            var isSayisiKayitlari = projeler.SelectMany(p => p.Programis).Distinct()
                .Where(p => p.Yil == yil
                    && (p.YatirimDurumu == YatirimDurumu.Uygulaniyor || p.YatirimDurumu == YatirimDurumu.Uygulandi)
                    && p.Birim == YolRapor.Mudurluk)
                .Select(p => new FaaliyetIsSayisi.Kayit(p.Imalat, p.Ilce, p.Koy, "program" + p.ID))
                .ToList();

            isSayisiKayitlari.AddRange(_dbContext.PurEmanets
                .Where(p => p.Tarih.Year == yil && p.Imalat.Mudurluk == YolRapor.Mudurluk)
                .Select(p => new { Imalat = p.Imalat.Isim, Ilce = p.Ilce.Adi, Koy = p.Koy.Adi, p.ID })
                .ToList()
                .Select(p => new FaaliyetIsSayisi.Kayit(p.Imalat, p.Ilce, p.Koy, "puremanet" + p.ID)));

            FaaliyetIsSayisi.SatirEkle(dataGridView1, isSayisiKayitlari, imalatlar, ilkImalatSutunu: 2);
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
