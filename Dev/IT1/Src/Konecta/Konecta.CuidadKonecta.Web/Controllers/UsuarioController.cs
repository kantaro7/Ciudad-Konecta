using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Konecta.Modelo;


/*@Autor:Madelyn leos
 @Version 1.0
 @Fecha Creacion: 10/11/2014
 @Descripcion:Controlador para ejecutar las acciones referente al usuario de Ciudad Konecta
 @Alertas:
 @Notas:*/

namespace Konecta.CuidadKonecta.Web.Controllers
{
    public class UsuarioController : Controller
    {
        //
        // GET: /Usuario/

        #region Servicios Utilizados

        Konecta.ReglasNegocio.LogicaNegocio _objLogicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
       // svcKonectaService.KonectaMobileServiceClient _svcMobile = new svcKonectaService.KonectaMobileServiceClient();
    
        

        #endregion

        #region Metodos ActionResult

        public ActionResult Login(string pMensaje, string email,bool? reset)
        {
            //Session.Timeout = 100000;
            if (pMensaje != string.Empty)
            {
                ViewBag.Mensaje = pMensaje;
            }
            if ((email != string.Empty))
            {
                ViewBag.EmailAndroid = email;
                //vMensaje = ex.Message;
               // return RedirectToAction("RecuperarContrasena", "Usuario", new { pMensaje = vMensaje });//, 
            }
            return View();
        }

        public ActionResult Registro(int pAccion,long pCodUsuarioKonecta)
        {
            ViewBag.Email = string.Empty;
            ViewBag.Nombre = string.Empty;
            ViewBag.Apellido = string.Empty;
            ViewBag.FechaNacimiento = string.Empty;
            ViewBag.Sexo = string.Empty;
          
            if (pAccion == 1)//crea un nuevo registro
            { 
                ViewBag.Accion = 1;
                ViewBag.CodKonectado = 0;

            }
            else // modifica registro existente
            {
                if (pCodUsuarioKonecta > 0)//desde el perfil modificar datos
                { //recuperar datos del usuario
                   // ViewBag.CodigoVerificacion = 0;
                    Konectado UsuarioKonectado = new Konectado();
                    UsuarioKonectado = _objLogicaNegocio.ObtenerKonectado("", "", "", pCodUsuarioKonecta);
                    ViewBag.Email = UsuarioKonectado.Correo;
                    ViewBag.Nombre = UsuarioKonectado.NombreUsuario;
                    ViewBag.Apellido = UsuarioKonectado.Apellidos;
                    ViewBag.FechaNacimiento = UsuarioKonectado.FechaNacimiento;
                    ViewBag.Sexo = UsuarioKonectado.Sexo;
                    ViewBag.Accion = 2;
                    ViewBag.CodKonectado = pCodUsuarioKonecta;
                    ViewBag.Cedula = UsuarioKonectado.NumeroDocumento;

                }
                else
                {//envio de clave de verificacion
                     //ViewBag.CodigoVerificacion = 0;
                    ViewBag.Accion = 0;
                    ViewBag.CodKonectado = 0;

                }
               
              
            }
            return View();
        }

        public ActionResult CambiarContrasena() {
            //Session.Timeout = 100000;
            return View();
        }

        public ActionResult TerminosYCondiciones()
        {
            //Session.Timeout = 100000;
            return View();
        }
        public ActionResult RecuperarContrasena(string pEmail,string pCodverificacion)
        {
            string CodVerificacion = string.Empty;
            var c1 = ControllerContext.HttpContext.Request.Cookies["CodigoVerificacion"];
            if (c1 != null)
            {
                 CodVerificacion = c1.Value;
                 ViewBag.CodigoVerificacion2 = CodVerificacion;
            }
           // Session.Timeout = 100000;
           


            return View();
        }

        #endregion

