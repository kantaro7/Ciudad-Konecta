using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class VoucherPG
    {
        public string Id { get; set; }
        public bool Confirmacion { get; set; }
        public string MensajeRespuesta { get; set; }
        public int CodigoRespuesta { get; set; }
        public long Referencia { get; set; }
        public string Comprobante { get; set; }
    }
}
