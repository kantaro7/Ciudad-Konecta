using Konecta.Mercadeo.Helpers;
using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Konecta.Mercadeo.Controllers
{
    public class UsuarioController : Controller
    {
        //
        ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        ProveedorSeguridad Pseguridad = new ProveedorSeguridad();
        //
        // GET: /Usuario/

        public ActionResult Ingresar()
        {

      
            return View();
        }

        [Authorize]
        public ActionResult Registro()
        {
            return View();
        }

        public ActionResult Activar(string token)
        {
            if (!String.IsNullOrWhiteSpace(token))
            {
                try
                {
                    ViewBag.Activado = DataService.ActivarKonectado(token);
                }
                catch (Exception)
                {
                    ViewBag.Activado = false;
                }
            }
            else
            {
                ViewBag.Activado = false;
            }
                
            return View();
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<ActionResult> InicioSesion(Konecta.Modelo.Usuario pUsuario)
        {
            try
            {
                Usuario usuario = await VerificarUsuario(pUsuario.UserName, pUsuario.Clave);

                if (usuario != null)
                {
                    AuthTicket(pUsuario);
                    TempData["Usuario"] = usuario;
                    Session["Rolusuario"] = DataService.ObtenerRolesxUsuario(usuario.Codigo);
                    return RedirectToAction("Index", "Default");
                }
                else
                {
                    TempData["AlertMessage"] = "Usuario Invalido";
                    return RedirectToAction("Ingresar", "Usuario");

                }
            }
            catch (Exception)
            {

                TempData["AlertMessage"] = "Usuario Invalido";
                return RedirectToAction("Ingresar", "Usuario");
            }

            
        }

        public ActionResult CerrarSesion()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);

          
            HttpCookie cookie2 = new HttpCookie(".ASPXAUTH", "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie2);

            return RedirectToAction("Index", "Default");
        }

        private void AuthTicket(Modelo.Usuario pUsuario)
        { 
            // Crea un ticket con los datos de inicio
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                            1,
                            pUsuario.UserName,
                            DateTime.Now,
                            DateTime.Now.AddMinutes(90),
                            true,
                            pUsuario.Clave);   


            // Encrypt the ticket into text.
            String encryptedTicket = FormsAuthentication.Encrypt(ticket);

            // Create the cookie (note: some of this code is v1.1 only)
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName,
                                                                  encryptedTicket);
            cookie.Path = FormsAuthentication.FormsCookiePath;
            cookie.Secure = FormsAuthentication.RequireSSL;
            Response.Cookies.Add(cookie);
             
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Ingresar", "Usuario");
        }

        private async Task<Usuario> VerificarUsuario(string pUsuario, string pContrasena)
        {

            try
            {
                Func<Usuario> funcion = new Func<Usuario>(() => GetUsuario(pUsuario, pContrasena));
                Usuario resultado = await Task.Run<Usuario>(funcion);
                //Usuario Usuario = DataService.LoginUser(pUsuario, pContrasena);

                if (resultado != null)
                {
                   
                    return resultado;
                }
                else
                {
                    
                    return null;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
               
                return null;
            }

        }

        public Usuario GetUsuario(string pUsuario, string pContrasena)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglasNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return reglasNegocio.LoginUser(pUsuario, pContrasena);

            }
            catch (Exception)
            {
                return null;
            }

        }


    }
}
