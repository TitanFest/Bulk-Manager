using System;
using System.Collections.Generic;
using System.Text;

namespace BulkManager.Models
{
    internal class Variante
    {
        int id { get; set; }
        int productoId { get; set; }
        string talla { get; set; } = string.Empty;
        string color { get; set; } = string.Empty;
        int stockActual { get; set; }
    }


}
