using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Marca
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Profesion
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Ramo
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Ciudad
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }

        public double Longitud
        {
            get;
            set;
        }
        public double Latitud
        {
            set;
            get;
        }
    }

    public class TipoBeneficio
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }

        #region CodigosTiposBeneficios

        public const long Trivia = 6;
        public const long PostAsignacion = 7;
        public const long Articulo = 3;
        public const long Evento = 5;
        public const long Publicidad = 8;
        public const long Cupon = 4;
        public const long Producto = 9;

        #endregion CodigosTiposBeneficios
    }

    public class TipoCategoria
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }
    public class TipoServicio
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Nombre
        {
            get;
            set;
        }
    }
    public class Servicio
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Nombre
        {
            get;
            set;
        }
        public long Categoria
        {
            get;
            set;
        }
    }
    public class Banco
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Pais
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
        public int CodigoPlantilla { get; set; }
        public List<string> Des_PlantillaDivision { get; set; }
        public List<Estados> Estados { get; set; }
    }


    public class Estados
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }

        public List<Ciudad> Ciudades { get; set; }

    }
    public class DivisionTerritorial
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
        public long IdPais{ get; set; }
    }

    public class SubDivisionTerritorial
    {
        public SubDivisionTerritorial()
        {
            if (Division == null)
                Division = new DivisionTerritorial();
            if (Pais == null)
                Pais = new Pais();
        }
        public long Codigo
        {
            get;
            set;
        }
        public long Id_xTerritorio
        {
            get;
            set;
        }
        public long Id_Territorio
        {
            get;
            set;
        }
        public long CodKonectada { get; set; }

        public string Descripcion
        {
            get;
            set;
        }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public bool Konectada { get; set; }
        public Pais Pais { get; set; }
        public DivisionTerritorial Division { get; set; }

    }



    public class TipoEvento
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }

        #region Tipos de eventos

        //Revisar estos eventos con la BD
        public const long PromocionMercadeo = 2;
        public const long Login = 3;
        public const long NOmeGusta = 5;
        public const long MeGusta = 4;
        public const long Compartir = 6;
        public const long Leer = 7;
	    public const long RecordarContrasenia = 8;
        public const long InvitarAKonectarse = 9;
        public const long RegistroKonecta = 10;
        public const long LoginMobile = 11;

        #endregion Tipos de eventos
    }

    public class TipoRol
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class MedioDifusion
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
        public Contenido Contenido { get; set; }

        #region CodigosdeMedios
        public const int VirtualPrint = 1;
        public const int PaginaWeb = 4;
        public const int AplicacionMovil = 5;
        public const int Email = 6;
        public const int Facebook = 7;
        public const int Twitter = 8;
        public const int Gmail = 9;
        public const int Monolito = 10;
        public const int Trivia = 11;
        #endregion CodigosdeMedios
    }



    public class Acciones
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class TipoKonexion
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
        public bool GrupoFamiliar { get; set; }
    }
    public class CategoriaBeneficio
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }
    public class TokenCompra
    {
        public long CodigoKonectado
        {
            get;
            set;
        }
        public string CodigoToken
        {
            get;
            set;
        }
    }
    public class PublicidadAliado
    {
        public long CodEmpresa
        {
            get;
            set;
        }

        public long CodPerfil
        {
            get;
            set;
        }

        public string DesEmpresa
        {
            get;
            set;
        }

        public string URLImagen
        {
            get;
            set;
        }
    }
    public class RespuestaSecreta
    {
        public long CodPregunta
        {
            get;
            set;
        }
        public string DesPregunta
        {
            get;
            set;
        }
        public string Respuesta
        {
            get;
            set;
        }
    }
    public class Redes
    {
        public const int Konecta = 0;
        public const int Facebook = 1;
        public const int Google = 2;
        public const int Twitter = 3;
        public const int Instagram = 4;
    }
    public class ConfiguracionSubDivision
    {
        [Required(ErrorMessage = "Por favor seleccione una opción.")]
        public int Codigo { get; set; }
        public long CodPais { get; set; }
        public long CodDivision { get; set; }
        [Required]
        public long CodSubDivision { get; set; }
        public string Descripcion { get; set; }
    }
    public class Territorio
    {
        #region campos
        private List<SubDivisionTerritorial> _subdivisiones;
        #endregion

        public int Codigo { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
        public Pais Pais { get; set; }
        public List<SubDivisionTerritorial> Subdivisiones { get { return _subdivisiones; } set { _subdivisiones = value; } }

        public Territorio()
        {
            this._subdivisiones = new List<SubDivisionTerritorial>();
        }
    }
}
