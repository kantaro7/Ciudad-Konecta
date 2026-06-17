using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Contenido
    {
        public long Codigo { get; set; }
	    public string Descripcion { get; set; }
        public decimal CantidadKonects { get; set; }
        public string URL { get; set; }
        public byte[] byImagen { get; set; }
        public Imagen imagen { get; set; }
    }
}
