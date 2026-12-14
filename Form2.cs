using YatirimTakip;
using YatirimTakip.Models;
using System.Drawing.Drawing2D;

namespace WinFormsApp1
{
    internal partial class AnaEkran : Form
    {
        private readonly User _user;
        public AnaEkran(User user)
        {
            InitializeComponent();
            _user = user;
            // Menü butonları sol panelin yüksekliğine göre yeniden yerleşir (küçük ekran çözünürlükleri için)
            panelLeft.Resize += (s, e) => MenuButonlariniYerlestir();
        }
        private void AnaEkran_Load(object sender, EventArgs e)
        {
            label2.Text = _user.Isim + " " + _user.Soyisim;
            // Kullanıcı adı rozeti uzun isimlerde sağ kenardan taşmasın
            label2.Left = ClientSize.Width - label2.Width - 24;
            //if (DateTime.Now.Day == 31 && DateTime.Now.Month == 12)
            //{
            //    var devir = new YatirimProgramiDevir();
            //    devir.ProgramDevret();
            //}
            SetVisibilities();
            MenuButonlariniYerlestir();
        }

        private const int MenuButonMinYukseklik = 40;
        private const int MenuButonMaxYukseklik = 104;
        private const int MenuButonAralik = 8;

        // Her butonun özgün (tam boy) simgesi; küçülen butonlarda buradan ölçeklenir
        private readonly Dictionary<Button, Image?> _menuSimgeleri = new();
        private readonly Dictionary<Button, Image?> _olceklenmisSimgeler = new();

        /// <summary>
        /// Görünür menü butonlarını (Yol, Asfalt, Sanat Yapıları, Tarımsal, Su, Destek, Tanımlamalar, Raporlar)
        /// sol panele sığacak şekilde alt alta dizer. Alan darsa butonlar ve simgeleri küçülür;
        /// böylece son buton (Raporlar) ekranın altında kalmaz.
        /// </summary>
        private void MenuButonlariniYerlestir()
        {
            if (panelLeft == null || panel1 == null) return;

            var butonlar = new[] { button1, btnAsfaltYapim, btnSanatYapilari, button3, btnSu, btnDestek, btnTanimlama, btnRapor }
                .Where(b => b.Visible).ToList();
            if (butonlar.Count == 0) return;

            int ust = panel1.Bottom + MenuButonAralik;
            int alan = panelLeft.ClientSize.Height - ust - MenuButonAralik;
            int yukseklik = (alan - MenuButonAralik * (butonlar.Count - 1)) / butonlar.Count;
            yukseklik = Math.Clamp(yukseklik, MenuButonMinYukseklik, MenuButonMaxYukseklik);

            int y = ust;
            foreach (var b in butonlar)
            {
                b.SetBounds(b.Left, y, b.Width, yukseklik);
                SimgeyiOlcekle(b, yukseklik);
                y += yukseklik + MenuButonAralik;
            }

            // Sol kenardaki seçim çubuğu aktif butonla hizalı kalsın
            if (_aktifButon != null && _aktifButon.Visible)
                slidePanel(_aktifButon);
        }

        private void SimgeyiOlcekle(Button b, int butonYuksekligi)
        {
            if (!_menuSimgeleri.ContainsKey(b))
                _menuSimgeleri[b] = b.Image;

            var asil = _menuSimgeleri[b];
            if (asil == null) return;

            int hedef = Math.Min(asil.Height, butonYuksekligi - 16);
            hedef = Math.Max(hedef, 16);

            Image? yeni = null;
            if (hedef < asil.Height)
            {
                int genislik = Math.Max(1, asil.Width * hedef / asil.Height);
                var bmp = new Bitmap(genislik, hedef);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(asil, 0, 0, genislik, hedef);
                }
                yeni = bmp;
            }

            var eski = _olceklenmisSimgeler.GetValueOrDefault(b);
            b.Image = yeni ?? asil;
            _olceklenmisSimgeler[b] = yeni;
            eski?.Dispose();
        }
        private Button? _aktifButon;

        private void slidePanel(Button btn)
        {
            _aktifButon = btn;
            panelSide.Height = btn.Height;
            panelSide.Top = btn.Top;
        }

