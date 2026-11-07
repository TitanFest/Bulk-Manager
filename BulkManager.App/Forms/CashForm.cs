using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;
using BulkManager.Domain.Entities;

namespace BulkManager.App.Forms;

public class CashForm:Form
{
    private readonly IBulkManagerService _service;private readonly DataGridView _grid=Ui.Grid();private List<CashMovementDto> _items=[];private readonly Label total=new(){AutoSize=true,Font=new Font("Segoe UI Semibold",16)};
    public CashForm(IBulkManagerService service){_service=service;Text="Caja y movimientos";Width=1100;Height=680;StartPosition=FormStartPosition.CenterParent;var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=60,Padding=new Padding(8)};var a=Ui.Button("Entrada / retiro",140);a.Click+=async(_,_)=>await AdjustmentAsync();top.Controls.Add(a);var r=Ui.Button("Actualizar",110);r.Click+=async(_,_)=>await LoadAsync();top.Controls.Add(r);top.Controls.Add(total);Controls.Add(_grid);Controls.Add(top);Shown+=async(_,_)=>await LoadAsync();}
    private async Task LoadAsync(){_items=await _service.GetCashMovementsAsync(null,null);_grid.DataSource=_items.Select(x=>new{Fecha=x.Date.ToString("dd/MM/yyyy HH:mm"),Tipo=x.Type.ToString(),Concepto=x.Concept,Monto=(x.IsIncome?"+":"-")+Ui.MoneyText(x.Amount),Referencia=x.Reference,Notas=x.Notes}).ToList();var balance=_items.Sum(x=>x.IsIncome?x.Amount:-x.Amount);total.Text=$"Saldo histórico: {Ui.MoneyText(balance)}";}
    private async Task AdjustmentAsync(){using var f=new CashAdjustmentForm(_service);if(f.ShowDialog(this)==DialogResult.OK)await LoadAsync();}
}

public class CashAdjustmentForm:Form
{
    private readonly IBulkManagerService _service;private readonly TextBox concept=Ui.TextBox(),notes=Ui.TextBox();private readonly NumericUpDown amount=Ui.Money();private readonly ComboBox type=Ui.Combo();
    public CashAdjustmentForm(IBulkManagerService service){_service=service;Text="Movimiento manual de caja";Width=500;Height=320;StartPosition=FormStartPosition.CenterParent;var t=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(15)};t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,140));t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Add(t,"Concepto",concept);Add(t,"Monto",amount);Add(t,"Tipo",type);Add(t,"Notas",notes);type.Items.Add("Entrada");type.Items.Add("Retiro");type.SelectedIndex=0;var s=Ui.Button("Guardar");s.Click+=async(_,_)=>await SaveAsync();var c=Ui.Button("Cancelar");c.Click+=(_,_)=>DialogResult=DialogResult.Cancel;t.Controls.Add(new Label(),0,t.RowCount);t.Controls.Add(new FlowLayoutPanel{Controls={s,c}},1,t.RowCount);t.RowCount++;Controls.Add(t);}
    private void Add(TableLayoutPanel t,string l,Control c){int r=t.RowCount++;t.Controls.Add(Ui.Label(l),0,r);t.Controls.Add(c,1,r);}
    private async Task SaveAsync(){try{await _service.CreateCashAdjustmentAsync(concept.Text,amount.Value,type.SelectedIndex==0,notes.Text);DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(ex.Message);}}
}
