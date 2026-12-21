using Microsoft.EntityFrameworkCore;
using System.Linq;
using WinFormsApp1.Data;
using YatirimTakip.Helpers;

namespace WinFormsApp1
{
    internal record ToplamUygulama(int programId,string ilce, string imalat, double tahakkkuk, double toplamUygulama, double uygulama, double oransalTahakkuk);
    public partial class RprButce : Form
    {
        private AppDbContext _dbContext;
        public RprButce()
        {
            InitializeComponent();
            YatirimTakip.Helpers.ExcelButonu.Stil(button1);
            YatirimTakip.Helpers.ProjeYilFiltresi.Doldur(cmbYil);
            YatirimTakip.Helpers.GetirButonu.Stil(btnGetir);
        }

        private void RprButce_Load(object sender, EventArgs e)
        {
            _dbContext = new AppDbContext();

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
        /// Yol şubesi bütçe takip raporu. İmalat sütunları veritabanından dinamik oluşur.
        /// Her hücre: programın hakediş payı + püremanet tutarı + (asfalt imalatlarında) döküm bedeli.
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

            var tutarlar = new Dictionary<(string Ilce, string Imalat), double>(); // ilçe + imalat -> tutar

            foreach (var item in projeler)
            {
                var projeToplamUygulama = item.Programis.Sum(p => p.Uygulama);

                foreach (var s in item.Programis)
                {
                    if (string.IsNullOrWhiteSpace(s.Ilce) || string.IsNullOrWhiteSpace(s.Imalat) || s.Birim != YolRapor.Mudurluk)
                        continue;

                    var pay = s.Uygulama / projeToplamUygulama * item.HakedisToplamTahakkuk;
                    var tutar = double.IsNaN(pay) ? 0 : pay + AsfaltDokumBedel(s.ID);

                    YolRapor.Ekle(tutarlar, (s.Ilce, s.Imalat), tutar);
                }
            }

            foreach (var p in purEmanets)
            {
                if (string.IsNullOrWhiteSpace(p.Ilce?.Adi))
                    continue;

                YolRapor.Ekle(tutarlar, (p.Ilce.Adi, p.Imalat.Isim), YolRapor.Temiz(p.Tutar));
            }

            foreach (var d in dokumler)
            {
                if (string.IsNullOrWhiteSpace(d.YatirimProgrami?.Ilce))
                    continue;

                YolRapor.Ekle(tutarlar, (d.YatirimProgrami.Ilce, d.YatirimProgrami.Imalat), d.DokumBedeli);
            }

            var imalatlar = YolRapor.SutunlariSirala(_dbContext, tutarlar.Keys.Select(k => k.Imalat));
            var ilceAdlari = tutarlar.Keys.Select(k => k.Ilce).Distinct().OrderBy(a => a).ToList();

            // Sütunlar: İlçe | imalatlar...
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("Ilce", "İlçe");
            foreach (var imalat in imalatlar)
                dataGridView1.Columns.Add(imalat, imalat);
            for (int i = 1; i < dataGridView1.Columns.Count; i++)
                dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";

            foreach (var ilce in ilceAdlari)
            {
                var degerler = new object[dataGridView1.Columns.Count];
                degerler[0] = ilce;
                for (int i = 0; i < imalatlar.Count; i++)
                    degerler[i + 1] = tutarlar.TryGetValue((ilce, imalatlar[i]), out var t) ? YolRapor.Temiz(t) : 0;
                dataGridView1.Rows.Add(degerler);
            }

            // "Tümü" satırı en altta
            var toplamlar = new object[dataGridView1.Columns.Count];
            toplamlar[0] = "Tümü";
            for (int c = 1; c < toplamlar.Length; c++)
                toplamlar[c] = dataGridView1.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).Sum(r => Convert.ToDouble(r.Cells[c].Value ?? 0));
            int tumuIndex = dataGridView1.Rows.Add(toplamlar);
            dataGridView1.Rows[tumuIndex].DefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.Rows[tumuIndex].DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
        }

        private double AsfaltDokumBedel(int id)
        {
            var asfaltBedel = _dbContext.AsfaltDokums.Where(a => a.YatirimProgrami.ID == id)
                .Select(a => a.DokumBedeli).FirstOrDefault();

            return asfaltBedel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExceleAktar exceleAktar = new ExceleAktar();
            exceleAktar.DataGridViewToExcelButce(dataGridView1);
        }

        private void RprButce_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
