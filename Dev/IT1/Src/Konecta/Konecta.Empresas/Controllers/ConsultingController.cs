using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Empresas.Controllers
{
    public class ConsultingController : Controller
    {

        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();

        #region Vistas

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Vista para la solicitud de una consultoría
        /// </summary>
        /// <returns></returns>
        public ActionResult SolicitudConsulting()
        {
            return View();
        }

        /// <summary>
        /// Vista para la visualización de las consultorias existentes
        /// </summary>
        /// <returns></returns>
        public ActionResult Consulting()
        {
            ViewBag.ListaSolicitudConsultoria = ListaSolicitudConsultoria();
            return View();
        }

        #endregion

        #region Data

        /// <summary>
        /// Método que obtiene la lista de consultorias
        /// </summary>
        /// <returns></returns>
        public List<SolicitudConsultoria> ListaSolicitudConsultoria()
        {
            List<SolicitudConsultoria> pLista = new List<SolicitudConsultoria>();
            try
            {
                //List<SolicitudBeneficio> pLista = DataService.ObtenerSolicitudBeneficio(0, 0, string.Empty,SolicitudBeneficio.Creada);
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                pLista = DataService.ObtenerListaSolicitudConsultoriaxEmpresa(rol.Compania.Codigo, 0);                                
                foreach (var p in pLista)
                {                    
                    p.Descripcion = p.Descripcion.Trim();
                    p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
                    string[] Split = p.Estatus.Descripcion.Split(new char []{'-'});
                    p.Estatus.Descripcion = Split[1];

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }            
            return pLista;
        }
        
        #endregion

        /// <summary>
        /// Metodo para Guardar una nueva consultoría
        /// </summary>
        /// <param name="pDescripcion"></param>
        /// <param name="pReferencia"></param>
        /// <returns></returns>
        #region Acciones

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult guardarConsultoria(string pDescripcion)
        {
            Modelo.SolicitudConsultoria SolConsultoria = new Modelo.SolicitudConsultoria();            
            try
            {                    
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                SolConsultoria.Descripcion = pDescripcion;
                SolConsultoria.Empresa = new Konecta.Modelo.Empresa() { Codigo = rol.Compania.Codigo };
                SolConsultoria.Estatus = new Konecta.Modelo.Estatus() { Codigo = Konecta.Modelo.SolicitudConsultoria.EnviadaAMercadeo };
                SolConsultoria.Solicitante = new Konecta.Modelo.Usuario() { Codigo = long.Parse(User.Identity.Name) };
                long Respuesta = DataService.InsertarSolicitudConsultoria(SolConsultoria);
                if(Respuesta >0){
                    int var = int.Parse(Session["Consultoria"].ToString());
                    Session["Consultoria"] = var +1;
                }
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
