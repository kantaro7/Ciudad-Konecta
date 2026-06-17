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
        public ActionResult AgregarUsuarios()
        {

            List<Empresa> aliados = CargarAliados();

            ViewBag.aliados = aliados;
            return View();
        }
        //Fecha: 26/11/2018
        //Autor: Jesus Reyes
        //Funcion: verifica que el usuario tiene acceso a la ruta
        [Authorize]
        public ActionResult IndexUsuarios()
        {

            if (Convert.ToInt32(Session["Rol"]) == Convert.ToInt32(Rol.roles.Operador))
                return RedirectToAction("Index", "Default");
            else
                return View();
        }

        //Fecha: 26/11/2018
        //Autor: Jesus Reyes
        //Funcion: Permitir registrar nuevos usuarios en el sistema
        [HttpPost]
        public ActionResult RegistrarUsuario(Usuario pUsuario, int Rol, int Empresa)
        {
            if(Rol == 2)
            {
                //Insertar Usuario de tipo Socio
                Usuario user = DataService.ObtenerUsuarioSocio(0, pUsuario.UserName, pUsuario.Correo, pUsuario.Cedula);

                if (user.UserName != null)
                {
                    return Json("Error, las credenciales ingresadas ya existen en el sistema, por favor intente de nuevo", JsonRequestBehavior.DenyGet);
                }
                else
                {
                    try
                    {
                        user = DataService.InsertarSocio(pUsuario, Convert.ToInt32(Session["Territorio"]));
                    }
                    catch
                    {
                        return Json("Error, Ocurrio un problema en el sistema al agregar su usuario", JsonRequestBehavior.DenyGet);
                    }

                    return Json("correcto", JsonRequestBehavior.DenyGet);
                }
            }
            else
            {
                //Insertar Usuario de tipo Operador
                Usuario user = DataService.ObtenerUsuarioOperador(0, pUsuario.UserName, pUsuario.Correo, pUsuario.Cedula);

                if(user == null)
                {
                    return Json("Error, las credenciales ingresadas ya existen en el sistema, por favor intente de nuevo", JsonRequestBehavior.DenyGet);
                }
                else
                {
                    try
                    {
                        user = DataService.InsertarusuarioApp(pUsuario);
                    }
                    catch
                    {
                        return Json("Error, Ocurrio un problema en el sistema al agregar su usuario", JsonRequestBehavior.DenyGet);
                    }

                    try
                    {
                        DataService.AsignarRolUsuario(user.Codigo, Rol, Empresa);
                    }
                    catch
                    {
                        return Json("Error, Ocurrio un problema en el sistema al agregar su usuario", JsonRequestBehavior.DenyGet);
                    }
                    return Json("correcto", JsonRequestBehavior.DenyGet);
                }
            }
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

                if (!usuario.Activo)
                {
                    TempData["AlertMessage"] = "Usuario no Activo";
                    return RedirectToAction("Ingresar", "Usuario");
                }

                if (usuario != null)
                {
                    AuthTicket(pUsuario);
                    TempData["Usuario"] = usuario;
                    Session["Rolusuario"] = usuario.Rol;
                    Session["Rol"] = usuario.Rol.Codigo;
                    //Session["configSubdivision"] = 
                    Rol rol = usuario.Rol;
                    var configuracion = new ConfiguracionSubDivision();

                    if (rol.Codigo == Convert.ToInt32(Rol.roles.Socio))
                    {
                        Session["Territorio"] = rol.Territorio == null ? 0 : rol.Territorio.Codigo;
                        Session["NombreConfig"] = rol.Territorio == null ? "Seleccione Territorio" : rol.Territorio.Descripcion;

                        configuracion.Codigo = rol.Territorio == null ? 0 : rol.Territorio.Codigo;

                        Session["configSubdivision"] = configuracion;

                        var territorio = DataService.ObtenerTerritorios(configuracion.Codigo);
                        Pais pais = new Pais();
                        if (territorio != null)
                            pais = DataService.ObtenerPaises(territorio.Count == 0 ? 0 : territorio.First().Pais.Codigo, "").FirstOrDefault();

                        Session["subdivision"] = pais.Des_PlantillaDivision[1];
                        Session["division"] = pais.Des_PlantillaDivision[0];
                        Session["pais"] = pais.Descripcion;

                        rol.Territorio.Pais = new Pais()
                        {
                            Codigo = pais.Codigo,
                            CodigoPlantilla = pais.CodigoPlantilla,
                            Descripcion = pais.Descripcion,
                            Des_PlantillaDivision = new List<string>(pais.Des_PlantillaDivision)
                        };
                        usuario.Rol = rol;
                        Session["Rolusuario"] = usuario.Rol;
                        TempData["Usuario"] = usuario;
                    }
                    else if (rol.Codigo == Convert.ToInt32(Rol.roles.Operador))
                    {
                        Session["Territorio"] = rol.Territorio == null ? 0 : rol.Territorio.Codigo;
                        Session["NombreConfig"] = rol.Territorio == null ? "Seleccione Territorio" : rol.Territorio.Descripcion;

                        configuracion.Codigo = rol.Territorio == null ? 0 : rol.Territorio.Codigo;

                        Session["configSubdivision"] = configuracion;

                        var territorio = DataService.ObtenerTerritorios(configuracion.Codigo);
                        Pais pais = new Pais();
                        if (territorio != null)
                            pais = DataService.ObtenerPaises(territorio.Count == 0 ? 0 : territorio.First().Pais.Codigo, "").FirstOrDefault();

                        Session["subdivision"] = pais.Des_PlantillaDivision[1];
                        Session["division"] = pais.Des_PlantillaDivision[0];
                        Session["pais"] = pais.Descripcion;

                        Session["Empresa"] = rol.Compania == null ? 0 : rol.Compania.Codigo;
                        Session["NombreEmpresa"] = rol.Compania == null ? "" : rol.Compania.Descripcion;

                        rol.Territorio.Pais = new Pais()
                        {
                            Codigo = pais.Codigo,
                            CodigoPlantilla = pais.CodigoPlantilla,
                            Descripcion = pais.Descripcion,
                            Des_PlantillaDivision = new List<string>(pais.Des_PlantillaDivision)
                        };
                        usuario.Rol = rol;
                        Session["Rolusuario"] = usuario.Rol;
                        TempData["Usuario"] = usuario;
                    }
                    else
                    {
                        ViewBag.warning = TempData["waring"];
                        if (Session["configSubdivision"] == null)
                            Session["NombreConfig"] = "Seleccione territorio";
                        else
                        {
                            configuracion.Codigo = 0;
                            Session["NombreConfig"] = "Seleccione territorio";
                            Session["configSubdivision"] = configuracion;
                        }
                    }
                    


                    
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

        public List<Empresa> CargarAliados()
        {
            if (!(Session["configSubdivision"] is ConfiguracionSubDivision pConfiguracion))
                pConfiguracion = new ConfiguracionSubDivision();
            else
                pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            //if (Session["Rolusuario"] != null)
            //{
            //    var lista = Session["Rolusuario"] as Rol;
            //    todas = lista.Where(x => x.Codigo == (int)Modelo.Rol.roles.SuperAdministrador).ToList().Count > 0 ? true:false;
            //}
            var rolesusuario = Session["Rolusuario"] as Rol;
            var rolCorrecto = (rolesusuario.Codigo == Convert.ToInt32(Modelo.Rol.roles.Mercadeo)) ? true : (rolesusuario.Codigo == Convert.ToInt32(Modelo.Rol.roles.Socio)) ? true : false;
            List<Konecta.Modelo.Empresa> Listaempresas = new List<Konecta.Modelo.Empresa>();
            Listaempresas = DataService.ObtenerListaEmpresas(pConfiguracion.Codigo).OrderBy(x => x.Descripcion).ToList();
            return Listaempresas;
        }


    }
}
