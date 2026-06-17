using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class BeneficioKonectadoMobile
    {
        public long Codigo { get; set; }
        public string CodigoBarra { get; set; }
        public BeneficioMobile Beneficio { get; set; }
        public Estatus Estatus { get; set; }
        public Evento Evento { get; set; }
        public bool Aplicado { get; set; }
        public DateTime FechaAplicado { get; set; }
        public int IntentosRestantes { get; set; }
    }
}
