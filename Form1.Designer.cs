namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanelAna = new TableLayoutPanel();
            panelKart = new Panel();
            tableLayoutPanelKart = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtUsername = new TextBox();
            label4 = new Label();
            txtPassword = new TextBox();
            button1 = new Button();
            linkLabel1 = new LinkLabel();
            tableLayoutPanelAna.SuspendLayout();
            panelKart.SuspendLayout();
            tableLayoutPanelKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanelAna  (kartı pencerenin ortasında tutar)
            // 
            tableLayoutPanelAna.BackColor = Color.FromArgb(122, 31, 46);
            tableLayoutPanelAna.ColumnCount = 3;
            tableLayoutPanelAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            tableLayoutPanelAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelAna.Controls.Add(panelKart, 1, 1);
            tableLayoutPanelAna.Dock = DockStyle.Fill;
            tableLayoutPanelAna.Location = new Point(0, 0);
            tableLayoutPanelAna.Name = "tableLayoutPanelAna";
            tableLayoutPanelAna.RowCount = 3;
            tableLayoutPanelAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 520F));
            tableLayoutPanelAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelAna.TabIndex = 0;
            // 
            // panelKart
            // 
            panelKart.BackColor = Color.White;
            panelKart.Controls.Add(tableLayoutPanelKart);
            panelKart.Dock = DockStyle.Fill;
            panelKart.Name = "panelKart";
            panelKart.Padding = new Padding(36, 24, 36, 24);
            panelKart.TabIndex = 0;
            // 
            // tableLayoutPanelKart
            // 
            tableLayoutPanelKart.ColumnCount = 1;
            tableLayoutPanelKart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelKart.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanelKart.Controls.Add(label1, 0, 1);
            tableLayoutPanelKart.Controls.Add(label2, 0, 2);
            tableLayoutPanelKart.Controls.Add(txtUsername, 0, 3);
            tableLayoutPanelKart.Controls.Add(label4, 0, 4);
            tableLayoutPanelKart.Controls.Add(txtPassword, 0, 5);
            tableLayoutPanelKart.Controls.Add(button1, 0, 6);
            tableLayoutPanelKart.Controls.Add(linkLabel1, 0, 7);
            tableLayoutPanelKart.Dock = DockStyle.Fill;
            tableLayoutPanelKart.Name = "tableLayoutPanelKart";
            tableLayoutPanelKart.RowCount = 8;
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tableLayoutPanelKart.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));
            tableLayoutPanelKart.TabIndex = 0;
            // 
            // pictureBox1  (logo pencereye göre ölçeklenir)
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Margin = new Padding(0, 0, 0, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Century Gothic", 13F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(122, 31, 46);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Yatırım Takip Yönetim Sistemi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Century Gothic", 9.5F);
            label2.ForeColor = Color.FromArgb(60, 60, 60);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Kullanıcı";
            label2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtUsername
            // 
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = new Font("Century Gothic", 12F);
            txtUsername.Margin = new Padding(0, 4, 0, 0);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Kullanıcı adınız";
            txtUsername.TabIndex = 0;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Century Gothic", 9.5F);
            label4.ForeColor = Color.FromArgb(60, 60, 60);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.TabIndex = 4;
            label4.Text = "Şifre";
            label4.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Century Gothic", 12F);
            txtPassword.Margin = new Padding(0, 4, 0, 0);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Şifreniz";
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(122, 31, 46);
            button1.Cursor = Cursors.Hand;
            button1.Dock = DockStyle.Fill;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 18, 30);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 40, 58);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Century Gothic", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Margin = new Padding(0, 20, 0, 8);
            button1.Name = "button1";
            button1.TabIndex = 2;
            button1.Text = "Giriş";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.FromArgb(80, 18, 30);
            linkLabel1.Dock = DockStyle.Fill;
            linkLabel1.LinkColor = Color.FromArgb(122, 31, 46);
            linkLabel1.Margin = new Padding(0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.TabIndex = 3;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Şifre Değiştir";
            linkLabel1.TextAlign = ContentAlignment.MiddleCenter;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // Form1
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(122, 31, 46);
            ClientSize = new Size(880, 600);
            Controls.Add(tableLayoutPanelAna);
            Font = new Font("Century Gothic", 9F);
            Margin = new Padding(2, 3, 2, 3);
            MinimumSize = new Size(520, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yatırım Takip Yönetim Sistemi";
            Load += Form1_Load;
            tableLayoutPanelAna.ResumeLayout(false);
            panelKart.ResumeLayout(false);
            tableLayoutPanelKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelAna;
        private Panel panelKart;
        private TableLayoutPanel tableLayoutPanelKart;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label label4;
        private Button button1;
        private LinkLabel linkLabel1;
    }
}
