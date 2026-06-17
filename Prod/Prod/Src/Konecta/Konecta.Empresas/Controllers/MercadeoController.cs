using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Empresas.Controllers
{
    public class MercadeoController : Controller
    {


        /// <summary>
        /// clase para toda la data
        /// </summary>
        public class data
        {
            List<personas> personasxconsumos;

            public List<personas> Personasxconsumos
            {
                get { return personasxconsumos; }
                set { personasxconsumos = value; }
            }
            List<productositem> productostop;

            public List<productositem> Productostop
            {
                get { return productostop; }
                set { productostop = value; }
            }
            List<personasitem> personastop;

            public List<personasitem> Personastop
            {
                get { return personastop; }
                set { personastop = value; }
            }
            List<personasitem> personaslista;

            public List<personasitem> Personaslista
            {
                get { return personaslista; }
                set { personaslista = value; }
            }
            List<productositem> productoslista;

            public List<productositem> Productoslista
            {
                get { return productoslista; }
                set { productoslista = value; }
            }
        }

        /// <summary>
        /// clase de personas con consumos
        /// </summary>
        public class personas
        {
            int idcliente;

            public int Idcliente
            {
                get { return idcliente; }
                set { idcliente = value; }
            }

            string nombre;

            public string Nombre
            {
                get { return nombre; }
                set { nombre = value; }
            }
            public List<cproductos> Lproductos;

            //public List<cproductos> Lproductos
            //{
            //    get { return lproductos; }
            //    set { lproductos = value; }
            //}
        }

        /// <summary>
        /// clase de productos y frecuencias totales
        /// </summary>
        public class productositem
        {
            int idproducto;

            public int Idproducto
            {
                get { return idproducto; }
                set { idproducto = value; }
            }
            string descripcion;

            public string Descripcion
            {
                get { return descripcion; }
                set { descripcion = value; }
            }
            int frecuencia;

            public int Frecuencia
            {
                get { return frecuencia; }
                set { frecuencia = value; }
            }
        }

        /// <summary>
        /// clase de personas y consumos totales
        /// </summary>
        public class personasitem
        {
            int idcliente;

            public int Idcliente
            {
                get { return idcliente; }
                set { idcliente = value; }
            }
            string nombre;

            public string Nombre
            {
                get { return nombre; }
                set { nombre = value; }
            }
            decimal monto;

            public decimal Monto
            {
                get { return monto; }
                set { monto = value; }
            }
        }

        /// <summary>
        /// clase de productos interna a la lista de personas con datos de consumos por producto
        /// </summary>
        public class cproductos
        {
            int idproducto;

            public int Idproducto
            {
                get { return idproducto; }
                set { idproducto = value; }
            }
            public string NombreProducto {get; set;}

            string alias;

            public string Alias
            {
                get { return alias; }
                set { alias = value; }
            }

            int vecescompras;

            public int Vecescompras
            {
                get { return vecescompras; }
                set { vecescompras = value; }
            }
            decimal unidadescompradas;

            public decimal Unidadescompradas
            {
                get { return unidadescompradas; }
                set { unidadescompradas = value; }
            }
            decimal montocomprado;

            public decimal Montocomprado
            {
                get { return montocomprado; }
                set { montocomprado = value; }
            }

            public bool Ind { get; set; }
        }


        //
        // GET: /Mercadeo/
        public class Personas
        {
            public int[] consumos = new int[30];
            public int TotalSiempre { get; set; }
        }

        /// <summary>
        /// Vista de la pantalla para los usuarios de mercadeo para visualizar los patrones de consumos de un cliente
        /// </summary>
        /// /// <param name="pid"></param> 
        /// <returns></returns>
        public ActionResult Index(int? pid)
        {
            
            DataSet ds = new DataSet();          

            if (pid != null)
            {
                DataSet ds2 = new DataSet();
                ds2.ReadXml(Server.MapPath("~/App_Data/") + "resumenpersonaspatronfinal.xml");

                ds.Tables.Add(ds2.Tables[0].Copy());
                ds.Tables.Add(ds2.Tables[2].Copy());
            }
            else {

                DataSet ds2 = new DataSet();
                ds2.ReadXml(Server.MapPath("~/App_Data/") + "resumenpersonaspatron.xml");

                ds.Tables.Add(ds2.Tables[0].Copy());
                ds.Tables.Add(ds2.Tables[2].Copy());
            }

            ViewBag.id = pid;
            ViewBag.ds = ds;
            
            return View();
        }

        public const string vecescompradas = "vecescompradas";
        public const string montoconsumidos = "montoconsumidos";
        public const string cantidadesconsumidas = "cantidadesconsumidas";
        public const string productos = "productos";
        public const string clientes = "clientes";


        /// <summary>
        /// Vista para la busqueda avanzada de los patrones de consumo
        /// </summary>
        public ActionResult BusquedaAvanzada()
        {
            return View();
        }

        public ActionResult Mapa()
        {
            return View();
        }

        public ActionResult mostrarImagen(string img, string ext)
        {
            var path = Server.MapPath("~/Content/img/imagenesMercadeo");
            var file = string.Format("{0}.{1}", img, ext);
            var tipo = string.Format("image/{0}", ext);
            var fullPath = Path.Combine(path, file);
            return File(fullPath, tipo, file);
        }
        public static List<Personas> ObtenerConsumos()
        {
            Random rand = new Random(78);
            List<Personas> lpersonas = new List<Personas>();
            Personas per;
            for (int i = 0; i < 300; i++)
            {
                per = new Personas();
                for (int j = 0; j < 30; j++)
                {
                    per.consumos[j] = rand.Next(0, 4);

                }
                lpersonas.Add(per);
            }
            return lpersonas;
        }

        /// <summary>
        /// Obtener el patron de consumo de cada una de las personas en BD
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ObtenerPoblacion()
        {
            DataSet dsDataCargada = new DataSet();
            dsDataCargada.ReadXml(Server.MapPath("~/App_Data/") + "patronproductospersonas.xml");

            data datapersonas = new data();

            List<personas> lpersonas = ObtenerPersonas(dsDataCargada);

            List<personasitem> lpersonastop = new List<personasitem>();
            List<productositem> lproductostop = new List<productositem>();
            List<personasitem> lpersonasTotales = new List<personasitem>();
            List<productositem> lproductosTotales = new List<productositem>();

            lpersonastop = ObtenerTopPersonas(lpersonas, 5);
            lproductostop = ObtenerTopProductos(lpersonas, 5);
            lpersonasTotales = ObtenerTopPersonas(lpersonas);
            lproductosTotales = ObtenerTopProductos(lpersonas);


            ActualizarListaProductoPersonas(lpersonas, lpersonastop, lproductostop);


            datapersonas.Personasxconsumos = lpersonas;           
            datapersonas.Personastop = lpersonastop;            
            datapersonas.Productostop = lproductostop;            
            datapersonas.Personaslista = lpersonasTotales;            
            datapersonas.Productoslista = lproductosTotales;

            return Json(new
            {
                datapersonas = datapersonas
            });
        }



        #region Consulltas de patrones de consumo

        /// <summary>
        /// Obtener top de personas por consumo
        /// </summary>
        /// <param name="lPersonas">lista de personas con todos los datos para poder filtrar el top ordenado por consumo</param>
        /// <param name="nTop"></param>
        /// <returns></returns>
        public static List<personasitem> ObtenerTopPersonas(List<personas> lPersonas, int nTop)
        {
            List<personasitem> lPersonasItem = new List<personasitem>();
            personasitem PersonasItem = new personasitem();
            foreach (personas item in lPersonas)
            {
                PersonasItem = new personasitem();
                PersonasItem.Nombre = item.Nombre;
                PersonasItem.Idcliente = item.Idcliente;
                foreach (cproductos itemProductos in item.Lproductos)
                {
                    PersonasItem.Monto += itemProductos.Montocomprado;
                }
                lPersonasItem.Add(PersonasItem);
            }
            return lPersonasItem.OrderByDescending(a => a.Monto).Take<personasitem>(nTop).ToList<personasitem>();
        }

        /// <summary>
        /// sobrecarga del metodo anterior para obtener toda la lista de personas sin ningun ordenamiento, ni top
        /// </summary>
        /// <param name="lPersonas"></param>
        /// <returns></returns>
        public static List<personasitem> ObtenerTopPersonas(List<personas> lPersonas)
        {
            List<personasitem> lPersonasItem = new List<personasitem>();
            personasitem PersonasItem = new personasitem();
            foreach (personas item in lPersonas)
            {
                PersonasItem = new personasitem();
                PersonasItem.Nombre = item.Nombre;
                PersonasItem.Idcliente = item.Idcliente;
                foreach (cproductos itemProductos in item.Lproductos)
                {
                    PersonasItem.Monto += itemProductos.Montocomprado;
                }
                lPersonasItem.Add(PersonasItem);
            }
            return lPersonasItem;
        }

        /// <summary>
        /// Obtener top de productos por mayor frecuencia
        /// </summary>
        /// <param name="lPersonas"></param>
        /// <param name="nTop"></param>
        /// <returns></returns>
        public static List<productositem> ObtenerTopProductos(List<personas> lPersonas, int nTop)
        {
            List<productositem> lProductosItem = new List<productositem>();
            productositem ProductosItem = new productositem();
            foreach (personas item in lPersonas)
            {

                foreach (cproductos itemProductos in item.Lproductos)
                {
                    ProductosItem = lProductosItem.Find(p => p.Idproducto == itemProductos.Idproducto);
                    if (ProductosItem != null)
                    {
                        ProductosItem.Frecuencia += itemProductos.Vecescompras;
                    }
                    else
                    {
                        ProductosItem = new productositem();
                        ProductosItem.Descripcion = itemProductos.NombreProducto;
                        ProductosItem.Idproducto = itemProductos.Idproducto;
                        ProductosItem.Frecuencia = itemProductos.Vecescompras;
                        lProductosItem.Add(ProductosItem);
                    }
                }
            }
            return lProductosItem.OrderByDescending(p => p.Frecuencia).Take(nTop).ToList<productositem>();
        }

        /// <summary>
        /// sobrecarga del metodo anterior para obtener toda la lista de productos sin ningun ordenamiento, ni top
        /// </summary>
        /// <param name="lPersonas"></param>
        /// <returns></returns>
        public static List<productositem> ObtenerTopProductos(List<personas> lPersonas)
        {
            List<productositem> lProductosItem = new List<productositem>();
            productositem ProductosItem = new productositem();
            foreach (personas item in lPersonas)
            {

                foreach (cproductos itemProductos in item.Lproductos)
                {
                    ProductosItem = lProductosItem.Find(p => p.Idproducto == itemProductos.Idproducto);
                    if (ProductosItem != null)
                    {
                        ProductosItem.Frecuencia += itemProductos.Vecescompras;
                    }
                    else
                    {
                        ProductosItem = new productositem();
                        ProductosItem.Descripcion = itemProductos.NombreProducto;
                        ProductosItem.Idproducto = itemProductos.Idproducto;
                        ProductosItem.Frecuencia = itemProductos.Vecescompras;
                        lProductosItem.Add(ProductosItem);
                    }
                }
            }
            return lProductosItem;
        }

        /// <summary>
        /// Metodo para obtener el listado de personas que entraron en el patron de consumo
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        public static List<personas> ObtenerPersonas(DataSet ds)
        {
            List<personas> lPersonas = new List<personas>();
            personas per;
            int id = 0;
            string alias;
            string columna = string.Empty;
            cproductos p = new cproductos();
            int idcliente = 0;
            foreach (DataRow filas in ds.Tables[vecescompradas].Rows)
            {
                
                per = new personas();
                per.Lproductos = new List<cproductos>();
                id = 0;
                foreach (DataColumn columnas in ds.Tables[vecescompradas].Columns)
                {
                    id = id + 1;
                    if (columnas.ColumnName.ToLower() == "idcliente")
                    {
                        idcliente = int.Parse(filas["idcliente"].ToString());
                        per.Idcliente = int.Parse(filas["idcliente"].ToString());
                        per.Nombre = ds.Tables[clientes].Select("idcliente = '" + filas["idcliente"].ToString() + "'")[0]["nombre"].ToString();
                    }
                    else
                    {
                        alias = "SKU" + id;

                        string a = ds.Tables[productos].Select("idproducto = '" + columnas.ColumnName.ToString() + "'")[0]["Descripcion"].ToString();
                        columna = columnas.ColumnName;
                        //Console.WriteLine(filas[columna].ToString());
                        p = new cproductos()
                        {
                            Idproducto = int.Parse(columnas.ColumnName.ToString()),
                            Alias = alias,
                            Vecescompras = filas[columna].ToString() == "" ? 0 : int.Parse(filas[columna].ToString().Replace('.', ',')),
                            NombreProducto = ds.Tables[productos].Select("idproducto = '" + columnas.ColumnName.ToString() + "'")[0]["Descripcion"].ToString(),
                            Montocomprado = ds.Tables[montoconsumidos].Select("idcliente = '" + idcliente + "'")[0][columna].ToString() == string.Empty ? 0 : decimal.Parse(ds.Tables[montoconsumidos].Select("idcliente = '" + idcliente + "'")[0][columna].ToString().Replace('.', ',')),
                            Unidadescompradas = ds.Tables[cantidadesconsumidas].Select("idcliente = '" + idcliente + "'")[0][columna].ToString() == string.Empty ? 0 : decimal.Parse(ds.Tables[cantidadesconsumidas].Select("idcliente = '" + idcliente + "'")[0][columna].ToString().Replace('.', ','))
                        };
                        per.Lproductos.Add(p);
                    }
                }
                lPersonas.Add(per);
            }
            return lPersonas;
        }

        public static void ActualizarListaProductoPersonas(List<personas> lPersonas, List<personasitem> ltoppersonas, List<productositem> ltopproductos)
        {
            personas auxper = new personas();
            int i = 0;
            foreach (personasitem item in ltoppersonas)
            {
                auxper = lPersonas.Find(p => p.Idcliente == item.Idcliente);
                auxper.Lproductos.Find(y => y.Idproducto == ltopproductos[i].Idproducto).Ind = true;
                i++;
            }
        }


        #endregion

    }
}
