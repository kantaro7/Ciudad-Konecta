using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Mercadeo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ConfiguracionController : Controller
    {
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        // GET: /Configuracion/
        #region Vistas

        public ActionResult Index()
        {
            ViewBag.ListCategoriaKonecta = ListaCategoriaKonecta();
            ViewBag.ListaCategoriaDiccionario = ListaCategoriaDiccionario();
            ViewBag.ListProductosKonecta = ListaProductosKonecta();
            ViewBag.ListaProductosDiccionario = ListaProductosDiccionario();
            ViewBag.ListMarcaKonecta = ListaMarcaKonecta();
            ViewBag.ListaMarcaDiccionario = ListaMarcaDiccionario();
            return View();
        }

        #endregion


        #region Data
        public List<Diccionario> ListaCategoriaKonecta()
        {

            var pLista = DataService.ObtenerDiccionarioCategoria(0, 0, true);
            return pLista;
        }

        public List<Diccionario> ListaCategoriaDiccionario() {
            List<Diccionario> pLista = new List<Diccionario>();
            pLista.Add(new Diccionario { Codigo = 1, CodigoEmpresa = "2", CodigoKonecta = 3, Empresa = new Empresa { Codigo=1, Descripcion="Sigo" }, DescripcionEmpresa="Categoria SIGO 1" });
            pLista.Add(new Diccionario { Codigo = 2, CodigoEmpresa = "2", CodigoKonecta = 3, Empresa = new Empresa { Codigo = 1, Descripcion="Sigo" }, DescripcionEmpresa = "Categoria SIGO 2" });
            pLista.Add(new Diccionario { Codigo = 3, CodigoEmpresa = "2", CodigoKonecta = 3, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Categoria SIGO 3" });
            pLista.Add(new Diccionario { Codigo = 4, CodigoEmpresa = "2", CodigoKonecta = 3, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Categoria SIGO 4" });
            pLista.Add(new Diccionario { Codigo = 5, CodigoEmpresa = "2", CodigoKonecta = 3, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Categoria SIGO 5" });
            return pLista;    
        }


        public List<DiccionarioProducto> ListaProductosKonecta()
        {
            List<DiccionarioProducto> pLista = DataService.ObtenerDiccionarioProducto(0,0,true);
            

            return pLista;
        }

        public List<Diccionario> ListaProductosDiccionario()
        {
            List<Diccionario> pLista = new List<Diccionario>();
            pLista.Add(new Diccionario { Codigo = 1, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Producto SIGO 1" });
            pLista.Add(new Diccionario { Codigo = 2, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Producto SIGO 2" });
            pLista.Add(new Diccionario { Codigo = 3, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Producto SIGO 3" });
            pLista.Add(new Diccionario { Codigo = 4, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Producto SIGO 4" });
            pLista.Add(new Diccionario { Codigo = 5, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Producto SIGO 5" });
            return pLista;

        }

        //Lista para Marca
        public List<Modelo.Diccionario> ListaMarcaKonecta()
        {
            List<Modelo.Diccionario> pLista = DataService.ObtenerDiccionarioMarca(0,0,false);
            
            return pLista;
        }

        public List<Diccionario> ListaMarcaDiccionario()
        {
            List<Diccionario> pLista = new List<Diccionario>();
            pLista.Add(new Diccionario { Codigo = 1, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Marca SIGO 1" });
            pLista.Add(new Diccionario { Codigo = 2, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Marca SIGO 2" });
            pLista.Add(new Diccionario { Codigo = 3, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Marca SIGO 3" });
            pLista.Add(new Diccionario { Codigo = 4, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Marca SIGO 4" });
            pLista.Add(new Diccionario { Codigo = 5, CodigoEmpresa = "2", CodigoKonecta = 0, Empresa = new Empresa { Codigo = 1, Descripcion = "Sigo" }, DescripcionEmpresa = "Marca SIGO 5" });
            return pLista;

        }
        #endregion

        #region Metodos

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ExisteCategoriaxCategoria(string pCodigoCategoria)
        {

            bool existe = true;
            if (long.Parse(pCodigoCategoria) > 3)
                existe=false;

            return Json(existe, JsonRequestBehavior.DenyGet);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarProductosxCategoria(string pCodigoCategoria) {

            var vListaProductos = ListaProductosKonecta();

            return Json(vListaProductos, JsonRequestBehavior.DenyGet);
        
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarCategoriaxCategoria(string pCodigoCategoria)
        {

            var vListaProductos = ListaCategoriaKonecta();

            return Json(vListaProductos, JsonRequestBehavior.DenyGet);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GuardarConfiguracionProductos(string pCodigoProducto, string pCodigoKonecta)
        {
            List<Diccionario> vListaProductos = ListaProductosDiccionario();
            foreach (var p in vListaProductos)
            {
                if (p.Codigo == long.Parse(pCodigoProducto))
                {
                    p.CodigoKonecta = long.Parse(pCodigoKonecta);
                }
            }

            //GuardarConfiguracion(listaProductos);

            return Json(vListaProductos, JsonRequestBehavior.DenyGet);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GuardarConfiguracionMarca(string pCodigoMarca, string pCodigoMarcaKonecta)
        {
            List<Diccionario> vListaMarca = ListaMarcaDiccionario();
            foreach (var p in vListaMarca)
            {
                if (p.Codigo == long.Parse(pCodigoMarca))
                {
                    p.CodigoKonecta = long.Parse(pCodigoMarcaKonecta);
                }
            }

            //GuardarConfiguracionMarca(listaMarca);

            return Json(vListaMarca, JsonRequestBehavior.DenyGet);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GuardarConfiguracionCategoria(string pCodigoCategoria, string pCodigoCategoriaKonecta)
        {
            List<Diccionario> listaCategoria = ListaCategoriaDiccionario();
            foreach (var p in listaCategoria)
            {
                if (p.Codigo == long.Parse(pCodigoCategoria))
                {
                    p.CodigoKonecta = long.Parse(pCodigoCategoriaKonecta);
                }
            }

            //GuardarConfiguracionCategoria(listaCategoria);

            return Json(listaCategoria, JsonRequestBehavior.DenyGet);

        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarMarcaKonecta()
        {
            List<Modelo.Diccionario> pLista = DataService.ObtenerDiccionarioMarca(0, 0, false);
            var vLista = (from t in pLista select t).Take(10000);
            return Json(vLista, JsonRequestBehavior.AllowGet);
        }

       

        #endregion



    }
}
