using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;

namespace BulkManager.App.Forms;

public class ProductsForm : Form
{
    private readonly IBulkManagerService _service;
    private readonly DataGridView _grid = Ui.Grid();
    private readonly TextBox _search = Ui.TextBox();
    private List<ProductDto> _items = [];

    public ProductsForm(IBulkManagerService service)
    {
        _service = service; Text = "Productos e inventario"; Width = 1200; Height = 700; StartPosition = FormStartPosition.CenterParent;
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(8) };
        top.Controls.Add(Ui.Label("Buscar:")); top.Controls.Add(_search);
        var bSearch = Ui.Button("Buscar", 100); bSearch.Click += async (_, _) => await LoadAsync(); top.Controls.Add(bSearch);
        var bNew = Ui.Button("Nuevo producto", 150); bNew.Click += async (_, _) => await EditAsync(null); top.Controls.Add(bNew);
        var bDeactivate = Ui.Button("Desactivar", 120); bDeactivate.Click += async (_, _) => await DeactivateAsync(); top.Controls.Add(bDeactivate);
        Controls.Add(_grid); Controls.Add(top);
        _grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await EditAsync(_items[e.RowIndex]); };
        Shown += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _items = await _service.GetProductsAsync(_search.Text);
        _grid.DataSource = _items.Select(x => new { x.Id, Código = x.Code, Producto = x.Name, Categoría = x.Category, Talla = x.Size, Color = x.Color, Precio = Ui.MoneyText(x.SalePrice), Costo = Ui.MoneyText(x.LastCost), Stock = x.Stock, Mínimo = x.MinimumStock }).ToList();
        if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Visible = false;
    }

    private async Task EditAsync(ProductDto? existing)
    {
        using var f = new ProductEditForm(_service, existing); if (f.ShowDialog(this) == DialogResult.OK) await LoadAsync();
    }

    private async Task DeactivateAsync()
    {
        if (_grid.CurrentRow == null) return;
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("¿Desactivar este producto?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        await _service.DeactivateProductAsync(id); await LoadAsync();
    }
}

public class ProductEditForm : Form
{
    private readonly IBulkManagerService _service; private readonly ProductDto? _existing;
    private readonly TextBox code = Ui.TextBox(), name = Ui.TextBox(), category = Ui.TextBox(), size = Ui.TextBox(), color = Ui.TextBox();
    private readonly NumericUpDown sale = Ui.Money(), cost = Ui.Money(), stock = Ui.Int(), minimum = Ui.Int(1);
    private readonly ComboBox supplier = Ui.Combo(); private List<SupplierDto> suppliers = [];

    public ProductEditForm(IBulkManagerService service, ProductDto? existing)
    {
        _service = service; _existing = existing; Text = existing == null ? "Nuevo producto" : "Editar producto"; Width = 550; Height = 520; StartPosition = FormStartPosition.CenterParent;
        Build(); Shown += async (_, _) => await LoadAsync();
    }

    private void Build()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(15) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Add(table, "Código", code); Add(table, "Nombre", name); Add(table, "Categoría", category); Add(table, "Talla", size); Add(table, "Color", color); Add(table, "Precio venta", sale); Add(table, "Último costo", cost); Add(table, "Stock", stock); Add(table, "Stock mínimo", minimum); Add(table, "Proveedor", supplier);
        var save = Ui.Button("Guardar", 130); save.Click += async (_, _) => await SaveAsync();
        var cancel = Ui.Button("Cancelar", 130); cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        table.Controls.Add(new Label(), 0, table.RowCount); table.Controls.Add(new FlowLayoutPanel { Controls = { save, cancel }, Dock = DockStyle.Fill }, 1, table.RowCount); table.RowCount++;
        Controls.Add(table);
    }

    private void Add(TableLayoutPanel table, string label, Control control)
    { int r = table.RowCount++; table.RowStyles.Add(new RowStyle(SizeType.AutoSize)); table.Controls.Add(Ui.Label(label), 0, r); table.Controls.Add(control, 1, r); }

    private async Task LoadAsync()
    {
        suppliers = await _service.GetSuppliersAsync(); supplier.Items.Clear(); supplier.Items.Add(new ComboItem<int?>(null, "Sin proveedor")); foreach (var s in suppliers) supplier.Items.Add(new ComboItem<int?>(s.Id, s.Name)); supplier.SelectedIndex = 0;
        if (_existing == null) return;
        code.Text = _existing.Code; name.Text = _existing.Name; category.Text = _existing.Category; size.Text = _existing.Size; color.Text = _existing.Color; sale.Value = _existing.SalePrice; cost.Value = _existing.LastCost; stock.Value = _existing.Stock; minimum.Value = _existing.MinimumStock;
        supplier.SelectedIndex = Math.Max(0, supplier.Items.Cast<ComboItem<int?>>().ToList().FindIndex(x => x.Value == _existing.DefaultSupplierId));
    }

    private async Task SaveAsync()
    {
        try
        {
            var sid = (supplier.SelectedItem as ComboItem<int?>)?.Value;
            await _service.SaveProductAsync(new ProductDto(_existing?.Id ?? 0, code.Text, name.Text, category.Text, size.Text, color.Text, sale.Value, cost.Value, (int)stock.Value, (int)minimum.Value, true, sid));
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}

public record ComboItem<T>(T Value, string Text) { public override string ToString() => Text; }
