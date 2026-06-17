using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class ContactoAliado
    {
        public string Correo { get; set; }
        public string Facebook { get; set; }
        public string Instagram { get; set; }
        public string SitioWeb { get; set; }
        public List<string> Telefonos { get; set; }
        public string Twitter { get; set; }
    }
}
