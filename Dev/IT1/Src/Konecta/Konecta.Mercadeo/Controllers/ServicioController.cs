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
    [Authorize]
    public class ServicioController : Controller
    {
        //
        // GET: /Servicio/
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public PerfilAliado servicios;
        public List<string> telefonos = new List<string>();
        List<Konecta.Modelo.Sucursal> sucursales = new List<Konecta.Modelo.Sucursal>();
        #region Vista
        public ActionResult Index()
        {
            ViewBag.servicios = CargarListaServicio();
            return View();
        }
        public ActionResult nuevoServicio()
        {
            ViewBag.listacategoria = ListaCategoria();
            
            var configuracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            ViewBag.ListaSubdivisiones = new SelectList(DataService.ObtSubdivisionesxTerritorio(configuracion.Codigo).Where(x => x.Konectada), "Codigo", "Descripcion");

            return View();
        }
        [HttpPost]
        public ActionResult nuevoServicio(int pcategoria, string pNombre, string ptelefono1, string pdireccion, string pinformacion, string pcoordenadax, string  pcoordenaday, int pterritorio)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                PerfilAliado servicio = new Konecta.Modelo.PerfilAliado();
                //telefonos lista
                telefonos.Add(ptelefono1);
                //categoria
                servicio.Categoria = pcategoria;
         
                //nombre
                servicio.Nombre = pNombre;
                //telefonos
                servicio.InformacionContacto = new ContactoAliado();
                servicio.InformacionContacto.Telefonos = telefonos;              
                // direccion
                servicio.Direccion = pdireccion;
                //informacion 
                servicio.Descripcion = pinformacion;
                //coordenadas x
                servicio.Principal = new Sucursal();
                CultureInfo usCulture = new CultureInfo("en-US");

                var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
                servicio.IdSubdivision = pterritorio;

                servicio.Principal.Latitud = Decimal.Parse(pcoordenaday, usCulture);
                //coordenadas y
                servicio.Principal.Longitud = Decimal.Parse(pcoordenadax, usCulture);
                //telefonos

                DataService.InsertarServicio(servicio);
                return Json(JsonRequestBehavior.DenyGet);
            }
            catch (NullReferenceException ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        public ActionResult CargarCoordenadas()
        {
            return PartialView();
        }
        [HttpPost]
        public JsonResult CargarCoordenadas(string pLatitud, string pLongitud)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
                //latitud
                sucursal.Latitud = decimal.Parse(pLatitud);
                //longitud
                sucursal.Longitud = decimal.Parse(pLongitud);

                sucursales.Add(sucursal);
                return Json(pLatitud, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        public ActionResult ModificarServicio(long pservicio)
        {

            PerfilAliado servicios = DataService.ObtenerServicios(pservicio,0).First();
            ViewBag.listacategoria = ListaCategoria();
            var configuracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            ViewBag.ListaSubdivisiones = new SelectList(DataService.ObtSubdivisionesxTerritorio(configuracion.Codigo), "Codigo", "Descripcion");
            return View(servicios);

        }
        [HttpPost]
        public ActionResult ModificarServicio(int pcategoria, string pNombre, string ptelefono1, string pdireccion, string pinformacion, string pcoordenadax, string pcoordenaday, int pCodservicio, int pcodsubdivision)
        {

            Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
            PerfilAliado servicio = new Konecta.Modelo.PerfilAliado();
            try
            {
                if (ModelState.IsValid)
                {
                    ///categoria
                    servicio.Categoria = pcategoria;
                    servicio.IdSubdivision = pcodsubdivision;
                    //telefonos lista
                    telefonos.Add(ptelefono1);
                    //categoria
                    servicio.Categoria = pcategoria;
                   //codigo
                    servicio.Codigo = pCodservicio;
                    //nombre
                    servicio.Nombre = pNombre;
                    //telefonos
                    servicio.InformacionContacto = new ContactoAliado();
                    servicio.InformacionContacto.Telefonos = telefonos;                  
                    // direccion
                    servicio.Direccion = pdireccion;
                    //informacion 
                    servicio.Descripcion = pinformacion;
                    //coordenadas x
                    servicio.Principal = new Sucursal();
                    CultureInfo usCulture = new CultureInfo("en-US");
                    servicio.Principal.Latitud = decimal.Parse(pcoordenaday.Replace(",", "."), usCulture);
                    //coordenadas y,
                    servicio.Principal.Longitud = decimal.Parse(pcoordenadax.Replace(",", "."), usCulture);
                    //telefonos

                    DataService.ActualizarServicio(servicio);
                }
                return Json(JsonRequestBehavior.DenyGet);
            }

            catch (NullReferenceException ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);

            }
        }
        public ActionResult cargarcoordenadase()
        {
           
            return PartialView();
        }
        [HttpPost]
        public JsonResult CargarCoordenadase(string pLatitud, string pLongitud)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
                //latitud
                sucursal.Latitud = decimal.Parse(pLatitud);
                //longitud
                sucursal.Longitud = decimal.Parse(pLongitud);

                sucursales.Add(sucursal);
                return Json(pLatitud, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        #endregion
        #region Data
        public List<PerfilAliado> CargarListaServicio()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            var confSubdivision = Session["configSubdivision"] as ConfiguracionSubDivision;
            

            var rolesUsuario = Session["Rolusuario"] as List<Rol>;
            //var superadmin = rolesUsuario == null ? false : rolesUsuario.Where(x => x.Codigo == (int)Rol.roles.SuperAdministrador).ToList().Count > 0 ? true: false;//Verificamos si el usuaRIO ACTUALMENTE LOGEADO es superadmin
            var codigo = confSubdivision == null ? 0 : confSubdivision.Codigo;//si es super admin  trae todos los servicios, sino los filtra por codigo de subdivision configurada

            List<Konecta.Modelo.PerfilAliado> ListaServicio = DataService.ObtenerServicios(0, codigo);
            return ListaServicio;
        }
        public List<CategoriaBeneficio> ListaCategoria()
        {
            List<CategoriaBeneficio> pLista = new List<CategoriaBeneficio>();
            pLista = DataService.ObtenerCategoriasBeneficio();
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }
            return pLista;
        }
        //// obtener servicio por codigo
        //private void CargarServicio(long pServicio)
        //{


        //}

        #endregion
    }
}