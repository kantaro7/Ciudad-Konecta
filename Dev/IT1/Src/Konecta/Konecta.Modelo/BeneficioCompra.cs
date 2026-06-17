using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class BeneficioCompra
    {
        public List<InformacionVenta> InfoVenta { get; set; }
        public BeneficioMobile beneficio { get; set; }
    }
}
