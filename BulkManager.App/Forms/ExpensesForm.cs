using BulkManager.Domain.Entities;
using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.App.UI;

namespace BulkManager.App.Forms;

public class ExpensesForm : Form
{
    private readonly IBulkManagerService _service; private readonly DataGridView _grid=Ui.Grid(); private List<ExpenseDto> _items=[];
    public ExpensesForm(IBulkManagerService service){_service=service;Text="Gastos";Width=1050;Height=650;StartPosition=FormStartPosition.CenterParent;var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55,Padding=new Padding(8)};var n=Ui.Button("Registrar gasto",140);n.Click+=async(_,_)=>await NewAsync();top.Controls.Add(n);var r=Ui.Button("Actualizar",110);r.Click+=async(_,_)=>await LoadAsync();top.Controls.Add(r);Controls.Add(_grid);Controls.Add(top);Shown+=async(_,_)=>await LoadAsync();}
    private async Task LoadAsync(){_items=await _service.GetExpensesAsync(DateTime.Today.AddMonths(-1),DateTime.Now);_grid.DataSource=_items.Select(x=>new{Fecha=x.Date.ToString("dd/MM/yyyy HH:mm"),Concepto=x.Concept,Categoría=x.Category,Monto=Ui.MoneyText(x.Amount),Pago=x.PaymentMethod.ToString(),Notas=x.Notes}).ToList();}
    private async Task NewAsync(){using var f=new ExpenseEditForm(_service);if(f.ShowDialog(this)==DialogResult.OK)await LoadAsync();}
}

public class ExpenseEditForm:Form
{
    private readonly IBulkManagerService _service;private readonly TextBox concept=Ui.TextBox(),category=Ui.TextBox(),notes=Ui.TextBox();private readonly NumericUpDown amount=Ui.Money();private readonly ComboBox payment=Ui.Combo();
    public ExpenseEditForm(IBulkManagerService service){_service=service;Text="Registrar gasto";Width=520;Height=360;StartPosition=FormStartPosition.CenterParent;Build();}
    private void Build(){var t=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(15)};t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,140));t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Add(t,"Concepto",concept);Add(t,"Categoría",category);Add(t,"Monto",amount);Add(t,"Forma de pago",payment);Add(t,"Notas",notes);payment.Items.AddRange(Enum.GetNames<PaymentMethod>());payment.SelectedIndex=0;var s=Ui.Button("Guardar");s.Click+=async(_,_)=>await SaveAsync();var c=Ui.Button("Cancelar");c.Click+=(_,_)=>DialogResult=DialogResult.Cancel;t.Controls.Add(new Label(),0,t.RowCount);t.Controls.Add(new FlowLayoutPanel{Controls={s,c}},1,t.RowCount);t.RowCount++;Controls.Add(t);}
    private void Add(TableLayoutPanel t,string l,Control c){int r=t.RowCount++;t.Controls.Add(Ui.Label(l),0,r);t.Controls.Add(c,1,r);}
    private async Task SaveAsync(){try{await _service.SaveExpenseAsync(new ExpenseDto(null,DateTime.Now,concept.Text,category.Text,amount.Value,Enum.Parse<PaymentMethod>(payment.Text),notes.Text));DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(ex.Message);}}
}
