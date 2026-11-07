using System.Globalization;

namespace BulkManager.App.UI;

public static class Ui
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-CO");
    public static readonly Font Font = new("Segoe UI", 10);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 22);

    public static Button Button(string text, int width = 160) => new() { Text = text, Width = width, Height = 38, FlatStyle = FlatStyle.System, Font = Font, Margin = new Padding(4) };
    public static TextBox TextBox(string placeholder = "") => new() { Width = 220, Height = 30, Font = Font, Text = placeholder };
    public static NumericUpDown Money(decimal value = 0) => new() { DecimalPlaces = 0, Maximum = 1000000000, Minimum = 0, Increment = 1000, Value = value, Width = 150, Font = Font, ThousandsSeparator = true };
    public static NumericUpDown Int(int value = 0) => new() { Minimum = 0, Maximum = 1000000, Value = value, Width = 100, Font = Font, ThousandsSeparator = true };
    public static ComboBox Combo() => new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180, Font = Font };
    public static DataGridView Grid() => new() { Dock = DockStyle.Fill, AutoGenerateColumns = true, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window, Font = Font };
    public static Label Label(string text) => new() { Text = text, AutoSize = true, Font = Font, Margin = new Padding(4, 7, 4, 4) };
    public static GroupBox Group(string text) => new() { Text = text, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), Font = new Font("Segoe UI Semibold", 10) };
    public static string MoneyText(decimal n) => n.ToString("C0", Culture);
}
