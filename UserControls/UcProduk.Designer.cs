namespace SmartPOS.UserControls
{
    partial class UcProduk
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
            txtKode = new TextBox();
            txtNama = new TextBox();
            cmbKategori = new ComboBox();
            numHarga = new NumericUpDown();
            numStok = new NumericUpDown();
            btnSimpan = new Button();
            txtCari = new TextBox();
            btnReset = new Button();
            btnHapus = new Button();
            btnUbah = new Button();
            dgvProduk = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numHarga).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).BeginInit();
            SuspendLayout();
            // 
            // txtKode
            // 
            txtKode.Location = new Point(21, 20);
            txtKode.Name = "txtKode";
            txtKode.Size = new Size(120, 23);
            txtKode.TabIndex = 0;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(163, 20);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(120, 23);
            txtNama.TabIndex = 1;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(298, 20);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(156, 23);
            cmbKategori.TabIndex = 2;
            // 
            // numHarga
            // 
            numHarga.Location = new Point(21, 49);
            numHarga.Name = "numHarga";
            numHarga.Size = new Size(120, 23);
            numHarga.TabIndex = 3;
            // 
            // numStok
            // 
            numStok.Location = new Point(163, 49);
            numStok.Name = "numStok";
            numStok.Size = new Size(120, 23);
            numStok.TabIndex = 4;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(298, 49);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "button1";
            btnSimpan.UseVisualStyleBackColor = true;
            // 
            // txtCari
            // 
            txtCari.Location = new Point(183, 80);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(229, 23);
            txtCari.TabIndex = 6;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(379, 51);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 9;
            btnReset.Text = "button4";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(21, 78);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(75, 23);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "button3";
            btnHapus.UseVisualStyleBackColor = true;
            // 
            // btnUbah
            // 
            btnUbah.Location = new Point(102, 79);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(75, 23);
            btnUbah.TabIndex = 7;
            btnUbah.Text = "button2";
            btnUbah.UseVisualStyleBackColor = true;
            // 
            // dgvProduk
            // 
            dgvProduk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduk.Location = new Point(21, 152);
            dgvProduk.Name = "dgvProduk";
            dgvProduk.Size = new Size(545, 217);
            dgvProduk.TabIndex = 10;
            // 
            // UcProduk
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvProduk);
            Controls.Add(btnReset);
            Controls.Add(btnHapus);
            Controls.Add(btnUbah);
            Controls.Add(txtCari);
            Controls.Add(btnSimpan);
            Controls.Add(numStok);
            Controls.Add(numHarga);
            Controls.Add(cmbKategori);
            Controls.Add(txtNama);
            Controls.Add(txtKode);
            Name = "UcProduk";
            Size = new Size(587, 387);
            ((System.ComponentModel.ISupportInitialize)numHarga).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKode;
        private TextBox txtNama;
        private ComboBox cmbKategori;
        private NumericUpDown numHarga;
        private NumericUpDown numStok;
        private Button btnSimpan;
        private TextBox txtCari;
        private Button btnReset;
        private Button btnHapus;
        private Button btnUbah;
        private DataGridView dgvProduk;
    }
}
