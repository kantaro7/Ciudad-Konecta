using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        
        svcAccesoDatos.AccesoDatosClient AD = new svcAccesoDatos.AccesoDatosClient();
        //Konecta.Modelo.Konectado K;
        /// <summary>
        /// Metodo para obtener Konectado al momento de logearse
        /// </summary>
        /// <param name="Correo"></param>
        /// <param name="Contrasenia"></param>
        /// <param name="ID_OAUTH"></param>
        /// <param name="LlenarListas"></param>
        /// <returns></returns>
        public Modelo.Konectado ObtenerKonectado(string Correo, string nDocumento, string Contrasenia, string ID_OAUTH = "", bool LlenarListas = false)
        {
            return new Modelo.Konectado();
            /*try
            {
                if (Correo != string.Empty && Contrasenia != string.Empty)
                {
                    K = AD.ObtenerKonectado(0, nDocumento, Correo);
                    if (K == null)
                    {
                        throw new Exception("Usuario no encontrado, por favor verifique.");
                    }
                    if (K.DatosSeguridad.Contrasenia != Public.EncriptarTexto(Contrasenia))
                    {
                        throw new Exception("Contraseña invalida, por favor verifique.");
                    }
                }
                if (ID_OAUTH != string.Empty)
                {
                    K = AD.ObtenerKonectadoID_OUATH(ID_OAUTH);
                    if (K != null)
                    {
                        throw new Exception("Usuario de Red Social no valido.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo Usuario Konectado."+ex.Message);
            }
                return K;
             */
        }

        /// <summary>
        /// Método para obtener Konectado, se busca en el orden en que se encuentran los parametros, Correo, ID_OAUTH, y CodigoKonectado
        /// </summary>
        /// <param name="Correo">Correo del usuario</param>
        /// <param name="ID_OAUTH">Id de la red social con la que se quiere conectar</param>
        /// <param name="CodigoKonectado">Codigo Inteno del usuario en Konecta</param>
        /// <returns></returns>
        public Modelo.Konectado ObtenerKonectado(string Correo, string nDocumento, string ID_OAUTH = "", long CodigoKonectado = 0)
        {
            //Konecta.Modelo.Konectado K;
            Konecta.Modelo.Konectado K = new Modelo.Konectado();
            try
            {
                if (Correo != string.Empty && Correo != null)
                {
                    K = AD.ObtenerKonectado(0, null, Correo);
                    //return K;
                }

                if (nDocumento != string.Empty && nDocumento != null)
                {
                    K = AD.ObtenerKonectado(0, nDocumento, null);
                    //return K;
                }

                if (CodigoKonectado > 0)
                {
                    K = AD.ObtenerKonectado(CodigoKonectado, null, null);
                    //return K;
                }
                if (K.Codigo != 0)
                {
                    K.DatosSeguridad = (K.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) ? 
                        AD.ObtenerDatosSeguridadKonectadoTemporal(K.Codigo) : AD.ObtenerDatosSeguridadKonectado(K.Codigo);
                }
                    
                else
                    K = null;

                return K;
                //return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo Konectado. /n" + ex.Message);
            }
        }

        public bool VerificarCorreoRegistrado(string Correo)
        {
            if (String.IsNullOrWhiteSpace(Correo))
                throw new Exception("Debe especificar un correo para verificar");

            return (AD.ObtenerKonectado(0, string.Empty, Correo) != null);
        }

        public Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectado(long CodigoKonectado)
        {
            Modelo.SeguridadKonectado secReturn = null;
            if (CodigoKonectado > 0)
                secReturn = AD.ObtenerDatosSeguridadKonectado(CodigoKonectado);

            return secReturn;

        }

        public Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectadoTemporal(long CodigoKonectado)
        {
            Modelo.SeguridadKonectado secReturn = null;
            if (CodigoKonectado > 0)
                secReturn = AD.ObtenerDatosSeguridadKonectadoTemporal(CodigoKonectado);

            return secReturn;

        }

        public List<Modelo.Pais> ObtenerUbicacionesDisponibles()
        {
            List<Modelo.Pais> ubicacionesDisponibles = AD.ObtenerUbicacionesDisponibles();
            if (ubicacionesDisponibles != null)
                return ubicacionesDisponibles;
            else
                throw new InvalidOperationException("No se obtuvieron ubicaciones disponibles");
        }

        public List<Modelo.CodigoDescripcion> ObtenerTerritoriosActivos()
        {
            List<Modelo.CodigoDescripcion> territoriosActivos = AD.obtenerTerritorio(0, true);
            if (territoriosActivos != null)
                return territoriosActivos;
            else
                throw new InvalidOperationException("No se obtuvieron territorios disponibles");
        }

        /// <summary>
        /// Metodo para loggear al konectado, a través de su correo y contraseña
        /// </summary>
        /// <param name="Correo"></param>
        /// <param name="Contrasenia"></param>
        /// <param name="PlataformaLogin">Especificar el medio de Difusion o plataforma desde donde se logea el usuario con el objeto MedioDifusion</param>
        /// <returns>Objeto KONECTADO</returns>
        //public Modelo.Konectado Login(string Usuario, string Contrasenia, long PlataformaLogin = Modelo.TipoEvento.LoginWeb)
        public Modelo.Konectado LoginKonectado(string Correo, string Contrasenia, Modelo.MedioDifusion PlataformaLogin)
        {

           
            Modelo.Konectado konRet = AD.ObtenerKonectado(0, null, Correo);
            if (konRet != null && konRet.Codigo != 0)
            {
                string cryptedPwd = Public.EncriptarTexto(Contrasenia);

                if (konRet.DatosSeguridad == null)
                {
                    if ((konRet.EstatusKonecta.Codigo == (Modelo.Konectado.RegistroTemporal)  || (konRet.EstatusKonecta.Codigo == Modelo.Konectado.RegistroEviado)))
                        konRet.DatosSeguridad = ObtenerDatosSeguridadKonectadoTemporal(konRet.Codigo); 
                    else if (konRet.EstatusKonecta.Codigo == Modelo.Konectado.CompletoActivo)
                        konRet.DatosSeguridad = ObtenerDatosSeguridadKonectado(konRet.Codigo);

                } 
                    

                string xs = Public.DesencriptaContrasenia(konRet.DatosSeguridad.Contrasenia);

                if (konRet.DatosSeguridad.Contrasenia != cryptedPwd)
                {
                    konRet = null;
                    throw new AccessViolationException("Contraseña inválida");
                }

            }
            else
                throw new KeyNotFoundException("El usuario no está registrado");


            Modelo.Evento loginEvent = new Modelo.Evento()
            {
                Fecha = DateTime.Now,
                Tipo = new Modelo.TipoEvento() { Codigo = 3, Descripcion = "Login" },
                MedioDifusion = PlataformaLogin
            };
            if ((konRet.EstatusKonecta.Codigo != (Modelo.Konectado.RegistroTemporal) && (konRet.EstatusKonecta.Codigo != Modelo.Konectado.RegistroEviado)))
                InsertarEventoKonectado(loginEvent, konRet);

            return konRet;

        }


        /// <summary>
        /// Metodo para insertar Usuario Konectado, la encriptacion de la contraseña se va a realizar dentro de este metodo.
        /// Las condiciones del Password son: Entre 8 y 15 caracteres, 2 letras, 2 números, 1 mayúscula, 1 minúscula
        /// </summary>
        /// <param name="NuevoKonectado"></param>
        /// <returns></returns>
        //public Modelo.Konectado InsertKonectado(Modelo.Konectado NuevoKonectado)
        public long RegistrarKonectado(Modelo.Konectado NuevoKonectado)
        {

            if (NuevoKonectado == null) throw new ArgumentNullException("Debe especificar el konectado");
            
            //if (NuevoKonectado.DatosSeguridad == null) throw new ArgumentNullException("Debe especificar los datos de seguridad");
            //if (NuevoKonectado.DatosSeguridad.Contrasenia == null || NuevoKonectado.DatosSeguridad.Contrasenia == string.Empty) throw new ArgumentNullException("Debe especificar la contraseña de seguridad");
            
            //NuevoKonectado.DatosSeguridad.Contrasenia = NuevoKonectado.DatosSeguridad.Contrasenia != string.Empty ? Public.EncriptarTexto(NuevoKonectado.DatosSeguridad.Contrasenia) : NuevoKonectado.DatosSeguridad.Contrasenia;
            string sPattern = @"^(?=(.*\d){1})(?=.*[a-z])(?=.*[A-Z]).{8,15}$";

            if (NuevoKonectado.DatosSeguridad != null)
            { 

                //Respuestas Secretas
                if (NuevoKonectado.DatosSeguridad.PreguntaSecreta == null)
                    NuevoKonectado.DatosSeguridad.PreguntaSecreta = new List<Modelo.RespuestaSecreta>();

                //if (Regex.IsMatch(NuevoKonectado.DatosSeguridad.Contrasenia, sPattern))
                if (NuevoKonectado.DatosSeguridad.Contrasenia.Trim().Length < 5)
                    throw new InvalidOperationException("El password debe tener al menos 6 caracteres");
                else
                    NuevoKonectado.DatosSeguridad.Contrasenia = Public.EncriptarTexto(NuevoKonectado.DatosSeguridad.Contrasenia);
            }
            else
            {
                NuevoKonectado.DatosSeguridad = new Modelo.SeguridadKonectado() {
                    Contrasenia = string.Empty,
                    PreguntaSecreta = new List<Modelo.RespuestaSecreta>()
                };
            }

            //Pais de Origen
            if (NuevoKonectado.PaisOrigen == null)
            { 
                NuevoKonectado.PaisOrigen = new Modelo.CodigoDescripcion();
                NuevoKonectado.PaisOrigen.Codigo = 0;
            }else
                if (NuevoKonectado.PaisOrigen.Codigo != 0)
                    NuevoKonectado.PaisOrigenActuaizado = true;

            //Ciudad de Residencia
            if (NuevoKonectado.TerritorioActual == null)
            {
                NuevoKonectado.TerritorioActual = new Modelo.CodigoDescripcion();
                NuevoKonectado.TerritorioActual.Codigo = 0;
            }else
                if (NuevoKonectado.TerritorioActual.Codigo != 0)
                    NuevoKonectado.PaisOrigenActuaizado = true;

            //Profesion
            if (NuevoKonectado.Profesion == null)
            {
                NuevoKonectado.Profesion = new Modelo.CodigoDescripcion();
                NuevoKonectado.Profesion.Codigo = 0;
            }else
                if (NuevoKonectado.Profesion.Codigo != 0)
                    NuevoKonectado.ProfesionActualizada = true;

            //Estado Civil
            if (NuevoKonectado.EstadoCivil == null)
            {
                NuevoKonectado.EstadoCivil = new Modelo.EstadoCivil();
                NuevoKonectado.EstadoCivil.Codigo = '\0';
            }else
                if (NuevoKonectado.EstadoCivil.Codigo != '\0')
                    NuevoKonectado.EstadoCivilActualizado = true;

            //NumeroDocumento
            if (NuevoKonectado.NumeroDocumento == null)
                NuevoKonectado.NumeroDocumento = string.Empty;
            if (NuevoKonectado.NumeroDocumento != string.Empty)
                NuevoKonectado.NumeroDocumentoActualizado = true;

            //Nombres
            if (NuevoKonectado.NombreUsuario == null)
                NuevoKonectado.NombreUsuario = string.Empty;
            if (NuevoKonectado.NombreUsuario != string.Empty)
                NuevoKonectado.NombreActualizado = true;

            //Apellidos
            if (NuevoKonectado.Apellidos == null)
                NuevoKonectado.Apellidos = string.Empty;
            if (NuevoKonectado.Apellidos != string.Empty)
                NuevoKonectado.ApellidosActualizado = true;

            //Fecha de Nacimiento
            if (NuevoKonectado.FechaNacimiento == DateTime.MinValue)
                NuevoKonectado.FechaNacimiento = DateTime.Parse(System.Data.SqlTypes.SqlDateTime.MinValue.ToString());
            else
               NuevoKonectado.FechaNacimientoActualizada = true;

            //Sexo
            if (NuevoKonectado.Sexo != '\0')
               NuevoKonectado.SexoActualizado = true;

            //Teléfono
            if (NuevoKonectado.Telefono == null)
                NuevoKonectado.Telefono = string.Empty;
            if (NuevoKonectado.Telefono != string.Empty)
                NuevoKonectado.TelefonoActualizado = true;

            //Número de hijos
            if (NuevoKonectado.NroHijos != null)
                NuevoKonectado.NroHijosActualizado = true;

            //Correo
            if (NuevoKonectado.Correo == null)
                NuevoKonectado.Correo = string.Empty;
            if (NuevoKonectado.Correo != string.Empty)
                NuevoKonectado.CorreoActualizado = true;

            //Pregunta Alias
            if (NuevoKonectado.Alias == null)
                NuevoKonectado.Alias = string.Empty;

           

            //Estatus
            if (NuevoKonectado.EstatusKonecta == null)
            { 
                NuevoKonectado.EstatusKonecta = new Modelo.CodigoDescripcion();
                NuevoKonectado.EstatusKonecta.Codigo = Modelo.Konectado.Confirmado;
            }
            


            //Konecta.Modelo.Konectado k = new Modelo.Konectado();
            try
            {
                //if (NuevoKonectado.DatosSeguridad!=null)
                //    NuevoKonectado.DatosSeguridad.Contrasenia = NuevoKonectado.DatosSeguridad.Contrasenia != string.Empty ? Public.EncriptarTexto(NuevoKonectado.DatosSeguridad.Contrasenia) : NuevoKonectado.DatosSeguridad.Contrasenia;

               
                NuevoKonectado.Codigo = AD.InsertarKonectado(NuevoKonectado);

            }
            catch (Exception ex)
            {                
                throw new Exception("Error Insertando Konectado"+ex.Message);
            }

            //return k;
            return NuevoKonectado.Codigo;
            
        }

        /// <summary>
        /// Author: Ervin La Rosa
        /// Fecha: 04/08/2016
        /// Descripcion: Inserta un Usuario de Ciudad Konecta en la tabla de usuarios temporales para su posterior activacion
        /// </summary>
        public string RegistroKonectado(Modelo.Konectado NuevoKonectado)
        {
            string tokenKonectadoTmp = string.Empty;

            if (NuevoKonectado == null) throw new ArgumentNullException("Debe especificar el konectado");

            if (String.IsNullOrWhiteSpace(NuevoKonectado.Correo)) throw new ArgumentNullException("Debe especificar un correo");

            if (String.IsNullOrWhiteSpace(NuevoKonectado.NombreUsuario)) throw new ArgumentNullException("Debe especificar un nombre de usuario");

            if (NuevoKonectado.DatosSeguridad == null || String.IsNullOrWhiteSpace(NuevoKonectado.DatosSeguridad.Contrasenia)) throw new ArgumentNullException("Debe especificar Datos de seguridad");

            if (NuevoKonectado.TerritorioActual == null || NuevoKonectado.TerritorioActual.Codigo <= 0)
            {
                NuevoKonectado.TerritorioActual = new Modelo.CodigoDescripcion() { Codigo = 1 };
            }

            if (NuevoKonectado.DatosSeguridad.Contrasenia.Trim().Length > 5)
            {
                string Contrasenia = Public.EncriptarTexto(NuevoKonectado.DatosSeguridad.Contrasenia);
                NuevoKonectado.DatosSeguridad.Contrasenia = Contrasenia;
            }
            else
                throw new InvalidOperationException("El password debe tener al menos 6 caracteres");
            
            try
            {
                tokenKonectadoTmp = AD.InsertarKonectadoTemporal(NuevoKonectado);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Insertando Konectado" + ex.Message);
            }
            
            return (!String.IsNullOrEmpty(tokenKonectadoTmp)) ? (tokenKonectadoTmp) : string.Empty;
            

        }
        /// <summary>
        /// Author: Ervin La Rosa
        /// Fecha: 04/08/2016
        /// Descripcion: Activa un Usuario de Ciudad Konecta que se encuentre en la tabla de usuarios temporales
        /// </summary>
        public bool ActivarKonectado(string tokenUsrTmp)
        {
            if (String.IsNullOrWhiteSpace(tokenUsrTmp))
                throw new Exception("Token Invalido");

            try
            {
               AD.ActivarKonectadoTemporal(tokenUsrTmp);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }

        public void LlenarAutenticacionesUsuario(Modelo.Konectado KonectadoConsultar)
        {
            //try
            //{

            //}
            //catch (Exception ex)
            //{

            //    throw new Exception("");
            //} 
            //throw new NotImplementedException();
        }

        public Modelo.AutenticacionRS InsertarAutenticacionRS(double CodigoUsuario, Modelo.AutenticacionRS Autenticacion)
        {
            try
            {
                
            }
            catch (Exception)
            {
                
                throw;
            }
            throw new NotImplementedException();
        }

        public void ActualizarDatosKonectado(Modelo.Konectado Konectado)
        {
            if (Konectado.Codigo == 0) throw new InvalidCastException("No se especifico el código del usuario");

            Modelo.Konectado KonectadoAnterior = AD.ObtenerKonectado(Konectado.Codigo, null, null);

            Konectado.PaisOrigenActuaizado = KonectadoAnterior.PaisOrigenActuaizado;
            if (Konectado.PaisOrigen == null)
                Konectado.PaisOrigen = KonectadoAnterior.PaisOrigen;
            else 
                if (KonectadoAnterior.PaisOrigen.Codigo != Konectado.PaisOrigen.Codigo)
                    Konectado.PaisOrigenActuaizado = true;

            if (Konectado.TerritorioActual == null || Konectado.TerritorioActual.Codigo == 0)
                Konectado.TerritorioActual = KonectadoAnterior.TerritorioActual;
            else
                if (KonectadoAnterior.TerritorioActual.Codigo != Konectado.TerritorioActual.Codigo)
                    Konectado.PaisOrigenActuaizado = true;

            KonectadoAnterior.ProfesionActualizada = KonectadoAnterior.ProfesionActualizada;
            if (Konectado.Profesion == null)
                Konectado.Profesion = KonectadoAnterior.Profesion;
            else
                if (KonectadoAnterior.Profesion.Codigo != Konectado.Profesion.Codigo)
                    Konectado.ProfesionActualizada = true;

            Konectado.EstadoCivilActualizado = KonectadoAnterior.EstadoCivilActualizado;
            if (Konectado.EstadoCivil == null)
                Konectado.EstadoCivil = KonectadoAnterior.EstadoCivil;
            else
                if (KonectadoAnterior.EstadoCivil.Codigo != Konectado.EstadoCivil.Codigo)
                    Konectado.EstadoCivilActualizado = true;

            Konectado.NumeroDocumentoActualizado = KonectadoAnterior.NumeroDocumentoActualizado;
            if (String.IsNullOrWhiteSpace(Konectado.NumeroDocumento))
                Konectado.NumeroDocumento = KonectadoAnterior.NumeroDocumento;
            else
                if (KonectadoAnterior.NumeroDocumento != Konectado.NumeroDocumento && Konectado.NumeroDocumento != string.Empty)
                    Konectado.NumeroDocumentoActualizado = true;

            Konectado.NombreActualizado = KonectadoAnterior.NombreActualizado;
            if (String.IsNullOrWhiteSpace(Konectado.NombreUsuario))
                Konectado.NombreUsuario = KonectadoAnterior.NombreUsuario;
            else
                if (KonectadoAnterior.NombreUsuario != Konectado.NombreUsuario && Konectado.NombreUsuario!= string.Empty)
                    Konectado.NombreActualizado = true;

            Konectado.ApellidosActualizado = KonectadoAnterior.ApellidosActualizado;
            if (String.IsNullOrWhiteSpace(Konectado.Apellidos))
                Konectado.Apellidos = KonectadoAnterior.Apellidos;
            else
                if (KonectadoAnterior.Apellidos != Konectado.Apellidos && (Konectado.Apellidos != string.Empty))
                    Konectado.ApellidosActualizado = true;

            Konectado.FechaNacimientoActualizada = KonectadoAnterior.FechaNacimientoActualizada;
            /*if ((DateTime.Parse(System.Data.SqlTypes.SqlDateTime.MinValue.ToString()) != Konectado.FechaNacimiento)
                && (Konectado.FechaNacimiento.ToString("yyyyMMdd") != DateTimeOffset.MinValue.ToString("yyyyMMdd")))*/
            if ((Konectado.FechaNacimiento.ToString("yyyyMMdd") == DateTimeOffset.MinValue.ToString("yyyyMMdd")))
                Konectado.FechaNacimiento = KonectadoAnterior.FechaNacimiento;
            else
                if (KonectadoAnterior.FechaNacimiento != Konectado.FechaNacimiento && (DateTime.Parse(System.Data.SqlTypes.SqlDateTime.MinValue.ToString()) != Konectado.FechaNacimiento))
                    Konectado.FechaNacimientoActualizada = true;

            Konectado.SexoActualizado = KonectadoAnterior.SexoActualizado;
            if (KonectadoAnterior.Sexo != Konectado.Sexo && Konectado.Sexo != '\0')
                Konectado.SexoActualizado = true;

            Konectado.TelefonoActualizado = KonectadoAnterior.TelefonoActualizado;
            if (String.IsNullOrWhiteSpace(Konectado.Telefono))
                Konectado.Telefono = KonectadoAnterior.Telefono;
            else
                if (KonectadoAnterior.Telefono != Konectado.Telefono && KonectadoAnterior.Telefono == string.Empty)
                    Konectado.TelefonoActualizado = true;

            Konectado.NroHijosActualizado = KonectadoAnterior.NroHijosActualizado;
            if (KonectadoAnterior.NroHijos != Konectado.NroHijos)
                Konectado.NroHijosActualizado = true;

            Konectado.CorreoActualizado = KonectadoAnterior.CorreoActualizado;
            if (String.IsNullOrWhiteSpace(Konectado.Correo))
                Konectado.Correo = KonectadoAnterior.Correo;
            else
                if (KonectadoAnterior.Correo != Konectado.Correo && Konectado.Correo != string.Empty)
                    Konectado.CorreoActualizado = true;

            if (Konectado.EstatusKonecta == null)
                Konectado.EstatusKonecta = KonectadoAnterior.EstatusKonecta;
                    
            try
            {
                AD.ActualizarKonectado(Konectado);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        //public Modelo.Konectado ActualizarKonectado(Modelo.Konectado KonectadoActualizar)
        //{
        //    //try
        //    //{
        //    //    AD.ActualizarKonectado(KonectadoActualizar);
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    throw new Exception("Error Actualizando Konectado"+ex.Message);
        //    //}
        //    return KonectadoActualizar;
        //}

        public Modelo.AutenticacionRS ActualizarAutenticacionRS(double CodigoUsuario, Modelo.AutenticacionRS AutenticacionRSActualizar)
        {
            try
            {
                
            }
            catch (Exception)
            {

                throw;
            }
            throw new NotImplementedException();
        }

        public List<Modelo.BeneficioKonectado> ObtenerBeneficios(Modelo.Konectado konectado, int codEmpresa, int CodMedioDifusion)
        {
            List<Modelo.BeneficioKonectado> myBenefits = new List<Modelo.BeneficioKonectado>();
            if(konectado != null)
                if(CodMedioDifusion != 0)
                    myBenefits = AD.ObtenerBeneficiosKonectado(konectado.Codigo, codEmpresa, CodMedioDifusion).ToList<Modelo.BeneficioKonectado>();
                else
                    myBenefits = AD.ObtenerBeneficiosKonectadoSinMedio(konectado.Codigo, codEmpresa).ToList<Modelo.BeneficioKonectado>();

            List<Modelo.MedioDifusion> medios = null;

            foreach (Modelo.BeneficioKonectado bk in myBenefits)
            {
                bk.Beneficio.Empresa.Sucursales = ObtenerSucursalesEmpresa((int)bk.Beneficio.Empresa.Codigo);

                medios = ObtenerMedioDifusionxBeneficio(bk.Beneficio.Codigo);

                if (medios.Count > 0)
                {
                    List<Modelo.MedioDifusion> lMdif = new List<Modelo.MedioDifusion>();

                    if (CodMedioDifusion == 0)
                    {
                        foreach (Modelo.MedioDifusion mdif in medios)
                        {
                            var md = from mds in medios
                                     where mds.Codigo == mdif.Codigo
                                     select mds;
                            lMdif.Add((Modelo.MedioDifusion)md.First());
                        }
                    }
                    else
                    {
                        var md = from mds in medios
                                 where mds.Codigo == CodMedioDifusion
                                 select mds;

                        lMdif.Add((Modelo.MedioDifusion)md.First());

                    }


                    if(bk.Beneficio.MediosDifusion == null)
                        bk.Beneficio.MediosDifusion = new List<Modelo.MedioDifusion>();

                    bk.Beneficio.MediosDifusion = lMdif;
                    //bk.Beneficio.MediosDifusion.Add((Modelo.MedioDifusion)md.First());

                }
            }

            return myBenefits;

        }

        public List<Modelo.BeneficioKonectado> ObtenerBeneficiosVP(Modelo.Konectado konectado, int codEmpresa, int CodMedioDifusion)
        {
            List<Modelo.BeneficioKonectado> myBenefits = new List<Modelo.BeneficioKonectado>();
            if (konectado != null)
                if (CodMedioDifusion != 0)
                    myBenefits = AD.ObtenerBeneficiosKonectado(konectado.Codigo, codEmpresa, CodMedioDifusion).ToList<Modelo.BeneficioKonectado>();
                //else
                //    myBenefits = AD.ObtenerBeneficiosKonectadoSinMedio(konectado.Codigo, codEmpresa).ToList<Modelo.BeneficioKonectado>();

            List<Modelo.MedioDifusion> medios = null;

            foreach (Modelo.BeneficioKonectado bk in myBenefits)
            {
                bk.Beneficio.Empresa.Sucursales = ObtenerSucursalesEmpresa((int)bk.Beneficio.Empresa.Codigo);

                medios = ObtenerMedioDifusionxBeneficioVP(bk.Beneficio.Codigo);

                if (medios.Count > 0)
                {
                    List<Modelo.MedioDifusion> lMdif = new List<Modelo.MedioDifusion>();

                    if (CodMedioDifusion == 0)
                    {
                        foreach (Modelo.MedioDifusion mdif in medios)
                        {
                            var md = from mds in medios
                                     where mds.Codigo == mdif.Codigo
                                     select mds;
                            lMdif.Add((Modelo.MedioDifusion)md.First());
                        }
                    }
                    else
                    {
                        var md = from mds in medios
                                 where mds.Codigo == CodMedioDifusion
                                 select mds;

                        lMdif.Add((Modelo.MedioDifusion)md.First());

                    }


                    if (bk.Beneficio.MediosDifusion == null)
                        bk.Beneficio.MediosDifusion = new List<Modelo.MedioDifusion>();

                    bk.Beneficio.MediosDifusion = lMdif;
                    //bk.Beneficio.MediosDifusion.Add((Modelo.MedioDifusion)md.First());

                }
            }

            return myBenefits;

        }

        public List<Modelo.BeneficioKonectado> ObtenerBeneficioKonectadoDeFavorito(long codKonectado)
        {

            List<Modelo.BeneficioKonectado> lRet = null;

            if (codKonectado != 0)
                lRet = AD.ObtenerBeneficioKonectadoFavorito(codKonectado);

            return lRet;

        }
        public List<Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodKonectado, int pTipoBeneficio = 0)
        {
            if (pCodKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            List<Modelo.BeneficioCompra> itemsCarrito = AD.ObtenerItemsCarritoCompraKonectado(pCodKonectado, pTipoBeneficio);
            return itemsCarrito;
        }
        public long InsertarItemCarritoCompraKonectado(Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            if (pCodKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            if (pVenta == null || pVenta.CodBeneficio <= 0)
                throw new Exception("Informacion incorrecta");

            List<Modelo.BeneficioCompra> itemsCarrito = ObtenerItemsCarritoCompraKonectado(pCodKonectado);

            if (itemsCarrito.Exists(x => x.beneficio.Codigo == pVenta.CodBeneficio))
                throw new InvalidOperationException("Ya lo tienes en tu carrito de compras");

            return AD.InsertarItemCarritoCompra(pVenta, pCodKonectado);
        }
        public void ActualizarItemCarritoCompraKonectado(Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            if (pCodKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            if (pVenta == null || pVenta.CodBeneficio < 0)
                throw new Exception("Informacion de beneficio incorrecta");

            List<Modelo.BeneficioCompra> itemsCarrito = ObtenerItemsCarritoCompraKonectado(pCodKonectado);

            if (!itemsCarrito.Exists(x => x.beneficio.Codigo == pVenta.CodBeneficio))
                throw new InvalidOperationException("El beneficio especificado no existe en tu carrito de compras");

            if (pVenta.Cantidad == 0)
            {
                AD.EliminarItemCarritoCompra(pVenta, pCodKonectado);
            }
            else
            {
                AD.ActualizarItemCarritoCompra(pVenta, pCodKonectado);
            }
        }
        public List<Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodigoKonectado, string pToken)
        {
            long CodigoDetalleCompra = 0;
            if (pCodigoKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            if (pToken == null)
                throw new Exception("Codigo Token Incorrecto");
            if (pToken != string.Empty)
                CodigoDetalleCompra = AD.ObtenerDetalleCompraxToken(pToken, false);

            if (CodigoDetalleCompra < 0)
                throw new InvalidOperationException("No hay Compras asociadas a ese token");

            List<Modelo.BeneficioCompra> beneficioCompras = AD.ObtenerComprasKonectado(pCodigoKonectado, CodigoDetalleCompra, 1);
            return beneficioCompras;
        }
        public List<string> ObtenerVouchersCompraKonectadoxbeneficio(long pCodigoKonectado, long pCodigoBeneficio, long pCodigoTipoEntrada){
            if (pCodigoKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            if (pCodigoBeneficio <= 0)
                throw new Exception("CodigoBeneficio Token Incorrecto");
            if (pCodigoTipoEntrada <= 0)
                throw new Exception("CodigoTipoEntrada Token Incorrecto");

            return AD.ObtenerVouchersCompraKonectadoxBeneficio(pCodigoKonectado, pCodigoBeneficio, pCodigoTipoEntrada);
        }
        public List<Modelo.BeneficioCompra> ObtenerCompraPendiente(long pCodigoKonectado, string pToken)
        {
            long CodigoDetalleCompra = 0;
            if (pCodigoKonectado <= 0)
                throw new Exception("CodigoKonectado Incorrecto");
            if (pToken == null || pToken.Equals(string.Empty))
                throw new Exception("Codigo Token Incorrecto");
            
            CodigoDetalleCompra = AD.ObtenerDetalleCompraxToken(pToken, true);

            if (CodigoDetalleCompra < 0)
                throw new InvalidOperationException("No hay Compras asociadas a ese token");


            List<Modelo.BeneficioCompra> beneficioCompras = AD.ObtenerComprasKonectado(pCodigoKonectado, CodigoDetalleCompra, 0);
            return beneficioCompras;
        }
        public Modelo.Contenido InsertarContenido(Modelo.Contenido contenidoNuevo)
        {
            if (contenidoNuevo == null)
                throw new ArgumentNullException("Debe especificar el CONTENIDO");

            contenidoNuevo.Codigo = AD.InsertarContenido(contenidoNuevo);
            return contenidoNuevo;
        }

        /// <summary>
        /// Inserta o asigna un beneficio a un konectado
        /// </summary>
        /// <param name="benkonNuevo">Objeto BeneficioKonectado</param>
        /// <param name="NumeroDocumento">Numero de cedula del konectado</param>
        /// <returns>Objeto beneficio konectado con los campos CodigoBarra y CODIGO asignado</returns>
        public Modelo.BeneficioKonectado InsertarBeneficioKonectado(Modelo.BeneficioKonectado benkonNuevo, long CodigoKonectado, long TipoBeneficio = 0)
        {
            if (benkonNuevo == null)
                throw new ArgumentNullException("Debe especificar el CONTENIDO");

            if (TipoBeneficio == Modelo.TipoBeneficio.PostAsignacion)
            {
                Modelo.BeneficioKonectado aux = AD.ObtenerBeneficiosKonectadoxAsignar(benkonNuevo.Beneficio.Codigo);
                if (aux == null)
                    throw new Exception("No existen beneficios disponibles");
                else
                    benkonNuevo.Codigo = aux.Codigo;// ObtenerSiguienteBeneficioPostAsignacion(CodigoBeneficio);
                AD.ActualizarBeneficioKonectadoPostAsignacion(CodigoKonectado, benkonNuevo.Codigo);
            }
            else
            {
                //benkonNuevo.Codigo = AD.InsertarBeneficioKonectado(benkonNuevo, benkonNuevo.Beneficio.Codigo, CodigoConectado);
                List<string> codigos = new List<string>();
                codigos.Add(CodigoKonectado.ToString());

                benkonNuevo.Codigo = AD.InsertarBeneficioKonectado(benkonNuevo, benkonNuevo.Beneficio.Codigo, codigos);
            }

               
                


            benkonNuevo.CodigoBarra = "BK-" + benkonNuevo.Codigo.ToString().PadLeft(10, '0');
            return benkonNuevo;

        }


        public long InsertarBeneficioKonectado(long CodigoBeneficio, long CodigoKonectado, string barracodigo = "", long TipoBeneficio = 0)
        { 
            Modelo.BeneficioKonectado benkonNuevo = new Modelo.BeneficioKonectado()
            {
                Beneficio = new Modelo.Beneficio() { Codigo = CodigoBeneficio },
                CodigoBarra = barracodigo,
                Aplicado = false,
                Estatus = new Modelo.Estatus() { Codigo = Modelo.BeneficioKonectado.Emitido },
                Evento = new Modelo.Evento() { Tipo = new Modelo.TipoEvento() { Codigo = Modelo.TipoEvento.PromocionMercadeo } },
                
                IntentosRestantes = 0
            };

            if (TipoBeneficio == Modelo.TipoBeneficio.PostAsignacion)
            {
                benkonNuevo.Codigo = AD.ObtenerBeneficiosKonectadoxAsignar(CodigoBeneficio).Codigo;// ObtenerSiguienteBeneficioPostAsignacion(CodigoBeneficio);
                AD.ActualizarBeneficioKonectadoPostAsignacion(CodigoKonectado, benkonNuevo.Codigo); 
            }
            else
            {
                List<string> codigos = new List<string>();
                codigos.Add(CodigoKonectado.ToString());
                //benkonNuevo.Codigo = AD.InsertarBeneficioKonectado(benkonNuevo, benkonNuevo.Beneficio.Codigo, CodigoConectado);
                benkonNuevo.Codigo = AD.InsertarBeneficioKonectado(benkonNuevo, benkonNuevo.Beneficio.Codigo, codigos);
            }
                
            return benkonNuevo.Codigo;

        }

        public void InsertarTokenGCM(long pCodigoUsuario, string pTokenGCM)
        {
            try
            {
                AD.InsertarTokenGCMUsuario(pCodigoUsuario, pTokenGCM);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        //CAMBIAR AL ARCHIVO BENEFICIO

        public bool EliminarBeneficioFavorito(long codBeneficio, long codKonectado, bool SumarDisponibilidad)
        {
            if (codBeneficio == 0) throw new Exception("Especifique el Beneficio");
            if (codKonectado == 0) throw new Exception("Especifique el Konectado");
            try
            {
                return AD.EliminarBeneficioFavorito(codBeneficio, codKonectado, SumarDisponibilidad);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public bool EnviarCorreoBienvenida(Modelo.Konectado pKonectado)
        {
            /** Aqui se envía el correo de Bienvenida al Usuario de la AppMovil
                 * **/
            string correo = pKonectado.Correo;
            string asunto = string.Empty;
            string contenidoHTML = string.Empty;
            asunto = "Bienvenido a Ciudad Konecta";
            contenidoHTML = "<body lang=ES-VE link=blue vlink='#954F72' style='tab-interval:35.4pt'> "
                            + " <div class=WordSection1> "
                            + " <p class=MsoNormal>Bienvenid@ <b style='mso-bidi-font-weight:normal'>" + pKonectado.NombreCompleto
                            + " </b>  a Ciudad Konecta, " 
                            + " <b style='mso-bidi-font-weight: "
                            + " normal'>lo que te gusta, te encuentra.</b></p> <br> "
                            + "<p class=MsoNormal>Su registro en la aplicación fue exitoso. </p>"
                            + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                            //+ " <p class=MsoNormal>Si usted no ha realizado esta operación  "
                            //+ " por favor comuníquese con nuestros operadores al (0295)2652169.</p> "
                            + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                            + " <p class=MsoNormal><b style='mso-bidi-font-weight:normal'><span "
                            + " style='font-size:10.0pt;line-height:107%'>La información contenida en este "
                            + " correo es confidencial. Si usted recibió este correo "
                            + " por error, por favor elimínelo, así como cualquier copia guardada en su "
                            + " sistema y notifique inmediatamente a <a "
                            + " href=mailto:soporte@ciudadkonecta.com><ahref='mailto:soporte@ciudadkonecta.com'>soporte@ciudadkonecta.com</a>.<o:p></o:p></span></b></p> "
                            + " <p class=MsoNormal>Esta es una cuenta de correo no monitoreada. Por favor, no "
                            + " responda ni reenvíe mensajes a esta cuenta.</p> "
                            + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                            + " </div> "
                            + " </body>";

            AD.EnviarCorreo(correo, asunto, contenidoHTML);
            /**
             * fin de envío de Correo a nuevo usuario.
             * **/

            return true;
        }
        
        public bool EnviarCorreoActivacion(Modelo.Konectado pKonectadoTmp, string tokenUsuarioTmp)
        {
            string correo = pKonectadoTmp.Correo;
            //string linkActivacion = "http://mercadeo.konecta.com.ve/calidad/Usuario/Activar?token=" + tokenUsuarioTmp;
            string linkActivacion = "http://mercadeo.konecta.com.ve/konecta/Usuario/Activar?token=" + tokenUsuarioTmp;
            string asunto = "Activar Cuenta CiudadKonecta";
            string contenido = "<body lang=ES-VE link=blue vlink='#954F72' style='tab-interval:35.4pt'> "
                + "<p class=MsoNormal> " +
                "Estimado(a) " + pKonectadoTmp.NombreCompleto + ": " +
                "<br/> <br/>" +
                "Muchas gracias por registrarse en Ciudad Konecta. " +
                "Su cuenta ha sido creada, pero para poder utilizar la " +
                "aplicación y disfrutar de todos los beneficios de la misma " +
                "es necesario confirmes tu correo siguiendo el siguiente link " +
                "<a href="+ linkActivacion + ">Activar Cuenta Ciudad Konecta</a>.<o:p></o:p> " +
                "<br/> <br/>" +
                "Link de Activación: " + "<a href=" + linkActivacion + ">"+linkActivacion+ "</a>" +
                "<br/> <br/>" +
                "Si ya ingreso en la aplicación, quizas sea necesario cerrar sesión y volver a ingresar una vez active su para actualizar los cambios." +
                "<br/> <br/>" +
                "Le invitamos a disfrutar Ciudad Konecta. " +
                "<br/> <br/>" +
                "Atentamente," +
                "<br/>" +
                "El equipo de Ciudad Konecta - Norkut"+
                 "</p> "+
                 " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                            + " <p class=MsoNormal><b style='mso-bidi-font-weight:normal'><span "
                            + " style='font-size:10.0pt;line-height:107%'>La información contenida en este "
                            + " correo es confidencial. Si usted recibió este correo "
                            + " por error, por favor elimínelo, así como cualquier copia guardada en su "
                            + " sistema y notifique inmediatamente a <a "
                            + " href=mailto:soporte@ciudadkonecta.com><ahref='mailto:soporte@ciudadkonecta.com'>soporte@ciudadkonecta.com</a>.<o:p></o:p></span></b></p> "
                            + " <p class=MsoNormal>Esta es una cuenta de correo no monitoreada. Por favor, no "
                            + " responda ni reenvíe mensajes a esta cuenta.</p> "
                            + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> " +
                 "</body>";
            AD.EnviarCorreo(correo, asunto, contenido);
            return true;
        }
    }
}
