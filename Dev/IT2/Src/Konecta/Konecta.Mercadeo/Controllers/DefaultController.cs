using Konecta.Mercadeo.Models;
using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Mercadeo.Controllers
{
    [Authorize]
    public class DefaultController : Controller
    {
        //
        // GET: /Default/

        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();



        #region Vistas

        public ActionResult Index()
        {

            return View();
        }
        public JsonResult GetDivisionesXIdPais(int pIdPais)
        {
            return Json(new SelectList(CargarDivisiones(pIdPais).ToList(), "Codigo", "Descripcion"));
        }
        public JsonResult GetSubDivisionesXIdDivision(long pCodigoDiv)
        {
            return Json(new SelectList(ObtSubdivisiones(pCodigoDiv), "Codigo", "Descripcion"));
        }
        private List<SubDivisionTerritorial> ObtSubdivisiones(long pCodigoDiv)
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            var empresa = Session["Rolusuario"] as Rol;
            return rgl.ObtSubdivisionesxEmpresa((empresa.Codigo == Convert.ToInt32(Rol.roles.Mercadeo)) ? 0 : (empresa == null) ? 0 : empresa.Compania.Codigo ,0).Where(x => x.Division.Codigo == pCodigoDiv).ToList().OrderBy(x => x.Descripcion).ToList();

        }
        public ActionResult CambiarCiudad()
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            var paises = CargarPaises();

            if (Session["configSubdivision"] == null)
            {
                var divisiones = CargarDivisiones(paises.Count > 0 ? paises.First().Codigo : 0);
                var subdivisiones = CargarSubDivisiones(divisiones.Count > 0 ? divisiones.First().Codigo : 0);
                Session["configSubdivision"] = new ConfiguracionSubDivision() { Codigo = 1, CodDivision = divisiones.Count > 0 ? divisiones.First().Codigo : 0, CodPais = paises.Count > 0 ? paises.First().Codigo : 0, CodSubDivision = subdivisiones.Count > 0 ? subdivisiones.First().Codigo : 0 };

            }

            var item = Session["configSubdivision"] as ConfiguracionSubDivision;
            ViewBag.ListaTerritorios = new SelectList(DataService.ObtenerTerritorios().Where(x => x.Activo).OrderBy(x => x.Descripcion).ToList(), "Codigo", "Descripcion");
            //ViewBag.ListaPaises = new SelectList(paises, "Codigo", "Descripcion");
            //ViewBag.ListaDivisiones = new SelectList(item.CodDivision == 0 ? new List<DivisionTerritorial>():CargarDivisiones(item.CodPais), "Codigo", "Descripcion");
            var empresa = Session["Rolusuario"] as Rol;
            //ViewBag.ListaSubDivisiones = new SelectList(item.CodDivision == 0 ? new List<SubDivisionTerritorial>():ObtSubdivisiones(item.CodDivision), "Codigo", "Descripcion");


            return PartialView("_CambiarCiudad", item);
        }
        private List<Pais> CargarPaises()
        {
            List<Pais> paises = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return rgl.ObtenerListaPais().Where(x => x.Codigo != 0).ToList().ToList();
        }
        private List<DivisionTerritorial> CargarDivisiones(long pPais)
        {
            List<Pais> paises = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return rgl.ObtDivisionTerritorial().Where(x => x.IdPais == pPais).ToList();
        }
        private List<SubDivisionTerritorial> CargarSubDivisiones(long pDivision)
        {
            List<Pais> paises = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            if (pDivision == 0)
                return rgl.ObtSubdivisionesxEmpresa(0, 0);
            else
                return rgl.ObtSubdivisionesxEmpresa(0,0).Where(x => x.Division.Codigo == pDivision).ToList().OrderBy(x => x.Descripcion).ToList(); ;
        }

        public ActionResult Default()
        {
            return View();
        }
        public ActionResult PatronConsumo()
        {
            //ViewBag.ConsumoxRamo = ConsumosxRamo();
            //ViewBag.ConsumoxRamoxTrimestre = ConsumosxRamoxmesTrimestre();

            ViewBag.CodProducto = "Producto";
            ViewBag.Periodo = "Periodo";
            ViewBag.Descripcion = "descripcion";
            DataSet ds = DataService.ObtenerPatrones(4);
            ViewBag.Patrones = ds;

            return View();

        }
        public ActionResult AnalisisPoblacion()
        {
            return View();
        }

        public ActionResult AnalisisInfografia()
        {
            return View();
        }



        public ActionResult FiltrosPoblacion()
        {
            ViewBag.ListCategoria = ListaCategoria();
            ViewBag.ListDetalleDemograficos = ListaDetalleDemograficos();
            ViewBag.ListDetalleMarcas = ListaDetalleMarcas();
            ViewBag.ListDetalleTipoConsumo = ListaDetalleTipoConsumo();
            //ViewBag.ListDetalleCategoria = ListaDetalleCategoria();
            return View();
        }

        public ActionResult DetallePatron(int pCodCategoria, int pCodPatron)
        {
            var ds = DataService.ObtenerPatronesDetalles(4, pCodPatron, pCodCategoria);
            ds.Tables[0].Columns.Add("Porcentaje", Type.GetType("System.Decimal"));
            decimal total = 0;
            foreach (DataRow item in ds.Tables[0].Rows)
            {
                total += decimal.Parse(item["consumos"].ToString());
            }
            foreach (DataRow item in ds.Tables[0].Rows)
            {
                item["Porcentaje"] = (decimal.Parse(item["consumos"].ToString()) / total) * 100;
            }

            ViewBag.DetalleCategoria = ds;
            return View();
        }

        #endregion

        #region Data

        public List<SolicitudBeneficio> ListaSolicitudes(int pCodBeneficio, long pCodEmpresa)
        {
            List<SolicitudBeneficio> pLista = new List<SolicitudBeneficio>();
            List<SolicitudBeneficio> CodigosUnicos = new List<SolicitudBeneficio>();
            string[] EstatusSplit;
            
            pLista = DataService.ObtenerSolicitudBeneficio(0, pCodEmpresa, "",0, 0);
 
            bool x = false;
            foreach (var item in pLista)
            {

                x = false;

                foreach (var item1 in CodigosUnicos)
                {
                    if (item.Codigo == item1.Codigo)
                    {
                        x = true;
                    }
                }
                if (!x)
                {
                    CodigosUnicos.Add(item);
                }

            }

            foreach (var p in CodigosUnicos)
            {

                p.Descipcion = p.Descipcion.Trim();
                p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
                EstatusSplit = p.Estatus.Descripcion.Split('-');
                p.Estatus.Descripcion = EstatusSplit[1];
            }





            return CodigosUnicos;
        }
        public List<Beneficio> ListaBeneficios(int pCodBeneficio, string pDescripcion = "", long pSubDiv = 0)
        {
            List<Beneficio> pLista = new List<Beneficio>();
            List<Beneficio> CodigosUnicos = new List<Beneficio>();
            string[] EstatusSplit;
            if (String.IsNullOrWhiteSpace(pDescripcion)) { 

                pLista = DataService.ObtenerListaxTiposBeneficios(Beneficio.Activo, 0, pCodBeneficio, pSubDiv);
                //if(Convert.ToInt32(Session["Rol"]) < 3)
                //{
                //    pLista.AddRange(DataService.ObtenerListaxTiposBeneficios(Beneficio.Enviado, 0, pCodBeneficio, pSubDiv));
                //}
                //else
                //{
                //    pLista.AddRange(DataService.ObtenerListaxTiposBeneficios(Beneficio.Rechazado, 0, pCodBeneficio, pSubDiv));
                //}
            }
            else
            { 
                pLista = DataService.ObtenerListaxDescripcion(pDescripcion, Beneficio.Activo, 0, pCodBeneficio, pSubDiv);
            }

            bool x = false;
            foreach (var item in pLista)
            {

                x = false;

                foreach (var item1 in CodigosUnicos)
                {
                    if (item.Codigo == item1.Codigo)
                    {
                        x = true;
                    }
                }
                if (!x)
                {
                    CodigosUnicos.Add(item);
                }
                
            }

            foreach (var p in CodigosUnicos)
            {

                p.Descripcion = p.Descripcion.Trim();
                p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
                EstatusSplit = p.Estatus.Descripcion.Split('-');
                p.Estatus.Descripcion = EstatusSplit[1];
            }
      

           


            return CodigosUnicos;
        }

        public List<Empresa> CargarEmpresa()
        {

            List<Konecta.Modelo.Empresa> ListEmpresas = new List<Empresa>();
            ListEmpresas.Add(new Konecta.Modelo.Empresa() { Codigo = -1, Descripcion = "Todas" });
            ListEmpresas = DataService.ObtenerListaEmpresasActivasLight();
            return ListEmpresas;
        }

        public List<Categoria> ListaDetalleDemograficos()
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista.Add(new Categoria { Codigo = 1, Descripcion = "Edad", Padre = null });
            pLista.Add(new Categoria { Codigo = 2, Descripcion = "Sexo", Padre = null });
            pLista.Add(new Categoria { Codigo = 3, Descripcion = "Edo. Civil", Padre = null });
            pLista.Add(new Categoria { Codigo = 4, Descripcion = "Nivel de Instrucción", Padre = null });
            pLista.Add(new Categoria { Codigo = 5, Descripcion = "Ciudad de Residencia", Padre = null });
            return pLista;
        }

        public List<Marca> ListaDetalleMarcas()
        {
            List<Marca> pLista = new List<Marca>();

            pLista = DataService.ObtenerListaMarca(string.Empty);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }
            return pLista;
        }

        public List<Ramo> ListaDetalleTipoConsumo()
        {
            List<Ramo> pLista = new List<Ramo>();
            pLista = DataService.ObtenerListaRamoEmpresa(0, string.Empty);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }
            return pLista;
        }

        public List<Categoria> ListaCategoria()
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, 0, false);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }
            return pLista;
        }

        #endregion

        #region FiltrosPoblacion
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarSubCategoriasKonecta(int pCodigoCategoria)
        {
            //List<Categoria> pLista = new List<Categoria>();
            //pLista.Add(new Categoria { Codigo = 1, Descripcion = "SubCategoria1" + pCodigoCategoria, Padre = null });
            //pLista.Add(new Categoria { Codigo = 2, Descripcion = "SubCategoria2" + pCodigoCategoria, Padre = null });
            //pLista.Add(new Categoria { Codigo = 3, Descripcion = "SubCategoria3" + pCodigoCategoria, Padre = null });
            //pLista.Add(new Categoria { Codigo = 4, Descripcion = "SubCategoria4" + pCodigoCategoria, Padre = null });
            //pLista.Add(new Categoria { Codigo = 5, Descripcion = "SubCategoria5" + pCodigoCategoria, Padre = null });
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, pCodigoCategoria, true);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }

            return Json(pLista, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Patron de Consumo

        //[AcceptVerbs(HttpVerbs.Post)]
        private List<decimal> ConsumosxRamo()
        {
            decimal val;
            var list = DataService.ObtenerConsumosxRamo_MDX("");
            List<decimal> Valores = new List<decimal>();
            foreach (var item in list)
            {
                val = Convert.ToDecimal(item);
                Valores.Add(Math.Round(Convert.ToDecimal(item) / 10000));
            }

            return Valores;
        }

        private List<decimal> ConsumosxRamoxmesTrimestre()
        {

            decimal val;
            int sp = 0;
            var list = DataService.ObtenerConsumosxRamoxTrimestre_MDX("");
            List<decimal> Valores = new List<decimal>();
            foreach (string item in list)
            {
                if ((sp != 1) && (sp != 2) && (sp != 6) && (sp != 7) && (sp != 12) && (sp != 13))
                {
                    val = Convert.ToDecimal(item);
                    Valores.Add(Math.Round(Convert.ToDecimal(item) / 10000));
                }

                sp++;

            }

            return Valores;
        }


        #endregion

        #region PartialView

        [HttpGet]
        public ActionResult PartialTipoBeneficio(int id)

        {
    
            List<Empresa> empresas = CargarEmpresa();
            List<Beneficio> beneficios = new List<Beneficio>();
            List<SolicitudBeneficio> solicitudes = new List<SolicitudBeneficio>();
            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion == null)
                pConfiguracion = new ConfiguracionSubDivision();
            switch (id)
            {
                
                case 0:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Evento),"", pConfiguracion.Codigo));
                    break;
                case 1:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.PostAsignacion),"", pConfiguracion.Codigo));
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Cupon),"", pConfiguracion.Codigo));
                    break;
                case 2:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Articulo),"", pConfiguracion.Codigo));
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Publicidad),"", pConfiguracion.Codigo));
                    break;
                case 3:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Producto),"", pConfiguracion.Codigo));
                    break;
                case 4:
                    foreach (var item in empresas)
                    {
                        item.Solicitudes = ListaSolicitudes(0, item.Codigo);
                        item.IdSubdivision = id;
                    }
                    empresas = empresas.Where(x => x.Solicitudes.Count > 0).ToList();
                    return PartialView("Solicitudes", pConfiguracion == null ? new List<Empresa>() : pConfiguracion.Codigo == 0 ? new List<Empresa>() : empresas);
                default:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(0),"", pConfiguracion.Codigo));
                    break;
            }


            foreach (var emp in empresas)
            {
              
                emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo).ToList();
                emp.IdSubdivision = id;
            }
            empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();


          
            return PartialView("TipoBeneficio", pConfiguracion == null ? new List<Empresa>() : pConfiguracion.Codigo == 0 ? new List<Empresa>(): empresas);
        }

        [HttpGet]
        public ActionResult PartialTipoBeneficioEmpresa(int id, int empresa)
        {

            Empresa Actual = DataService.ObtenerEmpresa(empresa);
            List<SolicitudBeneficio> solicitudes = new List<SolicitudBeneficio>();
            List<Beneficio> beneficios = new List<Beneficio>();
            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion == null)
                pConfiguracion = new ConfiguracionSubDivision();
            switch (id)
            {

                case 0:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Evento), "", pConfiguracion.Codigo));
                    break;
                case 1:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.PostAsignacion), "", pConfiguracion.Codigo));
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Cupon), "", pConfiguracion.Codigo));
                    break;
                case 2:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Articulo), "", pConfiguracion.Codigo));
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Publicidad), "", pConfiguracion.Codigo));
                    break;
                case 3:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Producto), "", pConfiguracion.Codigo));
                    break;
                case 4:
                    Actual.Solicitudes = ListaSolicitudes(0, Actual.Codigo);
                    Actual.IdSubdivision = id;
                    return PartialView("TipoBeneficioEmpresa", pConfiguracion == null ? new Empresa() : pConfiguracion.Codigo == 0 ? new Empresa() : Actual);
                default:
                    beneficios.AddRange(ListaBeneficios(Convert.ToInt32(0), "", pConfiguracion.Codigo));
                    break;
            }


            

            Actual.Beneficios = beneficios.Where(x => x.Empresa.Codigo == Actual.Codigo).ToList();
            Actual.IdSubdivision = id;

            return PartialView("TipoBeneficioEmpresa", pConfiguracion == null ? new Empresa() : pConfiguracion.Codigo == 0 ? new Empresa() : Actual);
        }

        public ActionResult BuscarBeneficios(int pCodTipoBeneficio, string pDescripcionBeneficio)
        {
            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion == null)
                pConfiguracion = new ConfiguracionSubDivision();

            List<Empresa> listaEmpresas = CargarEmpresa();
            List<Beneficio> listaBeneficios = new List<Beneficio>();

            //if (pCodTipoBeneficio == 0)
            //    pCodTipoBeneficio = 5;

            switch (pCodTipoBeneficio)
            {
                case 0:
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Evento), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    break;
                case 1:
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.PostAsignacion), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Cupon), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    break;
                case 2:
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Articulo), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Publicidad), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    break;
                case 3:
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(TipoBeneficio.Producto), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    break;
                default:
                    listaBeneficios.AddRange(ListaBeneficios(Convert.ToInt32(0), pDescripcionBeneficio, pConfiguracion.CodSubDivision));
                    break;
            }

            foreach (var empresa in listaEmpresas)
            {
                empresa.Beneficios = listaBeneficios.Where(beneficio => beneficio.Empresa.Codigo == empresa.Codigo).ToList();
            }
            listaEmpresas = listaEmpresas.Where(emp => emp.Beneficios.Count > 0).ToList();

            return PartialView("TipoBeneficio", listaEmpresas);
        }
        #endregion

        #region Configuracion
        public ActionResult GuardarConfiguracion(Konecta.Modelo.ConfiguracionSubDivision pConfiguracion)
        {
            if (!ModelState.IsValid)
            {
                TempData["waring"] = "Debe seleccionar una subdivisión";
                pConfiguracion.Codigo = 0;
            }
            else
                TempData["waring"] = "";
            
            Session["configSubdivision"] = pConfiguracion;
            var territorio = DataService.ObtenerTerritorios(pConfiguracion.Codigo);
            Pais pais = new Pais();
            if (territorio != null)
                pais = DataService.ObtenerPaises(territorio.Count == 0 ? 0 : territorio.First().Pais.Codigo, "").FirstOrDefault();

            Territorio actual = territorio.Count == 0 ? null : territorio.First();
            Session["subdivision"] = pais.Des_PlantillaDivision[1];
            Session["Territorio"] = actual.Codigo;
            Session["NombreConfig"] = actual.Descripcion;
            Session["division"] = pais.Des_PlantillaDivision[0];
            Session["pais"] = pais.Descripcion;

            return RedirectToAction("Index");
        }
        #endregion
    }
}
