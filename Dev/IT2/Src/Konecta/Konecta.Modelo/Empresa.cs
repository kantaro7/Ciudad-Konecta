using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Konecta.Modelo
{
    public class Empresa
    {
        [Required]
        public long Codigo { get; set; }
	    public CodigoDescripcion Ramo { get; set; }
	    public Usuario OperadorContacto { get; set; }
        [StringLength(50, ErrorMessage = "el nombre no debe tener mas de 50 caracteres.")]
	    public string Descripcion { get; set; }
        [RegularExpression ("([jJ]){1}-({8})(-{1})/", ErrorMessage="formato de rif invalido ejemplo j-123456778-0" )]
	    public string Rif { get; set; }
        [StringLength(50, ErrorMessage = "el nombre no debe tener mas de 50 caracteres.")]
        public string Direccion { get; set; }
        [RegularExpression("([0-9]{4})-([0-9]{7})/", ErrorMessage = "formato de telefono invalido ejemplo 0295-2970000")]
        public string Telefono { get; set; }
        public bool EsActiva { get; set; }
        //public string correo { get; set; }
        //public string sitioweb{get; set;}
        //public string twitter { get; set; }
        public string infempresa { get; set;}
        public bool guiaurbana { get; set; }
        public List<Sucursal> Sucursales { get; set; }
        public List<Beneficio> Beneficios { get; set; }
        public List<SolicitudBeneficio> Solicitudes { get; set; }
        public PerfilAliado MiPerfilAliado { get; set; }
        public long IdSubdivision { get; set; }

    }

}
