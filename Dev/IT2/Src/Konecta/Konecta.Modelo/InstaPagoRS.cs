using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class InstaPagoRS
    {
        public Boolean success { get; set; }
        public string message { get; set; }
        public string id { get; set; }
        public string code { get; set; }
        public string reference { get; set; }
        public string voucher { get; set; }
        public string ordernumber { get; set; }
        public string sequence { get; set; }
        public string approval { get; set; }
        public string lote { get; set; }
        public string responsecode { get; set; }
        public Boolean deferred { get; set; }
        public string datetime { get; set; }
        public string amount { get; set; }
        public Boolean enviado { get; set; }
        public Boolean recibido { get; set; }
    }
  
}
