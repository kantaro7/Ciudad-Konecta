using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Imagen
    {
        public long Codigo {get; set;}
        public string Nombre { get; set; }
        public byte[] ValorImagen { get; set; }
        public string Extension { get; set; }
        public string URL { get; set; }
    }
}
