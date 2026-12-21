namespace WinFormsApp1
{
    partial class YatirimTanimlama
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
            grpYukle = new GroupBox();
            btnDosyaSec = new Button();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            txtYil = new MaskedTextBox();
            label3 = new Label();
            cmbKaynak = new ComboBox();
            btnEkle = new Button();
            grpListe = new GroupBox();
            lblFiltreYil = new Label();
            cmbFiltreYil = new ComboBox();
            lblFiltreKaynak = new Label();
            cmbFiltreKaynak = new ComboBox();
            btnFiltreTemizle = new Button();
            dataGridView1 = new DataGridView();
            Kaynak = new DataGridViewTextBoxColumn();
            Yil = new DataGridViewTextBoxColumn();
            Detay = new DataGridViewButtonColumn();
            Sil = new DataGridViewButtonColumn();
            grpYukle.SuspendLayout();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // grpYukle
            // 
            grpYukle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpYukle.Controls.Add(btnDosyaSec);
            grpYukle.Controls.Add(label4);
            grpYukle.Controls.Add(label1);
            grpYukle.Controls.Add(label2);
            grpYukle.Controls.Add(txtYil);
            grpYukle.Controls.Add(label3);
            grpYukle.Controls.Add(cmbKaynak);
            grpYukle.Controls.Add(btnEkle);
            grpYukle.Location = new Point(16, 12);
            grpYukle.Name = "grpYukle";
            grpYukle.Size = new Size(968, 176);
            grpYukle.TabIndex = 0;
            grpYukle.TabStop = false;
            grpYukle.Text = "Excel'den Yeni Program Yükle";
            // 
            // btnDosyaSec
            // 
            btnDosyaSec.Location = new Point(16, 38);
            btnDosyaSec.Name = "btnDosyaSec";
            btnDosyaSec.Size = new Size(220, 40);
            btnDosyaSec.TabIndex = 0;
            btnDosyaSec.Text = "Yatırım Dosyası Seç";
            btnDosyaSec.UseVisualStyleBackColor = true;
            btnDosyaSec.Click += selectButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(252, 46);
            label4.Name = "label4";
            label4.Size = new Size(130, 25);
            label4.TabIndex = 1;
            label4.Text = "Seçilen Dosya :";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoEllipsis = true;
            label1.Location = new Point(388, 46);
            label1.Name = "label1";
            label1.Size = new Size(564, 25);
            label1.TabIndex = 2;
            label1.Text = "-";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 116);
            label2.Name = "label2";
            label2.Size = new Size(39, 25);
            label2.TabIndex = 3;
            label2.Text = "Yıl :";
            // 
            // txtYil
            // 
            txtYil.Location = new Point(70, 113);
            txtYil.Name = "txtYil";
            txtYil.Size = new Size(120, 31);
            txtYil.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(220, 116);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 5;
            label3.Text = "Kaynak :";
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Items.AddRange(new object[] { "İl Özel İdaresi", "KÖYDES", "İlbank", "Diğer" });
            cmbKaynak.Location = new Point(304, 113);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(210, 33);
            cmbKaynak.TabIndex = 6;
            // 
            // btnEkle
            // 
            btnEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEkle.Location = new Point(712, 108);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(240, 42);
            btnEkle.TabIndex = 7;
            btnEkle.Text = "Sisteme Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // grpListe
            // 
            grpListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpListe.Controls.Add(lblFiltreYil);
            grpListe.Controls.Add(cmbFiltreYil);
            grpListe.Controls.Add(lblFiltreKaynak);
            grpListe.Controls.Add(cmbFiltreKaynak);
            grpListe.Controls.Add(btnFiltreTemizle);
            grpListe.Controls.Add(dataGridView1);
            grpListe.Location = new Point(16, 200);
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(968, 504);
            grpListe.TabIndex = 1;
            grpListe.TabStop = false;
            grpListe.Text = "Kayıtlı Yatırım Programları";
            // 
            // lblFiltreYil
            // 
            lblFiltreYil.AutoSize = true;
            lblFiltreYil.Location = new Point(16, 44);
            lblFiltreYil.Name = "lblFiltreYil";
            lblFiltreYil.Size = new Size(39, 25);
            lblFiltreYil.TabIndex = 0;
            lblFiltreYil.Text = "Yıl :";
            // 
            // cmbFiltreYil
            // 
            cmbFiltreYil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreYil.FormattingEnabled = true;
            cmbFiltreYil.Location = new Point(70, 41);
            cmbFiltreYil.Name = "cmbFiltreYil";
            cmbFiltreYil.Size = new Size(140, 33);
            cmbFiltreYil.TabIndex = 1;
            // 
            // lblFiltreKaynak
            // 
            lblFiltreKaynak.AutoSize = true;
            lblFiltreKaynak.Location = new Point(240, 44);
            lblFiltreKaynak.Name = "lblFiltreKaynak";
            lblFiltreKaynak.Size = new Size(77, 25);
            lblFiltreKaynak.TabIndex = 2;
            lblFiltreKaynak.Text = "Kaynak :";
            // 
            // cmbFiltreKaynak
            // 
            cmbFiltreKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreKaynak.FormattingEnabled = true;
            cmbFiltreKaynak.Location = new Point(324, 41);
            cmbFiltreKaynak.Name = "cmbFiltreKaynak";
            cmbFiltreKaynak.Size = new Size(210, 33);
            cmbFiltreKaynak.TabIndex = 3;
            // 
            // btnFiltreTemizle
            // 
            btnFiltreTemizle.Location = new Point(560, 38);
            btnFiltreTemizle.Name = "btnFiltreTemizle";
            btnFiltreTemizle.Size = new Size(180, 38);
            btnFiltreTemizle.TabIndex = 4;
            btnFiltreTemizle.Text = "Filtreyi Temizle";
            btnFiltreTemizle.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Kaynak, Yil, Detay, Sil });
            dataGridView1.Location = new Point(16, 92);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(936, 396);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // Kaynak
            // 
            Kaynak.DataPropertyName = "Kaynak";
            Kaynak.HeaderText = "Kaynak";
            Kaynak.MinimumWidth = 8;
            Kaynak.Name = "Kaynak";
            Kaynak.ReadOnly = true;
            Kaynak.Width = 150;
            // 
            // Yil
            // 
            Yil.DataPropertyName = "Yil";
            Yil.HeaderText = "Yıl";
            Yil.MinimumWidth = 8;
            Yil.Name = "Yil";
            Yil.ReadOnly = true;
            Yil.Width = 150;
            // 
            // Detay
            // 
            Detay.HeaderText = "Detay";
            Detay.MinimumWidth = 8;
            Detay.Name = "Detay";
            Detay.ReadOnly = true;
            Detay.Text = "Program Detay";
            Detay.ToolTipText = "Program Detayı";
            Detay.UseColumnTextForButtonValue = true;
            Detay.Width = 150;
            // 
            // Sil
            // 
            Sil.HeaderText = "Sil";
            Sil.MinimumWidth = 8;
            Sil.Name = "Sil";
            Sil.ReadOnly = true;
            Sil.Text = "Sil";
            Sil.ToolTipText = "Sil";
            Sil.UseColumnTextForButtonValue = true;
            Sil.Width = 150;
            // 
            // YatirimTanimlama
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 720);
            Controls.Add(grpListe);
            Controls.Add(grpYukle);
            MinimumSize = new Size(860, 600);
            Name = "YatirimTanimlama";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yatırım Programı Tanımlama";
            FormClosing += YatirimTanimlama_FormClosing;
            Load += YatirimTanimlama_Load;
            grpYukle.ResumeLayout(false);
            grpYukle.PerformLayout();
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpYukle;
        private Button btnDosyaSec;
        private Label label4;
        private Label label1;
        private Label label2;
        private MaskedTextBox txtYil;
        private Label label3;
        private ComboBox cmbKaynak;
        private Button btnEkle;
        private GroupBox grpListe;
        private Label lblFiltreYil;
        private ComboBox cmbFiltreYil;
        private Label lblFiltreKaynak;
        private ComboBox cmbFiltreKaynak;
        private Button btnFiltreTemizle;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Kaynak;
        private DataGridViewTextBoxColumn Yil;
        private DataGridViewButtonColumn Detay;
        private DataGridViewButtonColumn Sil;
    }
}
