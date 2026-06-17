using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Diccionario
    {
        public long Codigo { get; set; }
        public long CodigoKonecta { get; set; }
        public string CodigoEmpresa { get; set; }
        public Empresa Empresa { get; set; }
        public string DescripcionEmpresa { get; set; }
    }
}
