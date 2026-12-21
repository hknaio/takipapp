using WinFormsApp1.Data;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;
using YatirimTakip.Helpers;

namespace WinFormsApp1
{
    // Köy Genel raporu satırı: ortak FaaliyetRaporKoy kaydına dokunmadan başa İlçe eklenmiştir.
    internal record FaaliyetRaporKoyIlce(string ilce, string koyMezra, string program, string imalat, DateTime? tarih, double miktarUygulama, double harcama);

    public partial class FaaliyetRaporuKoyGenel : Form
    {
        private const string TumIlceler = "Tümü";
        private AppDbContext _dbContext;
        public FaaliyetRaporuKoyGenel()
        {
            InitializeComponent();
            YatirimTakip.Helpers.ExcelButonu.Stil(button1);
            YatirimTakip.Helpers.ProjeYilFiltresi.Doldur(cmbYil);
            YatirimTakip.Helpers.GetirButonu.Stil(btnGetir);
        }

        private void FaaliyetRaporuKoyGenel_Load(object sender, EventArgs e)
        {
            _dbContext = new AppDbContext();
            dataGridView1.Columns[6].DefaultCellStyle.Format = "N2";

            // "Tümü": bütün ilçelerin kayıtları. Veritabanı kaydı değildir, yalnızca listeye eklenir.
            List<Ilce> ilceList = [new Ilce { Adi = TumIlceler }, .. _dbContext.Ilces.AsNoTracking().ToList()];
            cmbIlce.DataSource = ilceList;
            cmbIlce.DisplayMember = "Adi"; cmbIlce.Invalidate();

            List<Imalat> imalatsDb = new List<Imalat> { new Imalat { Isim = "Hepsi" } };

            var imalats = _dbContext.Imalats.ToList();
            List<Imalat> imalatList = [.. imalatsDb, .. imalats];

            cmbImalat.DataSource = imalatList;
            cmbImalat.DisplayMember = "Isim"; cmbImalat.Invalidate();
        }
        private void btnGetir_Click(object sender, EventArgs e)
        {
            List<FaaliyetRaporKoyIlce> _toplamUygulamaList = [];

            if (cmbYil.Text != string.Empty)
            {
                if (cmbKaynak.Text != string.Empty)
                {
                    dataGridView1.DataSource = new List<FaaliyetRaporKoyIlce>();

                    var yil = Convert.ToInt32(cmbYil.Text);
                    var ilce = (Ilce)cmbIlce.SelectedValue!;
                    var koy = cmbKoy.Text;
                    bool tumIlceler = ilce.Adi == TumIlceler; // true ise ilçe filtresi uygulanmaz

                    List<PurEmanet> purEmanets = new();
                    List<Proje> projeler = new();

                    if (cmbKoy.Text == "Hepsi")
                    {
                        if (cmbKaynak.Text == "Hepsi")
                        {
                            purEmanets = _dbContext.PurEmanets
                      .Include(p => p.Koy)
                      .Include(p => p.Ilce)
                      .Include(p => p.Imalat)
                      .Where(p => p.Tarih.Year == yil
                  && (tumIlceler || p.Ilce.Adi == ilce.Adi) 
                  && (cmbImalat.Text == "Hepsi" || p.Imalat.Isim == cmbImalat.Text)).ToList();

                            projeler = _dbContext.Projes
                            .Include(p => p.Programis.Where(p => p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)) )
                            .ToList();

                            foreach (var item in projeler)
                            {
                                var list = item.Programis.Where(p => p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)
                                            && (cmbImalat.Text == "Hepsi" || p.Imalat == cmbImalat.Text))
                                    .Select(s => new FaaliyetRaporKoyIlce
                                 (
                                    s.Ilce,
                                    s.Koy,
                                     s.Kaynak,
                                     s.Imalat,
                                     item.KesinKabulTarihi is null ? new DateTime(1970, 01, 01) : item.KesinKabulTarihi.Value.Date,
                                     AsfaltDokumMesafe(s.ID, s.Uygulama),
double.IsNaN((s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)) ? 0 : (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)
                                 )).ToList();

                                _toplamUygulamaList.AddRange(list);
                            }
                        }

                        else
                        {
                            projeler = _dbContext.Projes.AsNoTracking()
                            .Include(p => p.Programis.Where(p => p.Kaynak == cmbKaynak.Text                                                             
                                                              && p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)
                                                              ))
                            .ToList();

                            foreach (var item in projeler)
                            {
                                var list = item.Programis.Where(p => p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)
                                                                  && p.Kaynak == cmbKaynak.Text
                                                                  && (cmbImalat.Text == "Hepsi" || p.Imalat == cmbImalat.Text))
                                    .Select(s => new FaaliyetRaporKoyIlce
                                 (
                                    s.Ilce,
                                    s.Koy,
                                     s.Kaynak,
                                     s.Imalat,
                                     item.KesinKabulTarihi is null ? new DateTime(1970, 01, 01) : item.KesinKabulTarihi.Value.Date,
                                     AsfaltDokumMesafe(s.ID,s.Uygulama),
double.IsNaN((s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)) ? 0 :
                                    (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)
                                 )).ToList();

                                _toplamUygulamaList.AddRange(list);
                            }
                        }
                    }

