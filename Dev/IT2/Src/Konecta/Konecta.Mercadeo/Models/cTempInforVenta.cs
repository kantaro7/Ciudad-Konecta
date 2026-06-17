using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Konecta.Mercadeo.Models
{
    public class cTempInforVenta
    {

        public int cantidad { get; set; }
        public long precio { get; set; }
        public int tipo { get; set; }
        public string descripcion { get; set; }

    }

    public class cTempInfoVentas2
    {
        public List<cTempInforVenta> Datos { get; set; } 
    }
}