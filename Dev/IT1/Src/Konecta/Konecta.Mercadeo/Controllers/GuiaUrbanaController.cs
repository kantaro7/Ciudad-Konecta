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
    public class GuiaUrbanaController : Controller
    {
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public Empresa empresa;      
        //
        // GET: /GuiaUrbana/

        public ActionResult Index()
        {
            ViewBag.Listaempresas = CargarAliados();
            return View();
        }

        // cargar la lista de los aliados
        public List<Empresa> CargarAliados()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Empresa> Listaempresas = DataService.ObtenerListaEmpresas();
            return Listaempresas;
        }
    }
}