                    else
                    {                        
                        if (cmbKaynak.Text == "Hepsi")
                        {
                            purEmanets = _dbContext.PurEmanets
                       .Include(p => p.Koy)
                      .Include(p => p.Ilce)
                       .Include(p => p.Imalat)
                       .Where(p => p.Tarih.Year == yil
                   && (tumIlceler || p.Ilce.Adi == ilce.Adi) && p.Koy.Adi == cmbKoy.Text
                   && (cmbImalat.Text == "Hepsi" || p.Imalat.Isim == cmbImalat.Text)).ToList();


                            projeler = _dbContext.Projes
                            .Include(p => p.Programis.Where(p => p.Yil == yil 
                                                              && (tumIlceler || p.Ilce == ilce.Adi)
                                                              ))
                            .ToList();

                            foreach (var item in projeler)
                            {
                                var list = item.Programis.Where(p => p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)
                                                                  && p.Koy.Contains(koy)
                                                                  && (cmbImalat.Text == "Hepsi" || p.Imalat == cmbImalat.Text))
                                    .Select(s => new FaaliyetRaporKoyIlce
                                 (
                                    s.Ilce,
                                    s.Koy,
                                     s.Kaynak,
                                     s.Imalat,
                                     item.KesinKabulTarihi is null ? new DateTime(1970, 01, 01) : item.KesinKabulTarihi.Value.Date,
                                     AsfaltDokumMesafe(s.ID, s.Uygulama),
double.IsNaN((s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)) ? 0 : (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)
                                 )).ToList();

                                _toplamUygulamaList.AddRange(list);
                            }
                        }

