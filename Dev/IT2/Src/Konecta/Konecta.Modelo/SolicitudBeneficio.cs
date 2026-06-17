using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class SolicitudBeneficio
    {
        public long Codigo { get; set; }
        public Empresa Empresa { get; set; }
        public Regla Regla { get; set; }
        public Usuario Solicitante { get; set; }
        public long Operador{ get; set; }
        public TipoBeneficio TipoBeneficio { get; set; }
        public Estatus Estatus { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime FechaCreacion { get; set; }
        public MedioDifusion Medio { get; set; }

        public List<InformacionVenta> ventas { get; set; }

        public DateTime FechaEvento{ get; set; }
        public string Titulo { get; set; } 
        public string Descipcion { get; set; }
        public byte[] Imagen { get; set; }
        public decimal Konects { get; set; }
        public decimal KonectsAdicionales { get; set; }
        public int CantidadInicial { get; set; }
        public List<Konectado> Beneficiados { get; set; }

        public List<Konectado> lKonectado;

        public long IdSubdivision { get; set; } 

        public int Categoria { get; set; }
        public List<ConfiguracionVentaBeneficio> DatosTicketBeneficio { get; set; }
        #region EstatusSolicitud

        //Estatus de la solicitud
        public const long Creada = 10;
        public const long Actualizada = 11;
        public const long ProcesadaMercadeo = 12;
        public const long Rechazada = 13;

        #endregion EstatusSolicitud

    }
}
