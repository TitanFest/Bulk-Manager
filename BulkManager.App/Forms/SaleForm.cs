using BulkManager.Domain.Entities;
using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;

namespace BulkManager.App.Forms;

public class SaleForm : Form
{
    private readonly IBulkManagerService _service;
    private readonly ComboBox product = Ui.Combo(), customer = Ui.Combo(), payment = Ui.Combo();
    private readonly NumericUpDown qty = Ui.Int(1), price = Ui.Money(), paid = Ui.Money();
    private readonly DataGridView grid = Ui.Grid();
    private readonly Label totalLabel = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 15) };
    private readonly TextBox notes = Ui.TextBox();
    private List<ProductDto> products = []; private List<CustomerDto> customers = []; private readonly List<SaleLineDto> lines = [];

    public SaleForm(IBulkManagerService service)
    {
        _service=service; Text="Nueva venta"; Width=1150; Height=720; StartPosition=FormStartPosition.CenterParent; Build(); Shown += async(_,_)=>await LoadAsync();
        product.SelectedIndexChanged += (_,_) => { if(product.SelectedItem is ComboItem<int> item && products.FirstOrDefault(x=>x.Id==item.Value) is ProductDto p) price.Value=p.SalePrice; };
        qty.ValueChanged += (_,_) => UpdateTotal();
    }
    private void Build()
    {
        var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=100,Padding=new Padding(8)};
        top.Controls.Add(Ui.Label("Producto")); top.Controls.Add(product); top.Controls.Add(Ui.Label("Cant.")); top.Controls.Add(qty); top.Controls.Add(Ui.Label("Precio")); top.Controls.Add(price); var add=Ui.Button("Agregar",100);add.Click+=(_,_)=>AddLine();top.Controls.Add(add);
        top.Controls.Add(Ui.Label("Cliente"));top.Controls.Add(customer);top.Controls.Add(Ui.Label("Pago"));top.Controls.Add(payment);
        Controls.Add(grid); Controls.Add(BuildBottom()); Controls.Add(top);
    }
    private Control BuildBottom(){var p=new Panel{Dock=DockStyle.Bottom,Height=125,Padding=new Padding(10)};var f=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};f.Controls.Add(Ui.Label("Pagado"));f.Controls.Add(paid);f.Controls.Add(Ui.Label("Total"));f.Controls.Add(totalLabel);f.Controls.Add(Ui.Label("Notas"));f.Controls.Add(notes);p.Controls.Add(f);var save=Ui.Button("Registrar venta",170);save.Click+=async(_,_)=>await SaveAsync();save.Dock=DockStyle.Right;p.Controls.Add(save);var clear=Ui.Button("Quitar línea",120);clear.Dock=DockStyle.Right;clear.Click+=(_,_)=>RemoveLine();p.Controls.Add(clear);return p;}
    private async Task LoadAsync(){products=await _service.GetProductsAsync();product.Items.Clear();foreach(var p in products)product.Items.Add(new ComboItem<int>(p.Id,$"{p.Code} - {p.Name} (stock {p.Stock})"));if(product.Items.Count>0)product.SelectedIndex=0;customers=await _service.GetCustomersAsync();customer.Items.Clear();customer.Items.Add(new ComboItem<int?>(null,"Sin cliente"));foreach(var c in customers)customer.Items.Add(new ComboItem<int?>(c.Id,$"{c.Name}{(c.Debt>0?$" - deuda {Ui.MoneyText(c.Debt)}":"")}"));customer.SelectedIndex=0;payment.Items.AddRange(Enum.GetNames<PaymentMethod>());payment.SelectedIndex=0;paid.Value=0;SetupGrid();UpdateTotal();}
    private void SetupGrid(){grid.DataSource=null;grid.DataSource=lines.Select((x,i)=>{var p=products.FirstOrDefault(p=>p.Id==x.ProductId);return new{Index=i+1,Producto=p?.Name??x.ProductId.ToString(),Cantidad=x.Quantity,Precio=Ui.MoneyText(x.UnitPrice),Subtotal=Ui.MoneyText(x.Quantity*x.UnitPrice)};}).ToList();}
    private void AddLine(){if(product.SelectedItem is not ComboItem<int> item)return;var p=products.First(x=>x.Id==item.Value);int q=(int)qty.Value;if(q<=0||q>p.Stock){MessageBox.Show($"Cantidad inválida. Stock disponible: {p.Stock}.");return;}if(price.Value<=0){MessageBox.Show("El precio debe ser mayor que cero.");return;}var existing=lines.FindIndex(x=>x.ProductId==p.Id);if(existing>=0){var n=lines[existing];var newQty=n.Quantity+q;if(newQty>p.Stock){MessageBox.Show("Supera el stock disponible.");return;}lines[existing]=n with{Quantity=newQty,UnitPrice=price.Value};}else lines.Add(new SaleLineDto(p.Id,q,price.Value,p.LastCost));SetupGrid();UpdateTotal();}
    private void RemoveLine(){if(grid.CurrentRow==null)return;int idx=Convert.ToInt32(grid.CurrentRow.Cells["Index"].Value)-1;if(idx>=0&&idx<lines.Count)lines.RemoveAt(idx);SetupGrid();UpdateTotal();}
    private void UpdateTotal(){var total=lines.Sum(x=>x.Quantity*x.UnitPrice);totalLabel.Text=Ui.MoneyText(total);if(paid.Value>total)paid.Value=total;}
    private async Task SaveAsync(){try{if(lines.Count==0)throw new InvalidOperationException("Agrega al menos un producto.");var total=lines.Sum(x=>x.Quantity*x.UnitPrice);var cid=(customer.SelectedItem as ComboItem<int?>)?.Value;var pm=Enum.Parse<PaymentMethod>(payment.Text);var id=await _service.CreateSaleAsync(new SaleDto(null,DateTime.Now,cid,null,pm,total,paid.Value,total-paid.Value,notes.Text,lines.ToList()));MessageBox.Show($"Venta #{id} registrada.","Listo",MessageBoxButtons.OK,MessageBoxIcon.Information);DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(ex.Message,"No se pudo registrar",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
}
