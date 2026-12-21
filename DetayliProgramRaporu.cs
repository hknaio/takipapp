using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using YatirimTakip.Helpers;

namespace WinFormsApp1
{
    /// <summary>
    /// 2026 Yatırım Programı Excel'indeki "İLÇE BAZLI" sekmesinin uygulama karşılığı.
    /// Seçilen yıl + müdürlük + ilçe + program (kaynak) için; satırlar imalat.
    /// Sütunlar: İş Miktarı, Uygulama, ProjeDurumu adetleri, Yaklaşık Maliyet, Sözleşme Bedeli, Harcama.
    /// Maliyet/sözleşme/harcama projeden, imalatın projedeki uygulama payına göre dağıtılır.
    /// Diğer sütunlar (program adedi, ödenek...) sonraki aşamada eklenecek.
    /// </summary>
    public partial class DetayliProgramRaporu : Form
    {
        private const string Hepsi = "Hepsi";
        private const string Puremanet = "Püremanet";
        private const string TumIlceler = "Tümü";
        private const string TumMudurlukler = "Tümü";

        // Ekranda görünen ad -> o müdürlüğe ait Birim / Imalat.Mudurluk değerleri
        // ("Destek ve Kültür" mevcut raporlardaki gibi iki birimi birlikte kapsar)
        internal static readonly Dictionary<string, string[]> Mudurlukler = new()
        {
            ["Yol ve Ulaşım Hizmetleri"] = new[] { "Yol ve Ulaşım Hizmetleri" },
            ["Su ve Kanalizasyon Hizmetleri"] = new[] { "Su ve Kanalizasyon Hizmetleri" },
            ["Tarımsal Hizmetler"] = new[] { "Tarımsal Hizmetler" },
            ["Destek ve Kültür"] = new[] { "Destek Hizmetler", "Kültür ve Sosyal İşler" },
        };

        private AppDbContext? _dbContext;

        // Son getirilen raporun seçimlerinden oluşan Excel dosya adı: yıl_müdürlük_ilçe_program
        private string _dosyaAdi = string.Empty;

        public DetayliProgramRaporu()
        {
            InitializeComponent();
            YatirimTakip.Helpers.ExcelButonu.Stil(btnExcel);
            YatirimTakip.Helpers.ProjeYilFiltresi.Doldur(cmbYil);
            YatirimTakip.Helpers.GetirButonu.Stil(btnGetir);
        }

