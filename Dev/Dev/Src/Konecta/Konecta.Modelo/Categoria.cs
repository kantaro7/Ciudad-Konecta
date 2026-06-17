using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Categoria
    {
        public long Codigo { get; set; }
        public string Descripcion { get; set; }
        public Categoria Padre { get; set; }
        public bool Hoja { get; set; }

       
    }
}
