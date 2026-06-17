using Konecta.Empresas.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Konecta.Modelo;
using System.Data;
using System.Dynamic;

namespace Konecta.Empresas.Controllers
{
    public class UsuarioController : Controller
    {
        ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        ProveedorSeguridad Pseguridad = new ProveedorSeguridad();

        #region Vistas

        public ActionResult Ingresar(string Valor)
        {
            if (Valor != null) {

                ViewBag.Mensaje = Valor;
            }           
            return View();
        }

        [Authorize]
        public ActionResult Registro()
        {
            return View();
        }

        /// <summary>
        /// Iniciar sesión
        /// </summary>
        /// <param name="pUsuario">Parametro de la clase usuario</param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult InicioSesion(Konecta.Modelo.Usuario pUsuario)
        {
            Usuario vUser = new Usuario();
            string vMensaje = string.Empty;            
            try
            {
                vUser = DataService.LoginUser(pUsuario.UserName, pUsuario.Clave);
                var usr = Pseguridad.GetUser(vUser.Codigo.ToString(), false);
                var key = usr.ProviderUserKey.ToString();
                AuthTicket(vUser);
                FormsAuthentication.SetAuthCookie(key, true);
            }
            catch (Exception ex)
            {
                vMensaje = "Error Login";
                return RedirectToAction("Ingresar", "Usuario", new {Valor = vMensaje});
            }
            TempData["Usuario"] = vUser.UserName;

            return RedirectToAction("UserValidation", "Usuario");
        }

