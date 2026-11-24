namespace WinFormsApp1
{
    partial class DetayliProgramRaporu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            lblYil = new Label();
            cmbYil = new ComboBox();
            lblMudurluk = new Label();
            cmbMudurluk = new ComboBox();
            lblIlce = new Label();
            cmbIlce = new ComboBox();
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            lblBilgi = new Label();
            btnGetir = new Button();
            btnExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            //
            // dataGridView1
            //
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlDarkDark;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(19, 66);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.Size = new Size(1020, 468);
            dataGridView1.TabIndex = 6;
            //
            // lblYil
            //
            lblYil.AutoSize = true;
            lblYil.Location = new Point(19, 9);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(22, 15);
            lblYil.TabIndex = 7;
            lblYil.Text = "Yıl";
            //
            // cmbYil
            //
            cmbYil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYil.FormattingEnabled = true;
            cmbYil.Items.AddRange(new object[] { "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            cmbYil.Location = new Point(19, 30);
            cmbYil.Margin = new Padding(2);
            cmbYil.Name = "cmbYil";
            cmbYil.Size = new Size(100, 23);
            cmbYil.TabIndex = 0;
            //
            // lblMudurluk
            //
            lblMudurluk.AutoSize = true;
            lblMudurluk.Location = new Point(135, 9);
            lblMudurluk.Name = "lblMudurluk";
            lblMudurluk.Size = new Size(55, 15);
            lblMudurluk.TabIndex = 8;
            lblMudurluk.Text = "Müdürlük";
            //
            // cmbMudurluk
            //
            cmbMudurluk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMudurluk.FormattingEnabled = true;
            cmbMudurluk.Location = new Point(135, 30);
            cmbMudurluk.Margin = new Padding(2);
            cmbMudurluk.Name = "cmbMudurluk";
            cmbMudurluk.Size = new Size(230, 23);
            cmbMudurluk.TabIndex = 1;
            //
            // lblIlce
            //
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(381, 9);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(27, 15);
            lblIlce.TabIndex = 9;
            lblIlce.Text = "İlçe";
            //
            // cmbIlce
            //
            cmbIlce.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Location = new Point(381, 30);
            cmbIlce.Margin = new Padding(2);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(160, 23);
            cmbIlce.TabIndex = 2;
            //
            // lblKaynak
            //
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(557, 9);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(47, 15);
            lblKaynak.TabIndex = 10;
            lblKaynak.Text = "Program";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(557, 30);
            cmbKaynak.Margin = new Padding(2);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(150, 23);
            cmbKaynak.TabIndex = 3;
            //
            // lblBilgi
            //
            lblBilgi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblBilgi.ForeColor = Color.DarkRed;
            lblBilgi.Location = new Point(19, 542);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(1020, 18);
            lblBilgi.TabIndex = 11;
            //
            // btnGetir
            //
            btnGetir.Location = new Point(725, 28);
            btnGetir.Margin = new Padding(2);
            btnGetir.Name = "btnGetir";
            btnGetir.Size = new Size(125, 25);
            btnGetir.TabIndex = 4;
            btnGetir.Text = "Rapor Getir";
            btnGetir.UseVisualStyleBackColor = true;
            btnGetir.Click += btnGetir_Click;
            //
            // btnExcel
            //
            btnExcel.Location = new Point(865, 28);
            btnExcel.Margin = new Padding(2);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(102, 25);
            btnExcel.TabIndex = 5;
            btnExcel.Text = "Excele Aktar";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            //
            // DetayliProgramRaporu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1058, 566);
            Controls.Add(lblBilgi);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            Controls.Add(btnExcel);
            Controls.Add(btnGetir);
            Controls.Add(cmbIlce);
            Controls.Add(lblIlce);
            Controls.Add(cmbMudurluk);
            Controls.Add(lblMudurluk);
            Controls.Add(cmbYil);
            Controls.Add(lblYil);
            Controls.Add(dataGridView1);
            Margin = new Padding(2);
            Name = "DetayliProgramRaporu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detaylı Program Raporu";
            FormClosing += DetayliProgramRaporu_FormClosing;
            Load += DetayliProgramRaporu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lblYil;
        private ComboBox cmbYil;
        private Label lblMudurluk;
        private ComboBox cmbMudurluk;
        private Label lblIlce;
        private ComboBox cmbIlce;
        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Label lblBilgi;
        private Button btnGetir;
        private Button btnExcel;
    }
}
