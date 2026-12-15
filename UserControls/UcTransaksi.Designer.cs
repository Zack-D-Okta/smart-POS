namespace SmartPOS.UserControls
{
    partial class UcTransaksi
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
            cmbProduk = new ComboBox();
            lblHargaInfo = new Label();
            lblStokInfo = new Label();
            lblBayar = new Label();
            this.lblKembali = new Label();
            numQty = new NumericUpDown();
            numBayar = new NumericUpDown();
            btnTambah = new Button();
            this.btnBatal = new Button();
            btnSimpanTransaksi = new Button();
            dgvKeranjang = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBayar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).BeginInit();
            SuspendLayout();
            // 
            // cmbProduk
            // 
            cmbProduk.FormattingEnabled = true;
            cmbProduk.Location = new Point(21, 31);
            cmbProduk.Name = "cmbProduk";
            cmbProduk.Size = new Size(121, 23);
            cmbProduk.TabIndex = 0;
            // 
            // lblHargaInfo
            // 
            lblHargaInfo.AutoSize = true;
            lblHargaInfo.Location = new Point(148, 34);
            lblHargaInfo.Name = "lblHargaInfo";
            lblHargaInfo.Size = new Size(39, 15);
            lblHargaInfo.TabIndex = 1;
            lblHargaInfo.Text = "Harga";
            // 
            // lblStokInfo
            // 
            lblStokInfo.AutoSize = true;
            lblStokInfo.Location = new Point(226, 34);
            lblStokInfo.Name = "lblStokInfo";
            lblStokInfo.Size = new Size(30, 15);
            lblStokInfo.TabIndex = 2;
            lblStokInfo.Text = "Stok";
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.Location = new Point(342, 291);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(33, 15);
            lblBayar.TabIndex = 3;
            lblBayar.Text = "Total";
            // 
            // lblKembali
            // 
            this.lblKembali.AutoSize = true;
            this.lblKembali.Location = new Point(342, 325);
            this.lblKembali.Name = "lblKembali";
            this.lblKembali.Size = new Size(50, 15);
            this.lblKembali.TabIndex = 4;
            this.lblKembali.Text = "Kembali";
            // 
            // numQty
            // 
            numQty.Location = new Point(270, 32);
            numQty.Name = "numQty";
            numQty.Size = new Size(74, 23);
            numQty.TabIndex = 5;
            // 
            // numBayar
            // 
            numBayar.Location = new Point(416, 283);
            numBayar.Name = "numBayar";
            numBayar.Size = new Size(156, 23);
            numBayar.TabIndex = 6;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(497, 30);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(75, 23);
            btnTambah.TabIndex = 7;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new Point(416, 321);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new Size(75, 23);
            this.btnBatal.TabIndex = 8;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            // 
            // btnSimpanTransaksi
            // 
            btnSimpanTransaksi.Location = new Point(497, 321);
            btnSimpanTransaksi.Name = "btnSimpanTransaksi";
            btnSimpanTransaksi.Size = new Size(75, 23);
            btnSimpanTransaksi.TabIndex = 9;
            btnSimpanTransaksi.Text = "Simpan";
            btnSimpanTransaksi.UseVisualStyleBackColor = true;
            // 
            // dgvKeranjang
            // 
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKeranjang.Location = new Point(21, 127);
            dgvKeranjang.Name = "dgvKeranjang";
            dgvKeranjang.Size = new Size(551, 150);
            dgvKeranjang.TabIndex = 10;
            // 
            // UcTransaksi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvKeranjang);
            Controls.Add(btnSimpanTransaksi);
            Controls.Add(this.btnBatal);
            Controls.Add(btnTambah);
            Controls.Add(numBayar);
            Controls.Add(numQty);
            Controls.Add(this.lblKembali);
            Controls.Add(lblBayar);
            Controls.Add(lblStokInfo);
            Controls.Add(lblHargaInfo);
            Controls.Add(cmbProduk);
            Name = "UcTransaksi";
            Size = new Size(587, 387);
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBayar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private Label lblBayar;
        private Label lblKembali;
        private Label label4;
        private NumericUpDown numQty;
        private NumericUpDown numBayar;
        private Button btnTambah;
        private Button btnBatal;
        private Button button2;
        private Button btnSimpanTransaksi;
        private DataGridView dgvKeranjang;
        private ComboBox cmbProduk;
        private Label lblHargaInfo;
        private Label lblStokInfo;
    }
}