        #region Metodos Post

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult EnviarCodigoVerficacionRecuperacion(string pEmail)
        {
            string pCodigoGenerado = string.Empty;
            HttpCookie Codgenerado;// string.Empty;
            if (pEmail != string.Empty)
            {
                pCodigoGenerado = _objLogicaNegocio.GeneraryEnviarCodigoVerificacion(pEmail, 10);
                if (pCodigoGenerado != string.Empty)
                {
                    ViewBag.CodigoVerificacion = pCodigoGenerado;
                    Codgenerado = new HttpCookie("CodigoVerificacion", pCodigoGenerado);
                    ControllerContext.HttpContext.Response.SetCookie(Codgenerado);
                   // Session["CodigoVerificacion"] = pCodigoGenerado;
                }
            }

            return Json(pCodigoGenerado, JsonRequestBehavior.DenyGet);
        }

        /// <summary>
        /// iniciar sesion en ciudad konecta
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult EnviarCodigoVerficacion(string pEmail)
        {
            HttpCookie CodVerificacion;
            string vMensaje = string.Empty;
            string pCodigoGenerado = string.Empty;
            bool VerificarCorreo = false;
            try
            {
                VerificarCorreo = _objLogicaNegocio.ValidarCorreoAfiliado(pEmail);//verifica que el correo no este repetido

                if (!VerificarCorreo)
                {
                    pCodigoGenerado = _objLogicaNegocio.GeneraryEnviarCodigoVerificacion(pEmail, 10);
                    //Session["CodigoVerificacion"] = pCodigoGenerado;
                    CodVerificacion = new HttpCookie("CodigoVerificacion", pCodigoGenerado);
                    ControllerContext.HttpContext.Response.SetCookie(CodVerificacion);
                }
                else
                {
                    vMensaje = "Error Login";
                }

            }
            catch (Exception)
            {
                vMensaje = "Error Login";
              
            }
            return Json(pCodigoGenerado, JsonRequestBehavior.DenyGet);
        }


        /// <summary>
        /// iniciar sesion en ciudad konecta
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult InicioSesion(Usuario pUsuario)
        {
            HttpCookie CodKonectado;
            HttpCookie NumeroDocumento;
           
            Konectado UsuarioKonectado = new Konectado();
           
            string vMensaje = string.Empty;
            try
            {
                MedioDifusion _medioD=new MedioDifusion();
                _medioD.Codigo = 1;

                UsuarioKonectado = _objLogicaNegocio.LoginKonectado(pUsuario.UserName, pUsuario.Clave, _medioD);
                FormsAuthentication.SetAuthCookie(pUsuario.UserName, true); //validarcorreoafiliado
                //Session["CodusuarioKonecta"] = UsuarioKonectado.Codigo;

                 CodKonectado = new HttpCookie("CodKonectado", UsuarioKonectado.Codigo.ToString());
                 ControllerContext.HttpContext.Response.SetCookie(CodKonectado);
                 NumeroDocumento = new HttpCookie("NumeroDocumento", UsuarioKonectado.NumeroDocumento);
                 ControllerContext.HttpContext.Response.SetCookie(NumeroDocumento);
              // Session["NumeroDocumento"]= UsuarioKonectado.NumeroDocumento;
                vMensaje = string.Empty;
                
            }
            catch (Exception ex)
            {
                vMensaje = ex.Message;
                return RedirectToAction("Login", "Usuario", new { pMensaje = vMensaje,email="",reset=false});//, 
            }


            return RedirectToAction("Index", "Default", new { pCodKonectado = UsuarioKonectado.Codigo });
        }
        /// <summary>
        /// Autor: Madelyn leos
        /// Fecha:20/11/2014
        /// crea un nuevo usuario en ciudad konecta
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ActualizarRegistroUsuario(Konectado pUsuario, string pCorreoAnterior)
        {

            long Resultado = 0;
             bool VerificarCorreo = false;
            try
            {
                if (pUsuario.Correo != pCorreoAnterior)
                {
                    VerificarCorreo = _objLogicaNegocio.ValidarCorreoAfiliado(pUsuario.Correo);//verifica que el correo no este repetido

                    if (!VerificarCorreo)
                    {

                        _objLogicaNegocio.ActualizarDatosKonectado(pUsuario);
                        Resultado = 1;
                    }
                    else
                    {
                        Resultado = 0;
                    }
                        
                }
                else
                {
                    _objLogicaNegocio.ActualizarDatosKonectado(pUsuario);
                    Resultado = 1;
                }
            }
            catch (Exception ex)
            {
                Resultado = 0;

            }

            return Json(Resultado, JsonRequestBehavior.DenyGet); //return resultado;
        }
        /// <summary>
        /// Autor: Madelyn leos
        /// Fecha:20/11/2014
        /// crea un nuevo usuario en ciudad konecta
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CrearRegistroUsuario(Konectado pUsuario)
        {
            ViewBag.Mensaje = "";
            long Resultado = 0;
            Konectado UsuarioK;
           //pUsuario.MiImagen
            try
            {
                string CodVerificacion = string.Empty;
            var c1 = ControllerContext.HttpContext.Request.Cookies["CodigoVerificacion"];
            if (c1 != null)
            {
                CodVerificacion = c1.Value;
            }
            if (pUsuario.DatosSeguridad.CodigoVerificacion == CodVerificacion)
                {
                    UsuarioK=_objLogicaNegocio.ObtenerKonectado("", pUsuario.NumeroDocumento);
                    if (UsuarioK != null)
                    {
                        _objLogicaNegocio.ActualizarDatosKonectado(pUsuario);
                        Resultado = 1;
                    }
                    else
                    {

                        Resultado = _objLogicaNegocio.RegistrarKonectado(pUsuario);
                        ViewBag.CodKonectado = Resultado;
                    }
                   
                }
                else
                {
                    Resultado = 0;
                }
            }
            catch (Exception ex)
            {
                Resultado = 0;
                ViewBag.Mensaje = "Error";
                return Json(Resultado , JsonRequestBehavior.DenyGet);
            }


            return Json(Resultado, JsonRequestBehavior.DenyGet); //return resultado;
        }

