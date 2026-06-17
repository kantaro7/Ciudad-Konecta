using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class PerfilAliado
    {
        public long Codigo { get; set; }
        public long CodigoEmpresa { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public ContactoAliado InformacionContacto { get; set; }
        public String URL { get; set; }
        public Sucursal Principal { get; set; }
        public long Categoria { get; set; }
        public bool Publicidad { get; set; }
        public Imagen img { get; set; }
        public long IdSubdivision { get; set; }
    }
}
