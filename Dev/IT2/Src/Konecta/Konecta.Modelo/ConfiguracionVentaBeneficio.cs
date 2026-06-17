using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class ConfiguracionVentaBeneficio
    {
        public int Cod_Beneficio { get; set; }
        public int Cod_TipoEntrada { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public double Comision { get; set; }
        public string Descripcion{ get; set; }

        public List<TipoEntrada> TipoEntrada { get; set; }
    }

    public class ConfigListado {

        public List<ConfiguracionVentaBeneficio> ListaConfVentaBenef { get; set; }
    }
}
