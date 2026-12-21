using WinFormsApp1.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using YatirimTakip.Helpers;
using WinFormsApp1.Models;
using System.Dynamic;

namespace WinFormsApp1
{
    internal record FaaliyetRaporTarimsal(string ilce, double isAdet,double kat1, double kat2, double bsk, double asfaltOnarim ,double kilitliParke, double stabilize,
        double yolOnarim ,double menfez, double istinat, double kopru, double reglaj, double kar,double beton, double yeniYol,
         double spiral, double icme, double tarim, double kaya, double diger, double miktar);

    public partial class FaaliyetRaporuTarimsal : Form
    {
        private AppDbContext _dbContext;
        public FaaliyetRaporuTarimsal()
        {
            InitializeComponent();
            YatirimTakip.Helpers.ExcelButonu.Stil(button1);
            YatirimTakip.Helpers.ProjeYilFiltresi.Doldur(cmbYil);
            YatirimTakip.Helpers.GetirButonu.Stil(btnGetir);
        }

        private void FaaliyetRaporuTarimsal_Load(object sender, EventArgs e)
        {
            _dbContext = new AppDbContext();
            _dbContext.AsfaltDokums.Load();

            for (int i = 1; i < dataGridView1.Columns.Count; i++)
                dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
           LoadExpandoDataGridView();
        }
        private void LoadExpandoDataGridView()
        {
            try
            {

                var purEmanets = _dbContext.PurEmanets.Where(p => p.Tarih.Year == Convert.ToInt32(cmbYil.Text)
                     && p.Imalat.Mudurluk == "Tarımsal Hizmetler")
                    .Select(m => m.Imalat.Isim)
                    .Distinct()
                    .ToList();

                var query = _dbContext.PurEmanets.Include(m => m.Imalat)
                    .Where(p => p.Tarih.Year == Convert.ToInt32(cmbYil.Text)
                     && p.Imalat.Mudurluk == "Tarımsal Hizmetler")
                    .GroupBy(m => m.Ilce)
                    .ToList();

                var projeler = _dbContext.Projes.Include(p => p.Programis)
                    .Where(p => p.Programis.Any(p => p.Yil == Convert.ToInt32(cmbYil.Text)
                    && (p.YatirimDurumu == Models.YatirimDurumu.Uygulandi || p.YatirimDurumu == Models.YatirimDurumu.Uygulaniyor) && p.Birim == "Tarımsal Hizmetler")
                    )
                    .ToList();

                var projeDatas = new List<ProjeData>();

                foreach (var item in projeler)
                {
                    var projeToplamUygulama = item.Programis.Sum(p => p.Uygulama);
                    var list = item.Programis
                        .GroupBy(p => new { p.Ilce, p.Imalat })
                        .Select(s => new ProjeData
                        (
                            s.Key.Ilce,
                            s.Sum(m => m.Uygulama),
                            s.Select(m => m.Imalat).FirstOrDefault(),
                            projeToplamUygulama > 0 ? s.Sum(m => m.Uygulama) / projeToplamUygulama * item.HakedisToplamTahakkuk : 0
                        )).ToList();

                    projeDatas.AddRange(list);
                }

                foreach (var item in projeDatas.Select(i => i.Imalat).Distinct())
                {
                    purEmanets.Add(item);
                }

                purEmanets = purEmanets.Distinct().ToList();

                // İş türü başlıklarında ölçü birimi gösterilir: "Menfez (ad)"
                var birimler = _dbContext.Imalats
                    .AsNoTracking()
                    .Select(i => new { i.Isim, i.Birim })
                    .ToList()
                    .Where(i => !string.IsNullOrWhiteSpace(i.Birim))
                    .GroupBy(i => i.Isim)
                    .ToDictionary(g => g.Key, g => g.First().Birim.Trim());

                // Satırlar: püremanet veya program verisi olan bütün ilçeler
                var ilceAdlari = query.Select(g => g.Key.Adi)
                    .Concat(projeDatas.Select(p => p.Ilce))
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Distinct()
                    .OrderBy(a => a)
                    .ToList();

                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("Ilce", "İlçe");
                foreach (var puremanet in purEmanets)
                {
                    string baslik = birimler.TryGetValue(puremanet, out var birim) ? $"{puremanet} ({birim})" : puremanet;
                    dataGridView1.Columns.Add(puremanet, baslik);
                }
                // En sağdaki tutar sütunu (Yol faaliyet raporundaki "Miktar (tl)" ile aynı)
                dataGridView1.Columns.Add("Miktar", "Miktar (tl)");
                for (int i = 1; i < dataGridView1.Columns.Count; i++)
                    dataGridView1.Columns[i].DefaultCellStyle.Format = "N2";

                foreach (var ilceAdi in ilceAdlari)
                {
                    var grp = query.FirstOrDefault(g => g.Key.Adi == ilceAdi);
                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridView1);
                    row.Cells[0].Value = ilceAdi;

                    for (int i = 0; i < purEmanets.Count; i++)
                    {
                        string imalat = purEmanets[i];
                        double toplam = grp?.Where(m => m.Imalat.Isim == imalat).Sum(m => m.Miktar) ?? 0;
                        toplam += projeDatas.Where(m => m.Ilce == ilceAdi && m.Imalat == imalat).Sum(m => m.Miktar);
                        row.Cells[i + 1].Value = toplam;
                    }

                    // Miktar (tl): püremanet tutarları + programların hakediş payları
                    double tutar = grp?.Sum(m => m.Tutar) ?? 0;
                    tutar += projeDatas.Where(m => m.Ilce == ilceAdi).Sum(m => m.Harcama);
                    row.Cells[purEmanets.Count + 1].Value = double.IsNaN(tutar) ? 0 : tutar;

                    dataGridView1.Rows.Add(row);
                }

                ExceleAktar aktar = new();
                aktar.AddTotalRowGeneric(dataGridView1);

                // En alta "Yapılan İş Sayısı" satırı: her imalat için iş yapılan köy sayısı (aynı köy 1 kayıt)
                int raporYili = Convert.ToInt32(cmbYil.Text);
                var isSayisiKayitlari = projeler.SelectMany(p => p.Programis).Distinct()
                    .Where(p => p.Yil == raporYili
                        && (p.YatirimDurumu == Models.YatirimDurumu.Uygulandi || p.YatirimDurumu == Models.YatirimDurumu.Uygulaniyor)
                        && p.Birim == "Tarımsal Hizmetler")
                    .Select(p => new FaaliyetIsSayisi.Kayit(p.Imalat, p.Ilce, p.Koy, "program" + p.ID))
                    .ToList();

                isSayisiKayitlari.AddRange(_dbContext.PurEmanets
                    .Where(p => p.Tarih.Year == raporYili && p.Imalat.Mudurluk == "Tarımsal Hizmetler")
                    .Select(p => new { Imalat = p.Imalat.Isim, Ilce = p.Ilce.Adi, Koy = p.Koy.Adi, p.ID })
                    .ToList()
                    .Select(p => new FaaliyetIsSayisi.Kayit(p.Imalat, p.Ilce, p.Koy, "puremanet" + p.ID)));

                FaaliyetIsSayisi.SatirEkle(dataGridView1, isSayisiKayitlari, purEmanets);
            }
            catch (Exception)
            {
                MessageBox.Show("Rapor hazırlanırken bir sorun oluştu. Lütfen tekrar deneyin; sorun sürerse sistem yöneticisine bildirin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ExceleAktar exceleAktar = new();
            exceleAktar.DataGridViewToExcel(dataGridView1);
        }

        private void FaaliyetRaporuTarimsal_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
