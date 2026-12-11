namespace WinFormsApp1
{
    partial class SpiralBoruTanimlama
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCap = new MaskedTextBox();
            txtBirim = new TextBox();
            txtStok = new MaskedTextBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Cap = new DataGridViewTextBoxColumn();
            Birim = new DataGridViewTextBoxColumn();
            BirimFiyat = new DataGridViewTextBoxColumn();
            StokMiktar = new DataGridViewTextBoxColumn();
            FiyatGecerlilikTarihi = new DataGridViewTextBoxColumn();
            BirimFiyatGuncelle = new DataGridViewButtonColumn();
            MiktarGuncelle = new DataGridViewButtonColumn();
            Sil = new DataGridViewButtonColumn();
            TarihListesi = new DataGridViewTextBoxColumn();
            btnEkle = new Button();
            label4 = new Label();
            txtBirimFiyat = new MaskedTextBox();
            cmbBirim = new ComboBox();
            label5 = new Label();
            txtIsim = new TextBox();
            label6 = new Label();
            txtPN = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 17);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "Çap :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(183, 19);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 1;
            label2.Text = "Birim :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(352, 19);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 15);
            label3.TabIndex = 2;
            label3.Text = "Stok Miktar :";
            // 
            // txtCap
            // 
            txtCap.Location = new Point(54, 17);
            txtCap.Margin = new Padding(2);
            txtCap.Name = "txtCap";
            txtCap.Size = new Size(106, 23);
            txtCap.TabIndex = 3;
            // 
            // txtBirim
            // 
            txtBirim.Location = new Point(223, 17);
            txtBirim.Margin = new Padding(2);
            txtBirim.Name = "txtBirim";
            txtBirim.Size = new Size(106, 23);
            txtBirim.TabIndex = 4;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(427, 17);
            txtStok.Margin = new Padding(2);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(106, 23);
            txtStok.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Cap, Birim, BirimFiyat, StokMiktar, FiyatGecerlilikTarihi, BirimFiyatGuncelle, MiktarGuncelle, Sil, TarihListesi });
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Location = new Point(38, 66);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1445, 276);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Visible = false;
            ID.Width = 150;
            // 
            // Cap
            // 
            Cap.DataPropertyName = "Cap";
            Cap.HeaderText = "Cap";
            Cap.MinimumWidth = 8;
            Cap.Name = "Cap";
            Cap.ReadOnly = true;
            Cap.Width = 150;
            // 
            // Birim
            // 
            Birim.DataPropertyName = "Birim";
            Birim.HeaderText = "Birim";
            Birim.MinimumWidth = 8;
            Birim.Name = "Birim";
            Birim.ReadOnly = true;
            Birim.Width = 150;
            // 
            // BirimFiyat
            // 
            BirimFiyat.DataPropertyName = "BirimFiyat";
            BirimFiyat.HeaderText = "BirimFiyat";
            BirimFiyat.MinimumWidth = 8;
            BirimFiyat.Name = "BirimFiyat";
            BirimFiyat.ReadOnly = true;
            BirimFiyat.Width = 150;
            // 
            // StokMiktar
            // 
            StokMiktar.DataPropertyName = "StokMiktar";
            dataGridViewCellStyle2.NullValue = "00";
            StokMiktar.DefaultCellStyle = dataGridViewCellStyle2;
            StokMiktar.HeaderText = "Stok Miktar";
            StokMiktar.MinimumWidth = 8;
            StokMiktar.Name = "StokMiktar";
            StokMiktar.ReadOnly = true;
            StokMiktar.Width = 150;
            // 
            // FiyatGecerlilikTarihi
            // 
            FiyatGecerlilikTarihi.DataPropertyName = "FiyatGecerlilikBaslangicTarihi";
            FiyatGecerlilikTarihi.HeaderText = "Fiyat Geçerlilik Başlangıç Tarihi";
            FiyatGecerlilikTarihi.MinimumWidth = 8;
            FiyatGecerlilikTarihi.Name = "FiyatGecerlilikTarihi";
            FiyatGecerlilikTarihi.ReadOnly = true;
            FiyatGecerlilikTarihi.Width = 150;
            // 
            // BirimFiyatGuncelle
            // 
            BirimFiyatGuncelle.HeaderText = "Birim Fiyat Güncelle";
            BirimFiyatGuncelle.MinimumWidth = 8;
            BirimFiyatGuncelle.Name = "BirimFiyatGuncelle";
            BirimFiyatGuncelle.ReadOnly = true;
            BirimFiyatGuncelle.Text = "Fiyat Güncelle";
            BirimFiyatGuncelle.UseColumnTextForButtonValue = true;
            BirimFiyatGuncelle.Width = 150;
            // 
            // MiktarGuncelle
            // 
            MiktarGuncelle.HeaderText = "Miktar Güncelle";
            MiktarGuncelle.MinimumWidth = 8;
            MiktarGuncelle.Name = "MiktarGuncelle";
            MiktarGuncelle.ReadOnly = true;
            MiktarGuncelle.Text = "Güncelle";
            MiktarGuncelle.UseColumnTextForButtonValue = true;
            MiktarGuncelle.Width = 150;
            // 
            // Sil
            // 
            Sil.HeaderText = "Sil";
            Sil.MinimumWidth = 8;
            Sil.Name = "Sil";
            Sil.ReadOnly = true;
            Sil.Text = "Sil";
            Sil.UseColumnTextForButtonValue = true;
            Sil.Width = 150;
            // 
            // TarihListesi
            // 
            TarihListesi.DataPropertyName = "TarihListesi";
            TarihListesi.HeaderText = "TarihListesi";
            TarihListesi.MinimumWidth = 8;
            TarihListesi.Name = "TarihListesi";
            TarihListesi.ReadOnly = true;
            TarihListesi.Visible = false;
            TarihListesi.Width = 150;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(1376, 18);
            btnEkle.Margin = new Padding(2);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(107, 23);
            btnEkle.TabIndex = 7;
            btnEkle.Text = "Listeye Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(877, 21);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 8;
            label4.Text = "Birim Fiyat :";
            // 
            // txtBirimFiyat
            // 
            txtBirimFiyat.Location = new Point(950, 18);
            txtBirimFiyat.Margin = new Padding(2);
            txtBirimFiyat.Name = "txtBirimFiyat";
            txtBirimFiyat.Size = new Size(106, 23);
            txtBirimFiyat.TabIndex = 9;
            // 
            // cmbBirim
            // 
            cmbBirim.FormattingEnabled = true;
            cmbBirim.Items.AddRange(new object[] { "Yol ve Ulaşım Hizmetleri", "Tarımsal Hizmetler", "Su ve Kanalizasyon Hizmetleri", "Destek Hizmetler", "Kültür ve Sosyal İşler" });
            cmbBirim.Location = new Point(1157, 19);
            cmbBirim.Margin = new Padding(2);
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Size = new Size(215, 23);
            cmbBirim.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1078, 22);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 14;
            label5.Text = "Müdürlük :";
            // 
            // txtIsim
            // 
            txtIsim.Location = new Point(577, 19);
            txtIsim.Margin = new Padding(2);
            txtIsim.Name = "txtIsim";
            txtIsim.Size = new Size(106, 23);
            txtIsim.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(537, 21);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(35, 15);
            label6.TabIndex = 15;
            label6.Text = "İsim :";
            // 
            // txtPN
            // 
            txtPN.Location = new Point(753, 17);
            txtPN.Margin = new Padding(2);
            txtPN.Name = "txtPN";
            txtPN.Size = new Size(106, 23);
            txtPN.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(714, 21);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(29, 15);
            label7.TabIndex = 17;
            label7.Text = "PN :";
            // 
            // SpiralBoruTanimlama
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1513, 353);
            Controls.Add(txtPN);
            Controls.Add(label7);
            Controls.Add(txtIsim);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbBirim);
            Controls.Add(txtBirimFiyat);
            Controls.Add(label4);
            Controls.Add(btnEkle);
            Controls.Add(dataGridView1);
            Controls.Add(txtStok);
            Controls.Add(txtBirim);
            Controls.Add(txtCap);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "SpiralBoruTanimlama";
            Text = "Spiral Boru Tanımlama";
            FormClosing += SpiralBoruTanimlama_FormClosing;
            Load += SpiralBoruTanimlama_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private MaskedTextBox txtCap;
        private TextBox txtBirim;
        private MaskedTextBox txtStok;
        private DataGridView dataGridView1;
        private Button btnEkle;
        private Label label4;
        private MaskedTextBox txtBirimFiyat;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Cap;
        private DataGridViewTextBoxColumn Birim;
        private DataGridViewTextBoxColumn BirimFiyat;
        private DataGridViewTextBoxColumn StokMiktar;
        private DataGridViewTextBoxColumn FiyatGecerlilikTarihi;
        private DataGridViewButtonColumn BirimFiyatGuncelle;
        private DataGridViewButtonColumn MiktarGuncelle;
        private DataGridViewButtonColumn Sil;
        private DataGridViewTextBoxColumn TarihListesi;
        private ComboBox cmbBirim;
        private Label label5;
        private TextBox txtIsim;
        private Label label6;
        private TextBox txtPN;
        private Label label7;
    }
}