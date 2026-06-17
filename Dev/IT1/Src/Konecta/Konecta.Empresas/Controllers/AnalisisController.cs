using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Modelo;

namespace Konecta.Empresas.Controllers
{
    public class AnalisisController : Controller
    {
        //
        // GET: /Analisis/
        ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        string idPatron = string.Empty;

        #region Vistas

        /// <summary>
        /// Vista de filtros para la realización del patrón de consumo 
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public ActionResult Index()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                ViewBag.Rol = rol.Codigo;

                if (rol.Codigo == 2)
                {
                    ViewBag.ListCategorias = ListaCategoria();
                }
                else {
                    ViewBag.ProductosMarcaDistribuidora = DataService.ObtenerMarcaDistribuidora(Convert.ToInt32(rol.Compania.Codigo));
                }
            }
            catch (Exception ex)
            {             
                throw ex;
            }
            return View();
        }

     
        /// <summary>
        /// Vista del patrón de consumo
        /// </summary>
        /// <param name="pCodProducto"></param>
        /// <param name="pPeriodo"></param>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        [Authorize]
        public ActionResult DetallePatrones(string pCodProducto, string pPeriodo, string pDescripcion, string pMarca)
        {
            if(pCodProducto == null || pPeriodo == null && pDescripcion == null && pMarca == null)
            {
                return RedirectToAction("DetallePatrones");
            }

            try
            {
                ViewBag.CodProducto = pCodProducto;
                ViewBag.Periodo = pPeriodo;
                ViewBag.Descripcion = pDescripcion;
                ViewBag.Marca = pMarca;
                ObtenerPrimeraFecha(pPeriodo);
                ObtenerUltimaFecha(pPeriodo);
                DataSet ds = DataService.ObtenerPatronConsumoProducto(DateTime.Now, DateTime.Now, Convert.ToInt32(pCodProducto));
                ViewBag.Patrones = ds;
                //TempData["Referencia"] = ds.Tables[0].Rows[2]["idpatron"].ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return View();
        }

        #endregion

        #region Acciones

        [Authorize]
        [HttpPost]
        public void ValorPivoteo(string pCodProducto)
        {
            RedirectToAction("DetallePatrones", new { pCodProducto = pCodProducto });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult consultoriaIdPatron(string pIdPatron)
        {
            try
            {
                if (pIdPatron != string.Empty)
                {
                    idPatron = pIdPatron;
                    TempData["IdPatron"] = idPatron;
                }
                return Json(JsonRequestBehavior.DenyGet);
                
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }

        /// <summary>
        /// Obtener fecha final para obtener el patrón
        /// </summary>
        /// <param name="FechaActual"></param>
        /// <returns></returns>
        public static DateTime ObtenerUltimaFecha(string periodo)
        {
            DateTime FechaFinal = DateTime.MinValue, d=DateTime.MinValue;
            int dias = 0;
            switch (periodo)
            {
                case "1":
                    //d = DateTime.Now.AddDays(-7);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaFinal = DateTime.Parse(DateTime.Today.Day + "/" + DateTime.Today.Month + "/" + DateTime.Today.Year + " 23:59:59");
                    break;
                case "2":
                    //d = DateTime.Now.AddDays(-15);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaFinal = DateTime.Parse(DateTime.Today.Day + "/" + DateTime.Today.Month + "/" + DateTime.Today.Year + " 23:59:59");
                    break;
                case "3":
                    d = DateTime.Now.AddDays(-28);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaFinal = DateTime.Parse(dias + "/" + d.Month + "/" + d.Year + " 23:59:59");
                    break;
                default:

                    break;
            }
            
            return (FechaFinal);
        }

        /// <summary>
        /// Obtener fecha inicial para calcular el patrón
        /// </summary>
        /// <returns></returns>
        public static DateTime ObtenerPrimeraFecha(string periodo)
        {
            DateTime FechaInicial = DateTime.MinValue, d = DateTime.MinValue;
            int dias = 0;
            switch (periodo)
            {
                case "1":
                    d = DateTime.Now.AddDays(-7);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaInicial = DateTime.Parse(d.Day + "/" + d.Month + "/" + d.Year + " 23:59:59");
                    break;
                case "2":
                    d = DateTime.Now.AddDays(-15);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaInicial = DateTime.Parse(d.Day + "/" + d.Month + "/" + d.Year + " 23:59:59");
                    break;
                case "3":
                    d = DateTime.Now.AddDays(-28);
                    //d = d.AddMonths(-1);
                    dias = DateTime.DaysInMonth(d.Year, d.Month);
                    FechaInicial = DateTime.Parse("01/" + d.Month + "/" + d.Year + " 23:59:59");
                    break;
                default:

                    break;
            }

            return (FechaInicial);
        }

        #endregion

        #region Data

        private dynamic ListaCategoria()
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, 0, false);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
              }
            return pLista;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarSubCategorias(int pCodigoCategoria)
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, pCodigoCategoria, true);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }

            return Json(pLista, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult obtenerDetalleSubCategorias(int pCodigoCategoria)
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, pCodigoCategoria, true);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }

            return Json(pLista, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult obtenerProductos(int pCodigoSubCategoria, long pCodigoMarca)
        {
            List<Producto> pLista = new List<Producto>();
            pLista = DataService.ObtenerProducto(0, string.Empty, string.Empty, pCodigoSubCategoria, pCodigoMarca);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }

            return Json(pLista.OrderByDescending(x => x.Descripcion).ToList(), JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}
