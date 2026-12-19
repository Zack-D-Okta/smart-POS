namespace SmartPOS.UserControls
{
    partial class UcDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            chartPenjualan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1 = new Panel();
            lblStokMenipis = new Label();
            lblTotalTransaksi = new Label();
            lblPendapatanHariIni = new Label();
            ((System.ComponentModel.ISupportInitialize)chartPenjualan).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // chartPenjualan
            // 
            chartArea1.Name = "ChartArea1";
            chartPenjualan.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartPenjualan.Legends.Add(legend1);
            chartPenjualan.Location = new Point(37, 191);
            chartPenjualan.Name = "chartPenjualan";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartPenjualan.Series.Add(series1);
            chartPenjualan.Size = new Size(511, 193);
            chartPenjualan.TabIndex = 0;
            chartPenjualan.Text = "chart1";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblStokMenipis);
            panel1.Controls.Add(lblTotalTransaksi);
            panel1.Controls.Add(lblPendapatanHariIni);
            panel1.Location = new Point(37, 37);
            panel1.Name = "panel1";
            panel1.Size = new Size(511, 90);
            panel1.TabIndex = 1;
            // 
            // lblStokMenipis
            // 
            lblStokMenipis.AutoSize = true;
            lblStokMenipis.Location = new Point(360, 18);
            lblStokMenipis.Name = "lblStokMenipis";
            lblStokMenipis.Size = new Size(75, 15);
            lblStokMenipis.TabIndex = 2;
            lblStokMenipis.Text = "Stok menipis";
            // 
            // lblTotalTransaksi
            // 
            lblTotalTransaksi.AutoSize = true;
            lblTotalTransaksi.Location = new Point(210, 18);
            lblTotalTransaksi.Name = "lblTotalTransaksi";
            lblTotalTransaksi.Size = new Size(82, 15);
            lblTotalTransaksi.TabIndex = 1;
            lblTotalTransaksi.Text = "Total transaksi";
            // 
            // lblPendapatanHariIni
            // 
            lblPendapatanHariIni.AutoSize = true;
            lblPendapatanHariIni.Location = new Point(32, 18);
            lblPendapatanHariIni.Name = "lblPendapatanHariIni";
            lblPendapatanHariIni.Size = new Size(111, 15);
            lblPendapatanHariIni.TabIndex = 0;
            lblPendapatanHariIni.Text = "Pendapatan Hari Ini";
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(chartPenjualan);
            Name = "UcDashboard";
            Size = new Size(587, 387);
            ((System.ComponentModel.ISupportInitialize)chartPenjualan).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartPenjualan;
        private Panel panel1;
        private Label lblStokMenipis;
        private Label lblTotalTransaksi;
        private Label lblPendapatanHariIni;
    }
}