        private void addControls(UserControl uc)
        {
            panelContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(uc);
            uc.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "YOL YAPIM BAKIM ONARIM";
            slidePanel(button1);
            UCYolYapim ucc = new(_user);
            addControls(ucc);
        }

        private void btnTanimlama_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "TANIMLAMALAR";
            slidePanel(button1);
            UCTanimlamalar ucc = new(_user);
            addControls(ucc);
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "RAPORLAR";
            slidePanel(button1);
            UCRaporlar ucc = new(_user);
            addControls(ucc);
        }

        private void btnAsfaltYapim_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "ASFALT YAPIM";
            slidePanel(button1);
            UCAsfalt ucc = new();
            addControls(ucc);
        }

        private void btnSanatYapilari_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "SANAT YAPILARI";
            slidePanel(button1);
            UCYolYapimSanat ucc = new(_user);
            addControls(ucc);
        }

        private void SetVisibilities()
        {
            if (_user.Role == "Asfalt")
            {
                //button1.Visible = false;
                var asfaltOldLoc = btnAsfaltYapim.Location;
                //btnAsfaltYapim.Location = button1.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                button3.Visible = false;
                btnSu.Visible = false;
                btnDestek.Visible = false;
                btnRapor.Location = btnSanatYapilari.Location;
            }

            if (_user.Role == "Yol")
            {
                var asfaltOldLoc = btnAsfaltYapim.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                btnAsfaltYapim.Visible = false;
                button3.Visible = false;
                btnSu.Visible = false;
                btnDestek.Visible = false;
                btnRapor.Location = asfaltOldLoc;
            }

            if (_user.Role == "Sanat")
            {
                button1.Visible = false;
                var asfaltOldLoc = btnAsfaltYapim.Location;
                btnAsfaltYapim.Visible = false;
                btnTanimlama.Visible = false;
                button3.Visible = false;
                btnSu.Visible = false;
                btnDestek.Visible = false;
                btnRapor.Location = asfaltOldLoc;
                btnSanatYapilari.Location = button1.Location;
            }

            if (_user.Role == "Su")
            {
                button1.Visible = false;
                var yolOldLoc = button1.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                btnAsfaltYapim.Visible = false;
                btnSu.Location = yolOldLoc;
                button3.Visible = false;
                btnDestek.Visible = false;
                btnRapor.Location = btnAsfaltYapim.Location;
            }

            if (_user.Role == "Tarımsal")
            {
                button1.Visible = false;
                var yolOldLoc = button1.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                btnAsfaltYapim.Visible = false;
                button3.Location = yolOldLoc;
                btnSu.Visible = false;
                btnDestek.Visible = false;
                btnRapor.Location = btnAsfaltYapim.Location;
            }

            if (_user.Role == "Destek" || _user.Role == "Kültür")
            {

                button1.Visible = false;
                var yolOldLoc = button1.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                btnAsfaltYapim.Visible = false;
                button3.Visible = false;
                btnDestek.Location = yolOldLoc;
                btnSu.Visible = false;
                btnRapor.Location = btnAsfaltYapim.Location;
            }

            if (_user.Role == "Rapor")
            {
                button1.Visible = false;
                var yolOldLoc = button1.Location;
                btnSanatYapilari.Visible = false;
                btnTanimlama.Visible = false;
                button3.Visible = false;
                btnSu.Visible = false;
                btnDestek.Visible = false;
                btnAsfaltYapim.Visible = false;
                btnRapor.Location = yolOldLoc;
                btnDestek.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "TARIMSAL HİZMETLER";
            slidePanel(button1);
            UCTarimsal ucc = new(_user);
            addControls(ucc);
        }

        private void btnSu_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "SU VE KANALİZASYON";
            slidePanel(button1);
            UCSu ucc = new(_user);
            addControls(ucc);
        }

        private void btnDestek_Click(object sender, EventArgs e)
        {
            lblTitle.Text = _user.Birim;
            slidePanel(button1);
            UCDestek ucc = new(_user);
            addControls(ucc);
        }
    }
}
