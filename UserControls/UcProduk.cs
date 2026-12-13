using System.Reflection.Metadata.Ecma335;
using Microsoft.Data.SqlClient;
using SmartPOS.Helpers;

namespace SmartPOS.UserControls;

public partial class UcProduk : UserControl
{
    private int _selectedId = 0;

    public UcProduk()
    {
        InitializeComponent();
        LoadKategori();
        LoadData();
    }

    private void LoadKategori()
    {
        string sql = "SELECT CategoryId, CategoryName FROM Categories";
        cmbKategori.DataSource = Db.GetTable(sql);
        cmbKategori.DisplayMember = "CategoryName";
        cmbKategori.ValueMember = "CategoryId";
    }

    private void LoadData(string keyword = "")
    {
        string sql = @"SELECT p.ProductId,
                        p.ProductCode AS [Kode],
                        p.ProductName AS [Nama Produk],
                        c.CategoryName AS [Kategori],
                        p.CategorryId,
                        p.Price AS [Harga],
                        p.Stock AS [Stok]
                        FROM products p
                        Join Categories c ON p.CategoryId = c.CategoryId
                        WHERE p.ProductName LIKE @kw OR p.ProductCode LIKE @kw
                        ORDER BY p.ProductId DESC";

        dgvProduk.DataSource = Db.GetTable(
            sql,
            new SqlParameter("@kw", $"%{keyword}%")
            );

        if (dgvProduk.Columns["ProductId"] != null)
            dgvProduk.Columns["productId"].Visible = false;
        if (dgvProduk.Columns["CategoryId"] != null)
            dgvProduk.Columns["CategoryId"].Visible = false;
    }

    private void ClearForm()
    {
        _selectedId = 0;
        txtKode.Clear();
        txtNama.Clear();
        numHarga.Value = 0;
        numStok.Value = 0;
        if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
        txtKode.Focus();
    }

    private bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(txtKode.Text) ||
            string.IsNullOrWhiteSpace(txtNama.Text))
        {
            MessageBox.Show(
                "Kode dan nama produk harus diisi",
                "validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
        if (numHarga.Value <= 0)
        {
            MessageBox.Show(
                "harga jual harus lebih dari 0",
                "validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
            return false;
        }
        return true;
    }
}