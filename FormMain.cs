using SmartPOS.Helpers;
using SmartPOS.UserControls;

namespace SmartPOS;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        lblUserInfo.Text = $"{Session.FullName} ({Session.Role})";

        LoadPage(new UcProduk(), "manajemen data produk", btnMenuProduk);
    }

    private void LoadPage(
        UserControl page,
        string title,
        Button activeBtn)
    {
        lblPageTitle.Text = title;

        foreach (Control c in pnlSidebar.Controls) 
        {
            if (c is Button btn)
            {
                btn.BackColor = Color.FromArgb(10, 94, 74);
            }
        }

        activeBtn.BackColor = Color.FromArgb(12, 133, 104);

        pnlContent.Controls.Clear();
        page.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(page);
    }

    private void btnMenuProduk_Click(object sender, EventArgs e)
    {
        LoadPage(new UcProduk(), "manajemen data produk", btnMenuProduk);
    }

    private void btnMenuTransaksi_Click(object sender, EventArgs e)
    {
        LoadPage(
            new UcTransaksi(),
            "transakasi kasir (POS)",
            btnMenuTransaksi
        );
    }

    private void btnMenuDashboard_Click(object sender, EventArgs e)
    {
        //LoadPage(
        //      new UcDashboard(),
        //      "Dashboard dan grafik penjualan",
        //      btnMenuDashboard
        //);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        new FormLogin().Show();
        this.Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (Application.OpenForms.Count == 0)
        {
            Application.Exit();
        }
    }
}