using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Mercadeo.Controllers
{
    public class DefaultController : Controller
    {
        //
        // GET: /Default/

        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();

        #region Vistas

        public ActionResult Index()
        {
            List<Empresa> empresas = CargarEmpresa();
            List<Beneficio> beneficios = ListaBeneficios();
            //ViewBag.ListBeneficios = ListaBeneficios();
            foreach (var emp in empresas)
            {
                emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo).ToList();
            }
            empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();

            
            ViewBag.ListaEmpresaBeneficio = empresas.ToList();
            
            return View(empresas);
        
        
        }

        //public List<Konecta.Modelo.TipoBeneficio> _Layout()
       
        //{
        //    List<Konecta.Modelo.TipoBeneficio> lstBeneficios = DataService.ObtenerListaTiposBeneficio();
        //    Konecta.Modelo.TipoBeneficio tb = new Konecta.Modelo.TipoBeneficio() { Codigo = -1, Descripcion = "Todas" };
        //    ViewBag.LayoutTipoBenef = lstBeneficios;

        //    return lstBeneficios;
        //}
        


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

        public List<Beneficio> ListaBeneficios()
        {
            List<Beneficio> pLista = new List<Beneficio>();
            pLista = DataService.ObtenerListaBeneficios(Beneficio.Activo);

            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
                p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
            }
            return pLista;
        }



        public List<Empresa> CargarEmpresa()
        {

            List<Konecta.Modelo.Empresa> ListEmpresas = new List<Empresa>();
            ListEmpresas.Add(new Konecta.Modelo.Empresa() { Codigo = -1, Descripcion = "Todas" });
            ListEmpresas = DataService.ObtenerListaEmpresasActivas();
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
            pLista = DataService.ObtenerCategoria(0, string.Empty, 0,false);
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
            var list=DataService.ObtenerConsumosxRamo_MDX("");
            List<decimal> Valores = new List<decimal>();
            foreach (var item in list)
            {
                val = Convert.ToDecimal(item);
                Valores.Add(Math.Round(Convert.ToDecimal(item) / 10000));
            }

            return Valores;
        }

        private List<decimal> ConsumosxRamoxmesTrimestre() {
            
            decimal val;
            int sp=0;
            var list = DataService.ObtenerConsumosxRamoxTrimestre_MDX("");
            List<decimal> Valores = new List<decimal>();
            foreach (string item in list)
            {
                if((sp!=1)&&(sp!=2)&&(sp!=6)&&(sp!=7)&&(sp!=12)&&(sp!=13)){
                    val = Convert.ToDecimal(item);
                    Valores.Add(Math.Round(Convert.ToDecimal(item) / 10000));
                }

                sp++;
               
            }

            return Valores;
        }
        
        
        #endregion


        #region PartialView

        //public ActionResult Navegador(int id)
        //{
        //    List<Empresa> empresas = CargarEmpresa();
        //    List<Beneficio> beneficios = ListaBeneficios();

        //    if (id != 0)
        //    {
        //        foreach (var emp in empresas)
        //        {
        //            emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo && x.TipoBeneficio.Codigo == id).ToList();
        //        }
        //        empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();
        //    }
        //    else
        //    {
        //        foreach (var emp in empresas)
        //        {
        //            emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo ).ToList();
        //        }
        //        empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();
        //    }

            

           
        //    return PartialView("TipoBeneficio", empresas);
        //}


        public ActionResult PartialTipoBeneficio(int id)
        {

            List<Empresa> empresas = CargarEmpresa();
            List<Beneficio> beneficios = ListaBeneficios();

            

            if (id != 0)
            {
                foreach (var emp in empresas)
                {
                    emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo && x.TipoBeneficio.Codigo == id).ToList();
                }
                empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();

                //foreach (var item in empresas)
                //{
                //    foreach (var item2 in item.Beneficios)
                //    {
                //        List<MedioDifusion> m = DataService.ObtenerMediosDifusionxBeneficioFirstOrDefault(item2.Codigo);
                //        item2.MediosDifusion = m;
                //    }
                //}
            }
            else
            {
                foreach (var emp in empresas)
                {
                    emp.Beneficios = beneficios.Where(x => x.Empresa.Codigo == emp.Codigo && (x.TipoBeneficio.Codigo != 5 && x.TipoBeneficio.Codigo != 8 && x.TipoBeneficio.Codigo != 9)).ToList();
                }
                empresas = empresas.Where(x => x.Beneficios.Count > 0).ToList();
            }



            return PartialView("TipoBeneficio",empresas);
        }
        #endregion
    }
}
