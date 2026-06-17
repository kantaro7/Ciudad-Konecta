using Konecta.Mercadeo.Models;
using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.IO;
using System.Text;
using Konecta.Mercadeo.Helpers;
using System.Web.Security;
using System.Globalization;
using System.Security.Principal;
using System.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;


/*
     CREADO
     @Autor: Saniuris Villazana
     @Versión:1
     @Fecha:30/03/2016
     @Descripcion: CREACIÓN DEl CONTROLADOR  ADMIN MAESTGROS
     */
/*
     modificado
     @Autor: SERGIO HERNANDEZ
     @Versión:1
     @Fecha:19/05/2016
     @Descripcion: se mejoararon y agregaron los metodos del controloodr, asi como se crearon nuevas vista parciales
     */
namespace Konecta.Mercadeo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminMaestroController : Controller
    {
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        DataSet datasetMaestros = new DataSet();
        public Beneficio beneficio = null;
        public List<string> listNombres = new List<string>();
        public List<string> listRegistros = new List<string>();
        public static List<SubDivisionTerritorial> subdivisionesxterritorio = new List<SubDivisionTerritorial>();

        // GET: /AdminMaestro/
        public ActionResult VistaMaestro()
        {
            if (TempData["message"] != null)
                ViewBag.MensajeCiudad = TempData["message"];

            if (TempData["tipo"] != null)
                ViewBag.Tipo = TempData["tipo"];

            if(TempData["Konectada"] == null)
                TempData["Konectada"] = new ConfiguracionSubDivision();
            
            ViewBag.Konectada = TempData["Konectada"];

            if(TempData["pantalla"] != null)
            {
                ViewBag.pantalla = TempData["pantalla"]; //subdivision = 1, 

            }

            CargarSet();
            ViewBag.Maestros = datasetMaestros.Tables[0];
            return View();
        }

        public ActionResult asd()
        {
            return null;
        }



        #region Funcionalidad nueva de edicion de maestros
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ActualizarRegistroCiudad(Modelo.SubDivisionTerritorial pCiudad)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            if (pCiudad.Division.Codigo == 0)
                return Json("error", JsonRequestBehavior.DenyGet);
            if (pCiudad.Descripcion.Trim() == "")
                return Json("error", JsonRequestBehavior.DenyGet);

            reglaNegocio.GuardarSubDivision(pCiudad);
            TempData["message"] = "Se ha modificado el registro";
            TempData["tipo"] = "1";
            return RedirectToAction("VistaMaestro");
        }

        public ActionResult EditarRegistroRamo(long pCod_Ramo,string pDescripcion="")
        {
            Konecta.Modelo.Ramo ramo = new Ramo();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            var listaRamo = reglaNegocio.ObtenerListaRamoEmpresa(pCod_Ramo, pDescripcion);

            ramo = listaRamo.FirstOrDefault(x => x.Codigo == pCod_Ramo);

            return PartialView("_EditarRamo", ramo);
        }
        public ActionResult ActualizarRegistroRamo(Modelo.Ramo pRamo)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            var ramo = reglaNegocio.ActualizarRamo(pRamo);
            TempData["message"] = "Se ha modificado el registro";
            TempData["tipo"] = "2";
            return RedirectToAction("VistaMaestro");
        }

        public ActionResult EditarRegistroEntrada(long pCod_Entrada)
        {
            List<Konecta.Modelo.TipoEntrada> ListaEntrada = new List<TipoEntrada>();
            Konecta.Modelo.TipoEntrada entrada = new TipoEntrada();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            ListaEntrada = reglaNegocio.ListarTipoEntrada();

            entrada = ListaEntrada.FirstOrDefault(x => x.Codigo == pCod_Entrada);

            return PartialView("_EditarTipoEntrada", entrada);
        }
        const string division_KEY = "DivisionTerritorial";
        public List<Konecta.Modelo.DivisionTerritorial> lstDivisiones
        {
            get { return System.Web.HttpContext.Current.Session[division_KEY] != null ? (List<Konecta.Modelo.DivisionTerritorial>)System.Web.HttpContext.Current.Session[division_KEY] : new List<DivisionTerritorial>(); }
            set { System.Web.HttpContext.Current.Session[division_KEY] = value; }
        }
        /// <summary>
        /// Autor: Julio Alchacoa
        /// Fecha inicio: 29/11/2016 
        /// Fecha final: cuando terminemos
        /// Descripcion: Nuevas funcionalidades de CRUD de maestros mediante modales, algunas funcionan otras no si vas a modificar algo de la funcionaldiad vieja es bajo tu propio riesgo
        /// </summary>

        public ActionResult EditarRegistoCiudad(long pCod_SubDivision, string pDescripcion, long pCod_Division, long pCod_Pais, decimal pLatitud, decimal pLongitud, bool pKonectada, long pCodKonectada)
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            if (lstDivisiones == null || lstDivisiones.Count == 0)
                lstDivisiones = rgl.ObtDivisionTerritorial();
 
            ViewBag.ListaPaises = new SelectList(CargarPaises(), "Codigo", "Descripcion");
            ViewBag.ListaDivisiones = new SelectList(rgl.ObtDivisionTerritorial(pCod_Pais),"Codigo", "Descripcion");
            return PartialView("_EditarCiudad", new SubDivisionTerritorial() { Codigo = pCod_SubDivision, Descripcion = pDescripcion, Konectada = pKonectada, CodKonectada = pCodKonectada, Pais = new Pais() { Codigo = pCod_Pais }, Division = new DivisionTerritorial() { Codigo = pCod_Division }, Latitud = pLatitud, Longitud = pLongitud });
        }
        public PartialViewResult _NuevaCiudad()
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            lstDivisiones = rgl.ObtDivisionTerritorial();
            
            ViewBag.ListaPaises = new SelectList(CargarPaises(), "Codigo", "Descripcion");
            return PartialView("_NuevaCiudad", new Konecta.Modelo.SubDivisionTerritorial());
        }



        public JsonResult GetDivisionesXIdPais(int pIdPais)
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return Json(new SelectList(rgl.ObtenerDivisionesTerritoriales(pIdPais), "Codigo", "Descripcion"));
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Descripción: obtiene las Divisiones, incluso, las que no tengan subdivisiones asociadas.
        /// @Fecha: 11/05/2017
        /// </summary>
        /// <param name="pIdPais"></param>
        /// <returns></returns>
        public JsonResult GetDivisionesXPais(int pIdPais)
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return Json(new SelectList(rgl.ObtenerDivisiones(pIdPais), "Codigo", "Descripcion"));
        }

        public JsonResult GetSubDivisionesXIdDivision(long pCodigoDiv)
        {
            return Json(new SelectList(ObtSubdivisiones(pCodigoDiv),"Codigo", "Descripcion"));
        }
       private List<SubDivisionTerritorial> ObtSubdivisiones(long pCodigoDiv)
        {
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return rgl.ObtSubDivisiones(0, pCodigoDiv).ToList().OrderBy(x => x.Descripcion).ToList().OrderBy(x => x.Descripcion).ToList();


        }
        private List<Pais> CargarPaises()
        {
            List<Pais> paises = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return rgl.ObtenerPaises(0,"").Where(x => x.Codigo != 0).ToList().ToList().OrderBy(x => x.Descripcion).ToList();
        }
        private List<Pais> CargarPaisesConDivySubdivisiones()
        {
            List<Pais> paises = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            return rgl.ObtenerPaises(0,"").Where(x => x.Codigo != 0).ToList().ToList().OrderBy(x => x.Descripcion).ToList();
        }
        public PartialViewResult _NuevoRamo()
        {
            return PartialView("_NuevoRamo", new Ramo());
        }

        public PartialViewResult _NuevoEntrada()
        {
            return PartialView("_NuevoEntrada", new TipoEntrada()); 
        }

        public ActionResult InsertarRegistroCiudad(Konecta.Modelo.SubDivisionTerritorial pCiudad)
        {
            try
            {
                if (pCiudad.Division.Codigo == 0)
                    return Json("error", JsonRequestBehavior.DenyGet);
                if(pCiudad.Descripcion.Trim() == "")
                    return Json("error", JsonRequestBehavior.DenyGet);


                InsertarCiudad(pCiudad);
                TempData["message"] = "Registro exitoso";
                TempData["tipo"] = "1";
                Pais pais = DataService.ObneterPaisPorCodigo(pCiudad.Pais.Codigo);
                if (pCiudad.Konectada)
                    TempData["Konectada"] = new ConfiguracionSubDivision() { Codigo = 1, CodSubDivision = pCiudad.Codigo, CodPais = pCiudad.Pais.Codigo, CodDivision = pCiudad.Division.Codigo, Descripcion = pCiudad.Descripcion + " - " + pais.Descripcion};
                else
                    TempData["Konectada"] = new ConfiguracionSubDivision();

            }
            catch (Exception)
            {
                TempData["message"] = "Error al insertar el registro";
            }
            return RedirectToAction("VistaMaestro");
        }

        public ActionResult InsertarRegistroRamo(Konecta.Modelo.Ramo pRamo)
        {
            try
            {
                InsertarRamo(pRamo);
                TempData["message"] = "Registro exitoso";
                TempData["tipo"] = "2";
            }
            catch (Exception)
            {
                TempData["message"] = "Error al insertar el registro";
            }
            return RedirectToAction("VistaMaestro");
        }

        public ActionResult InsertarRegistroEntrada(Konecta.Modelo.TipoEntrada pTipoEntrada)
        {
            try
            {
                InsertarTipoEntrada(pTipoEntrada);
                TempData["message"] = "Registro exitoso";
                TempData["tipo"] = "3";
            }
            catch (Exception)
            {
                TempData["message"] = "Error al insertar el registro";
            }
            return RedirectToAction("VistaMaestro");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ActualizarEntrada(Modelo.TipoEntrada pTipoEntrada)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            var ciudad = reglaNegocio.ActualizarTipoEntrada(pTipoEntrada);
            TempData["message"] = "Se ha modificado el registro";
            TempData["tipo"] = "3";
            return RedirectToAction("VistaMaestro");
        }




        #endregion

        #region konecta viejo


        public List<String> CargarLista()
        {
            var lista = new List<string>();
            lista.Add("Ciudades");
            lista.Add("Estatus");
            lista.Add("Marcas");
            lista.Add("Profesionales");
            lista.Add("Ramos");
            lista.Add("Roles");
            lista.Add("TipoRamo");
            lista.Add("TiposBeneficios");
            lista.Add("TiposCategorias");
            lista.Add("TiposEventos");
            lista.Add("TipoEntrada");
            // Iterate through the list.
            return lista;
        }

        //[AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        public ActionResult LLenar(string tabla)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            datasetMaestros = reglaNegocio.ObtenerDataMaestro(tabla);
            ViewBag.Maestros = datasetMaestros.Tables[0];
            //ViewBag.Maestros.Columns[0];

            return PartialView("~/Views/AdminMaestro/_VistaParcial.cshtml", ViewBag.Maestros);

        }

        [HttpGet]
        public void CargarSet()
        {
            Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
            //Cargamos nuestro dataset con las tablas maestras seleccionadas
            datasetMaestros = DataService.ObtenerDataMaestro("Ciudades");
        }
       

        //[HttpPost]
        //public ActionResult VistaMaestro(string nombreMaestro)
        //{
        //    datasetMaestros = DataService.ObtenerDataMaestro(nombreMaestro);        
        //    DataTableCollection tables = datasetMaestros.Tables;

        //    foreach (DataTable tablasMaestros in tables)
        //    {
        //        foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
        //        {
        //            string nombreCampo = (column.ColumnName);
        //            //string nombreCampo = row.ColumnName.ToString();
        //            listNombres.Add(nombreCampo);
        //        }

        //        foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
        //        {
        //            for (int i = 0; i < tablasMaestros.Columns.Count; i++)
        //            {
        //                string tabla = tablasMaestros.TableName.ToString();
        //                string nombreRegistro = row[i].ToString();

        //                listRegistros.Add(nombreRegistro);
        //            }
        //        }
        //        ViewBag.Maestros = tablasMaestros;
        //    }

        //    return View();
        //}
        /*
       @Autor: SERGIO HERNANDEZ
       @Versión:1
       @Fecha:19/05/2016
       @Descripcion: //vista  parcial para cargar las tablas  de los maestro
       */
        //vista  parcial para cargar las tablas maestros profesiones, Ramos,tipo Rol,Tipo Categoria
        public ActionResult cargaTabla(string nombreMaestro)
        {
            datasetMaestros = DataService.ObtenerDataMaestro(nombreMaestro);
            DataTableCollection tables = datasetMaestros.Tables;

            int pageSize = 5;
            int rows = datasetMaestros.Tables[0].Rows.Count;
            int pages = (rows + pageSize - 1) / pageSize;
        
            foreach (DataTable tablasMaestros in tables)
            {
                foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
                {
                    string nombreCampo = (column.ColumnName);
                    //string nombreCampo = row.ColumnName.ToString();
                    listNombres.Add(nombreCampo);
                }
                foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
                {
                    for (int i = 0; i < tablasMaestros.Columns.Count; i++)
                    {
                        string tabla = tablasMaestros.TableName.ToString();
                        string nombreRegistro = row[i].ToString();

                        listRegistros.Add(nombreRegistro);
                    }
                }

                DataView dv = tablasMaestros.DefaultView;
                dv.Sort = "Des_Ramo";
                DataTable tablasMaestrosSorted = dv.ToTable();

                ViewBag.Maestros = tablasMaestrosSorted;
            }
            return PartialView();
        }
        //vista  parcial para cargar la tabla maestro Tipo Entrada
        public ActionResult cargaTablaTentrada(string nombreMaestro)
        {
            datasetMaestros = DataService.ObtenerDataMaestro(nombreMaestro);
            DataTableCollection tables = datasetMaestros.Tables;

            int pageSize = 5;
            int rows = datasetMaestros.Tables[0].Rows.Count;
            int pages = (rows + pageSize - 1) / pageSize;

            foreach (DataTable tablasMaestros in tables)
            {
                foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
                {
                    string nombreCampo = (column.ColumnName);
                    //string nombreCampo = row.ColumnName.ToString();
                    listNombres.Add(nombreCampo);
                }
                foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
                {
                    for (int i = 0; i < tablasMaestros.Columns.Count; i++)
                    {
                        string tabla = tablasMaestros.TableName.ToString();
                        string nombreRegistro = row[i].ToString();

                        listRegistros.Add(nombreRegistro);
                    }
                }
                DataView dv = tablasMaestros.DefaultView;
                dv.Sort = "nombre";
                DataTable tablasMaestrosSorted = dv.ToTable();
                ViewBag.Maestros = tablasMaestrosSorted;
            }
            return PartialView();
        }
        //vista  parcial para cargar la tabla maestro Ciudad
        public ActionResult cargaTablaCiudad(string nombreMaestro ="")
        {
            var ListaSubdivisiones = DataService.ObtSubDivisiones();
            //DataTableCollection tables = datasetMaestros.Tables;
            ////DataTableCollection ciudadesOrdenadas;
            //List<string> ciudades = new List<string>();

            //int pageSize = 5;
            //int rows = datasetMaestros.Tables[0].Rows.Count;
            //int pages = (rows + pageSize - 1) / pageSize;

            //foreach (DataTable tablasMaestros in tables)
            //{
            //    foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
            //    {
            //        string nombreCampo = (column.ColumnName);
            //        listNombres.Add(nombreCampo);
            //    }
            //    foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
            //    {
            //        for (int i = 0; i < tablasMaestros.Columns.Count; i++)
            //        {
            //            string tabla = tablasMaestros.TableName.ToString();
            //            string nombreRegistro = row[i].ToString();

            //            listRegistros.Add(nombreRegistro);

            //        }
            //    }
            //    //ViewBag.Maestros = tablasMaestros.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();

            //    DataView dv = tablasMaestros.DefaultView;
            //    dv.Sort = "Des_Ciudad";
            //    DataTable tablasMaestrosSorted = dv.ToTable();

            //    ViewBag.Maestros = tablasMaestrosSorted;
            //}          
            ViewBag.SubDivisiones = ListaSubdivisiones;
            return PartialView();
        }
        #region Territorio
        public ActionResult cargaTablaTerritorio()
        {
            try
            {
                ViewBag.ListaTerritorios = DataService.ObtenerTerritorios();
                return PartialView();
            }
            catch (Exception e)
            {

                return Json(e.Message, JsonRequestBehavior.DenyGet);
            }
        }

        public ActionResult EditarTerritorio(int pCodigo, int pPais, string pDescripcion, bool pActivo)
        {
           
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();

            var paises = CargarPaisesConDivySubdivisiones();
            if (paises != null && paises.Count > 0)
                paises = paises.Where(x => x.Codigo == pPais).ToList();

            ViewBag.ListaPaises = new SelectList(paises, "Codigo", "Descripcion");
            ViewBag.Divisiones = new SelectList(DataService.ObtDivisionTerritorial(pPais), "Codigo", "Descripcion");

            subdivisionesxterritorio = rgl.ObtSubdivisionesxTerritorio(pCodigo);
            ViewBag.ListaSubxTerritorio = subdivisionesxterritorio;
            ViewBag.CodPais = pPais;

            return PartialView("_EditarTerritorio", new Territorio() { Codigo = pCodigo, Descripcion = pDescripcion, Activo = pActivo, Pais = new Pais() { Codigo = pPais} });
        }

        public PartialViewResult _NuevoTerritorio()
        {
            subdivisionesxterritorio = new List<SubDivisionTerritorial>();
            Konecta.ReglasNegocio.LogicaNegocio rgl = new Konecta.ReglasNegocio.LogicaNegocio();
            var paises = CargarPaisesConDivySubdivisiones();
            ViewBag.ListaPaises = new SelectList(paises, "Codigo", "Descripcion");

            return PartialView("_NuevoTerritorio", new Territorio());
        }

        public ActionResult AgregarSubdivision(int codigo, bool actio, int codregistro)
        {
            if (codregistro > 0)
            {
                subdivisionesxterritorio.ForEach(x =>
                {
                    if (x.Codigo == codigo)
                        x = new SubDivisionTerritorial() { Codigo = codigo, Konectada = actio, Id_xTerritorio = codregistro} ;
                });
            }
            else
                subdivisionesxterritorio.Add(new SubDivisionTerritorial() { Codigo = codigo, Konectada = actio, Id_xTerritorio = codregistro });

            return Json(JsonRequestBehavior.DenyGet);
        }

        public ActionResult EliminarSubdivision(int codigo)
        {
            if (codigo> 0)
                subdivisionesxterritorio.Remove(subdivisionesxterritorio.Find(x => x.Codigo == codigo));
            return Json(JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult InsertarTerritorio(Konecta.Modelo.Territorio pTerritorio)
        {
            try
            {
                if(subdivisionesxterritorio.Count > 0)
                {
                    pTerritorio.Subdivisiones = subdivisionesxterritorio;
                    pTerritorio.Pais = subdivisionesxterritorio.First().Pais;
                    pTerritorio.Codigo = DataService.GuardarTerritorio(pTerritorio);
                    TempData["message"] = "Registro exitoso";
                    TempData["tipo"] = "4";

                }else
                    return Json("Error", JsonRequestBehavior.DenyGet);
                


            }
            catch (Exception)
            {
                TempData["message"] = "Error al insertar el registro";
            }
            return RedirectToAction("VistaMaestro");
        }

        #endregion
        //vista  parcial para cargar la tabla maestro Marca
        public ActionResult cargaTablaMarca(string nombreMaestro)
        {
            datasetMaestros = DataService.ObtenerDataMaestro(nombreMaestro);
            DataTableCollection tables = datasetMaestros.Tables;

            int pageSize = 5;
            int rows = datasetMaestros.Tables[0].Rows.Count;
            int pages = (rows + pageSize - 1) / pageSize;

            foreach (DataTable tablasMaestros in tables)
            {
                foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
                {
                    string nombreCampo = (column.ColumnName);
                    //string nombreCampo = row.ColumnName.ToString();
                    listNombres.Add(nombreCampo);
                }
                foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
                {
                    for (int i = 0; i < tablasMaestros.Columns.Count; i++)
                    {
                        string tabla = tablasMaestros.TableName.ToString();
                        string nombreRegistro = row[i].ToString();

                        listRegistros.Add(nombreRegistro);
                    }
                }
                //ViewBag.Maestros = tablasMaestros.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                ViewBag.Maestros = tablasMaestros;
            }
            return PartialView();
        }
        //vista  parcial para cargar la tabla maestro Marca
        public ActionResult cargaTablaRoles(string nombreMaestro)
        {
            datasetMaestros = DataService.ObtenerDataMaestro(nombreMaestro);
            DataTableCollection tables = datasetMaestros.Tables;

            int pageSize = 5;
            int rows = datasetMaestros.Tables[0].Rows.Count;
            int pages = (rows + pageSize - 1) / pageSize;

            foreach (DataTable tablasMaestros in tables)
            {
                foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
                {
                    string nombreCampo = (column.ColumnName);
                    //string nombreCampo = row.ColumnName.ToString();
                    listNombres.Add(nombreCampo);
                }
                foreach (DataRow row in tablasMaestros.Rows)//Se recorre por Fila la tabla seleccionada.
                {
                    for (int i = 0; i < tablasMaestros.Columns.Count; i++)
                    {
                        string tabla = tablasMaestros.TableName.ToString();
                        string nombreRegistro = row[i].ToString();

                        listRegistros.Add(nombreRegistro);
                    }
                }
                //ViewBag.Maestros = tablasMaestros.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                ViewBag.Maestros = tablasMaestros;
            }
            return PartialView();
        }
        [HttpGet]
        public ActionResult AgregarMaestros(string nombreMaestro)
        {
            try
            {

                return PartialView();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*
       @Autor: SERGIO HERNANDEZ
       @Versión:1
       @Fecha:19/05/2016
       @Descripcion: // controlador para  eliminar el registro  de la tabla maestro
       */
        [HttpPost]
        public ActionResult eliminarregistro(string nombreMaestro, string nColumna, int codigo)
        {
            var registro = DataService.EliminarFilaMaestro(nombreMaestro, nColumna, codigo);
            return View("vistaMaestro");
        }
        ///
        [HttpPost]
        public ActionResult Insertar(string pNombre, string[] Campos)
        {
            try
            {
                var x = Campos[0];

                switch (pNombre)
                {
                    case "Estatus":
                        //Estatus
                        InsertarEstatus(Campos);
                        return View("vistaMaestro");
                    case "TipoRamo":
                        //TipoRamo
                        InsertarTipoRamo(Campos);
                        TempData["tipo"] = "2";
                        return View("vistaMaestro");
                    case "Marcas":
                        //Marcas
                        InsertarMarca(Campos);
                        return View("vistaMaestro");
                    case "TiposRoles":
                        
                        //Tiposroles
                        InsertarTipoRoles(Campos);
                        return View("vistaMaestro");
                    case "Profesiones":
                        //Profesiones
                        InsertarProfesion(Campos);
                        return View("vistaMaestro");
                    //case "Ramos":
                    //    //Ramos
                    //    InsertarRamo(Campos);
                    ////    return View("vistaMaestro");
                    //case "TipoEntrada":
                    //    //Tipo Entrada
                    //    InsertarTipoEntrada(Campos);
                    //    return View("vistaMaestro");
                    case "Roles":
                        //Roles
                        InsertarRol(Campos);
                        return View("vistaMaestro");
                    case "TiposBeneficios":
                        //TiposBeneficios
                        InsertarTipoBeneficio(Campos);
                        return View("vistaMaestro");
                    case "TiposCategorias":
                        //TiposCategorias
                        InsertarTipoCategoria(Campos);
                        return View("vistaMaestro");
                    case "TiposEventos":
                        //TiposEventos
                        InsertarTipoEvento(Campos);
                        return View("vistaMaestro");
                    //case "Ciudades":
                    //    //Ciudades
                    //    InsertarCiudad(Campos);
                    //    return View("vistaMaestro");
                }
             
                return Json(JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }

        #endregion

        #region Data
        public void InsertarEstatus(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Estatus _ModeloEstatus = new Konecta.Modelo.Estatus();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            try
            {

                _ModeloEstatus.Descripcion = listCampos[1].ToString().Trim();//DesEstatus
                reglaNegocio.InsertarEstatus(_ModeloEstatus);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void InsertarTipoRamo(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            try
            {
                int codRamo = Int32.Parse(listCampos[1].ToString().Trim());
                String descripcion = listCampos[2].ToString().Trim();
                reglaNegocio.InsertarTipoRamo(codRamo, descripcion);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertarTipoEntrada(Konecta.Modelo.TipoEntrada pTipoEntrada)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoEntrada _ModeloEntrada = new Konecta.Modelo.TipoEntrada();
            //List<string> listCampos = new List<string>();
            //foreach (string item in Campos)
            //{
            //    listCampos.Add(item);
            //}
            try
            {
                //_ModeloEntrada.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarTipoEntrada(pTipoEntrada);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertarMarca(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Marca _ModeloMarca = new Konecta.Modelo.Marca();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            try
            {

                int idDistribuido = Int32.Parse(listCampos[1].ToString().Trim());
                _ModeloMarca.Descripcion = listCampos[2].ToString().Trim();
                reglaNegocio.InsertarMarca(_ModeloMarca, idDistribuido);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertarProfesion(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Profesion _ModeloProfesion = new Konecta.Modelo.Profesion();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            try
            {
                _ModeloProfesion.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarProfesion(_ModeloProfesion);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertarRamo(Konecta.Modelo.Ramo pRamo)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ramo _ModeloRamo = new Konecta.Modelo.Ramo();
            //List<string> listCampos = new List<string>();
            //foreach (string item in Campos)
            //{
            //    listCampos.Add(item);
            //}

            try
            {
                //_ModeloRamo.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarRamo(pRamo);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public ActionResult GuardarKonectada(long pCodKonectada, bool pKonectada, long pCodSubDivision)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                var item = new SubDivisionTerritorial() { CodKonectada = pCodKonectada, Konectada = pKonectada, Codigo = pCodSubDivision };

                reglaNegocio.GuardarSubDivisionKonectada(item);
                var itemActualizado = reglaNegocio.ObtSubDivisiones(pCodSubDivision, 0);
                return Json(new { success = true, responseText = itemActualizado.Count > 0 ? itemActualizado.First().CodKonectada.ToString():"0" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
               
                throw e; 
            }
        }

        public ActionResult GuardarCiudadenTerritorio(long pCodigo, bool pKonectada)
        {
            try
            {
                subdivisionesxterritorio.Find(x => x.Id_xTerritorio == pCodigo).Konectada = pKonectada;
                return Json(new { success = true, responseText = "0" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {

                throw e;
            }
        }


        public void InsertarRol(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Rol _ModeloRol = new Konecta.Modelo.Rol();
            Konecta.Modelo.TipoRol _ModeloTipoRol = new Konecta.Modelo.TipoRol();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }


            try
            {

                _ModeloTipoRol.Codigo = Int32.Parse(listCampos[1].ToString());
                _ModeloRol.Tipo = _ModeloTipoRol;
                _ModeloRol.Descripcion = listCampos[2].ToString().Trim();

                string activo = listCampos[3].ToString();

                if (activo == "False" || activo == "false")
                {
                    _ModeloRol.Activo = false;
                }
                else
                {
                    _ModeloRol.Activo = true;
                }

                reglaNegocio.InsertarRol(_ModeloRol);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void InsertarTipoBeneficio(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoBeneficio _ModeloTipoBeneficio = new Konecta.Modelo.TipoBeneficio();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }



            try
            {


                _ModeloTipoBeneficio.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarTipoBeneficio(_ModeloTipoBeneficio);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void InsertarTipoRoles(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoRol _ModeloTipoRol = new Konecta.Modelo.TipoRol();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }


            try
            {


                _ModeloTipoRol.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertTipoRol(_ModeloTipoRol);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertarTipoCategoria(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoCategoria _ModeloTipoCategoria = new Konecta.Modelo.TipoCategoria();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }

            //_ModeloTipoCategoria.Descripcion = listCampos[0].ToString();

            try
            {

                _ModeloTipoCategoria.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarTipoCategoria(_ModeloTipoCategoria);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void InsertarTipoEvento(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoEvento _ModeloTipoEvento = new Konecta.Modelo.TipoEvento();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }

            try
            {
                _ModeloTipoEvento.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarTipoEvento(_ModeloTipoEvento);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertarCiudad(Konecta.Modelo.SubDivisionTerritorial pCiudad)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<string> listCampos = new List<string>();
            //foreach (string item in Campos)
            //{
            //    listCampos.Add(item);
            //}
            //listCampos.RemoveAt(0);     
            try
            {

                //int codigo_estado = Int32.Parse(listCampos[1].ToString().Trim());
                //_ModeloCiudad.Descripcion = listCampos[2].ToString().Trim();

                reglaNegocio.GuardarSubDivision(pCiudad);
                TempData["tipo"] = "1";
                
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Modificar(string pNombre, String[] Campos)
        {
            try
            {
                var x = Campos[0];
                switch (pNombre)
                {
                    case "Estatus":
                        //Estatus
                        ModificarEstatus(Campos);
                        return View("vistaMaestro");
                    case "TipoRamo":
                        //TipoRamo
                        TempData["tipo"] = "2";
                        ModificarTipoRamo(Campos);
                        return View("vistaMaestro");
                    case "Marcas":
                        //Marcas
                        ModificarMarca(Campos);
                        return View("vistaMaestro");
                    case "TiposRoles":
                        //Tiposroles
                        ModificarTipoRoles(Campos);
                        return View("vistaMaestro");
                    case "Profesiones":
                        //Profesiones
                        ModificarProfesion(Campos);
                        return View("vistaMaestro");
                    //case "TipoEntrada":
                    //    //Tipo Entrada
                    //    ModificarTipoEntrada(Campos);
                    //    return View("vistaMaestro");
                    case "Ramos":
                        //Ramos
                        ModificarRamo(Campos);
                        return View("vistaMaestro");
                    case "Roles":
                        //Roles
                        ModificarRol(Campos);
                        return View("vistaMaestro");
                    case "TiposBeneficios":
                        //TiposBeneficios
                        ModificarTipoBeneficio(Campos);
                        return View("vistaMaestro");
                    case "TiposCategorias":
                        //TiposCategorias
                        ModificarTipoCategoria(Campos);
                        return View("vistaMaestro");
                    case "TiposEventos":
                        //TiposEventos
                        ModificarTipoEvento(Campos);
                        return View("vistaMaestro");
                    case "Ciudades":
                        //Ciudades
                        ModificarCiudad(Campos);
                        return View("vistaMaestro");
                }

                return Json(JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        public void ModificarEstatus(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Estatus _ModeloEstatus = new Konecta.Modelo.Estatus();

            List<string> listCampos = Campos[0].Split(',').ToList();


            try
            {

                _ModeloEstatus.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloEstatus.Descripcion = listCampos[1].ToString();//DesEstatus
                reglaNegocio.ActualizarEstatus(_ModeloEstatus);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void ModificarTipoRamo(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<string> listCampos = Campos[0].Split(',').ToList();


            try
            {

                int codRamo = Int32.Parse(listCampos[0].ToString());
                String descripcion = listCampos[1].ToString();
                int codIndex = Int32.Parse(listCampos[2].ToString());
                reglaNegocio.ActualizarTipoRamo(codRamo, descripcion, codIndex);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void ModificarMarca(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Marca _ModeloMarca = new Konecta.Modelo.Marca();
            List<string> listCampos = Campos[0].Split(',').ToList();


            try
            {
                _ModeloMarca.Codigo = Convert.ToInt32(listCampos[0]);
                int idDistribuido = Int32.Parse(listCampos[1].ToString());
                _ModeloMarca.Descripcion = listCampos[2].ToString();
                reglaNegocio.ActualizarMarca(_ModeloMarca, idDistribuido);



            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void ModificarProfesion(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Profesion _ModeloProfesion = new Konecta.Modelo.Profesion();
            List<string> listCampos = Campos[0].Split(',').ToList();


            try
            {
                _ModeloProfesion.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloProfesion.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarProfesion(_ModeloProfesion);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void ModificarRamo(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ramo _ModeloRamo = new Konecta.Modelo.Ramo();
            List<string> listCampos = Campos[0].Split(',').ToList();
            //listCampos.RemoveAt(0);
           

            try
            {
                _ModeloRamo.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloRamo.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarRamo(_ModeloRamo);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void ModificarRol(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Rol _ModeloRol = new Konecta.Modelo.Rol();
            Konecta.Modelo.TipoRol _ModeloTipoRol = new Konecta.Modelo.TipoRol();
            List<string> listCampos = Campos[0].Split(',').ToList();


            try
            {
                _ModeloRol.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloTipoRol.Codigo = Int32.Parse(listCampos[1].ToString());
                _ModeloRol.Tipo = _ModeloTipoRol;
                _ModeloRol.Descripcion = listCampos[2].ToString();

                string activo = listCampos[3].ToString();

                if (activo == "False" || activo == "false")
                {
                    _ModeloRol.Activo = false;
                }
                else
                {
                    _ModeloRol.Activo = true;
                }

                reglaNegocio.ActualizarRol(_ModeloRol);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void ModificarTipoBeneficio(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoBeneficio _ModeloTipoBeneficio = new Konecta.Modelo.TipoBeneficio();
            List<string> listCampos = Campos[0].Split(',').ToList();



            try
            {

                _ModeloTipoBeneficio.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloTipoBeneficio.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarTipoBeneficio(_ModeloTipoBeneficio);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        //public void ModificarTipoEntrada(string[] Campos)
        //{

        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    Konecta.Modelo.TipoEntrada _ModeloTipoEntrada = new Konecta.Modelo.TipoEntrada();
        //    List<string> listCampos = Campos[0].Split(',').ToList();



        //    try
        //    {

        //        _ModeloTipoEntrada.Codigo = Convert.ToInt32(listCampos[0]);
        //        _ModeloTipoEntrada.Descripcion = listCampos[1].ToString();
        //        reglaNegocio.ActualizarTipoEntrada(_ModeloTipoEntrada);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        public void ModificarTipoRoles(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoRol _ModeloTipoRol = new Konecta.Modelo.TipoRol();
            List<string> listCampos = Campos[0].Split(',').ToList();



            try
            {

                _ModeloTipoRol.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloTipoRol.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarTipoRol(_ModeloTipoRol);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void ModificarTipoCategoria(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoCategoria _ModeloTipoCategoria = new Konecta.Modelo.TipoCategoria();
            List<string> listCampos = Campos[0].Split(',').ToList();

           

            try
            {
                _ModeloTipoCategoria.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloTipoCategoria.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarTipoCategoria(_ModeloTipoCategoria);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void ModificarTipoEvento(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoEvento _ModeloTipoEvento = new Konecta.Modelo.TipoEvento();
            List<string> listCampos = Campos[0].Split(',').ToList();
            try
            {
                _ModeloTipoEvento.Codigo = Convert.ToInt32(listCampos[0]);
                _ModeloTipoEvento.Descripcion = listCampos[1].ToString();
                reglaNegocio.ActualizarTipoEvento(_ModeloTipoEvento);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void ModificarCiudad(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ciudad _ModeloCiudad = new Konecta.Modelo.Ciudad();
            List<string> listCampos = Campos[0].Split(',').ToList();
            try
            {
                _ModeloCiudad.Codigo = Convert.ToInt32(listCampos[0]);
                int codigo_estado = Int32.Parse(listCampos[1].ToString());
                _ModeloCiudad.Descripcion = listCampos[2].ToString();
                reglaNegocio.ActualizarCiudad(_ModeloCiudad, codigo_estado);
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        #endregion

    }

}


