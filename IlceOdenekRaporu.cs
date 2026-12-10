using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using YatirimTakip.Helpers;

namespace WinFormsApp1
{
    /// <summary>
    /// İlçe Ödenek Raporu: satırlar ilçeler (en altta toplam), sütunlar müdürlükler.
    /// Hücre = o ilçede o müdürlüğe harcanan para (yatırım programları + asfalt döküm + püremanet);
    /// harcama hesabı Detaylı Program Raporu ile aynıdır. Son sütun: ilçenin genel toplamdaki payı (%).
    /// </summary>
    public partial class IlceOdenekRaporu : Form
    {
        private const string Hepsi = "Hepsi";
        private const string Puremanet = "Püremanet";

        private AppDbContext? _dbContext;
        private string _dosyaAdi = string.Empty;

        public IlceOdenekRaporu()
        {
            InitializeComponent();
        }

        private void IlceOdenekRaporu_Load(object sender, EventArgs e)
        {
            try
            {
                _dbContext = new AppDbContext();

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
            catch (SqlException ex) when (DetayliProgramRaporu.BaglantiHatasiMi(ex))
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

            if (cmbKaynak.SelectedItem is not string kaynak)
            {
                MessageBox.Show("Lütfen bir program (kaynak) seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LoadRapor(yil, kaynak);
        }

        private void LoadRapor(int yil, string kaynak)
        {
            if (_dbContext == null)
            {
                MessageBox.Show("Veritabanı bağlantısı hazır değil. Raporu kapatıp yeniden açın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Bütün ilçelerin programları (yıl + program/kaynak filtresi)
                var programlar = _dbContext.YatirimProgramis
                    .AsNoTracking()
                    .Where(p => p.Yil == yil && (kaynak == Hepsi || p.Kaynak == kaynak))
                    .Select(p => new
                    {
                        p.ID,
                        p.Ilce,
                        p.Birim,
                        p.Imalat,
                        p.Uygulama,
                        ProjeId = p.Proje != null ? (int?)p.Proje.ID : null
                    })
                    .ToList();

                // Harcama dağıtımı için projeler: harcama = programın projedeki payı x hakediş toplamı
                // (Detaylı Program Raporu ile aynı kural; pay projedeki TÜM programlara göre hesaplanır)
                var projeBilgi = _dbContext.Projes
                    .AsNoTracking()
                    .Where(pr => pr.Programis.Any(x => x.Yil == yil && (kaynak == Hepsi || x.Kaynak == kaynak)))
                    .Select(pr => new
                    {
                        pr.ID,
                        pr.HakedisToplamTahakkuk,
                        ToplamUygulama = pr.Programis.Sum(x => x.Uygulama)
                    })
                    .ToDictionary(pr => pr.ID);

                // Asfalt döküm bedelleri (program bazında)
                var dokumBedelleri = _dbContext.AsfaltDokums
                    .AsNoTracking()
                    .Where(d => d.DokumBedeli != 0
                        && d.DokumTarihi.Year == yil
                        && d.YatirimProgrami.Yil == yil
                        && (kaynak == Hepsi || d.YatirimProgrami.Kaynak == kaynak))
                    .Select(d => new { ProgramId = d.YatirimProgrami.ID, d.DokumBedeli })
                    .ToList()
                    .GroupBy(d => d.ProgramId)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.DokumBedeli));

                // Püremanet: yalnızca "Hepsi" veya "Püremanet" seçiliyken; müdürlük imalatın müdürlüğünden gelir
                var puremanetler = _dbContext.PurEmanets
                    .AsNoTracking()
                    .Where(p => (kaynak == Hepsi || kaynak == Puremanet) && p.Tarih.Year == yil)
                    .Select(p => new { Ilce = p.Ilce.Adi, p.Imalat.Mudurluk, p.Tutar })
                    .ToList();

                // Sütunlar: Detaylı Program Raporu'ndaki müdürlük adları
                string[] mudurlukler = DetayliProgramRaporu.Mudurlukler.Keys.ToArray();

                // (ilçe, müdürlük) -> harcama
                var harcama = new Dictionary<(string Ilce, string Mud), double>();
                void Ekle(string? ilce, string mud, double tutar)
                {
                    if (string.IsNullOrWhiteSpace(ilce) || !mudurlukler.Contains(mud)) return;
                    var anahtar = (ilce, mud);
                    harcama[anahtar] = harcama.GetValueOrDefault(anahtar) + tutar;
                }

                foreach (var p in programlar)
                {
                    string mud = DetayliProgramRaporu.MudurlukGoruntuAdi(p.Birim);
                    double tutar = 0;

                    if (DetayliProgramRaporu.AsfaltMi(p.Imalat))
                        tutar += dokumBedelleri.GetValueOrDefault(p.ID);

                    if (p.ProjeId is int projeId
                        && projeBilgi.TryGetValue(projeId, out var proje)
                        && proje.ToplamUygulama > 0)
                    {
                        tutar += p.Uygulama / proje.ToplamUygulama * proje.HakedisToplamTahakkuk;
                    }

                    Ekle(p.Ilce, mud, tutar);
                }

                foreach (var pur in puremanetler)
                    Ekle(pur.Ilce, DetayliProgramRaporu.MudurlukGoruntuAdi(pur.Mudurluk), pur.Tutar);

                // Satırlar: tanımlı ilçeler + (tanımsız olsa da) harcaması olan ilçeler
                var ilceler = _dbContext.Ilces.AsNoTracking().OrderBy(i => i.Adi).Select(i => i.Adi).ToList();
                foreach (var ilce in harcama.Keys.Select(k => k.Ilce).Distinct().OrderBy(x => x))
                {
                    if (!ilceler.Contains(ilce)) ilceler.Add(ilce);
                }

                double genelToplam = harcama.Values.Sum();

                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();

                dataGridView1.Columns.Add("Ilce", "İlçe");
                for (int i = 0; i < mudurlukler.Length; i++)
                    dataGridView1.Columns.Add("Mudurluk" + i, mudurlukler[i]);
                dataGridView1.Columns.Add("IlceToplam", "İlçe Toplamı");
                dataGridView1.Columns.Add("Oran", "Genel Toplama Oran (%)");

                for (int i = 1; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";
                    dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                foreach (var ilce in ilceler)
                {
                    var satir = new object[mudurlukler.Length + 3];
                    satir[0] = ilce;
                    double ilceToplam = 0;
                    for (int i = 0; i < mudurlukler.Length; i++)
                    {
                        double deger = harcama.GetValueOrDefault((ilce, mudurlukler[i]));
                        satir[i + 1] = deger;
                        ilceToplam += deger;
                    }
                    satir[mudurlukler.Length + 1] = ilceToplam;
                    // İlçeye harcanan / toplam harcanan x 100
                    satir[mudurlukler.Length + 2] = genelToplam > 0 ? ilceToplam / genelToplam * 100 : 0d;
                    dataGridView1.Rows.Add(satir);
                }

                // Alt toplam satırı (oran sütunu da toplanır; yuvarlama farkı dışında 100 çıkar)
                new ExceleAktar().AddTotalRowGeneric(dataGridView1);

                Text = $"İlçe Ödenek Raporu - {kaynak} - {yil}";
                _dosyaAdi = DetayliProgramRaporu.DosyaAdiOlustur("İlçe Ödenek Raporu", yil, kaynak);
            }
            catch (SqlException ex) when (DetayliProgramRaporu.BaglantiHatasiMi(ex))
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok. Önce raporu getirin.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Müdürlük sütunları ve ilçe toplamı para biçimiyle (₺), oran sütunu sayı olarak aktarılır
            var paraSutunlari = dataGridView1.Columns.Cast<DataGridViewColumn>()
                .Select(c => c.Name)
                .Where(ad => ad.StartsWith("Mudurluk") || ad == "IlceToplam")
                .ToArray();

            new ExceleAktar().DataGridViewToExcel(dataGridView1, _dosyaAdi, paraSutunlari);
        }

        private void IlceOdenekRaporu_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
