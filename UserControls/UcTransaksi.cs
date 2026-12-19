using System.Data;
using Microsoft.Data.SqlClient;
using SmartPOS.Helpers;

namespace SmartPOS.UserControls;

public partial class UcTransaksi : UserControl
{
    private DataTable _dtProduk = new();
    private DataTable _cart = new();

    public UcTransaksi()
    {
        InitializeComponent();
        InitCart();
        LoadProduk();
    }

    private void InitCart()
    {
        _cart = new DataTable();
        _cart.Columns.Add("ProductId", typeof(int));
        _cart.Columns.Add("Nama Produk", typeof(string));
        _cart.Columns.Add("Harga", typeof(decimal));
        _cart.Columns.Add("Qty", typeof(int));
        _cart.Columns.Add("Subtotal", typeof(decimal));

        dgvKeranjang.DataSource = _cart;
        dgvKeranjang.Columns["ProductId"]!.Visible = false;
    }
    private void LoadProduk()
    {
        string sql = @"SELECT ProductId, ProductName, Price, Stock
                            FROM Products
                            WHERE Stock > 0
                            ORDER BY ProductName";

        _dtProduk = Db.GetTable(sql);
        cmbProduk.DataSource = _dtProduk;
        cmbProduk.DisplayMember = "ProductName";
        cmbProduk.ValueMember = "ProductId";
        UpdateInfoProduk();
    }


    private void UpdateInfoProduk()
    {
        if (cmbProduk.SelectedIndex < 0 || _dtProduk.Rows.Count == 0) return;

        var row = _dtProduk.Rows[cmbProduk.SelectedIndex];
        decimal harga = Convert.ToDecimal(row["Price"]);
        lblHargaInfo.Text = $"Harga: Rp {harga:N0}";
        lblStokInfo.Text = $"Stok Tersedia: {row["Stock"]}";
    }

