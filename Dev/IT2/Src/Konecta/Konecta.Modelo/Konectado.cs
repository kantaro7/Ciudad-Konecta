using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Konectado
    {
        public long Codigo { get; set; }
        public string Alias { get; set; }
        public string NombreCompleto
        {
            get { return NombreUsuario + " " + Apellidos; }
        }
        public string NombreUsuario { get; set;  }
        public bool NombreActualizado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Nivel  { get;  set; }
        public List<BeneficioKonectado> Beneficios { get;  set; }        
        public Confirmacion Confirmacion { get; set; }
        public List<AutenticacionRS> OAUTHs {get; set; }
        public string NumeroDocumento { get; set; }
        public bool NumeroDocumentoActualizado { get; set; }
        public char Sexo  { get;  set; }
        public bool SexoActualizado { get; set; }
        public DateTime FechaNacimiento  { get;  set; }
        public long FechaNacimientoUniversal { get; set; }
        public bool FechaNacimientoActualizada { get; set; }
        public string Telefono  {  get;  set;  }
        public bool TelefonoActualizado { get; set; }
        public int NroHijos {  get;  set; }
        public bool NroHijosActualizado { get; set; }
        public EstadoCivil EstadoCivil { get;  set; }
        public bool EstadoCivilActualizado { get; set; }
        public CodigoDescripcion EstatusKonecta  { get; set; }
        public CodigoDescripcion Profesion { get; set; }
        public bool ProfesionActualizada { get; set; }
        public SeguridadKonectado DatosSeguridad { get; set; }
        public CodigoDescripcion PaisOrigen   { get; set; }
        public bool PaisOrigenActuaizado { get; set; }
        public string Apellidos  {get; set;}
        public bool ApellidosActualizado { get; set; }
        public string Correo  {  get; set;}
        public bool CorreoActualizado { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public List<Konexiones> MisKonexiones { get; set; }
        public List<Evento> MisEventos { get; set; }
        public Imagen MiImagen { get; set; }
        public CodigoDescripcion TerritorioActual { get; set; }

        #region EstatusKonectado

        //Estatus del beneficio
        public const long Confirmado = 2;
        public const long CompletoActivo = 3;
        public const long Inactivo = 4;
        public const long RegistroTemporal = 33;
        public const long RegistroEviado = 34;

        #endregion EstatusKonectado

        /* Propiedades por publicar
         * 
        List<GrupoFamiliar> MiGrupoFamiliar
        {
            get;
            set;
        }
        
        public Membresia MiMembresiaActual
        {
            get;
            set;
        }

        public List<Insignias> MisInsignias
        {
            get;
            set;
        }
        
        public Consumo Consumo
        {
            get;
            set;
        }

        public Konexiones Konexiones
        {
            get;
            set;
        }

        public Insignias Insignias
        {
            get;
            set;
        }

        public Membresia Membresia
        {
            get;
            set;
        }

        public PatronComportamiento PatronComportamiento
        {
            get;
            set;
        }

       
        public Ciudades CiudadResidencia
        {
            get;
            set;
        }

        
        public AutenticacionRS AutenticacionRS
        {
            get;
            set;
        }
        */

        //Clase Resumen para verificacion en CiudadKonecta
        public class Resumen
        {
            public string NombreCompleto
            {
                get { return NombreUsuario + " " + Apellidos; }
            }
            public string NombreUsuario { get; set; }
            public string Apellidos { get; set; }
            public string Correo { get; set; }
            public string URLImagen { get; set; }

            public static Resumen ResumirKonectado(Konectado kon)
            {
                if (kon == null)
                    return null;
                Resumen resumenKon = new Resumen()
                {
                    NombreUsuario = kon.NombreUsuario,
                    Apellidos = kon.Apellidos,
                    Correo = kon.Correo,
                    URLImagen = (kon.MiImagen != null) ? " " + kon.MiImagen.Codigo : null
                };
                return resumenKon;
            }
        }
    }


}

