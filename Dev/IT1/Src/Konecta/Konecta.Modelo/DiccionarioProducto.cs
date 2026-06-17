using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class DiccionarioProducto:Diccionario
    {
        public string CodigoMarcaEmpresa {get; set;}
        public string CodigoCategoriaEmpresa { get; set; }
        public string ReferenciaEmpresa { get; set; }

    }
}