    private void cmbProduk_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateInfoProduk();
    }

    private void btnTambah_Click(object sender, EventArgs e)
    {
        if (cmbProduk.SelectedIndex < 0) return;
        var row = _dtProduk.Rows[cmbProduk.SelectedIndex];
        int prodId = Convert.ToInt32(row["ProductId"]);
        string prodName = row["ProductName"].ToString()!;
        decimal price = Convert.ToDecimal(row["Price"]);
        int availableStock = Convert.ToInt32(row["Stock"]);
        int qty = (int)numQty.Value;

        // Cek apakah barang sudah ada di keranjang
        DataRow? existingRow = null;
        int currentQtyInCart = 0;

        foreach (DataRow r in _cart.Rows)
        {
            if (Convert.ToInt32(r["ProductId"]) == prodId)
            {
                existingRow = r;
                currentQtyInCart = Convert.ToInt32(r["Qty"]);
                break;
            }
        }

        if (currentQtyInCart + qty > availableStock)
        {
            MessageBox.Show(
            $"Stok tidak mencukupi! Sisa stok: {availableStock}",
            "Stok Kurang",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            return;
        }
        
        if (existingRow != null)
        {
            int newQty = currentQtyInCart + qty;
            existingRow["Qty"] = newQty;
            existingRow["Subtotal"] = newQty * price;
        }
        else
        {
            _cart.Rows.Add(prodId, prodName, price, qty, qty * price);
        }
        numQty.Value = 1;
        HitungTotal();
    }

    private decimal GetTotalBelanja()
    {
        decimal total = 0;
        foreach (DataRow r in _cart.Rows)
        {
            total += Convert.ToDecimal(r["Subtotal"]);
        }
        return total;
    }

    private void HitungTotal()
    {
        decimal total = GetTotalBelanja();
        lblTotal.Text = $"Rp {total:N0}";
        decimal kembali = numBayar.Value - total;
        if (kembali >= 0)
        {
            lblKembali.Text = $"Rp {kembali:N0}";
            lblKembali.ForeColor = Color.FromArgb(10, 94, 74);
        }
        else
        {
            lblKembali.Text = "Uang Kurang";
            lblKembali.ForeColor = Color.Crimson;
        }
    }

    private void numBayar_ValueChanged(object sender, EventArgs e)
    {
        HitungTotal();
    }

    private void btnBatal_Click(object sender, EventArgs e)
    {
        _cart.Rows.Clear();
        numBayar.Value = 0;
        HitungTotal();
    }

    private void btnSimpanTransaksi_Click(object sender, EventArgs e)
    {
        if (_cart.Rows.Count == 0)
        {
            MessageBox.Show(
            "Keranjang belanja masih kosong!",
            "Peringatan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
            );
            return;
        }

        decimal total = GetTotalBelanja();
        if (numBayar.Value < total)
        {
            MessageBox.Show(
            "Nominal pembayaran kurang dari total belanja!",
            "Peringatan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
            );
            return;
        }

        string invoiceNo = $"INV-{DateTime.Now:yyyyMMddHHmmss}";
        decimal bayar = numBayar.Value;
        decimal kembali = bayar - total;
        using var conn = new SqlConnection(Db.ConnString);
        conn.Open();
        using var trans = conn.BeginTransaction();

        try
        {
            // Simpan header transaksi lalu ambil TransactionId baru
            string sqlHeader = @"INSERT INTO Transactions
                                (InvoiceNo, TransactionDate, UserId,
                                TotalAmount, PayAmount, ChangeAmount)
                                OUTPUT INSERTED.TransactionId
                                VALUES (@inv, GETDATE(), @uid, @tot, @pay, @chg)";
            using var cmdHeader = new SqlCommand(sqlHeader, conn, trans);
            cmdHeader.Parameters.AddWithValue("@inv", invoiceNo);
            cmdHeader.Parameters.AddWithValue("@uid", Session.UserId);
            cmdHeader.Parameters.AddWithValue("@tot", total);
            cmdHeader.Parameters.AddWithValue("@pay", bayar);
            cmdHeader.Parameters.AddWithValue("@chg", kembali);

            int transId = Convert.ToInt32(cmdHeader.ExecuteScalar());

            // Simpan detail transaksi dan kurangi stok produk
            foreach (DataRow item in _cart.Rows)
            {
                string sqlDet = @"INSERT INTO TransactionDetails
                                (TransactionId, ProductId, Qty, Price, Subtotal)
                                VALUES (@tid, @pid, @qty, @prc, @sub)";
                using var cmdDet = new SqlCommand(sqlDet, conn, trans);
                cmdDet.Parameters.AddWithValue("@tid", transId);
                cmdDet.Parameters.AddWithValue("@pid", item["ProductId"]);
                cmdDet.Parameters.AddWithValue("@qty", item["Qty"]);
                cmdDet.Parameters.AddWithValue("@prc", item["Harga"]);
                cmdDet.Parameters.AddWithValue("@sub", item["Subtotal"]);
                cmdDet.ExecuteNonQuery();
                string sqlStok = @"UPDATE Products
                                SET Stock = Stock - @qty
                                WHERE ProductId = @pid";
                using var cmdStok = new SqlCommand(sqlStok, conn, trans);
                cmdStok.Parameters.AddWithValue("@qty", item["Qty"]);
                cmdStok.Parameters.AddWithValue("@pid", item["ProductId"]);
                cmdStok.ExecuteNonQuery();
            }

            // Konfirmasi semua perubahan ke database
            trans.Commit();
            MessageBox.Show(
            $"Transaksi {invoiceNo} berhasil disimpan!\n" +
            $"Kembalian: Rp {kembali:N0}",
            "Transaksi Sukses",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
            btnBatal.PerformClick();
            LoadProduk();
        }
        catch (Exception ex)
        {
            // Batalkan semua query jika terjadi error di tengah jalan
            trans.Rollback();
            MessageBox.Show(
            "Transaksi gagal disimpan: " + ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
            );
        }
    }
}