        /// <summary>
        /// Cerrar sesión del usuario
        /// </summary>
        /// <returns></returns>
        public ActionResult CerrarSesion()
        {
            //Session["CodigoVerificacion"] = null;           
            //Session["CodusuarioKonecta"] = null;
            //Session["NumeroDocumento"] = null;
            //System.Web.HttpContext.Request.Cookies.Remove(cookieName); // for example .ASPXAUTH
            //System.Web.HttpContext.Response.Cookies.Remove(cookieName);

            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Usuario");
        }

        /// <summary>
        /// Proceso para el cambio de contraseña, el metodo CambiarContrasenia verifica que la contraseña anterior sea correcta y la nueva tenga los estandares necesarios
        /// </summary>
        /// <param name="pAnterior"></param>
        /// <param name="pNueva"></param>
        /// <param name="pRepetirNueva"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ActualizarContrasena(string pAnterior, string pNueva, string pRepetirNueva,string pCodverficacion)
        {
            //dynamic contenedor = new ExpandoObject();
            Konectado konectado;// = new Usuario();
            string ClaveEncriptada=string.Empty;
            if(pAnterior!=string.Empty)
                 ClaveEncriptada = ReglasNegocio.Public.EncriptarTexto(pAnterior);
            bool Respuesta = false;
            try
            {
                konectado = new Konectado()
                {
                    Correo=User.Identity.Name,
                    DatosSeguridad=new SeguridadKonectado(){
                        Contrasenia = ClaveEncriptada                       
                    }
                    //Clave = ClaveEncriptada
                };
                if (pCodverficacion == string.Empty)
                {
                    Respuesta = _objLogicaNegocio.CambiarContraseniaKonectado(konectado, pNueva, pAnterior);
                }
                else
                {
                    Respuesta = _objLogicaNegocio.CambiarContraseniaKonectado(konectado, pNueva);
                }
                return Json(Respuesta, JsonRequestBehavior.DenyGet);

            }
            catch (Exception ex)
            {
                Respuesta = false;
                return Json(Respuesta, JsonRequestBehavior.DenyGet);
            }
        }

        #endregion

    }
}
