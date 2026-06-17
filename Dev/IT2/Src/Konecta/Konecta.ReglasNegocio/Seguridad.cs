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

        public Modelo.Usuario ObtenerUsuarioOperador(long CodigoUsuario, string NombreUsuario = "", string Correo = "", string cedula = "")
        {

            Modelo.Usuario usrRet = AD.ObtenerOperador(CodigoUsuario, NombreUsuario, Correo, cedula);

            return usrRet;

        }

        public Modelo.Usuario ObtenerUsuarioSocio(long CodigoUsuario, string NombreUsuario = "", string Correo = "", string cedula = "")
        {

            Modelo.Usuario usrRet = AD.ObtenerSocio(CodigoUsuario, Correo, NombreUsuario, cedula);

            return usrRet;

        }

        public Modelo.Usuario LoginUser(string Usuario, string Contrasenia)
        {
            string cryptedPwd = Public.EncriptarTexto(Contrasenia);

            Modelo.Usuario user = AD.LoginUsuario(Usuario, cryptedPwd);

           

            if (user == null)
                throw new AccessViolationException("El usuario o contraseña son inválidos");          

            if (!user.Activo)
                throw new TypeAccessException("Usuario INACTIVO");

            return user;

        }

        /// <summary>
        /// Para actualizar la contraseña del usuario.
        /// Las condiciones del Password son: Entre 8 y 15 caracteres, 2 letras, 2 números, 1 mayúscula, 1 minúscula
        /// </summary>
        /// <param name="user"></param>
        /// <param name="ContraseniaNueva"></param>
        /// <returns></returns>
        public bool CambiarContrasenia(Modelo.Usuario user, string ContraseniaNueva, string ContraseniaActual)
        {
  
            string criptedPWD = Public.EncriptarTexto(ContraseniaNueva);
            string criptedActualPwd = Public.EncriptarTexto(ContraseniaActual);
            
            if (user == null) throw new ArgumentNullException("Debe especificar el usuario");
            if (!user.Clave.Equals(criptedActualPwd)) throw new AccessViolationException("La contraseña actual no coincide");
            if (user.Clave.Equals(criptedPWD)) throw new InvalidOperationException("Las contraseñas no pueden ser iguales");
           
            bool respuesta = false;

            string sPattern = @"^(?=(.*\d){1})(?=.*[a-z])(?=.*[A-Z]).{8,15}$";
            
            //if (Regex.IsMatch(ContraseniaNueva, sPattern))
            if(ContraseniaNueva.Trim().Length > 5)
                respuesta = AD.ActualizarContraseniaOperador(user, criptedPWD);
            else
                throw new InvalidOperationException("La contraseña debe tener al menos 6 caracteres");
            return respuesta;
            
           
        }

        public List<Modelo.Rol> ObtenerListaRoles(string NombreRol = "")
        {
            List<Modelo.Rol> lstRol = AD.ObtenerRol(0, NombreRol);

            return lstRol;

        }

        public Modelo.Rol ObtenerRolPorCodigo(long CodigoRol)
        {
            if(CodigoRol == 0)
                throw new InvalidCastException("Debe especificar el código del Rol");

            List<Modelo.Rol> lstRol = AD.ObtenerRol(CodigoRol, "");

            if (lstRol.Count == 1)
                return lstRol[0];
            else
                throw new NotFiniteNumberException("Más de una coincidencia");

        }

        public List<Modelo.Acciones> ObtenerAcciones(long CodigoRol = 0)
        {
            try
            {  
                List<Modelo.Acciones> lstRet = new List<Modelo.Acciones>();

                if (CodigoRol == 0)
                    lstRet = AD.ObtenerAccion(0, "");
                else
                    lstRet = AD.ObtenerAccionesRol(CodigoRol);

                return lstRet;

            }
            catch (Exception ex)
            {
                throw new Exception("Error obteniendo lista de acciones", ex);
            }
        }

        public Modelo.Usuario InsertarusuarioApp(Modelo.Usuario usuarioNuevo)
        {

            if (usuarioNuevo == null)
                throw new Exception("Debe especificar el usuario a ingresar");
            usuarioNuevo.Clave = Public.EncriptarTexto(usuarioNuevo.Clave);
            usuarioNuevo.Codigo = AD.InsertarOperador(usuarioNuevo);
            return usuarioNuevo;
            
        }

        public Modelo.Usuario InsertarSocio(Modelo.Usuario usuarioNuevo, int Territorio)
        {

            if (usuarioNuevo == null)
                throw new Exception("Debe especificar el usuario a ingresar");

            usuarioNuevo.Clave = Public.EncriptarTexto(usuarioNuevo.Clave);

            usuarioNuevo.Codigo = AD.InsertarSocio(usuarioNuevo, Territorio);
            return usuarioNuevo;

        }


        public Modelo.Rol InsertarRol(Modelo.Rol rolNuevo)
        {
            if (rolNuevo == null)
                throw new Exception("Debe especificar el ROL a ingresar");

            rolNuevo.Codigo = AD.InsertarRol(rolNuevo);
            return rolNuevo;
        }

        public Modelo.TipoRol InsertTipoRol(Modelo.TipoRol tipoRol)
        {
            if (tipoRol == null)
                throw new Exception("Debe especificar el TIPO DE ROL a ingresar");

            tipoRol.Codigo = AD.InsertarTipoRol(tipoRol);
            return tipoRol;
        }

        public List<Modelo.Rol> ObtenerRolesUsuario(long CodigoUsuario, long CodEmpresa)
        {
            if (CodigoUsuario == 0)
                throw new InvalidCastException("Debe especificar el codigo del operador para obtener sus roles");

            Modelo.Rol listItem = AD.ObtenerRolOperadorEmpresa(CodigoUsuario, CodEmpresa);

            List<Modelo.Rol> list = new List<Modelo.Rol>();
            list.Add(listItem);
            return list;

        }

        public List<Modelo.Usuario> ObtenerUsuariosDelRol(long CodigoRol)
        {
            throw new NotImplementedException();
        }

        public bool AsignarRolUsuario(long CodigoUsuario, long CodigoRol, long CodEmpresa)
        {
            if (CodigoUsuario == 0) throw new InvalidCastException("No se especifico el código del usuario");

            Modelo.Rol myRol = ObtenerRolPorCodigo(CodigoRol);

            if (myRol == null) throw new InvalidCastException("El codigo del rol no se encuentra en la base de datos");

            try
            {
                List<Modelo.Rol> roleList = new List<Modelo.Rol>();
                roleList.Add(myRol);
                AD.InsertarRolesOperador(CodigoUsuario, CodEmpresa, roleList);

                return true;

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo asignar el rol al operador", ex);
            }

        }

        public bool EliminarRolUsuario(long CodigoUsuario, long CodigoRol, long CodCompania)
        {
            if (CodigoUsuario == 0) throw new InvalidCastException("No se especifico el código del usuario");

            Modelo.Rol myRol = ObtenerRolPorCodigo(CodigoRol);

            if (myRol == null) throw new InvalidCastException("El codigo del rol no se encuentra en la base de datos");
            try
            {
                AD.EliminarRolUsuarioCompania(CodigoUsuario, CodCompania, myRol);

                return true;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("No se pudo eliminar el rol del operador", ex);
            }
        }

        public bool InactivarRol(long CodigoRol)
        {
            return true;
        }

        public List<Modelo.Usuario> ObtenerUsuariosRol(Modelo.Rol rolBuscar)
        {
            return new List<Modelo.Usuario>();
        }

        public Modelo.Acciones InsertarAccion(Modelo.Acciones accion)
        {
            return accion;
        }

        public bool AsignarAccionARol(Modelo.Acciones accion, Modelo.Rol rol)
        {
            try
            {
                AD.InsertarAccionRol(accion.Codigo, rol.Codigo);
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo asignar la accion al Rol", ex);
            }
        }


        public bool ValidarCodigoVerificacion(long Cod_Konectado, string CodigoVerificacion)
        {

            if (Cod_Konectado == 0) throw new InvalidCastException("No se especifico el código del usuario");

            if (CodigoVerificacion == string.Empty) throw new InvalidCastException("No especificó el código de verificación");
            try
            {
                string CodigoBD = AD.ObtenerCodigoVerificacion(Cod_Konectado);
                
                string cryptedCodigo = Public.EncriptarTexto(CodigoVerificacion);

                if (CodigoBD != cryptedCodigo)
                        return true;
                
                return false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo eliminar el rol del operador", ex);
            }
        }


        public bool ValidarContraseniaKonectado(Modelo.Konectado Konectado, string Valor)
        {

            if (Konectado == null) throw new InvalidCastException("No se especifico el código del usuario");

            if (Konectado.DatosSeguridad == null)
                Konectado.DatosSeguridad = Konectado.DatosSeguridad = (Konectado.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) ?
                        AD.ObtenerDatosSeguridadKonectadoTemporal(Konectado.Codigo) : AD.ObtenerDatosSeguridadKonectado(Konectado.Codigo);

            if (Valor == string.Empty) throw new InvalidCastException("No especificó la contraseña a validar");
            try
            {
                string cryptedCodigo = Public.EncriptarTexto(Valor);

                if (Konectado.DatosSeguridad.Contrasenia == cryptedCodigo)
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public long ValidarRespuestaSecretaKonectado(string pCorreo, int pCodPregunta, string pValorRespuesta)
        {
            if (String.IsNullOrWhiteSpace(pCorreo)) throw new NullReferenceException("No se especifico el Correo Electronico");

            if (pCodPregunta <= 0) throw new NullReferenceException("No se especifico la pregunta Secreta");

            if (String.IsNullOrWhiteSpace(pValorRespuesta)) throw new NullReferenceException("No se especifico la respuesta secreta");

            Modelo.Konectado kon = AD.ObtenerKonectado(0, string.Empty, pCorreo);

            if (kon == null) throw new NullReferenceException("No se encontro el konectado");

            pValorRespuesta = Public.EncriptarTexto(pValorRespuesta);

            try
            {
                if (AD.ValidarRespuestaSecretaKonectado(kon.Codigo, pCodPregunta, pValorRespuesta))
                    return kon.Codigo;
                else
                    return 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ValidarCorreoAfiliado(string Correo)
        {

            if (Correo == string.Empty) throw new InvalidCastException("No especificó el correo a validar");
            try
            {
                if (ObtenerKonectado(Correo, string.Empty).Codigo != 0)
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool CambiarContraseniaKonectado(Modelo.Konectado Konectado, string ContraseniaNueva, string ContraseniaActual)
        {
            if (Konectado == null) throw new ArgumentNullException("Debe especificar el konectado");

            if (Konectado.DatosSeguridad == null)
                Konectado.DatosSeguridad = Konectado.DatosSeguridad = (Konectado.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) ?
                        AD.ObtenerDatosSeguridadKonectadoTemporal(Konectado.Codigo) : AD.ObtenerDatosSeguridadKonectado(Konectado.Codigo);

            string ContraseniaNuevaEncryp = Public.EncriptarTexto(ContraseniaNueva);
            string ContraseniaActualEncryp = Public.EncriptarTexto(ContraseniaActual);



            if (!Konectado.DatosSeguridad.Contrasenia.Equals(ContraseniaActualEncryp)) throw new AccessViolationException("La contraseña actual no es correcta");
            if (Konectado.DatosSeguridad.Contrasenia.Equals(ContraseniaNuevaEncryp)) throw new InvalidOperationException("Las contraseñas no pueden ser iguales");

            bool respuesta = false;

            string sPattern = "(?!^[0-9]*$)(?!^[a-z]*$)(?!^[A-Z]*$)^(.{8,15})$";

            //if (Regex.IsMatch(ContraseniaNueva, sPattern))
            if(ContraseniaNueva.Trim().Length > 5)
            {
                Konectado.DatosSeguridad.Contrasenia = ContraseniaNuevaEncryp;
                AD.ActualizarContraseniaKonectado(Konectado);
                respuesta = true;
            }
            else
                throw new InvalidOperationException("El password debe tener al menos 6 caracteres");

            return respuesta;
        }


        public bool CambiarContraseniaKonectado(Modelo.Konectado Konectado, string ContraseniaNueva)
        {
            if (Konectado == null) throw new ArgumentNullException("Debe especificar el konectado");

            if (Konectado.DatosSeguridad == null)
                Konectado.DatosSeguridad = Konectado.DatosSeguridad = (Konectado.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) ?
                        AD.ObtenerDatosSeguridadKonectadoTemporal(Konectado.Codigo) : AD.ObtenerDatosSeguridadKonectado(Konectado.Codigo);

            string ContraseniaNuevaEncryp = Public.EncriptarTexto(ContraseniaNueva);

            if (Konectado.DatosSeguridad.Contrasenia.Equals(ContraseniaNuevaEncryp)) throw new InvalidOperationException("Las contraseñas nueva no puede ser igual a la anterior");

            bool respuesta = false;

            //string sPattern = "(?!^[0-9]*$)(?!^[a-z]*$)(?!^[A-Z]*$)^(.{8,15})$";

            //if (Regex.IsMatch(ContraseniaNueva, sPattern))
            if (ContraseniaNueva.Trim().Length > 5)
            {
                Konectado.DatosSeguridad.Contrasenia = ContraseniaNuevaEncryp;
                AD.ActualizarContraseniaKonectado(Konectado);
                respuesta = true;
            }

            else
                throw new InvalidOperationException("El password debe tener al menos 6 caracteres");
                //throw new InvalidOperationException("El password no coindice con los requerimientos mínimos");

            return respuesta;
        }

        public bool ReestablecerContraseniaKonectado(Modelo.Konectado pKonectado, string pContrasenia)
        {
            //if (pKonectado == null || pContrasenia == string.Empty) return false;

            if (pKonectado == null) return false;

            string myDecryptedPwd = string.Empty;

            if (pContrasenia == string.Empty)
            {
                if (pKonectado.DatosSeguridad == null)
                {
                    pKonectado.DatosSeguridad = pKonectado.DatosSeguridad = (pKonectado.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) ?
                        AD.ObtenerDatosSeguridadKonectadoTemporal(pKonectado.Codigo) : AD.ObtenerDatosSeguridadKonectado(pKonectado.Codigo);
                }
            }

            myDecryptedPwd = Public.DesencriptaContrasenia(pKonectado.DatosSeguridad.Contrasenia);
            pContrasenia = myDecryptedPwd;

            string correo = pKonectado.Correo;
            string asunto = string.Empty;
            string contenidoHTML = string.Empty;
                    asunto = "Contraseña de Ciudad Konecta";
                    contenidoHTML = "<body lang=ES-VE link=blue vlink='#954F72' style='tab-interval:35.4pt'> "
                                    + " <div class=WordSection1> "
                                    + " <p class=MsoNormal><span class=SpellE>Ciudad Konecta</span> le informa que su contraseña "
                                    + " es: <b style='mso-bidi-font-weight: "
                                    + " normal'>" + pContrasenia + "</b></p> "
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

            //if(CambiarContraseniaKonectado(pKonectado, pContrasenia))
            //{ 
                long CodEventoK = InsertarEventoKonectado(new Modelo.Evento()
                    {
                        Fecha = DateTime.Now,
                        MedioDifusion = new Modelo.MedioDifusion() { Codigo = 4 },
                        Tipo = new Modelo.TipoEvento() { Codigo = Modelo.TipoEvento.RecordarContrasenia }
                    }, pKonectado);
                
                AD.EnviarCorreo(correo, asunto, contenidoHTML);
            //}
            return true;
        }

        public List<Modelo.CodigoDescripcion> ObtenerPreguntasSecretas()
        {
            try
            {
                return AD.ObtenerPreguntasSecretas();
            }
            catch (Exception ex)
            {
                throw new Exception (ex.Message);
            }
        }

        public void CambiarPreguntaRespuestaKonectado(Modelo.Konectado Konectado)
        {
            if (Konectado == null) throw new ArgumentNullException("Debe especificar el konectado");

            if (Konectado.DatosSeguridad == null) throw new ArgumentNullException("Debe especificar los datos de seguridad");

           /* if (Konectado.DatosSeguridad.PreguntaSecreta == null || Konectado.DatosSeguridad.PreguntaSecreta == string.Empty) throw new ArgumentNullException("Debe especificar la pregunta secreta");
            if (Konectado.DatosSeguridad.Respuesta == null || Konectado.DatosSeguridad.Respuesta == string.Empty) throw new ArgumentNullException("Debe especificar la respuesta secreta");

            string RespuestaEncryp = Public.EncriptarTexto(Konectado.DatosSeguridad.Respuesta);

            Konectado.DatosSeguridad.Respuesta = RespuestaEncryp;*/

            foreach (Modelo.RespuestaSecreta ds in Konectado.DatosSeguridad.PreguntaSecreta)
            {
                ds.Respuesta = Public.EncriptarTexto(ds.Respuesta);
            }
            try
            {
                AD.ActualizarPreguntaRespuestaKonectado(Konectado);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Modelo.SeguridadKonectado ObtenerCamposxActualizar(long CodigoKonectado)
        {
            return new Modelo.SeguridadKonectado();
        }



        public string GeneraryEnviarCodigoVerificacion(string Correo, long TipoEvento)
        {
            try
            {
                string CodigoVefiricacion = Guid.NewGuid().ToString("n").Substring(0, 5); 
                //System.Web.Security.Membership.GeneratePassword(5, 1);
                //CodigoVefiricacion = Regex.Replace(CodigoVefiricacion, @"[^a-zA-Z0-9]", m => ""); 
                string asunto = string.Empty;
                string contenidoHTML = string.Empty;
                switch (TipoEvento)
                {
                    //case 10:
                    case Modelo.TipoEvento.RegistroKonecta:
                        asunto = "Codigo Verificación de Registro en Ciudad Konecta";
                        contenidoHTML = "<body lang=ES-VE link=blue vlink='#954F72' style='tab-interval:35.4pt'> "
                                        + " <div class=WordSection1> "
                                        + " <p class=MsoNormal><span class=SpellE>Ciudad Konecta</span> le informa que su código "
                                        + " de verificación para continuar con su operación es: <b style='mso-bidi-font-weight: "
                                        + " normal'>" + CodigoVefiricacion + "</b></p> "
                                        + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                                        + " <p class=MsoNormal>Si usted no ha realizado ninguna operación que requiera confirmación "
                                        + " por favor comuníquese con nuestros operadores al (0295)6252069.</p> "
                                        + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                                        + " <p class=MsoNormal><b style='mso-bidi-font-weight:normal'><span "
                                        + " style='font-size:10.0pt;line-height:107%'>LA INFORMACION CONTENIDA EN ESTE "
                                        + " CORREO Y SUS ANEXOS ES DE CARACTER CONFIDENCIAL. SI USTED RECIBIÓ ESTE CORREO "
                                        + " POR ERROR, POR FAVOR DESTRUYALO Y/O ELIMINE CUALQUIER COPIA GUARDADA EN SU "
                                        + " SISTEMA Y NOTIFIQUE INMEDIATAMENTE AL REMITENTE O A <a "
                                        + " href=mailto:helpdesk@sigosa.com><ahref='mailto:helpdesk@sigosa.com'>helpdesk@sigosa.com</a>.<o:p></o:p></span></b></p> "
                                        + " <p class=MsoNormal>Esta es una cuenta de correo no monitoreada. Por favor, no "
                                        + " responda ni reenvíe mensajes a esta cuenta</p> "
                                        + " <p class=MsoNormal><o:p>&nbsp;</o:p></p> "
                                        + " </div> "
                                        + " </body>";
                        break;
                }
                AD.EnviarCorreo(Correo, asunto, contenidoHTML);
                return CodigoVefiricacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        //<summary>
        //@Autor: Ervin La Rosa
        //@Fecha Creación: 18-09-2015
        //@Descripción: METODO PARA VERIFICAR VERSIÓN DE ANDROID EN EL DISPOSITIVO
        //</summary>
        //<param name="NumeroVersion"></param>
        //<returns>int</returns>

        public int VerificarCodigoVersion(int NumeroVersion)
        {
            if (NumeroVersion == 0)
                throw new InvalidCastException("No se especifico ningun Codigo de Version");
            return AD.VerificarNumeroVersion(NumeroVersion);
        }
    }
}
