using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Usuario
    {
        public long Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string UserName { get; set; }
        public string Clave { get; set; }
        public Imagen Imagen { get; set; }
        //public Konectado DatosKonectado { get; set; }
        public bool Activo { get; set; }
        public List<Rol> Roles { get; set; }
    }
}
