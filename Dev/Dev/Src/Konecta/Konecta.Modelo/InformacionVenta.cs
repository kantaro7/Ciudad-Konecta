using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class InformacionVenta
    {
        public long CodBeneficio { get; set; }
        public long CodigoEntrada { get; set; }
        public string DescripcionEntrada { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public long Comision { get; set; }
        public List<string> ListaTickets { get; set; }
    }
}
