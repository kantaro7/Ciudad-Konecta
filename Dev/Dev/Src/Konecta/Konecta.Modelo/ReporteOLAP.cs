using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class ReporteOLAP
    {
        private int _intVariable = 0;

        public long CodReporte { get; set; }
        public long Codusuario { get; set; }
        public string NombreReporte { get; set; }
        public string DatosReporte { get; set; }

    }
}