        /// <summary>
        /// Crear ticket de autorización
        /// </summary>
        /// <param name="pUsuario"></param>
        private void AuthTicket(Modelo.Usuario pUsuario)
        {
            try
            {
                FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(0,
                        pUsuario.Codigo.ToString(),
                        DateTime.Now, DateTime.Now.AddMinutes(20), //20 minutos de persistencia
                        true, pUsuario.Nombre);
                string encTicket = FormsAuthentication.Encrypt(authTicket);
                this.Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));
            }
            catch (Exception ex)
            {
                
                throw ex;
            }

        }

        public ActionResult UserValidation() {

            
            Modelo.Rol Rol = null;
            if (User.Identity.Name != string.Empty)
                Rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();

            Session["Promociones"] = ObtenerPromocionesxMercadeo(long.Parse(Rol.Compania.Codigo.ToString()));
            Session["Consultoria"] = DataService.ObtenerListaSolicitudConsultoriaxEmpresa(Rol.Compania.Codigo, 0).Count;
            Session["Productos"] = ObtenerProductosAsociados(long.Parse(Rol.Compania.Codigo.ToString()));
            Session["Usr"] = TempData["Usuario"].ToString();
            return RedirectToAction("Dashboard","Default");
  

        }

        /// <summary>
        /// Cerrar sesión del usuario
        /// </summary>
        /// <returns></returns>
        public ActionResult Logout(){
            FormsAuthentication.SignOut();
            return RedirectToAction("Ingresar","Usuario");
        }

        /// <summary>
        /// Vista del perfil del usuario conectado
        /// </summary>
        /// <returns></returns>
        public ActionResult Perfil()
        {
            ViewBag.DatosUsuario = ObtenerDatosUsuario();
            ViewBag.DatosEmpresa = ObtenerEmpresa();
            ViewBag.Promociones = ObtenerPromociones();
            ViewBag.Consultorias = ObtenerConsultorias();
            return View();            
        }

        /// <summary>
        /// Pagina de cambio de contraseña
        /// </summary>
        /// <returns></returns>
        public ActionResult CambiarContrasena(string Valor)
        {
            if (Valor != null) {
                ViewBag.Mensaje = Valor;
            }
            return View();
        }
        #endregion

        #region Data

        #region Layout

        /// <summary>
        /// Metodo para obtener los productos asociados a las empresas
        /// </summary>
        /// <returns>Retorna la cantidad de productos asociados a la empresa o usuario</returns>
        public int ObtenerProductosAsociados(long CodEmpresa)
        {
            int ProductosAsociados = 0;

            try
            {
                //ProductosAsociados = DataService.ObtenerProductosxEmpresas(CodEmpresa);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ProductosAsociados;
        }

        /// <summary>
        /// Metodo para obtener las solicitudes de consultorias
        /// </summary>
        /// <returns>Retorna la cantidad de solicitudes de consultorias</returns>
        public int ObtenerSolicitudesConsultorias(long CodEmpresa)
        {
            int SolicitudesConsultorias = 0;
            //List<SolicitudConsultoria> Consultorias = null;

            try
            {
                //Consultorias = DataService.ObtenerListaSolicitudesConsultorias(CodEmpresa);
                //SolicitudesConsultorias = Consultorias.Count();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return SolicitudesConsultorias;
        }

        /// <summary>
        /// Metodo para obtener las de promociones procesadas por mercadeo
        /// </summary>
        /// <returns>Retorna la cantidad de promociones</returns>
        public int ObtenerPromocionesxMercadeo(long CodEmpresa)
        {
            int CantPromociones = 0;
            List<Beneficio> Promociones = new List<Beneficio>();

            try
            {
                Promociones = DataService.ObtenerListaxTiposBeneficios(5, CodEmpresa, 2);
                CantPromociones = Promociones.Count();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return CantPromociones;
        }

        #endregion

        #region Perfil
        /// <summary>
        /// Metodo para obtener los datos principales del usuario que aparecerán en el perfil
        /// </summary>
        /// <returns>Retorna una clase Usuario</returns>
        public Usuario ObtenerDatosUsuario()
        {
            Usuario usuario = null;
            try
            {
                usuario = DataService.ObtenerUsuarioOperador(Convert.ToInt16(User.Identity.Name));
                usuario.Roles = DataService.ObtenerRolesUsuario(Convert.ToInt16(User.Identity.Name), 1);

            }
            catch (Exception ex)
            {
                return null;
                throw ex;
            }
            return usuario;
        }

        /// <summary>
        /// Método para obtener los datos de la empresa
        /// </summary>
        /// <returns></returns>
        private Empresa ObtenerEmpresa()
        {
            Empresa empresa = null;
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                empresa = DataService.ObtenerEmpresa(int.Parse(rol.Codigo.ToString()));
            }
            catch (Exception ex)
            {
                return null;
                throw ex;
            }
            return empresa;
        }

        /// <summary>
        /// Obtener listado de la cantidad de solicitudes de promoción por usuario
        /// </summary>
        /// <returns>Lista de cantidad de solicitudes</returns>
        public List<int> ObtenerPromociones()
        {
            int Cont = 0;
            List<int> Lista = new List<int>();
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                Lista.Add(DataService.ObtenerSolicitudBeneficio(0,long.Parse(rol.Compania.Codigo.ToString()),string.Empty,10,2).Count);
                Lista.Add(DataService.ObtenerSolicitudBeneficio(0, long.Parse(rol.Compania.Codigo.ToString()), string.Empty, 11,2).Count);
                Lista.Add(DataService.ObtenerSolicitudBeneficio(0, long.Parse(rol.Compania.Codigo.ToString()), string.Empty, 12,2).Count);
                Lista.Add(DataService.ObtenerSolicitudBeneficio(0, long.Parse(rol.Compania.Codigo.ToString()), string.Empty, 13,2).Count);
                for (int i = 0; i < Lista.Count; i++)
                {
                    Cont = Cont + int.Parse(Lista[i].ToString());
                }
                Lista.Add(Cont);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        /// <summary>
        /// Obtener listado de la cantidad de solicitudes de consultoria por usuario
        /// </summary>
        /// <returns>Lista de cantidad de consultorias</returns>
        public List<int> ObtenerConsultorias()
        {
            int Cont = 0;
            List<int> Lista = new List<int>();
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                Lista.Add(DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo,23).Count);
                Lista.Add(DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo,24).Count);
                Lista.Add(DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo,25).Count);
                Lista.Add(DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo,26).Count);
                Lista.Add(DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo,27).Count);                
                for (int i = 0; i < Lista.Count; i++)
                {
                    Cont = Cont + int.Parse(Lista[i].ToString());
                }
                Lista.Add(Cont);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return Lista;
        }

        #endregion
        
        #endregion

        #region Acciones

        /// <summary>
        /// Proceso para el cambio de contraseña, el metodo CambiarContrasenia verifica que la contraseña anterior sea correcta y la nueva tenga los estandares necesarios
        /// </summary>
        /// <param name="pAnterior"></param>
        /// <param name="pNueva"></param>
        /// <param name="pRepetirNueva"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult cambiarContrasena(string pAnterior, string pNueva, string pRepetirNueva)
        {
            //dynamic contenedor = new ExpandoObject();
            Usuario usuario = new Usuario();
            bool Respuesta = false;
            try
            {
                usuario = DataService.ObtenerUsuarioOperador(Convert.ToInt16(User.Identity.Name));
                Respuesta = DataService.CambiarContrasenia(usuario, pNueva, pAnterior);
                return Json(Respuesta, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {                                                                    
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }            
        }

        #endregion

    }
}
