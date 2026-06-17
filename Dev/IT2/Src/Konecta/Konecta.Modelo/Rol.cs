using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Rol
    {
        public long  Codigo { get; set; }
        public string Descripcion { get; set; }
        public TipoRol Tipo { get; set; }
        public List<Acciones> ListaAcciones { get; set; }
        public bool Activo { get; set; }
        public Empresa Compania { get; set; }
        public Territorio Territorio { get; set; }
        public enum roles { Mercadeo = 1, Socio = 2, Operador = 3 }
    }


    
}
