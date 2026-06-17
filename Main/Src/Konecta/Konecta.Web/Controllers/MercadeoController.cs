using Konecta.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace Konecta.Web.Controllers
{
    public class MercadeoController : Controller
    {
        //
        // GET: /Mercadeo/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PatronesResultados()
        {
            return View();
        }


        public ActionResult DetallePatron() {

            return View();
        
        }
        public ActionResult AnalisisResultados()
        {

            return View();

        }

        public ActionResult GenerarPromocion() {

            return View();
        
        }

        public ActionResult PermutacionCategorias() {
            return View();
        }

        public ActionResult dummy() {
            return View();
        }

        public ActionResult ResumenResultados() {
            return View();
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult BuscarAvances(int Categoria)
        {
            int []aux  =new int[10];
            aux[0] = Categoria;
            DataTable dt = cargarcategorias(aux);
            List<ptnCat> Value = new List<ptnCat>();
            Value = FiltroPatron(dt);
            if(Categoria>0){
                //var lsit=Value.Where(a=> a.Codigo!=Categoria);
                var lsit = Value.OrderByDescending(p=>p.Valor).Where(p=>p.Valor>0);
                return Json(lsit,JsonRequestBehavior.DenyGet);
            }

            return Json(Value.OrderByDescending(p => p.Valor).Where(p => p.Porcentaje > 0), JsonRequestBehavior.DenyGet);
        }



        class resumencategoria {
            int consumidorestotales;

            public int Consumidorestotales
            {
                get { return consumidorestotales; }
                set { consumidorestotales = value; }
            }
            int consumidorescategoria;

            public int Consumidorescategoria
            {
                get { return consumidorescategoria; }
                set { consumidorescategoria = value; }
            }            
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ResumenTotal(int Categoria)
        {
            #region obtener data
            DataSet ds = new DataSet();
            string file = Server.MapPath("~/Controllers");
            ds.ReadXml(file + "\\DataPatrones.xml");
            #endregion

            DataSet dsaux = new DataSet();
            DataTable dt = ds.Tables[0];

            DataTable row;
            row = new DataTable();
            DataTable dttable = new DataTable();
            int val = 0;
            row.Columns.Add("TClientes");

            int[] id = new int[10];
            id[0] = 0;
            int[] idaux = new int[10];
            idaux[0] = Categoria;
            int i = clientesvarios(ds.Tables[0], id, true);
            int x = clientesvarios(ds.Tables[0], idaux, true);
            resumencategoria rc = new resumencategoria() { 
                Consumidorescategoria = x,
                Consumidorestotales = i
            };
            

            //int[] aux = new int[10];
            //aux[0] = Categoria;
            //DataTable dt = cargarcategorias(aux);
            //List<ptnCat> Value = new List<ptnCat>();
            //Value = FiltroPatron(dt);
            if (Categoria > 0)
            {
                //var lsit=Value.Where(a=> a.Codigo!=Categoria);
                var lsit = rc;
                return Json(lsit, JsonRequestBehavior.DenyGet);
            }

            return Json(rc, JsonRequestBehavior.DenyGet);
        }

        private void FiltroPatron(List<ptnCat> listCategoria)
        {

            //listCategoria.Add(new ptnCat() { Codigo = 1, Nombre = "Televisores", Valor = 112 });
            //listCategoria.Add(new ptnCat() { Codigo = 2, Nombre = "Computadoras", Valor = 110 });
            //listCategoria.Add(new ptnCat() { Codigo = 3, Nombre = "Whisky", Valor = 200 });
            //listCategoria.Add(new ptnCat() { Codigo = 4, Nombre = "Boleto Adulto", Valor = 230 });
            //listCategoria.Add(new ptnCat() { Codigo = 5, Nombre = "Boleto Nino", Valor = 230 });
        }

        private List<ptnCat> FiltroPatron(DataTable listCategoria)
        {
            ptnCat p = new ptnCat();
            List<ptnCat> l = p.ptnCatdev(listCategoria);
            return l;
        }

        #region carga de patrones y datos
        public DataTable cargarcategorias(int []id)
        {

            DataSet ds = new DataSet();
            string file = Server.MapPath("~/Controllers");
            ds.ReadXml(file + "\\DataPatrones.xml");


            DataSet dsaux = new DataSet();
            DataTable dt = ds.Tables[0];
            
            dsaux.Tables.Add("categorias");
            dsaux.Tables["categorias"].Columns.Add("idCategoria", Type.GetType("System.Int16"));
            dsaux.Tables["categorias"].Columns.Add("Categoria", Type.GetType("System.String"));
            dsaux.Tables["categorias"].Columns.Add("Cantidad", Type.GetType("System.Int64"));
            dsaux.Tables["categorias"].Columns.Add("Cantidadpersonas", Type.GetType("System.Int64"));
            dsaux.Tables["categorias"].Columns.Add("Seleccion", Type.GetType("System.Boolean"));

            //clPatrones clpat = new clPatrones();
            DataTable dtaux = GetPatrones(id, true);
            for (int i = 3; i < dt.Columns.Count; i++)
            {
                dsaux.Tables["categorias"].Rows.Add(i - 2, dt.Columns[i].ColumnName, int.Parse(dtaux.Rows[0][dt.Columns[i].ColumnName].ToString()), int.Parse(dtaux.Rows[1][dt.Columns[i].ColumnName].ToString()), false);
            }


            return dsaux.Tables["categorias"];
        }
        string GetCategorias(string patrones)
        {
            string ret = patrones;
            //if (dgcategorias.ItemsSource != null)
            //{
            //    foreach (DataRowView item in (DataView)dgcategorias.ItemsSource)
            //    {
            //        if ((Boolean)item["Seleccion"] == true)
            //        {

            //            ret += ((ret != string.Empty) ? "#" : string.Empty) + item["Categoria"].ToString();
            //            //ret = item["Categoria"].ToString();
            //        }
            //    }
            //}
            return ret;
        }

        public DataTable GetPatrones(int []id, Boolean incluyente)
        {

            #region obtener data
            DataSet ds = new DataSet();
            string file = Server.MapPath("~/Controllers");
            ds.ReadXml(file + "\\DataPatrones.xml");
            #endregion

            DataSet dsaux = new DataSet();
            DataTable dt = ds.Tables[0];

            DataTable row;
            row = new DataTable();
            DataTable dttable = new DataTable();
            int val = 0;
            int valclientes = 0;
            row.Columns.Add("TClientes");
            //int tclientes = clientes(ds.PATRONES, columnbase);
            int tclientes = clientesvarios(ds.Tables[0], id, incluyente);
            for (int i = 3; i < dt.Columns.Count; i++)
            {
                row.Columns.Add(dt.Columns[i].ColumnName);
                //val = ocurrencias(ds.PATRONES, columnbase, dt.Columns[i].ColumnName, ref tclientes);
                val = ocurrenciasvarios(ds.Tables[0], id, i-2, ref tclientes, incluyente);
                valclientes = ocurrenciasvariosclientes(ds.Tables[0], id, i - 2, ref tclientes, true);
                if (row.Rows.Count == 0)
                {
                    row.Rows.Add(tclientes, val);
                    row.Rows.Add(0, valclientes);
                }
                else
                {
                    //row.Rows[0][dt.Columns[i].ColumnName] = ocurrencias(ds.PATRONES, columnbase, dt.Columns[i].ColumnName, ref tclientes);
                    row.Rows[0][dt.Columns[i].ColumnName] = ocurrenciasvarios(ds.Tables[0], id, i-2, ref tclientes, true);
                    row.Rows[1][dt.Columns[i].ColumnName] = ocurrenciasvariosclientes(ds.Tables[0], id, i - 2, ref tclientes, true);
                }
            }
            return row;
        }

        public DataTable GetPatronesClientes(int[] id, Boolean incluyente)
        {

            #region obtener data
            DataSet ds = new DataSet();
            string file = Server.MapPath("~/Controllers");
            ds.ReadXml(file + "\\DataPatrones.xml");
            #endregion

            DataSet dsaux = new DataSet();
            DataTable dt = ds.Tables[0];

            DataTable row;
            row = new DataTable();
            DataTable dttable = new DataTable();
            int val = 0;
            row.Columns.Add("TClientes");
            //int tclientes = clientes(ds.PATRONES, columnbase);
            int tclientes = clientesvarios(ds.Tables[0], id, incluyente);
            for (int i = 3; i < dt.Columns.Count; i++)
            {
                row.Columns.Add(dt.Columns[i].ColumnName);
                //val = ocurrencias(ds.PATRONES, columnbase, dt.Columns[i].ColumnName, ref tclientes);
                val = ocurrenciasvarios(ds.Tables[0], id, i - 2, ref tclientes, incluyente);
                if (row.Rows.Count == 0)
                {
                    row.Rows.Add(tclientes, val);
                }
                else
                {
                    //row.Rows[0][dt.Columns[i].ColumnName] = ocurrencias(ds.PATRONES, columnbase, dt.Columns[i].ColumnName, ref tclientes);
                    row.Rows[0][dt.Columns[i].ColumnName] = ocurrenciasvarios(ds.Tables[0], id, i - 2, ref tclientes, true);
                }
            }
            return row;
        }

        int clientesvarios(DataTable dt, int[] columnbase, Boolean incluyente)
        {
            string sql = " 0 = 0 ";
            foreach (int item in columnbase)
            {
                if (item != 0)
                {
                    DataTable dtaux1 = dt.Select(sql).CopyToDataTable();
                    string column = dtaux1.Columns[item + 2].ColumnName;
                    sql += ((sql != string.Empty) ? " " + ((incluyente) ? " and " : " or ") + " " : " ") + " [" + column + "]=1 ";
                }
            }
            int clientesaux = 0;
            DataTable dtaux = dt.Select(sql).CopyToDataTable();
            foreach (DataRow item in dtaux.Rows)
            {
                clientesaux += int.Parse(item["n personas"].ToString());
            }
            return clientesaux;
        }

        public int ocurrenciasvarios(DataTable dt, int []id, int columncomparacion, ref int clientes, Boolean incluyente)
        {
            Boolean bandera = true;
            string sql = " 0 = 0 ";
            string column = string.Empty;
            foreach (int item in id)
            {
                
                    if (item == columncomparacion)
                        bandera = false;
                    if (item != 0)
                    {
                        DataTable dtaux1 = dt.Select(sql).CopyToDataTable();
                        column = dtaux1.Columns[item + 2].ColumnName;
                        sql += ((sql != string.Empty) ? " " + ((incluyente) ? " and " : " or ") + " " : " ") + " [" + column + "]=1 ";
                    }
                
            }

            DataTable dtaux = dt.Select(sql).CopyToDataTable();
            column = dtaux.Columns[columncomparacion+2].ColumnName;
            if (bandera)
                return dtaux.Select("[" + column + "]=1").Length;
            else
                return dtaux.Select(sql).Length;


        }

        public int ocurrenciasvariosclientes(DataTable dt, int[] id, int columncomparacion, ref int clientes, Boolean incluyente)
        {
            Boolean bandera = true;
            string sql = " 0 = 0 ";
            string column = string.Empty;
            foreach (int item in id)
            {

                if (item == columncomparacion)
                    bandera = false;
                if (item != 0)
                {
                    DataTable dtaux1 = dt.Select(sql).CopyToDataTable();
                    column = dtaux1.Columns[item + 2].ColumnName;
                    sql += ((sql != string.Empty) ? " " + ((incluyente) ? " and " : " or ") + " " : " ") + " [" + column + "]=1 ";
                }

            }

            DataTable dtaux = dt.Select(sql).CopyToDataTable();
            column = dtaux.Columns[columncomparacion + 2].ColumnName;
            if (bandera)
            {
                int nclientes = 0;
                foreach (DataRow item in dtaux.Select("[" + column + "]=1"))
                {
                    nclientes += int.Parse(item["N PERSONAS"].ToString());
                }
                return nclientes;
                //dtaux.Select("[" + column + "]=1");
            }
            else
            {
                int nclientes = 0;
                foreach (DataRow item in dtaux.Select("[" + column + "]=1"))
                {
                    nclientes += int.Parse(item["N PERSONAS"].ToString());
                }
                return nclientes;
            }
                //return dtaux.Select(sql).Length;
        }

        #endregion


    }
}
