using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class SolicitudConsultoria : CodigoDescripcion
    {

        public Empresa Empresa { get; set; }
        public Usuario Solicitante { get; set; }
        public Estatus Estatus { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime FechaProcesamiento { get; set; }

        #region EstatusSolicitud

        //Estatus de la solicitud
        public const long Creada = 23;
        public const long Actualizada = 24;
        public const long EnviadaAMercadeo = 25;
        public const long ProcesadaMercadeo = 26;
        public const long Rechazada = 27;

        #endregion EstatusSolicitud

    }
}
