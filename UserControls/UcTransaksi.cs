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

    //muat produk
    private void LoadProduk()
    {

    }
}