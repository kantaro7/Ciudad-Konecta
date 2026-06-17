using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Evento
    {
        public long Codigo { get; set; }
        public TipoEvento Tipo { get; set; }
        public Contenido Contenido { get; set; }
        public DateTime Fecha { get; set; }
        public MedioDifusion MedioDifusion { get; set; }
    }
}
