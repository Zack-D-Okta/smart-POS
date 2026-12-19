namespace SmartPOS
{
    partial class FormMain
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
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnMenuTransaksi = new Button();
            btnMenuProduk = new Button();
            btnMenuDashboard = new Button();
            pnlHeader = new Panel();
            lblUserInfo = new Label();
            lblPageTitle = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.SeaGreen;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnMenuTransaksi);
            pnlSidebar.Controls.Add(btnMenuProduk);
            pnlSidebar.Controls.Add(btnMenuDashboard);
            pnlSidebar.Location = new Point(-9, -8);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(227, 467);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = SystemColors.Menu;
            btnLogout.Location = new Point(47, 362);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(133, 42);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnMenuTransaksi
            // 
            btnMenuTransaksi.BackColor = Color.White;
            btnMenuTransaksi.FlatStyle = FlatStyle.Flat;
            btnMenuTransaksi.ForeColor = SystemColors.MenuText;
            btnMenuTransaksi.Location = new Point(47, 226);
            btnMenuTransaksi.Name = "btnMenuTransaksi";
            btnMenuTransaksi.Size = new Size(133, 42);
            btnMenuTransaksi.TabIndex = 2;
            btnMenuTransaksi.Text = "Transaksi";
            btnMenuTransaksi.UseVisualStyleBackColor = false;
            btnMenuTransaksi.Click += btnMenuTransaksi_Click;
            // 
            // btnMenuProduk
            // 
            btnMenuProduk.BackColor = Color.White;
            btnMenuProduk.FlatStyle = FlatStyle.Flat;
            btnMenuProduk.ForeColor = SystemColors.MenuText;
            btnMenuProduk.Location = new Point(47, 178);
            btnMenuProduk.Name = "btnMenuProduk";
            btnMenuProduk.Size = new Size(133, 42);
            btnMenuProduk.TabIndex = 1;
            btnMenuProduk.Text = "Produk";
            btnMenuProduk.UseVisualStyleBackColor = false;
            btnMenuProduk.Click += btnMenuProduk_Click;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.BackColor = Color.White;
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.ForeColor = SystemColors.MenuText;
            btnMenuDashboard.Location = new Point(47, 130);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Size = new Size(133, 42);
            btnMenuDashboard.TabIndex = 0;
            btnMenuDashboard.Text = "Dashboard";
            btnMenuDashboard.UseVisualStyleBackColor = false;
            btnMenuDashboard.Click += btnMenuDashboard_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Location = new Point(216, -8);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(587, 82);
            pnlHeader.TabIndex = 2;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(506, 43);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(54, 15);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "User Info";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Location = new Point(10, 43);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(30, 15);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Title";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = SystemColors.Control;
            pnlContent.Location = new Point(216, 72);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(587, 387);
            pnlContent.TabIndex = 3;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "FormMain";
            Text = "Form1";
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Button btnLogout;
        private Button btnMenuTransaksi;
        private Button btnMenuProduk;
        private Button btnMenuDashboard;
        private Label lblUserInfo;
        private Label lblPageTitle;
    }
}