                        else
                        {
                            projeler = _dbContext.Projes.AsNoTracking()
                            .Include(p => p.Programis.Where(p => p.Kaynak == cmbKaynak.Text 
                                                              && p.Yil == yil
                                                              && (tumIlceler || p.Ilce == ilce.Adi)
                                                              ))
                            .ToList();

                            foreach (var item in projeler)
                            {
                                var list = item.Programis.Where(p => p.Yil == yil && (tumIlceler || p.Ilce == ilce.Adi)
                                && (cmbImalat.Text == "Hepsi" || p.Imalat == cmbImalat.Text)
                                && p.Koy.Contains(koy))
                                    .Select(s => new FaaliyetRaporKoyIlce
                                 (
                                    s.Ilce,
                                    s.Koy,
                                     s.Kaynak,
                                     s.Imalat,
                                     item.KesinKabulTarihi is null ? new DateTime(1970, 01, 01) : item.KesinKabulTarihi.Value.Date,
                                     AsfaltDokumMesafe(s.ID, s.Uygulama),
double.IsNaN((s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)) ? 0 :
                                    (s.Uygulama / item.Programis.Sum(p => p.Uygulama) * item.HakedisToplamTahakkuk)
                                    + AsfaltDokumBedel(s.ID)
                                 )).ToList();

                                _toplamUygulamaList.AddRange(list);
                            }
                        }
                    }
                   

                    if (purEmanets is not null)
                    {
                        var purEmanetGrouped = purEmanets.Select(s => new FaaliyetRaporKoyIlce
                        (
                            s.Ilce.Adi,
                            s.Koy.Adi,
                            "Püremanet",
                            s.Imalat.Isim == "Spiral Boru" ? 
                            s.Imalat.Isim + " " + _dbContext.SpiralBorus.Where(b => b.ID == s.SpiralBoruId).Select(b => b.Cap).FirstOrDefault().ToString()
                            : s.Imalat.Isim,
                            s.Tarih.Date,
                            s.Miktar,
                            s.Tutar
                        )).ToList();

                        _toplamUygulamaList = _toplamUygulamaList.Concat(purEmanetGrouped).OrderBy(u => u.ilce).ThenBy(u => u.koyMezra).ToList();
                    }

                    if (koy != "Hepsi")
                    {
                        if (cmbKaynak.Text == "Hepsi")
                        {
                            var onarimVeBsk = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                       p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Proje == null && p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım"))
                            && (tumIlceler || p.YatirimProgrami.Ilce == ilce.Adi) && p.YatirimProgrami.Yil == yil
                            && p.YatirimProgrami.Koy == koy
                            && (cmbImalat.Text == "Hepsi" || p.YatirimProgrami.Imalat == cmbImalat.Text))
                       .Select(p => new FaaliyetRaporKoyIlce
                       (
                           p.YatirimProgrami.Ilce,
                           p.YatirimProgrami.Koy,
                           p.YatirimProgrami.Kaynak,
                           p.YatirimProgrami.Imalat,
                           p.DokumTarihi,
                           p.DokumMesafesi,
                           p.DokumBedeli
                       )).ToList();

                            _toplamUygulamaList = _toplamUygulamaList.Concat(onarimVeBsk).OrderBy(u => u.ilce).ThenBy(u => u.koyMezra)
                                .ThenBy(u => u.imalat).ToList();
                        }

                        else
                        {
                            var onarimVeBsk = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                       p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Proje == null && p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım"))
                            && (tumIlceler || p.YatirimProgrami.Ilce == ilce.Adi) && p.YatirimProgrami.Yil == yil
                            && p.YatirimProgrami.Koy == koy
                            && p.YatirimProgrami.Kaynak == cmbKaynak.Text
                            && (cmbImalat.Text == "Hepsi" || p.YatirimProgrami.Imalat == cmbImalat.Text))
                       .Select(p => new FaaliyetRaporKoyIlce
                       (
                           p.YatirimProgrami.Ilce,
                           p.YatirimProgrami.Koy,
                           p.YatirimProgrami.Kaynak,
                           p.YatirimProgrami.Imalat,
                           p.DokumTarihi,
                           p.DokumMesafesi,
                           p.DokumBedeli
                       )).ToList();

                            _toplamUygulamaList = _toplamUygulamaList.Concat(onarimVeBsk).OrderBy(u => u.ilce).ThenBy(u => u.koyMezra)
                                .ThenBy(u => u.imalat).ToList();
                        }
                    }

                    else
                    {
                        if (cmbKaynak.Text == "Hepsi")
                        {

                            var onarimVeBsk = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                            p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Proje == null && p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım"))
                                 && (tumIlceler || p.YatirimProgrami.Ilce == ilce.Adi) && p.YatirimProgrami.Yil == yil
                                 && (cmbImalat.Text == "Hepsi" || p.YatirimProgrami.Imalat == cmbImalat.Text)
                                )
                            .Select(p => new FaaliyetRaporKoyIlce
                            (
                                p.YatirimProgrami.Ilce,
                                p.YatirimProgrami.Koy,
                                p.YatirimProgrami.Kaynak,
                                p.YatirimProgrami.Imalat,
                                p.DokumTarihi,
                                p.DokumMesafesi,
                                p.DokumBedeli
                            )).ToList();

                            _toplamUygulamaList = _toplamUygulamaList.Concat(onarimVeBsk).OrderBy(u => u.ilce).ThenBy(u => u.koyMezra)
                                .ThenBy(u => u.imalat).ToList();
                        }

                        else
                        {

                            var onarimVeBsk = _dbContext.AsfaltDokums.Include(p => p.YatirimProgrami).Where(
                            p => p.DokumBedeli != 0 && p.DokumTarihi.Year == yil && (p.YatirimProgrami.Proje == null && p.YatirimProgrami.Imalat.Contains("BSK") || p.YatirimProgrami.Imalat.Contains("Asfalt Bakım Onarım"))
                                 && (tumIlceler || p.YatirimProgrami.Ilce == ilce.Adi) && p.YatirimProgrami.Yil == yil
                                 && p.YatirimProgrami.Kaynak == cmbKaynak.Text
                                 && (cmbImalat.Text == "Hepsi" || p.YatirimProgrami.Imalat == cmbImalat.Text)
                                )
                            .Select(p => new FaaliyetRaporKoyIlce
                            (
                                p.YatirimProgrami.Ilce,
                                p.YatirimProgrami.Koy,
                                p.YatirimProgrami.Kaynak,
                                p.YatirimProgrami.Imalat,
                                p.DokumTarihi,
                                p.DokumMesafesi,
                                p.DokumBedeli
                            )).ToList();

                            _toplamUygulamaList = _toplamUygulamaList.Concat(onarimVeBsk).OrderBy(u => u.ilce).ThenBy(u => u.koyMezra)
                                .ThenBy(u => u.imalat).ToList();
                        }
                    }

                    var finalUygulamaList = _toplamUygulamaList.Select(f => new FaaliyetRaporKoyIlce(
                        f.ilce,
                        f.koyMezra,
                        f.program,
                        f.imalat.Contains("Spiral") ? f.imalat : f.imalat + " (" + _dbContext.Imalats.Where(i => i.Isim == f.imalat).Select(i => i.Birim).FirstOrDefault() + ")",
                        f.tarih,
                        f.miktarUygulama,
                        f.harcama
                        )).ToList();

                    dataGridView1.DataSource = finalUygulamaList;
                }

                cmbKaynak.Focus();               
            }

            cmbYil.Focus();
        }
        private double AsfaltDokumBedel(int id)
        {
            var asfaltBedel = _dbContext.AsfaltDokums.Where(a => a.YatirimProgrami.ID == id)
                .Select(a => a.DokumBedeli).FirstOrDefault();

            return asfaltBedel;
        }
        private double AsfaltDokumMesafe(int id, double uygulama)
        {
            var asfaltMesafe = _dbContext.AsfaltDokums.Where(a => a.YatirimProgrami.ID == id)
                .Select(a => a.DokumMesafesi).FirstOrDefault();

            if (asfaltMesafe == 0)
            {
                return uygulama;
            }

            else
            {
                return asfaltMesafe;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ExceleAktar exceleAktar = new ();
            exceleAktar.DataGridViewToExcel(dataGridView1);
        }
        private void FaaliyetRaporuKoyGenel_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            _dbContext?.Dispose();
            _dbContext = null;
        }
        private void cmbIlce_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedItem = cmbIlce.Text;
            List<Koy> koyList = [new Koy { Adi = "Hepsi" }];

            var koyListDB = _dbContext!.Koys.Where(k => k.Ilce.Adi == selectedItem).ToList();

            koyList = [.. koyList, .. koyListDB];

            if (koyList != null)
            {
                cmbKoy.DataSource = koyList;
                cmbKoy.DisplayMember = "Adi"; cmbKoy.Invalidate();
            }
        }
    }
}
