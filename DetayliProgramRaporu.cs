using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using YatirimTakip.Helpers;

namespace WinFormsApp1
{
    /// <summary>
    /// 2026 Yatırım Programı Excel'indeki "İLÇE BAZLI" sekmesinin uygulama karşılığı.
    /// Seçilen yıl + müdürlük + ilçe için; satırlar imalat, sütunlar ProjeDurumu.
    /// Diğer sütunlar (program adedi, ödenek, yaklaşık maliyet, sözleşme bedeli, harcama...) sonraki aşamada eklenecek.
    /// </summary>
    public partial class DetayliProgramRaporu : Form
    {
        // Ekranda görünen ad -> o müdürlüğe ait Birim / Imalat.Mudurluk değerleri
        // ("Destek ve Kültür" mevcut raporlarda olduğu gibi iki birimi birlikte kapsar)
        private static readonly Dictionary<string, string[]> Mudurlukler = new()
        {
            ["Yol ve Ulaşım Hizmetleri"] = new[] { "Yol ve Ulaşım Hizmetleri" },
            ["Su ve Kanalizasyon Hizmetleri"] = new[] { "Su ve Kanalizasyon Hizmetleri" },
            ["Tarımsal Hizmetler"] = new[] { "Tarımsal Hizmetler" },
            ["Destek ve Kültür"] = new[] { "Destek Hizmetler", "Kültür ve Sosyal İşler" },
        };

        private AppDbContext? _dbContext;

        public DetayliProgramRaporu()
        {
            InitializeComponent();
        }

        private void DetayliProgramRaporu_Load(object sender, EventArgs e)
        {
            try
            {
                _dbContext = new AppDbContext();

                cmbMudurluk.Items.AddRange(Mudurlukler.Keys.ToArray<object>());

                var ilceler = _dbContext.Ilces
                    .AsNoTracking()
                    .OrderBy(i => i.Adi)
                    .Select(i => i.Adi)
                    .ToArray<object>();
                cmbIlce.Items.AddRange(ilceler);

                cmbYil.SelectedItem = DateTime.Today.Year.ToString();
            }
            catch (SqlException)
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

            LoadRapor(yil, mudurlukAdi, ilce);
        }

        private void LoadRapor(int yil, string mudurlukAdi, string ilce)
        {
            if (_dbContext == null)
            {
                MessageBox.Show("Veritabanı bağlantısı hazır değil. Raporu kapatıp yeniden açın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string[] birimler = Mudurlukler[mudurlukAdi];

                // Satırlar: müdürlüğe tanımlı imalatlar (tanımlanma sırasıyla)
                var imalatlar = _dbContext.Imalats
                    .AsNoTracking()
                    .Where(i => birimler.Contains(i.Mudurluk))
                    .GroupBy(i => i.Isim)
                    .Select(g => new { Isim = g.Key, Sira = g.Min(x => x.ID) })
                    .OrderBy(x => x.Sira)
                    .Select(x => x.Isim)
                    .ToList();

                // Hücreler: imalat + proje durumu bazında program adedi
                var sayimlar = _dbContext.YatirimProgramis
                    .AsNoTracking()
                    .Where(p => p.Yil == yil
                        && p.Ilce == ilce
                        && birimler.Contains(p.Birim)
                        && p.Proje != null)
                    .Select(p => new { p.Imalat, p.Proje!.ProjeDurumu })
                    .ToList()
                    .GroupBy(p => (p.Imalat, p.ProjeDurumu))
                    .ToDictionary(g => g.Key, g => g.Count());

                // Imalat tablosunda tanımı olmayan ama programda geçen imalatları da kaybetme
                foreach (var imalat in sayimlar.Keys.Select(k => k.Imalat).Distinct())
                {
                    if (!imalatlar.Contains(imalat))
                        imalatlar.Add(imalat);
                }

                var durumlar = EnumList.EnumKeyValue<ProjeDurumu>().ToList();

                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();

                dataGridView1.Columns.Add("Imalat", "İş Türü");
                foreach (var durum in durumlar)
                {
                    dataGridView1.Columns.Add(durum.Key.ToString(), durum.Value);
                }

                for (int i = 1; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1.Columns[i].DefaultCellStyle.Format = "N0";
                    dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (imalatlar.Count == 0)
                {
                    MessageBox.Show("Seçilen müdürlük için tanımlı imalat bulunamadı.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var imalat in imalatlar)
                {
                    var satir = new object[durumlar.Count + 1];
                    satir[0] = imalat;

                    for (int i = 0; i < durumlar.Count; i++)
                    {
                        satir[i + 1] = sayimlar.TryGetValue((imalat, durumlar[i].Key), out int adet) ? adet : 0;
                    }

                    dataGridView1.Rows.Add(satir);
                }

                new ExceleAktar().AddTotalRowGeneric(dataGridView1);

                Text = $"Detaylı Program Raporu - {mudurlukAdi} - {ilce} - {yil}";
            }
            catch (SqlException)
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

            ExceleAktar exceleAktar = new();
            exceleAktar.DataGridViewToExcel(dataGridView1);
        }

        private void DetayliProgramRaporu_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
