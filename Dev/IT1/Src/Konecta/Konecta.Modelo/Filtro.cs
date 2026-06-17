using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Filtro
    {
        public int Cod_FiltroRegla { get; set; }
        public CampoFiltro Campo { get; set; }
        public string ValorInicial { get; set; }
        public string Condicion { get; set; }
	    public string ValorFinal { get; set; }
	    public string Des_FiltroRegla { get; set; }
    }
}
