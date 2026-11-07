using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;

namespace BulkManager.App.Forms;

public class MainForm : Form
{
    private readonly IBulkManagerService _service;
    private readonly TableLayoutPanel _cards = new() { Dock = DockStyle.Top, Height = 170, ColumnCount = 4, RowCount = 2, Padding = new Padding(10) };
    private readonly Label _status = new() { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft };

    public MainForm(IBulkManagerService service)
    {
        _service = service;
        Text = "Bulk Manager";
        Width = 1250; Height = 800; StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 650);
        Build();
        Shown += async (_, _) => await RefreshDashboardAsync();
    }

    private void Build()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(18, 10, 18, 5) };
        header.Controls.Add(new Label { Text = "BULK MANAGER", Font = Ui.TitleFont, AutoSize = true, Dock = DockStyle.Left });
        var refresh = Ui.Button("Actualizar", 110); refresh.Dock = DockStyle.Right; refresh.Click += async (_, _) => await RefreshDashboardAsync(); header.Controls.Add(refresh);
        Controls.Add(_status); Controls.Add(_cards); Controls.Add(BuildMenu()); Controls.Add(header);
    }

    private Control BuildMenu()
    {
        var p = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18), WrapContents = true };
        Add(p, "Productos", () => new ProductsForm(_service));
        Add(p, "Clientes", () => new CustomersForm(_service));
        Add(p, "Proveedores", () => new SuppliersForm(_service));
        Add(p, "Nueva venta", () => new SaleForm(_service));
        Add(p, "Nueva compra", () => new PurchaseForm(_service));
        Add(p, "Gastos", () => new ExpensesForm(_service));
        Add(p, "Caja", () => new CashForm(_service));
        Add(p, "Reportes", () => new ReportsForm(_service));
        return p;
    }

    private void Add(FlowLayoutPanel p, string text, Func<Form> factory)
    {
        var b = Ui.Button(text, 180);
        b.Click += async (_, _) => { using var f = factory(); f.ShowDialog(this); await RefreshDashboardAsync(); };
        p.Controls.Add(b);
    }

    private async Task RefreshDashboardAsync()
    {
        try
        {
            DashboardDto d = await _service.GetDashboardAsync();
            _cards.Controls.Clear();
            _cards.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++) _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            AddCard(d.SalesToday, "Ventas de hoy", 0, 0);
            AddCard(d.ProfitMonth, "Utilidad del mes", 1, 0);
            AddCard(d.Receivables, "Cartera pendiente", 2, 0);
            AddCard(d.CashBalance, "Saldo de caja", 3, 0);
            AddCard(d.StockValue, "Valor de inventario", 0, 1);
            AddCard(d.LowStockProducts, "Productos con stock bajo", 1, 1, true);
            AddCard(d.Products, "Productos activos", 2, 1, true);
            AddCard(d.Customers, "Clientes activos", 3, 1, true);
            _status.Text = $"Compras hoy: {Ui.MoneyText(d.PurchasesToday)}   |   Gastos del mes: {Ui.MoneyText(d.ExpensesMonth)}   |   Proveedores: {d.Suppliers}";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void AddCard(object value, string title, int col, int row, bool number = false)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BorderStyle = BorderStyle.FixedSingle };
        panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 28, Font = Ui.Font, Padding = new Padding(8, 7, 0, 0) });
        panel.Controls.Add(new Label { Text = number ? Convert.ToString(value) : Ui.MoneyText(Convert.ToDecimal(value)), Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 18), TextAlign = ContentAlignment.MiddleCenter });
        _cards.Controls.Add(panel, col, row);
    }
}
