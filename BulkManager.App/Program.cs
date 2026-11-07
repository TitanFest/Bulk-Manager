using BulkManager.App.Forms;
using BulkManager.Infrastructure;

namespace BulkManager.App;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            BulkManagerDb.InitializeAsync().GetAwaiter().GetResult();
            System.Windows.Forms.Application.Run(new MainForm(new BulkManagerService()));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No fue posible iniciar Bulk Manager.\n\n{ex.Message}", "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
