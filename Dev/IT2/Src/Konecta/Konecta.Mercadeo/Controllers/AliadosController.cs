using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Mercadeo.Models;
using Konecta.Modelo;
using System.Data;
using System.Dynamic;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using Konecta.Mercadeo.Helpers;
using System.Web.Security;
using System.Globalization;
using System.Security.Principal;


namespace Konecta.Mercadeo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AliadosController : Controller
    {
        //
        // GET: /Aliados/
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public Empresa empresa = null;
        #region Vistas
        public ActionResult Index()
        {
            ViewBag.Listaempresas = CargarAliados();
            return View();
        }

        public ActionResult EditarAliados(long pEmpresa)
        {
            CargarEmpresa(pEmpresa);
            ViewBag.Empresa = empresa;
            ViewBag.Listaramo = cargarlistaramo(pEmpresa);
        
            return View(pEmpresa);
        }
        #endregion

        #region Data
        public List<Empresa> CargarAliados()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Empresa> Listaempresas = DataService.ObtenerListaEmpresas();
            return Listaempresas;
        }
        private void CargarEmpresa(long pEmpresa)
        {
            empresa = DataService.ObtenerEmpresa(int.Parse(pEmpresa.ToString()));
             
         }
       
        public List<Ramo> cargarlistaramo(long pEmpresa)
        {
            List<Ramo> listaRamo = new List<Ramo>();
            listaRamo = DataService.ObtenerListaRamoEmpresa( pEmpresa, string.Empty);
            foreach (var p in listaRamo )
            {
                p.Descripcion = p.Descripcion.Trim();
            }
            return listaRamo;
        }
       
        #endregion
    }
}
