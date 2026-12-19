using System.Data;
using System.Windows.Forms.DataVisualization.Charting;
using SmartPOS.Helpers;

namespace SmartPOS.UserControls;

public partial class UcDashboard : UserControl
{
    public UcDashboard()
    {
        InitializeComponent();
        LoadRingkasan();
        LoadGrafik();
    }

    private void LoadRingkasan()
    {
        string sqlOmzet = @"SELECT ISNULL(SUM(TotalAmount), 0)
                            FROM Transactions
                            WHERE CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE)";
        object? rev = Db.GetScalar(sqlOmzet);
        lblPendapatanHariIni.Text = $"Rp {Convert.ToDecimal(rev):N0}";
       
        string sqlCount = @"SELECT COUNT(*)
                            FROM Transactions
                            WHERE CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE)";
        object? trxCount = Db.GetScalar(sqlCount);
        lblTotalTransaksi.Text = $"{trxCount} Transaksi";
       
        object? lowStock = Db.GetScalar(
        "SELECT COUNT(*) FROM Products WHERE Stock <= 5"
        );
        lblStokMenipis.Text = $"{lowStock} Item";
    }

    private void LoadGrafik()
    {
        DataTable dt = Db.GetTable(@"
                                    SELECT TOP 7
                                    FORMAT(CAST(TransactionDate AS DATE), 'dd MMM') AS Tanggal,
                                    SUM(TotalAmount) AS Omzet
                                    FROM Transactions
                                    GROUP BY CAST(TransactionDate AS DATE)
                                    ORDER BY CAST(TransactionDate AS DATE) ASC");
        // Bersihkan seri dan judul lama sebelum mengisi data baru
        chartPenjualan.Series.Clear();
        chartPenjualan.Titles.Clear();
        chartPenjualan.Titles.Add(
        "Grafik Pendapatan Harian (7 Hari Terakhir)"
        );
        // Buat seri grafik batang (Column)
        Series seri = new Series("Omzet Harian");
        seri.ChartType = SeriesChartType.Column;
        seri.Color = Color.FromArgb(12, 133, 104);
        seri.IsValueShownAsLabel = true;
        // masukkan setiap baris data ddari datebase ke dalam grafik
        foreach (DataRow row in dt.Rows)
        {
            string tanggal = row["Tanggal"].ToString()!;
            decimal omzet = Convert.ToDecimal(row["Omzet"]);
            seri.Points.AddXY(tanggal, omzet);
        }

        chartPenjualan.Series.Add(seri);

        chartPenjualan.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
        chartPenjualan.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
    }
}