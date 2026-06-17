using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Regla
    {
         public long Codigo { get; set; }
	     public Usuario Operador { get; set; }
		 public DateTime Fecha  { get; set; }
         public string Descripcion { get; set; }
         public List<Filtro> Filtros { get; set; }
    }
}
