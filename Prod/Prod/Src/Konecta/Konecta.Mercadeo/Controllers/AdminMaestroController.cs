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
using PagedList;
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

    public class AdminMaestroController : Controller
    {
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        DataSet datasetMaestros = new DataSet();
        public Beneficio beneficio = null;
        public List<string> listNombres = new List<string>();
        public List<string> listRegistros = new List<string>();
        // GET: /AdminMaestro/
        public ActionResult VistaMaestro()
        {
            CargarSet();
            ViewBag.Maestros = datasetMaestros.Tables[0];
            return View();
        }

        //public ActionResult Index()
        //{
        //    ViewBag.marca = ListaDetalleMarcas();
        //    ViewBag.Lista = CargarLista();
        //    //String nombre = Request["nombre"].ToString();
        //    CargarSet();
        //    ViewBag.Maestros = datasetMaestros.Tables[0];
        //    //tablasMaestros = datasetMaestros.Tables[0];
        //    DataTableCollection tables = datasetMaestros.Tables;
        //    foreach (DataTable tablasMaestros in tables)
        //    {
        //        foreach (DataColumn column in tablasMaestros.Columns)//Se recorre la fila de para obtener el nombre de los campos.
        //        {
        //            string nombreCampo = (column.ColumnName);
        //            //string nombreCampo = row.ColumnName.ToString();



        //            //listRegistros.Add(nombreRegistro);
        //        }
        //        //foreach (DataColumn column in )//Se recorre por columna la tabla seleccionada.
        //        //                 
        //        //}
        //    }
        //    //ViewBag.Registro = listRegistros;
        //    //ViewBag.Nombres = listNombres;

        //    return View();
        //}
        // carga la lista de las tablas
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
                //ViewBag.Maestros = tablasMaestros.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                ViewBag.Maestros = tablasMaestros;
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
                //ViewBag.Maestros = tablasMaestros.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                ViewBag.Maestros = tablasMaestros;
            }
            return PartialView();
        }
        //vista  parcial para cargar la tabla maestro Ciudad
        public ActionResult cargaTablaCiudad(string nombreMaestro)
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
                    case "Ramos":
                        //Ramos
                        InsertarRamo(Campos);
                        return View("vistaMaestro");
                    case "TipoEntrada":
                        //Tipo Entrada
                        InsertarTipoEntrada(Campos);
                        return View("vistaMaestro");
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
                    case "Ciudades":
                        //Ciudades
                        InsertarCiudad(Campos);
                        return View("vistaMaestro");
                }

                return Json(JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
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
        public void InsertarTipoEntrada(string[] Campos)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoEntrada _ModeloEntrada = new Konecta.Modelo.TipoEntrada();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            try
            {
                _ModeloEntrada.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarTipoEntrada(_ModeloEntrada);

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
        public void InsertarRamo(string[] Campos)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ramo _ModeloRamo = new Konecta.Modelo.Ramo();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }

            try
            {
                _ModeloRamo.Descripcion = listCampos[1].ToString().Trim();
                reglaNegocio.InsertarRamo(_ModeloRamo);

            }
            catch (Exception ex)
            {
                throw ex;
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

        public void InsertarCiudad(string[] Campos)
        {


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ciudad _ModeloCiudad = new Konecta.Modelo.Ciudad();
            List<string> listCampos = new List<string>();
            foreach (string item in Campos)
            {
                listCampos.Add(item);
            }
            //listCampos.RemoveAt(0);     
            try
            {

                int codigo_estado = Int32.Parse(listCampos[1].ToString().Trim());
                _ModeloCiudad.Descripcion = listCampos[2].ToString().Trim();
                reglaNegocio.InsertarCiudad(_ModeloCiudad, codigo_estado);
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


