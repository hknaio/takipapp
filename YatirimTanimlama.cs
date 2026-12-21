using System.ComponentModel;
using System.Data.Entity;
using CsvHelper;
using CsvHelper.Excel;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    // Listedeki satır: KayitVar=false ise o yıl ve kaynakta henüz yatırım programı kaydı yoktur.
    // KayitVar gizlidir (Browsable=false), tabloya ek sütun olarak eklenmez; sütunlar eskisi gibi kalır.
    internal record YatirimProgramSatiri(string Kaynak, int Yil, [property: Browsable(false)] bool KayitVar);

    public partial class YatirimTanimlama : Form
    {
        private AppDbContext? _dbContext;
        private List<YatirimProgramSatiri> _tumSatirlar = new();
        private bool _filtreDoluyor;
        private const string Tumu = "Tümü";
        private OpenFileDialog openFileDialog1;
        public YatirimTanimlama()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            openFileDialog1 = new OpenFileDialog()
            {
                FileName = "Yatırım programı dosyası seç.",
                Filter = "Text files (*.xlsx)|*.xlsx",
                Title = "Excel dosyası seç"
            };

            // Filtreler değişince liste hemen güncellenir
            cmbFiltreYil.SelectedIndexChanged += (_, _) => FiltreUygula();
            cmbFiltreKaynak.SelectedIndexChanged += (_, _) => FiltreUygula();
            btnFiltreTemizle.Click += (_, _) =>
            {
                cmbFiltreYil.SelectedIndex = 0;
                cmbFiltreKaynak.SelectedIndex = 0;
            };

            YatirimTakip.Helpers.GetirButonu.Stil(btnEkle);
        }

        private void YatirimTanimlama_Load(object sender, EventArgs e)
        {
            txtYil.Mask = "0000";
            _dbContext = new AppDbContext();
            _dbContext.YatirimProgramis.Distinct().Load();
            var mevcutlar = _dbContext.YatirimProgramis.Local
                .Select(y => new { y.Kaynak, y.Yil }).Distinct().ToList();

            var yatirimProgramlar = mevcutlar
                .Select(m => new YatirimProgramSatiri(m.Kaynak, m.Yil, true))
                .ToList();

            // Kaydı henüz olmayan yıl/kaynak çiftleri de listelenir; böylece ilk kayıt veritabanına
            // elle yazılmadan, Program Detay > Program Ekle ile eklenebilir. Kaynaklar sabittir.
            var tr = new System.Globalization.CultureInfo("tr-TR");
            var kaynaklar = cmbKaynak.Items.Cast<string>().ToList();
            int bugun = DateTime.Now.Year;
            int ilkYil = mevcutlar.Count > 0 ? Math.Min(mevcutlar.Min(m => m.Yil), bugun) : bugun;
            int sonYil = Math.Max(mevcutlar.Count > 0 ? mevcutlar.Max(m => m.Yil) : bugun, bugun + 1);

            for (int yil = ilkYil; yil <= sonYil; yil++)
            {
                foreach (var kaynak in kaynaklar)
                {
                    bool var = mevcutlar.Any(m => m.Yil == yil && string.Compare(m.Kaynak, kaynak, tr, System.Globalization.CompareOptions.IgnoreCase) == 0);
                    if (!var)
                        yatirimProgramlar.Add(new YatirimProgramSatiri(kaynak, yil, false));
                }
            }

            _tumSatirlar = yatirimProgramlar.OrderBy(p => p.Yil).ThenBy(p => p.Kaynak).ToList();

            // Filtre listeleri doldurulur; ekran yeniden yüklenirse seçili filtreler korunur
            string seciliYil = cmbFiltreYil.Text, seciliKaynak = cmbFiltreKaynak.Text;
            _filtreDoluyor = true;
            cmbFiltreYil.Items.Clear();
            cmbFiltreYil.Items.Add(Tumu);
            foreach (var y in _tumSatirlar.Select(p => p.Yil).Distinct().OrderByDescending(y => y))
                cmbFiltreYil.Items.Add(y.ToString());
            cmbFiltreKaynak.Items.Clear();
            cmbFiltreKaynak.Items.Add(Tumu);
            foreach (var k in _tumSatirlar.Select(p => p.Kaynak).Distinct().OrderBy(k => k))
                cmbFiltreKaynak.Items.Add(k);
            cmbFiltreYil.SelectedItem = cmbFiltreYil.Items.Contains(seciliYil) ? seciliYil : Tumu;
            cmbFiltreKaynak.SelectedItem = cmbFiltreKaynak.Items.Contains(seciliKaynak) ? seciliKaynak : Tumu;
            _filtreDoluyor = false;

            FiltreUygula();
        }

        private void FiltreUygula()
        {
            if (_filtreDoluyor) return;

            var tr = new System.Globalization.CultureInfo("tr-TR");
            IEnumerable<YatirimProgramSatiri> liste = _tumSatirlar;

            if (int.TryParse(cmbFiltreYil.Text, out int yil))
                liste = liste.Where(p => p.Yil == yil);

            if (cmbFiltreKaynak.Text != Tumu && cmbFiltreKaynak.Text != string.Empty)
                liste = liste.Where(p => string.Compare(p.Kaynak, cmbFiltreKaynak.Text, tr, System.Globalization.CompareOptions.IgnoreCase) == 0);

            dataGridView1.DataSource = liste.ToList();
        }

        // Kaydı olmayan satırlar soluk ve italik görünür
        private void dataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is YatirimProgramSatiri satir && !satir.KayitVar)
            {
                e.CellStyle!.ForeColor = Color.Gray;
                e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Italic);
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var filePath = openFileDialog1.FileName;
                    using (Stream str = openFileDialog1.OpenFile())
                    {
                        label1.Text = filePath;

                    }
                }
                catch (Exception ex)
                {
                    YatirimTakip.Helpers.HataMesaji.Goster(ex);
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (label1.Text == "-")
            {
                MessageBox.Show($"Hata.\n\nHata mesajı: Dosya seçiniz..\n\n");
                return;
            }

            if (IsModelValid())
            {
                try
                {
                    using var reader = new CsvReader(new ExcelParser(label1.Text));

                    var records = new List<YatirimProgrami>();
                    reader.Read(); reader.Read(); reader.Read();
                    while (reader.Read())
                    {                        
                            var record = new YatirimProgrami
                            {
                                Ilce = reader.GetField(1),
                                Koy = reader.GetField(2),
                                Birim = reader.GetField(3),
                                Imalat = reader.GetField(4),
                                Miktar = reader.GetField(5),
                                Kaynak = cmbKaynak.Text,
                                Yil = Convert.ToInt32(txtYil.Text),
                                Program = "Ana Program",
                                YatirimDurumu = YatirimDurumu.Uygulanmadi,
                            };
                            records.Add(record);
                    }

                    if (records.Count == 0)
                    {
                        MessageBox.Show("Kayıt eklenemedi. Excel'i inceleyip tekrar deneyiniz.");
                        txtYil.Focus();
                        
                    }

                    else
                    {
                        _dbContext!.YatirimProgramis.AddRange(records);
                        _dbContext.SaveChanges();
                        dataGridView1.Refresh();
                        this.OnLoad(e);
                        ClearTexts();

                        MessageBox.Show($"Başarılı.\n\nKayıtlar eklendi.");
                    }
                }
                catch (Exception ex)
                {
                    YatirimTakip.Helpers.HataMesaji.Goster(ex);
                }
            }

            txtYil.Focus();
        }

        private bool IsModelValid()
        {
            if (txtYil.Text != string.Empty && cmbKaynak.Text != string.Empty
                )
            {
                return true;
            }

            return false;
        }

        private void ClearTexts()
        {
            txtYil.Text = string.Empty;
            cmbKaynak.SelectedIndex = -1;
            label1.Text = "-";
        }

        private void YatirimTanimlama_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var yil = dataGridView1.CurrentRow.Cells["Yil"].Value;
            var kaynak = dataGridView1.CurrentRow.Cells["Kaynak"].Value;

            if (e.ColumnIndex ==
           dataGridView1.Columns[0].Index)
            {
                using (YatirimTanimlamaDetay yeniProje = new((int)yil,(string)kaynak))
                {
                    yeniProje.ShowDialog();
                    this.OnLoad(e);
                }
            }

            if (e.ColumnIndex == dataGridView1.Columns[1].Index)
            {
                if (dataGridView1.CurrentRow.DataBoundItem is YatirimProgramSatiri secili && !secili.KayitVar)
                {
                    MessageBox.Show("Bu yıl ve kaynakta silinecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var yatirimProgramlar = _dbContext!.YatirimProgramis.Where(y => y.Yil == (int)yil && y.Kaynak == (string)kaynak);

                try
                {
                    var buttons = MessageBoxButtons.YesNo;
                    var result = MessageBox.Show("Silmek İstediğinize Emin misiniz?", "Dikkat", buttons, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        _dbContext.RemoveRange(yatirimProgramlar);
                        _dbContext.SaveChanges();
                        dataGridView1.Refresh();
                        this.OnLoad(e);
                    }
                }
                catch (Exception ex)
                {
                    YatirimTakip.Helpers.HataMesaji.Goster(ex);
                }
            }
        }
    }
}
