namespace WinFormsApp1
{
    partial class UCProjeSu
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            btnNewProject = new Button();
            dataGridView1 = new DataGridView();
            Adi = new DataGridViewTextBoxColumn();
            Aciklama = new DataGridViewTextBoxColumn();
            YaklasikMaliyet = new DataGridViewTextBoxColumn();
            SozlesmeBedeli = new DataGridViewTextBoxColumn();
            ProjeDurumu = new DataGridViewTextBoxColumn();
            Yuklenici = new DataGridViewTextBoxColumn();
            GeciciKabulTarihi = new DataGridViewTextBoxColumn();
            KesinKabulTarihi = new DataGridViewTextBoxColumn();
            Sil = new DataGridViewButtonColumn();
            Uygulama = new DataGridViewButtonColumn();
            ID = new DataGridViewTextBoxColumn();
            label2 = new Label();
            lblYil = new Label();
            cmbYil = new ComboBox();
            cmbIlce = new ComboBox();
            btnGetir = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnNewProject
            // 
            btnNewProject.BackColor = SystemColors.GradientActiveCaption;
            btnNewProject.BackgroundImageLayout = ImageLayout.Center;
            btnNewProject.Image = YatirimTakip.Properties.Resources.icons8_add_64;
            btnNewProject.ImageAlign = ContentAlignment.MiddleLeft;
            btnNewProject.Location = new Point(0, 0);
            btnNewProject.Name = "btnNewProject";
            btnNewProject.Size = new Size(307, 69);
            btnNewProject.TabIndex = 0;
            btnNewProject.Text = "Yeni Proje Ekle";
            btnNewProject.UseVisualStyleBackColor = false;
            btnNewProject.Click += btnNewProject_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.BackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle21.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle21.ForeColor = SystemColors.ControlDarkDark;
            dataGridViewCellStyle21.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle21.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Adi, Aciklama, YaklasikMaliyet, SozlesmeBedeli, ProjeDurumu, Yuklenici, GeciciKabulTarihi, KesinKabulTarihi, Sil, Uygulama, ID });
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = SystemColors.Window;
            dataGridViewCellStyle24.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle24.ForeColor = SystemColors.Desktop;
            dataGridViewCellStyle24.SelectionBackColor = SystemColors.Window;
            dataGridViewCellStyle24.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle24.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle24;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(3, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            dataGridView1.Size = new Size(1401, 594);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // Adi
            // 
            Adi.DataPropertyName = "Adi";
            Adi.HeaderText = "Adı";
            Adi.MinimumWidth = 8;
            Adi.Name = "Adi";
            Adi.ReadOnly = true;
            // 
            // Aciklama
            // 
            Aciklama.DataPropertyName = "Aciklama";
            Aciklama.HeaderText = "Açıklama";
            Aciklama.MinimumWidth = 8;
            Aciklama.Name = "Aciklama";
            Aciklama.ReadOnly = true;
            // 
            // YaklasikMaliyet
            // 
            YaklasikMaliyet.DataPropertyName = "YaklasikMaliyet";
            YaklasikMaliyet.HeaderText = "Yaklaşık Maliyet";
            YaklasikMaliyet.MinimumWidth = 8;
            YaklasikMaliyet.Name = "YaklasikMaliyet";
            YaklasikMaliyet.ReadOnly = true;
            // 
            // SozlesmeBedeli
            // 
            SozlesmeBedeli.DataPropertyName = "SozlesmeBedeli";
            SozlesmeBedeli.HeaderText = "Sözleşme Bedeli";
            SozlesmeBedeli.MinimumWidth = 8;
            SozlesmeBedeli.Name = "SozlesmeBedeli";
            SozlesmeBedeli.ReadOnly = true;
            // 
            // ProjeDurumu
            // 
            ProjeDurumu.DataPropertyName = "ProjeDurumu";
            ProjeDurumu.HeaderText = "Durumu";
            ProjeDurumu.MinimumWidth = 8;
            ProjeDurumu.Name = "ProjeDurumu";
            ProjeDurumu.ReadOnly = true;
            // 
            // Yuklenici
            // 
            Yuklenici.DataPropertyName = "Yuklenici";
            Yuklenici.HeaderText = "Yüklenici";
            Yuklenici.MinimumWidth = 8;
            Yuklenici.Name = "Yuklenici";
            Yuklenici.ReadOnly = true;
            // 
            // GeciciKabulTarihi
            // 
            GeciciKabulTarihi.DataPropertyName = "GeciciKabulTarihi";
            GeciciKabulTarihi.HeaderText = "Geçici Kabul Tarihi";
            GeciciKabulTarihi.MinimumWidth = 8;
            GeciciKabulTarihi.Name = "GeciciKabulTarihi";
            GeciciKabulTarihi.ReadOnly = true;
            // 
            // KesinKabulTarihi
            // 
            KesinKabulTarihi.DataPropertyName = "KesinKabulTarihi";
            KesinKabulTarihi.HeaderText = "Kesin Kabul Tarihi";
            KesinKabulTarihi.MinimumWidth = 8;
            KesinKabulTarihi.Name = "KesinKabulTarihi";
            KesinKabulTarihi.ReadOnly = true;
            // 
            // Sil
            // 
            Sil.DataPropertyName = "Sil";
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.BackColor = Color.Tomato;
            dataGridViewCellStyle22.ForeColor = Color.White;
            Sil.DefaultCellStyle = dataGridViewCellStyle22;
            Sil.FlatStyle = FlatStyle.Flat;
            Sil.HeaderText = "Sil";
            Sil.MinimumWidth = 8;
            Sil.Name = "Sil";
            Sil.ReadOnly = true;
            Sil.Resizable = DataGridViewTriState.True;
            Sil.SortMode = DataGridViewColumnSortMode.Automatic;
            Sil.Text = "Sil";
            Sil.UseColumnTextForButtonValue = true;
            // 
            // Uygulama
            // 
            Uygulama.DataPropertyName = "Uygulama";
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.BackColor = Color.LimeGreen;
            dataGridViewCellStyle23.ForeColor = Color.White;
            Uygulama.DefaultCellStyle = dataGridViewCellStyle23;
            Uygulama.FlatStyle = FlatStyle.Flat;
            Uygulama.HeaderText = "Uygulama";
            Uygulama.MinimumWidth = 8;
            Uygulama.Name = "Uygulama";
            Uygulama.ReadOnly = true;
            Uygulama.Text = "Uygulama";
            Uygulama.UseColumnTextForButtonValue = true;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(443, 22);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 58;
            label2.Text = "İlçe : ";
            
            // 
            // lblYil
            // 
            lblYil.AutoSize = true;
            lblYil.Location = new Point(841, 22);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(52, 25);
            lblYil.TabIndex = 60;
            lblYil.Text = "Yıl : ";
            // 
            // cmbYil
            // 
            cmbYil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYil.FormattingEnabled = true;
            cmbYil.Location = new Point(895, 19);
            cmbYil.Name = "cmbYil";
            cmbYil.Size = new Size(110, 33);
            cmbYil.TabIndex = 61;
            // 
            // cmbIlce
            // 
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Items.AddRange(new object[] { "--" });
            cmbIlce.Location = new Point(521, 19);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(300, 33);
            cmbIlce.TabIndex = 57;
            cmbIlce.SelectedIndexChanged += cmbIlce_SelectedIndexChanged;
            // 
            // btnGetir
            // 
            btnGetir.Location = new Point(1025, 14);
            btnGetir.Name = "btnGetir";
            btnGetir.Size = new Size(179, 41);
            btnGetir.TabIndex = 59;
            btnGetir.Text = "Getir";
            btnGetir.UseVisualStyleBackColor = true;
            btnGetir.Click += btnGetir_Click_1;
            // 
            // UCProjeSu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(btnGetir);
            Controls.Add(label2);
            Controls.Add(cmbIlce);
            Controls.Add(cmbYil);
            Controls.Add(lblYil);
            Controls.Add(dataGridView1);
            Controls.Add(btnNewProject);
            Name = "UCProjeSu";
            Size = new Size(1411, 667);
            Load += UCProjeSu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNewProject;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Adi;
        private DataGridViewTextBoxColumn Aciklama;
        private DataGridViewTextBoxColumn YaklasikMaliyet;
        private DataGridViewTextBoxColumn SozlesmeBedeli;
        private DataGridViewTextBoxColumn ProjeDurumu;
        private DataGridViewTextBoxColumn Yuklenici;
        private DataGridViewTextBoxColumn GeciciKabulTarihi;
        private DataGridViewTextBoxColumn KesinKabulTarihi;
        private DataGridViewButtonColumn Sil;
        private DataGridViewButtonColumn Uygulama;
        private DataGridViewTextBoxColumn ID;
        private Label label2;
        private ComboBox cmbIlce;
        private ComboBox cmbYil;
        private Label lblYil;
        private Button btnGetir;
    }
}
