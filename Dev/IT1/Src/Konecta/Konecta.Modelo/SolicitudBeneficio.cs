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
        public Usuario Solicitante { get; set; }
        public TipoBeneficio TipoBeneficio { get; set; }
        public Estatus Estatus { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Titulo { get; set; } 
        public string Descipcion { get; set; }
        public byte[] Imagen { get; set; }
        public decimal Konects { get; set; }
        public int CantidadInicial { get; set; }

        public List<Konectado> lKonectado;

        public long IdSubdivision { get; set; } 

        #region EstatusSolicitud
        
        //Estatus de la solicitud
        public const long Creada = 10;
        public const long Actualizada = 11;
        public const long ProcesadaMercadeo = 12;
        public const long Rechazada = 13;

        #endregion EstatusSolicitud

    }
}
