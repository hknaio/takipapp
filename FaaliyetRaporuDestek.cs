using WinFormsApp1.Data;
using Microsoft.EntityFrameworkCore;
using YatirimTakip.Helpers;
using System.Dynamic;
using OfficeOpenXml;


namespace WinFormsApp1
{   
    public partial class FaaliyetRaporuDestek : Form
    {
        private AppDbContext _dbContext;
        public FaaliyetRaporuDestek()
        {
            InitializeComponent();
        }

        private void FaaliyetRaporuDestek_Load(object sender, EventArgs e)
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
        private void button1_Click(object sender, EventArgs e)
        {
            ExceleAktar exceleAktar = new();
            exceleAktar.DataGridViewToExcel(dataGridView1);
        }
        private void LoadExpandoDataGridView()
        {        
            try
            {
               
                    var purEmanets = _dbContext.PurEmanets.Where(p => p.Tarih.Year == Convert.ToInt32(cmbYil.Text)
                         && (p.Imalat.Mudurluk == "Destek Hizmetler" || p.Imalat.Mudurluk == "Kültür ve Sosyal İşler"))
                        .Select(m => m.Imalat.Isim)
                        .Distinct()
                        .ToList();

                    var query = _dbContext.PurEmanets.Include(m => m.Imalat)
                        .Where(p => p.Tarih.Year == Convert.ToInt32(cmbYil.Text)
                         && (p.Imalat.Mudurluk == "Destek Hizmetler" || p.Imalat.Mudurluk == "Kültür ve Sosyal İşler"))
                        .GroupBy(m => m.Ilce)
                        .ToList();

                    var projeler = _dbContext.Projes.Include(p => p.Programis)
                        .Where(p => p.Programis.Any(p => p.Yil == Convert.ToInt32(cmbYil.Text) 
                        && (p.YatirimDurumu == Models.YatirimDurumu.Uygulandi || p.YatirimDurumu == Models.YatirimDurumu.Uygulaniyor) && (p.Birim == "Destek Hizmetler" || p.Birim == "Kültür ve Sosyal İşler")) 
                        )                        
                        .ToList();

                    var projeDatas = new List<ProjeData>();

                    foreach (var item in projeler)
                    {
                        var list = item.Programis
                            .GroupBy(p => p.Ilce)
                            .Select(s => new ProjeData
                            (
                                s.Key,
                                s.Sum(m => m.Uygulama),
                                s.Select(m => m.Imalat).FirstOrDefault()
                            )).ToList();

                        projeDatas.AddRange(list);
                    }

                foreach (var item in projeDatas.Select(i => i.Imalat).Distinct())
                {
                    purEmanets.Add(item);
                }

                purEmanets = purEmanets.Distinct().ToList();

                var dinamikVeri = new List<dynamic>();

                    foreach (var grp in query)
                    {
                        dynamic expando = new ExpandoObject();
                        var expandoDict = (IDictionary<string, object>)expando;
                        expandoDict["Ilce"] = grp.Key;

                        foreach (var puremanet in purEmanets)
                        {
                            var toplam = grp.Where(m => m.Imalat.Isim == puremanet)
                                            .Sum(m => m.Miktar);

                            var projeMiktar = projeDatas.Where(m => m.Ilce == grp.Key.Adi && m.Imalat == puremanet)
                                .Sum(m => m.Miktar);

                            toplam += projeMiktar;

                            expandoDict[puremanet] = toplam;
                        }

                        dinamikVeri.Add(expando);
                    }

                    // İş türü başlıklarında ölçü birimi gösterilir: "Menfez (ad)"
                    var birimler = _dbContext.Imalats
                        .AsNoTracking()
                        .Select(i => new { i.Isim, i.Birim })
                        .ToList()
                        .Where(i => !string.IsNullOrWhiteSpace(i.Birim))
                        .GroupBy(i => i.Isim)
                        .ToDictionary(g => g.Key, g => g.First().Birim.Trim());

                    dataGridView1.Columns.Clear();
                    dataGridView1.Columns.Add("Ilce", "İlçe");

                    foreach (var puremanet in purEmanets)
                    {
                        string baslik = birimler.TryGetValue(puremanet, out var birim) ? $"{puremanet} ({birim})" : puremanet;
                        dataGridView1.Columns.Add(puremanet, baslik);
                    }

                    foreach (dynamic veri in dinamikVeri)
                    {
                        var row = new DataGridViewRow();
                        row.CreateCells(dataGridView1);
                        row.Cells[0].Value = veri.Ilce.Adi;

                        for (int i = 0; i < purEmanets.Count; i++)
                        {
                            row.Cells[i + 1].Value = ((IDictionary<string, object>)veri)[purEmanets[i]];
                        }

                        dataGridView1.Rows.Add(row);
                    }

                ExceleAktar aktar = new();
                aktar.AddTotalRowGeneric(dataGridView1);
            }
            catch (Exception ex)
            {
                YatirimTakip.Helpers.HataMesaji.Goster(ex);
            }
        }        

        private void FaaliyetRaporuDestek_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}
