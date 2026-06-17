using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    
    {
        public List<Konecta.Modelo.Reportes> ObtenerListaReportes()
        {
            return AD.ObtenerListaReportes();
        }
        public List<Konecta.Modelo.Reportes> ObtenerPath(string nombre)
        {
            return AD.ObtenerPath(nombre);
        }
    }
}