        private void DetayliProgramRaporu_Load(object sender, EventArgs e)
        {
            try
            {
                _dbContext = new AppDbContext();

                cmbMudurluk.Items.Add(TumMudurlukler);
                cmbMudurluk.Items.AddRange(Mudurlukler.Keys.ToArray<object>());

                var ilceler = _dbContext.Ilces
                    .AsNoTracking()
                    .OrderBy(i => i.Adi)
                    .Select(i => i.Adi)
                    .ToArray<object>();
                cmbIlce.Items.Add(TumIlceler);
                cmbIlce.Items.AddRange(ilceler);

                // Program (kaynak) listesi: veritabanında gerçekten kullanılan değerler
                // (İl Özel İdaresi, KÖYDES, AFAD, İlbank vb.)
                var kaynaklar = _dbContext.YatirimProgramis
                    .AsNoTracking()
                    .Where(p => p.Kaynak != null && p.Kaynak != "")
                    .Select(p => p.Kaynak)
                    .Distinct()
                    .OrderBy(k => k)
                    .ToArray<object>();
                cmbKaynak.Items.Add(Hepsi);
                cmbKaynak.Items.Add(Puremanet);
                cmbKaynak.Items.AddRange(kaynaklar);
                cmbKaynak.SelectedIndex = 0;

                cmbYil.SelectedItem = DateTime.Today.Year.ToString();
            }
            catch (SqlException ex) when (BaglantiHatasiMi(ex))
            {
                MessageBox.Show("Veritabanına bağlanılamadı. Bağlantınızı kontrol edip raporu yeniden açın.",
                    "Bağlantı Sorunu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Rapor ekranı açılırken bir sorun oluştu. Lütfen tekrar deneyin; sorun sürerse sistem yöneticisine bildirin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbYil.Text, out int yil))
            {
                MessageBox.Show("Lütfen bir yıl seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbMudurluk.SelectedItem is not string mudurlukAdi)
            {
                MessageBox.Show("Lütfen bir müdürlük seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbIlce.SelectedItem is not string ilce)
            {
                MessageBox.Show("Lütfen bir ilçe seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbKaynak.SelectedItem is not string kaynak)
            {
                MessageBox.Show("Lütfen bir program (kaynak) seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LoadRapor(yil, mudurlukAdi, ilce, kaynak);
        }

        private void LoadRapor(int yil, string mudurlukAdi, string ilce, string kaynak)
        {
            if (_dbContext == null)
            {
                MessageBox.Show("Veritabanı bağlantısı hazır değil. Raporu kapatıp yeniden açın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                lblBilgi.Text = string.Empty;
                // Not: dizi.Contains(...) EF Core 8'de OPENJSON ... WITH olarak çevrilir ve eski SQL Server
                // uyumluluk seviyelerinde hata verir; bu yüzden birimler tek tek karşılaştırılır (en fazla 2 birim).
                // "Tümü" seçilince müdürlük filtresi uygulanmaz (bütün müdürlüklerin imalat ve programları gelir).
                bool tumMudurlukler = mudurlukAdi == TumMudurlukler;
                string[] birimler = tumMudurlukler ? Mudurlukler.Values.First() : Mudurlukler[mudurlukAdi];
                string b1 = birimler[0];
                string b2 = birimler.Length > 1 ? birimler[1] : birimler[0];

                // "Tümü": ilçe filtresi uygulanmaz, şehrin tamamı getirilir
                bool tumIlceler = ilce == TumIlceler;

                // Satırlar: müdürlüğe tanımlı imalatlar (tanımlanma sırasıyla)
                var imalatlar = _dbContext.Imalats
                    .AsNoTracking()
                    .Where(i => tumMudurlukler || i.Mudurluk == b1 || i.Mudurluk == b2)
                    .GroupBy(i => new { i.Mudurluk, i.Isim })
                    .Select(g => new { g.Key.Mudurluk, g.Key.Isim, Sira = g.Min(x => x.ID) })
                    .OrderBy(x => x.Sira)
                    .ToList()
                    .Select(x => (Mud: MudurlukGoruntuAdi(x.Mudurluk), Imalat: x.Isim))
                    .Distinct()
                    .ToList();

                // Seçilen yıl / ilçe / müdürlük / program(kaynak) için tüm yatırım programı kayıtları.
                // Durum: programın bağlı olduğu projenin durumu (projelendirilmemişse null)
                var programlar = _dbContext.YatirimProgramis
                    .AsNoTracking()
                    .Where(p => p.Yil == yil
                        && (tumIlceler || p.Ilce == ilce)
                        && (tumMudurlukler || p.Birim == b1 || p.Birim == b2)
                        && (kaynak == Hepsi || p.Kaynak == kaynak))
                    .Select(p => new
                    {
                        p.ID,
                        p.Birim,
                        p.Imalat,
                        p.Miktar,
                        p.Uygulama,
                        Durum = p.Proje != null ? (ProjeDurumu?)p.Proje.ProjeDurumu : null,
                        ProjeId = p.Proje != null ? (int?)p.Proje.ID : null
                    })
                    .ToList();

                // Maliyet/harcama dağıtımı için ilgili projelerin tutarları ve projedeki TÜM programların
                // toplam uygulaması (filtreden bağımsız; oran projenin tamamına göre hesaplanır)
                var projeBilgi = _dbContext.Projes
                    .AsNoTracking()
                    .Where(pr => pr.Programis.Any(x => x.Yil == yil
                        && (tumIlceler || x.Ilce == ilce)
                        && (tumMudurlukler || x.Birim == b1 || x.Birim == b2)
                        && (kaynak == Hepsi || x.Kaynak == kaynak)))
                    .Select(pr => new
                    {
                        pr.ID,
                        pr.YaklasikMaliyet,
                        pr.SozlesmeBedeli,
                        pr.HakedisToplamTahakkuk,
                        ToplamUygulama = pr.Programis.Sum(x => x.Uygulama)
                    })
                    .ToDictionary(pr => pr.ID);

                // Asfalt döküm kayıtları (program bazında; seçilen yıldaki, bedeli 0 olmayan dökümler)
                var dokumler = _dbContext.AsfaltDokums
                    .AsNoTracking()
                    .Where(d => d.DokumBedeli != 0
                        && d.DokumTarihi.Year == yil
                        && d.YatirimProgrami.Yil == yil
                        && (tumIlceler || d.YatirimProgrami.Ilce == ilce)
                        && (tumMudurlukler || d.YatirimProgrami.Birim == b1 || d.YatirimProgrami.Birim == b2)
                        && (kaynak == Hepsi || d.YatirimProgrami.Kaynak == kaynak))
                    .Select(d => new { ProgramId = d.YatirimProgrami.ID, d.DokumMesafesi, d.DokumBedeli })
                    .ToList()
                    .GroupBy(d => d.ProgramId)
                    .ToDictionary(g => g.Key, g => (Mesafe: g.Sum(x => x.DokumMesafesi), Bedel: g.Sum(x => x.DokumBedeli)));

                // Püremanet (kendi imkânlarıyla yapılan işler): imalat bazında miktar ve tutar.
                // Diğer raporlardaki gibi yalnızca "Hepsi" (veya "Püremanet") seçiliyken dahil edilir.
                var puremanet = _dbContext.PurEmanets
                    .AsNoTracking()
                    .Where(p => (kaynak == Hepsi || kaynak == Puremanet)
                        && p.Tarih.Year == yil
                        && (tumIlceler || p.Ilce.Adi == ilce)
                        && (tumMudurlukler || p.Imalat.Mudurluk == b1 || p.Imalat.Mudurluk == b2))
                    .Select(p => new { Imalat = p.Imalat.Isim, p.Imalat.Mudurluk, p.Miktar, p.Tutar })
                    .ToList()
                    .GroupBy(p => (Mud: MudurlukGoruntuAdi(p.Mudurluk), p.Imalat))
                    .ToDictionary(g => g.Key, g => (Miktar: g.Sum(x => x.Miktar), Tutar: g.Sum(x => x.Tutar)));

                int sayiOlmayanMiktar = 0;

                var ozet = programlar
                    .GroupBy(p => (Mud: MudurlukGoruntuAdi(p.Birim), p.Imalat))
                    .ToDictionary(g => g.Key, g =>
                    {
                        // İş Miktarı: yatırım programı tablosundaki Miktar (metin alanı olduğu için sayıya çevrilir)
                        double miktar = 0;
                        foreach (var p in g)
                        {
                            var (deger, guvenilir) = MiktarCoz(p.Miktar);
                            miktar += deger;
                            if (!guvenilir) sayiOlmayanMiktar++;
                        }

                        // Durum adetleri: yalnızca projelendirilmiş programlar
                        var projeli = g.Where(p => p.Durum != null).ToList();

                        double uygulama = 0, yaklasikMaliyet = 0, sozlesmeBedeli = 0, harcama = 0;
                        foreach (var p in g)
                        {
                            dokumler.TryGetValue(p.ID, out var dokum);

                            if (AsfaltMi(p.Imalat))
                            {
                                // Asfalt işlerinde gerçekleşen miktar ve bedel asfalt döküm kayıtlarından gelir.
                                // 1. Kat, 2. Kat ve BSK'da projedeki uygulama sayılmaz (FaaliyetRaporu ile aynı kural);
                                // Asfalt Bakım Onarım'da projedeki uygulamaya döküm mesafesi eklenir.
                                double projeUygulama = p.Durum != null && !AsfaltKatMi(p.Imalat) ? p.Uygulama : 0;
                                uygulama += projeUygulama + dokum.Mesafe;
                                harcama += dokum.Bedel;
                            }
                            else if (p.Durum != null)
                            {
                                uygulama += p.Uygulama;
                            }

                            // Projedeki payı = programın uygulaması / projedeki toplam uygulama
                            // (örn. toplam 10, bu imalat 2 ise 0,2 x proje tutarı)
                            if (p.ProjeId is int projeId
                                && projeBilgi.TryGetValue(projeId, out var proje)
                                && proje.ToplamUygulama > 0)
                            {
                                double oran = p.Uygulama / proje.ToplamUygulama;
                                yaklasikMaliyet += oran * proje.YaklasikMaliyet;
                                sozlesmeBedeli += oran * proje.SozlesmeBedeli;
                                harcama += oran * proje.HakedisToplamTahakkuk;
                            }
                        }

                        return new
                        {
                            Miktar = miktar,
                            Uygulama = uygulama,
                            Adetler = projeli.GroupBy(p => p.Durum!.Value).ToDictionary(x => x.Key, x => x.Count()),
                            YaklasikMaliyet = yaklasikMaliyet,
                            SozlesmeBedeli = sozlesmeBedeli,
                            Harcama = harcama
                        };
                    });

                // Imalat tablosunda tanımı olmayan ama programda geçen imalatları da kaybetme
                foreach (var anahtar in ozet.Keys.Concat(puremanet.Keys))
                {
                    if (!imalatlar.Contains(anahtar))
                        imalatlar.Add(anahtar);
                }

                // İş Türü sütununda imalatın ölçü birimi parantez içinde gösterilir: "Asfalt (m)"
                var imalatBirimleri = _dbContext.Imalats
                    .AsNoTracking()
                    .Select(i => new { i.Isim, i.Birim })
                    .ToList()
                    .Where(i => !string.IsNullOrWhiteSpace(i.Birim))
                    .GroupBy(i => i.Isim)
                    .ToDictionary(g => g.Key, g => g.First().Birim.Trim());

                var durumlar = EnumList.EnumKeyValue<ProjeDurumu>().ToList();

                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();

                dataGridView1.Columns.Add("Mudurluk", "Müdürlük");
                dataGridView1.Columns.Add("Imalat", "İş Türü");
                dataGridView1.Columns.Add("IsMiktari", "İş Miktarı");
                dataGridView1.Columns.Add("Uygulama", "Uygulama");
                foreach (var durum in durumlar)
                {
                    dataGridView1.Columns.Add(durum.Key.ToString(), durum.Value);
                }
                dataGridView1.Columns.Add("YaklasikMaliyet", "Yaklaşık Maliyet");
                dataGridView1.Columns.Add("SozlesmeBedeli", "Sözleşme Bedeli");
                dataGridView1.Columns.Add("Harcama", "Harcama");

                // Sütunlar: 0 Müdürlük, 1 İş Türü, 2 İş Miktarı, 3 Uygulama, durumlar, maliyet/sözleşme/harcama
                for (int i = 2; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1.Columns[i].DefaultCellStyle.Format = (i <= 3 || i >= 4 + durumlar.Count) ? "N2" : "N0";
                    dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (imalatlar.Count == 0)
                {
                    MessageBox.Show("Seçilen müdürlük için tanımlı imalat bulunamadı.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var imalatAnahtari in imalatlar)
                {
                    // satir[0] = İş Türü ... (Müdürlük sütunu satır eklenirken başa konur)
                    var satir = new object[durumlar.Count + 6];
                    int maliyetSutunu = durumlar.Count + 3;
                    satir[0] = imalatBirimleri.TryGetValue(imalatAnahtari.Imalat, out var olcuBirimi)
                        ? $"{imalatAnahtari.Imalat} ({olcuBirimi})"
                        : imalatAnahtari.Imalat;

                    if (ozet.TryGetValue(imalatAnahtari, out var o))
                    {
                        satir[1] = o.Miktar;
                        satir[2] = o.Uygulama;
                        for (int i = 0; i < durumlar.Count; i++)
                        {
                            satir[i + 3] = o.Adetler.TryGetValue(durumlar[i].Key, out int adet) ? adet : 0;
                        }
                        satir[maliyetSutunu] = o.YaklasikMaliyet;
                        satir[maliyetSutunu + 1] = o.SozlesmeBedeli;
                        satir[maliyetSutunu + 2] = o.Harcama;
                    }
                    else
                    {
                        satir[1] = 0d;
                        satir[2] = 0d;
                        for (int i = 0; i < durumlar.Count; i++)
                        {
                            satir[i + 3] = 0;
                        }
                        satir[maliyetSutunu] = 0d;
                        satir[maliyetSutunu + 1] = 0d;
                        satir[maliyetSutunu + 2] = 0d;
                    }

                    // Püremanet: miktar uygulamaya, tutar harcamaya eklenir
                    if (puremanet.TryGetValue(imalatAnahtari, out var pur))
                    {
                        satir[2] = (double)satir[2] + pur.Miktar;
                        satir[maliyetSutunu + 2] = (double)satir[maliyetSutunu + 2] + pur.Tutar;
                    }

                    dataGridView1.Rows.Add(new object[] { imalatAnahtari.Mud }.Concat(satir).ToArray());
                }

                new ExceleAktar().AddTotalRowGeneric(dataGridView1);

                if (sayiOlmayanMiktar > 0)
                {
                    lblBilgi.Text = $"Dikkat: {sayiOlmayanMiktar} program kaydının Miktar alanı net bir sayı değil " +
                                    "(metin veya birden fazla sayı içeriyor); İş Miktarı eksik veya yaklaşık olabilir.";
                }

                Text = $"Detaylı Program Raporu - {mudurlukAdi} - {ilce} - {kaynak} - {yil}";
                _dosyaAdi = DosyaAdiOlustur(yil, mudurlukAdi, ilce, kaynak);
            }
            catch (SqlException ex) when (BaglantiHatasiMi(ex))
            {
                MessageBox.Show("Veritabanına ulaşılamadı. Bağlantınızı kontrol edip tekrar deneyin.",
                    "Bağlantı Sorunu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Rapor hazırlanırken bir sorun oluştu. Lütfen tekrar deneyin; sorun sürerse sistem yöneticisine bildirin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Birim / Imalat.Mudurluk değerini ekrandaki müdürlük adına çevirir
        // (Destek Hizmetler ve Kültür ve Sosyal İşler -> "Destek ve Kültür"); tanımsızsa değeri aynen döner.
        internal static string MudurlukGoruntuAdi(string? birim)
        {
            if (string.IsNullOrWhiteSpace(birim)) return string.Empty;
            foreach (var m in Mudurlukler)
                if (m.Value.Contains(birim)) return m.Key;
            return birim;
        }

        /// <summary>
        /// YatirimProgrami.Miktar serbest metin olduğundan ("2,5", "1.250", "3 km" gibi)
        /// içindeki ilk sayıyı Türkçe biçimle (nokta binlik, virgül ondalık) okur.
        /// Güvenilir = metin boş ya da tam olarak tek bir sayı içeriyor.
        /// </summary>
        private static (double Deger, bool Guvenilir) MiktarCoz(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return (0, true);

            var eslesmeler = Regex.Matches(metin, @"\d[\d.,]*");
            if (eslesmeler.Count == 0)
                return (0, false);

            string s = eslesmeler[0].Value.TrimEnd('.', ',');
            bool nokta = s.Contains('.');
            bool virgul = s.Contains(',');

            if (nokta && virgul)
                s = s.Replace(".", "").Replace(",", ".");
            else if (virgul)
                s = s.Replace(",", ".");
            else if (nokta && Regex.IsMatch(s, @"^\d{1,3}(\.\d{3})+$"))
                s = s.Replace(".", "");

            bool ok = double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double deger);
            return (ok ? deger : 0, ok && eslesmeler.Count == 1);
        }

        // Seçimleri "_" ile birleştirir; dosya adında geçersiz karakterleri (\ / : * ? " < > |) çıkarır
        internal static string DosyaAdiOlustur(params object[] secimler)
        {
            string ad = string.Join("_", secimler);
            foreach (char gecersiz in Path.GetInvalidFileNameChars())
            {
                ad = ad.Replace(gecersiz.ToString(), string.Empty);
            }
            return ad;
        }

        // Yalnızca gerçek bağlantı/oturum sorunları "bağlantı" mesajıyla gösterilir;
        // sorgu hataları gibi diğer SQL hataları genel uyarıya düşer (yanıltıcı mesaj vermemek için).
        internal static bool BaglantiHatasiMi(SqlException ex) =>
            ex.Number is -2 or -1 or 2 or 53 or 233 or 258 or 4060 or 18456;

        // Asfalt döküm kaydı tutulan imalatlar (FaaliyetRaporu / RprButce ile aynı isim eşleşmesi)
        internal static bool AsfaltMi(string imalat) =>
            AsfaltKatMi(imalat) || imalat.Contains("Asfalt Bakım Onarım");

        // Projedeki uygulaması sayılmayıp yalnızca döküm mesafesiyle raporlanan imalatlar
        internal static bool AsfaltKatMi(string imalat) =>
            imalat.Contains("1.") || imalat.Contains("2.") || imalat.Contains("BSK");

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok. Önce raporu getirin.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ExceleAktar exceleAktar = new();
            // Yaklaşık Maliyet, Sözleşme Bedeli ve Harcama aynı para biçimiyle (₺) aktarılır
            exceleAktar.DataGridViewToExcel(dataGridView1, _dosyaAdi, "YaklasikMaliyet", "SozlesmeBedeli", "Harcama");
        }

        private void DetayliProgramRaporu_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
