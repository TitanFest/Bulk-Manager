using System;
using System.Collections.Generic;
using System.Text;

namespace BulkManager.Models
{
    internal class Producto
    {
        int id { get; set; }
        string nombre { get; set; } = string.Empty;
        string descripcion { get; set; } = string.Empty;
        string categoria { get; set; } = string.Empty;
        int idProveedor { get; set; }



    }
}