using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class BeneficioMobile
    {
        public long Codigo { get; set; }
        public string Titulo { get; set; }
		public string Descripcion { get; set; }
        public EmpresaMobile Empresa { get; set; }
        public long FechaVencimientoUniversal { get; set; }
        public long FechaInicioUniversal { get; set; }
        public long FechaEventoUniversal { get; set; }
        public TipoBeneficioMobile TipoBeneficio { get; set; }
        public MedioDifusionMobile MediosDifusion { get; set; }
        public int CantidadDisponible { get; set; }
        public int Categoria { get; set; }
        public bool CompraDisponible { get; set; }
        public long IdSubdivision { get; set; }


        public class EmpresaMobile {
		    public long Codigo { get; set; }
		    public long Categoria { get; set; }
            public string Nombre { get; set; }
	    }
        public class TipoBeneficioMobile {
			public long Codigo { get; set; }
			public string Descripcion { get; set; }
		}
        public class MedioDifusionMobile
        {
            public long Codigo { get; set; }
			public ContenidoMobile Contenido { get; set; }
        }
        public class ContenidoMobile{
			public long Codigo { get; set; }
			public string Descripcion { get; set; }
			public string URL { get; set; }
		}
    }
}
