using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class BeneficioKonectado
    {

        public long Codigo { get; set; }
        public string CodigoBarra { get; set; }
        public Beneficio Beneficio { get; set; }
        public SolicitudBeneficio Solicitud { get; set; }
        public Estatus Estatus { get; set; }
        public Evento Evento { get; set; }
        public bool Aplicado { get; set; }
        public DateTime FechaAplicado { get; set; }
        public int IntentosRestantes { get; set; }

        #region EstatusBeneficioKonectado

        //Estatus del beneficio
        public const long Emitido = 6;
        public const long Notificado = 7;
        public const long Utilizado = 8;
        public const long DispararCondicion = 21;
        public const long BeneficioK_Cancelado = 22;

        #endregion EstatusBeneficioKonectado

    }
}
