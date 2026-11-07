using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;

namespace BulkManager.App.Forms;

public class SuppliersForm : Form
{
    private readonly IBulkManagerService _service; private readonly DataGridView _grid = Ui.Grid(); private readonly TextBox _search = Ui.TextBox(); private List<SupplierDto> _items = [];
    public SuppliersForm(IBulkManagerService service)
    {
        _service=service; Text="Proveedores"; Width=1000; Height=620; StartPosition=FormStartPosition.CenterParent; var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55,Padding=new Padding(8)};top.Controls.Add(Ui.Label("Buscar:"));top.Controls.Add(_search);var b=Ui.Button("Buscar",100);b.Click+=async(_,_)=>await LoadAsync();top.Controls.Add(b);var n=Ui.Button("Nuevo proveedor",150);n.Click+=async(_,_)=>await EditAsync(null);top.Controls.Add(n);Controls.Add(_grid);Controls.Add(top);_grid.CellDoubleClick+=async(_,e)=>{if(e.RowIndex>=0)await EditAsync(_items[e.RowIndex]);};Shown+=async(_,_)=>await LoadAsync();
    }
    private async Task LoadAsync(){_items=await _service.GetSuppliersAsync(_search.Text);_grid.DataSource=_items.Select(x=>new{x.Id,Proveedor=x.Name,Teléfono=x.Phone,Contacto=x.Contact,Notas=x.Notes}).ToList();if(_grid.Columns["Id"]!=null)_grid.Columns["Id"].Visible=false;}
    private async Task EditAsync(SupplierDto? x){using var f=new SupplierEditForm(_service,x);if(f.ShowDialog(this)==DialogResult.OK)await LoadAsync();}
}

public class SupplierEditForm:Form
{
    private readonly IBulkManagerService _service;private readonly SupplierDto? _existing;private readonly TextBox name=Ui.TextBox(),phone=Ui.TextBox(),contact=Ui.TextBox(),notes=Ui.TextBox();
    public SupplierEditForm(IBulkManagerService service,SupplierDto? existing){_service=service;_existing=existing;Text=existing==null?"Nuevo proveedor":"Editar proveedor";Width=520;Height=390;StartPosition=FormStartPosition.CenterParent;Build();}
    private void Build(){var t=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(15)};t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,130));t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Add(t,"Nombre",name);Add(t,"Teléfono",phone);Add(t,"Contacto",contact);Add(t,"Notas",notes);var s=Ui.Button("Guardar");s.Click+=async(_,_)=>await SaveAsync();var c=Ui.Button("Cancelar");c.Click+=(_,_)=>DialogResult=DialogResult.Cancel;t.Controls.Add(new Label(),0,t.RowCount);t.Controls.Add(new FlowLayoutPanel{Controls={s,c}},1,t.RowCount);t.RowCount++;Controls.Add(t);if(_existing!=null){name.Text=_existing.Name;phone.Text=_existing.Phone;contact.Text=_existing.Contact;notes.Text=_existing.Notes;}}
    private void Add(TableLayoutPanel t,string l,Control c){int r=t.RowCount++;t.Controls.Add(Ui.Label(l),0,r);t.Controls.Add(c,1,r);}
    private async Task SaveAsync(){try{await _service.SaveSupplierAsync(new SupplierDto(_existing?.Id??0,name.Text,phone.Text,contact.Text,notes.Text));DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(ex.Message);}}
}
