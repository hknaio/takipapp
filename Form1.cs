using WinFormsApp1.Data;
using CsvHelper;
using CsvHelper.Excel;
using WinFormsApp1.Models;
using YatirimTakip;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private AppDbContext? _dbContext;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Sunucuya ulaşılamazsa program çökmesin: kullanıcıya "Tekrar Dene / Kapat" seçeneği sunulur
            while (!VeritabaninaBaglan())
            {
                var cevap = MessageBox.Show(
                    "Veritabanı sunucusuna ulaşılamadı.\n\nAğ bağlantınızı kontrol edip \"Tekrar Dene\"yi seçin. " +
                    "Sorun devam ederse sistem yöneticisine bildirin.",
                    "Bağlantı Sorunu", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);

                if (cevap == DialogResult.Cancel)
                {
                    Close();
                    return;
                }
            }
            //IlceKoyMezraKayit();
        }

        /// <summary>
        /// Veritabanına bağlanmayı kısa aralıklarla birkaç kez dener (geçici ağ kopmaları için).
        /// Başarılıysa true döner; hata ayrıntısı kullanıcıya gösterilmez.
        /// </summary>
        private bool VeritabaninaBaglan()
        {
            const int denemeSayisi = 3;
            var oncekiImlec = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                for (int i = 1; i <= denemeSayisi; i++)
                {
                    try
                    {
                        _dbContext?.Dispose();
                        _dbContext = new AppDbContext();
                        _dbContext.Database.EnsureCreated();
                        return true;
                    }
                    catch (Exception)
                    {
                        if (i < denemeSayisi)
                            Thread.Sleep(700);
                    }
                }

                _dbContext?.Dispose();
                _dbContext = null;
                return false;
            }
            finally
            {
                Cursor = oncekiImlec;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            YatirimTakip.Models.User? user;
            try
            {
                if (_dbContext == null && !VeritabaninaBaglan())
                    throw new InvalidOperationException();

                user = _dbContext!.Users.Where(s => s.UserName == txtUsername.Text && s.Password == txtPassword.Text).FirstOrDefault();
            }
            catch (Exception)
            {
                MessageBox.Show("Veritabanı sunucusuna ulaşılamadı. Ağ bağlantınızı kontrol edip tekrar deneyin. " +
                    "Sorun devam ederse sistem yöneticisine bildirin.",
                    "Bağlantı Sorunu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtUsername.Text != string.Empty && txtPassword.Text != string.Empty)
            {
                if (user is not null)
                {
                    //using (AnaEkran main = new AnaEkran())
                    //{
                    //    main.ShowDialog();

                    //}
                    AnaEkran anaEkran = new AnaEkran(user);
                    this.Hide();
                    anaEkran.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                }
            }
            else
            {
                MessageBox.Show("Lütfen kullanıcı adınızı ve şifrenizi girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            txtUsername.Focus();
        }

        private void IlceKoyMezraKayit()
        {
            using var reader = new CsvReader(
                new ExcelParser("C:\\Users\\Hakan Aygüzer\\Documents\\imalat.xlsx"));

            reader.Read();
            while (reader.Read())
            {
                var tarih = reader.GetField(0);

                var ilce = reader.GetField(1);
                var ilcep = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(ilce.ToLower());

                var koy = reader.GetField(2);
                var koyp = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(koy.ToLower());
                var mezraKontrol = _dbContext.Mezras.Where(m => m.Adi == koyp).Any();

                int koyid = 0;
                if (mezraKontrol)
                {
                    koyid = _dbContext.Mezras.Where(m => m.Adi == koyp).Select(m => m.Koy.ID).FirstOrDefault();
                }

                var imalat = reader.GetField(3);
                var imalatp = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(imalat.ToLower());
                var imalatd = _dbContext.Imalats.Where(i => i.Isim == imalatp).FirstOrDefault();

                var miktar = reader.GetField(4);

                double v;
                if (double.TryParse(miktar, out v))
                {
                    var purEmanet = new PurEmanet
                    {
                        Tarih = Convert.ToDateTime(tarih),
                        IlceId = _dbContext.Ilces.Where(i => i.Adi == ilcep).Select(i => i.ID).FirstOrDefault(),
                        KoyId = mezraKontrol ? koyid : _dbContext.Koys.Where(i => i.Adi == koyp).Select(i => i.ID).FirstOrDefault(),
                        ImalatId = imalatd!.ID,
                        Miktar = v,
                        Tutar = imalatd!.BirimFiyat * v,
                    };

                    if (mezraKontrol)
                    {
                        var purEmanetMezra = new PurEmanetMezra
                        {
                            Mezra = _dbContext.Mezras.Where(i => i.Adi == koyp).FirstOrDefault(),
                            PurEmanet = purEmanet,
                        };


                        _dbContext.PurEmanetMezras.Add(purEmanetMezra);
                    }

                    _dbContext.PurEmanets.Add(purEmanet);
                    _dbContext.SaveChanges();
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SifreDegistir degistir = new())
            {
                degistir.ShowDialog();
                this.OnLoad(e);
            }
        }
    }
}
