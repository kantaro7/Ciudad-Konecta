using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Konecta.Modelo
{

    
    public class Beneficio
    {  
      
        public long Codigo { get; set; }
       
        public string Descripcion { get; set; }
        public string Titulo { get; set; }
        public int CantidadBeneficiados { get; set; }
        public Estatus Estatus { get; set; }
        public Empresa Empresa { get; set; }
        public Contenido Contenido { get; set; }
        public Regla Regla { get; set; }
        public Modelo.Usuario UsuarioCreador { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime FechaEvento { get; set; }
        public DateTime FechaInicio { get; set; }
        public long FechaCreacioUniversal { get; set; }
        public long FechaVencimientoUniversal { get; set; }
        public long FechaEventoUniversal { get; set; }
        public long FechaInicioUniversal { get; set; }
        public decimal KonectsAdicionales { get; set; }
        public TipoBeneficio TipoBeneficio {get; set;}
        public List<Konectado> Beneficiados { get; set; }
        public List<MedioDifusion> MediosDifusion { get; set; }
        public int CantidadDisponible { get; set; }
        public int MaximosIntentos { get; set; }
        public int Categoria { get; set; }
        public bool CompraDisponible { get; set; }
        public List<TipoEntrada> TipoEntrada { get; set; }
        public List<ConfiguracionVentaBeneficio> DatosTicketBeneficio { get; set; }
        public List<InformacionVenta> ventas { get; set; }
        public long IdSubdivision { get; set; }
        
        #region EstatusBeneficio

        //Estatus del beneficio
        public const long Activo = 5;
        public const long Cancelado = 14;
        public const long Finalizado = 15;
        public const long Enviado = 10;
        public const long Actualizado = 11;
        public const long Procesado = 12;
        public const long Rechazado = 13;
        

        #endregion EstatusBeneficio

    }
}
