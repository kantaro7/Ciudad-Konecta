using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Modelo;
using System.Data;
using System.IO;
using System.Web.Mvc;

namespace Konecta.Empresas.Controllers
{
    public class DefaultController : Controller
    {
        //
        // GET: /Empresas/
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();

        #region Vistas

        [Authorize]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Vista del DASHBOARD de las marcas y socios
        /// <param name="pPeriodo"></param>Periodo en el que se mostrara la informacion del DASHBOARD
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public ActionResult Dashboard(string pPeriodo=null)
        {
            if (pPeriodo == null || (pPeriodo != "1" && pPeriodo != "15" && pPeriodo != "30"))
            {
                ViewBag.Periodo = 1;
            }
            else
            {
                ViewBag.Periodo = pPeriodo;
            }

            Helpers.ProveedoresRoles helper = new Helpers.ProveedoresRoles();
            var Rol = helper.GetRolesForUser(User.Identity.Name.ToString());
            
            ObtenerConsumosxHora();
            ObtenerUnidadesxHora();

            ObtenerConsumosDia();
            ObtenerUnidadesDia();

            ObtenerConsumosxEmpresa();
            ObtenerUnidadesxEmpresa();

            #region revisar promerio de hora
            //ViewBag.PromedioxHora = (ViewBag.ConsumoxDia[0]) / 8760;
            //ViewBag.PromedioUxHora = (ViewBag.UxDia[0]) / 8760;
            ViewBag.PromedioxHora =  8760;
            ViewBag.PromedioUxHora = 354;
            #endregion
            return View();
        }

