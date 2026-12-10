namespace WinFormsApp1
{
    partial class IlceOdenekRaporu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            lblYil = new Label();
            cmbYil = new ComboBox();
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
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
            dataGridView1.Size = new Size(1020, 490);
            dataGridView1.TabIndex = 4;
            //
            // lblYil
            //
            lblYil.AutoSize = true;
            lblYil.Location = new Point(19, 9);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(22, 15);
            lblYil.TabIndex = 5;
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
            // lblKaynak
            //
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(135, 9);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(47, 15);
            lblKaynak.TabIndex = 6;
            lblKaynak.Text = "Program";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(135, 30);
            cmbKaynak.Margin = new Padding(2);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(170, 23);
            cmbKaynak.TabIndex = 1;
            //
            // btnGetir
            //
            btnGetir.Location = new Point(325, 28);
            btnGetir.Margin = new Padding(2);
            btnGetir.Name = "btnGetir";
            btnGetir.Size = new Size(125, 25);
            btnGetir.TabIndex = 2;
            btnGetir.Text = "Rapor Getir";
            btnGetir.UseVisualStyleBackColor = true;
            btnGetir.Click += btnGetir_Click;
            //
            // btnExcel
            //
            btnExcel.Location = new Point(465, 28);
            btnExcel.Margin = new Padding(2);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(102, 25);
            btnExcel.TabIndex = 3;
            btnExcel.Text = "Excele Aktar";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            //
            // IlceOdenekRaporu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1058, 576);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            Controls.Add(btnExcel);
            Controls.Add(btnGetir);
            Controls.Add(cmbYil);
            Controls.Add(lblYil);
            Controls.Add(dataGridView1);
            Margin = new Padding(2);
            Name = "IlceOdenekRaporu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "İlçe Ödenek Raporu";
            FormClosing += IlceOdenekRaporu_FormClosing;
            Load += IlceOdenekRaporu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lblYil;
        private ComboBox cmbYil;
        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnGetir;
        private Button btnExcel;
    }
}
