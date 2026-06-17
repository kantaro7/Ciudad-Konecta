using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Producto
    {
        public long Codigo {get; set;}
        public CodigoDescripcion Marca {get; set;}
        public Categoria Categoria { get; set; }
        public string Descripcion {get; set;}
        public string Referencia { get; set; }
    }
}