        [Authorize]
        public ActionResult DetalleDashboard(int codcategoria, int periodo, int idproducto, int idpatron)
        {
            //int codcategoria, int periodo, int idproducto, int idpatron
            try
            {
                DataSet ds = DataService.ObtenerDetalleCategoriasPatron(codcategoria, periodo, idproducto, idpatron);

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
                ViewBag.DetalleCategoria = ds.Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return View();
        }
        [Authorize]
        public ActionResult AnalisisPoblacion()
        {
            return View();
        }

        [Authorize]
        public ActionResult Promociones()
        {
            ViewBag.ListSolicitudBeneficio = ListaSolicitudBeneficio();
            ViewBag.ListEstatus = ListaEstatus();
            return View();
        }

        [Authorize]
        public ActionResult DetallePromociones(long pSolicitud)
        {
            ViewBag.SolicitudBeneficio = ObtenerSolicitudBeneficio(pSolicitud);
            return View();
        }

        [Authorize]
        public ActionResult SolicitudPromociones(long? pCodProducto, int? pPeriodo, int? pCodPatron, string Valor)
        {
            ViewBag.Mensaje = Valor;
            ViewBag.CodPoducto = (pCodProducto != null) ? pCodProducto : 0;
            ViewBag.Periodo = (pPeriodo != null) ? pPeriodo : 0;
            ViewBag.CodPatron = (pCodPatron != null) ? pCodPatron : 0;
            return View();
        }

        #endregion



        #region Dashboard

        #region Consumos

        /// <summary>
        /// Metodo para obtener los consumos por dias de una marca o socio.
        /// </summary>
        /// <returns></returns>
        private void ObtenerConsumosDia()
        {
            Modelo.Rol rol = null;
            try
            {
                if (User.Identity.Name != string.Empty)
                    rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();

                List<Cons_UnidxDescripcion> Lista = new List<Cons_UnidxDescripcion>();
                if (rol.Codigo == 3)
                {
                    Lista = DataService.ObtenerConsumoxDiaSemanaxAliado(int.Parse(rol.Compania.Codigo.ToString()), 1, "Consumos");
                }
                else
                {
                    Lista = DataService.ObtenerConsumoxDiaSemanaxSocio(int.Parse(rol.Compania.Codigo.ToString()), 1, "Consumos");
                }
                 
                List<decimal> Valores = new List<decimal>();
                foreach (Cons_UnidxDescripcion item in Lista)
                {
                    Valores.Add(Math.Round(Convert.ToDecimal(item.Cons_Unid)));
                }

                ViewBag.ConsumoxDia = Valores;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Metodo para obtener los consumos por empresas de una marca o socio.
        /// </summary>
        /// <returns></returns>
        private void ObtenerConsumosxEmpresa()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                var result = DataService.ObtenerConsumoxDiaSemanaxMarcaxEmpresa("", rol.Compania.Codigo.ToString(), "Consumos");
                decimal val;
                List<decimal> Valores = new List<decimal>();
                foreach (string item in result)
                {
                    val = Convert.ToDecimal(item);
                    Valores.Add(Math.Round(Convert.ToDecimal(item)));

                }


                ViewBag.xEmpresa = Valores;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            

        }

        /// <summary>
        /// Metodo para obtener los consumos por horas de una marca o socio.
        /// </summary>
        /// <returns></returns>
        private void ObtenerConsumosxHora()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();

                List<Cons_UnidxDescripcion> ListaConsumo = new List<Cons_UnidxDescripcion>();
                if (rol.Codigo == 3)
                {
                    ListaConsumo = DataService.ObtenerConsumoxHoraxAliado(int.Parse(rol.Compania.Codigo.ToString()), 1, "Consumos");
                }
                else {
                    ListaConsumo = DataService.ObtenerConsumoxHoraxSocio(int.Parse(rol.Compania.Codigo.ToString()), 1, "Consumos");
                }


                List<decimal> Valores = new List<decimal>();
                List<decimal> Lista = new List<decimal>();

                foreach (Cons_UnidxDescripcion item in ListaConsumo)
                {
                    Valores.Add(Math.Round(Convert.ToDecimal(item.Cons_Unid)));
                }

                Lista.Add(Valores[1] + Valores[2] + Valores[3]);
                Lista.Add(Valores[4] + Valores[5] + Valores[6]);
                Lista.Add(Valores[7] + Valores[8] + Valores[9]);
                Lista.Add(Valores[10] + Valores[11] + Valores[12]);

                ViewBag.xHora = Lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        #endregion

        #region Unidades

        private void ObtenerUnidadesDia()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();

                List<Cons_UnidxDescripcion> Lista = new List<Cons_UnidxDescripcion>();
                if (rol.Codigo == 3)
                {
                    Lista = DataService.ObtenerConsumoxDiaSemanaxAliado(int.Parse(rol.Compania.Codigo.ToString()), 1, "Unidades");
                }
                else
                {
                    Lista = DataService.ObtenerConsumoxDiaSemanaxSocio(int.Parse(rol.Compania.Codigo.ToString()), 1, "Unidades");
                }

                List<decimal> Valores = new List<decimal>();
                foreach (Cons_UnidxDescripcion item in Lista)
                {
                    Valores.Add(Math.Round(Convert.ToDecimal(item.Cons_Unid)));
                }
                ViewBag.UxDia = Valores;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ObtenerUnidadesxEmpresa()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                var result = DataService.ObtenerConsumoxDiaSemanaxMarcaxEmpresa("", rol.Compania.Codigo.ToString(), "Unidades");
                decimal val;
                List<decimal> Valores = new List<decimal>();
                foreach (string item in result)
                {
                    val = Convert.ToDecimal(item);
                    Valores.Add(Math.Round(Convert.ToDecimal(item)));

                }


                ViewBag.UxEmpresa = Valores;
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }

        private void ObtenerUnidadesxHora()
        {
            try
            {
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();

                List<Cons_UnidxDescripcion> ListaConsumo = new List<Cons_UnidxDescripcion>();
                if (rol.Codigo == 3)
                {
                    ListaConsumo = DataService.ObtenerConsumoxHoraxAliado(int.Parse(rol.Compania.Codigo.ToString()), 1, "Unidades");
                }

                List<decimal> Valores = new List<decimal>();
                foreach (Cons_UnidxDescripcion item in ListaConsumo)
                {
                    Valores.Add(Math.Round(Convert.ToDecimal(item.Cons_Unid)));

                }

                #region revisar
                List<decimal> Lista = new List<decimal>();
                //Lista.Add(Valores[1] + Valores[2] + Valores[3]);
                //Lista.Add(Valores[4] + Valores[5] + Valores[6]);
                //Lista.Add(Valores[7] + Valores[8] + Valores[9]);
                //Lista.Add(Valores[10] + Valores[11] + Valores[12]);
                Lista.Add(32500);
                Lista.Add(42102);
                Lista.Add(60124);
                Lista.Add(74620);
                #endregion
                ViewBag.UxHora = Lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #endregion



        #region Data

        public SolicitudBeneficio ObtenerSolicitudBeneficio(long pCodigoSolicitudPromocion)
        {
            SolicitudBeneficio beneficio = null;
            try
            {
                if (pCodigoSolicitudPromocion != 0)
                {
                    beneficio = DataService.ObtenerSolicitudBeneficio(pCodigoSolicitudPromocion, 0, string.Empty, 0,2)[0];
                    beneficio.Imagen = verificarBytesxImagen(beneficio.Imagen);
                    beneficio.Descipcion = beneficio.Descipcion.Trim();
                    beneficio.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(beneficio.Estatus.Codigo.ToString())).Descripcion;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return beneficio;
        }

        public List<SolicitudBeneficio> ListaSolicitudBeneficio()
        {
            List<SolicitudBeneficio> pLista = null;
            try
            {
                //List<SolicitudBeneficio> pLista = DataService.ObtenerSolicitudBeneficio(0, 0, string.Empty,SolicitudBeneficio.Creada);
                Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                pLista = DataService.ObtenerSolicitudBeneficio(0, long.Parse(rol.Compania.Codigo.ToString()), string.Empty, 0,2);
                foreach (var p in pLista)
                {
                    p.Descipcion = p.Descipcion.Trim();
                    p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
                    p.Imagen = verificarBytesxImagen(p.Imagen);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pLista;
        }

        private byte[] verificarBytesxImagen(byte[] Imagen)
        {
            int i = 0;
            foreach (byte img in Imagen)
            {
                if (img == 0)
                    i++;
            }
            if (i == Imagen.Length)
                return null;

            return Imagen;
        }


        private List<Estatus> ListaEstatus()
        {
            try
            {
                List<Estatus> eLista = DataService.ObtenerListaEstatus();
                var listaEstatus =
                        from l in eLista
                        where l.Codigo >=10 && l.Codigo<=13
                        select l;

                return listaEstatus.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        #endregion

        #region SolicitudPromociones

        //[AcceptVerbs(HttpVerbs.Post)]
        //public JsonResult crearSolicitud(string pNombre, string pDescripcion, string pFechaInicio, string pFechaFin, HttpPostedFileBase pImagen/*, int pCantidad*/)
        //{  

        //    //codigo de empresa viene dependiendo del usuario Konectado
        //    //el usuario solicitante depende del usuario logueado
        //    //Imagen temporal
        //    byte[] imagen = new byte[10];
        //    try            
        //    {
       
        //    Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
        //    Konecta.Modelo.SolicitudBeneficio sBene = new SolicitudBeneficio { TipoBeneficio = new TipoBeneficio { Codigo = 17 }, Konects = 0, Imagen = imagen, Estatus = new Estatus { Codigo = SolicitudBeneficio.Creada }, Solicitante = new Usuario { Codigo = long.Parse(User.Identity.Name) }, Empresa = new Empresa { Codigo = rol.Compania.Codigo }, Titulo = pNombre, Descipcion = pDescripcion, FechaInicio = DateTime.Parse(pFechaInicio), FechaFin = DateTime.Parse(pFechaFin), CantidadInicial = 0 };
            
        //        DataService.InsertarSolicitudBeneficio(sBene);
        //        return Json(JsonRequestBehavior.DenyGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(ex.Message, JsonRequestBehavior.DenyGet);
        //    }
        //}


        //[HttpPost]
        //public ActionResult Upload()
        //{
        //    if (Request.Files.Count > 0)
        //    {
        //        var file = Request.Files[0];
        //        var con = Request.Form["nombre"];
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            var fileName = Path.GetFileName(file.FileName);
        //            var path = Path.Combine(Server.MapPath("~/Images/"), fileName);
        //            file.SaveAs(path);
        //        }
        //    }
        //    return RedirectToAction("Imagen");
        //}

        [HttpPost]
        public ActionResult CrearSolicitud(long pCodProducto, int pPeriodo, int pCodPatron)
        {
            string vMensaje = string.Empty;
            if (Request.Form.Count > 0)
            {
                if (Request.Form["nombre"].ToString() != string.Empty && Request.Form["descripcion"].ToString() != string.Empty && Request.Form["datepicker"].ToString() != string.Empty && Request.Form["datepicker2"].ToString() != string.Empty && Request.Files.Count > 0)
                {
                    var file = Request.Files[0];
                    byte[] bImagen = new byte[file.ContentLength];
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var path = Path.Combine(Server.MapPath("~/Content/"), fileName);
                        file.SaveAs(path);
                        bImagen = System.IO.File.ReadAllBytes(path);
                        System.IO.File.Delete(path);
                    }
                    Modelo.Rol rol = DataService.ObtenerRolesUsuario(Convert.ToInt32(User.Identity.Name), 0).First();
                    List<Modelo.Konectado> lkonectado = DataService.ObtenerListaKonectadoPromocionbyPatronProducto(pCodProducto, pCodPatron, pPeriodo);

                    Konecta.Modelo.SolicitudBeneficio sBene = new SolicitudBeneficio { TipoBeneficio = new TipoBeneficio { Codigo = 2 }, Konects = 0, Imagen = bImagen, Estatus = new Estatus { Codigo = SolicitudBeneficio.Creada }, Solicitante = new Usuario { Codigo = long.Parse(User.Identity.Name) }, Empresa = new Empresa { Codigo = rol.Compania.Codigo }, Titulo = Request.Form["nombre"].ToString(), Descipcion = Request.Form["descripcion"].ToString(), FechaInicio = DateTime.Parse(Request.Form["datepicker"].ToString()), FechaFin = DateTime.Parse(Request.Form["datepicker2"].ToString()), CantidadInicial = 0 };
                    sBene.lKonectado = lkonectado;
                    Modelo.SolicitudBeneficio SolBen =  DataService.InsertarSolicitudBeneficio(sBene);
                    

                    vMensaje = "Guardado exitoso";
                }
                else
                {
                    vMensaje = "Ingrese todos los datos requeridos";
                }
            }            
            return RedirectToAction("SolicitudPromociones", "Default", new {Valor = vMensaje});
        }


        #endregion
    }
}
