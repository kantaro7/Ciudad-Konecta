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
using System.Net;
using System.Drawing;
using System.Web.Helpers;
using Konecta.ReglasNegocio.svcAccesoDatos;


namespace Konecta.Mercadeo.Controllers
{
    public class PromocionesController : Controller
    {
        //
        // GET: /Promociones/
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public static List<Konecta.Modelo.MedioDifusion> _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
        public List<Konecta.Modelo.Konectado> _ListaBeneficiados = new List<Konecta.Modelo.Konectado>();
        public List<Konecta.Modelo.Konectado> _Listacedulas = new List<Konecta.Modelo.Konectado>();
        Konecta.Modelo.SolicitudBeneficio _SolicitudBeneficio = null;
        public static Beneficio beneficio = null;
        public Empresa empresa = null;
        public List<String> CodigosExcel;
        public static long TipoCodigoBeneficio = 0;
        public static long CodigoBeneficioModificarAgregarMedio = 0;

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
            ViewBag.ListEmpresaBeneficio = empresas;
            ViewBag.ListBeneficios = ListaBeneficios();
            ViewBag.ListSolicitudBeneficio = ListaSolicitudBeneficio();
            ViewBag.ListEmpresas = CargarEmpresa();
            ViewBag.lstBeneficios = CargarTipoBeneficio();
            ViewBag.listestatus = CargarEstatu();

            return View();
        }
        ////prueba
        //[HttpPost]
        //public ActionResult Index(string CodEmpresa, string CodTipoBeneficio, string CodEstatus, DateTime? fecha1, DateTime? fecha2)
        //{

        //    ObtenerBeneficioEmpresa(CodEmpresa, CodTipoBeneficio, CodEstatus, fecha1, fecha2);

        //    return View();
        //} 

        public ActionResult NuevaPromocion()
        {
            ViewBag.ListTipoBeneficio = DataService.ObtenerListaTiposBeneficio();
            ViewBag.ListCategoria = ListaCategoria();
            ViewBag.ListDetalleFechas = ListaDetalleFechas();
            ViewBag.ListDetalleDemograficos = ListaDetalleDemograficos();
            ViewBag.ListDetalleMarcas = ListaDetalleMarcas();
            ViewBag.ListDetalleTipoConsumo = ListaDetalleTipoConsumo();
            ViewBag.ListEmpresas = CargarEmpresa();
            _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
            ViewBag.CategoriaBeneficio = ListarCatBeneficio();
            ViewBag.ListMediosDifusion = ListaMediosDifusion().OrderBy(i => i.Descripcion);
            ViewBag.SolicitudBeneficio = ObtenerSolicitudBeneficio(0);
            ViewBag.TipoEntrada = ListarTipoEntrada();
            return View();
        }

        public ActionResult Filtrado()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BeneficioFiltradoResult()
        {
            ViewBag.ListBeneficios = ListaBeneficios();
            ViewBag.ListSolicitudBeneficio = ListaSolicitudBeneficio();
            ViewBag.ListEmpresas = CargarEmpresa();
            ViewBag.lstBeneficios = CargarTipoBeneficio();
            ViewBag.listestatus = CargarEstatu();
            String Empresa = Request["descripcion"].ToString();
            String beneficio = Request["beneficio"].ToString();
            String estatus = Request["estatus"].ToString();
            String a = Request["FechaInicio"].ToString();
            DateTime fechainicial = DateTime.Parse(a);
            String b = Request["FechaFin"].ToString();
            DateTime fechafinal = DateTime.Parse(b);

            ViewBag.beneficios = ObtenerBeneficioEmpresa(Empresa, beneficio, estatus, fechainicial, fechafinal);

            return View();
        }



        public ActionResult DetallePromocion(long pPromocion)
        {

            //ViewBag.Beneficio = ObtenerBeneficio(pPromocion);
            CargarBeneficio(pPromocion);
            ViewBag.Beneficio = beneficio;
            ViewBag.MDListTipoBeneficio = DataService.ObtenerListaTiposBeneficio();

            if (beneficio.MediosDifusion[0].Contenido.imagen != null)
            {
                if (beneficio.MediosDifusion[0].Contenido.imagen.ValorImagen == null)
                    beneficio.MediosDifusion[0].Contenido.imagen = DataService.ObtenerImagenByArry(beneficio.MediosDifusion[0].Contenido.imagen.Codigo);

            }

            ViewBag.Filtro = Filtro(pPromocion);//ListaCampoFiltro(pPromocion);
            return View(beneficio);
        }

        public ActionResult ModificarPromocion(long pPromocion)
        {
            //ListaMediosExistentes.Clear();
            List<ConfiguracionVentaBeneficio> listaConfig = new List<ConfiguracionVentaBeneficio>();
            CargarBeneficio(pPromocion);
            ViewBag.Beneficio = beneficio;
            CodigoBeneficioModificarAgregarMedio = beneficio.Codigo;
            ViewBag.MDListTipoBeneficio = new SelectList(DataService.ObtenerListaTiposBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListEmpresa = new SelectList(CargarEmpresa(), "Codigo", "Descripcion");
            ViewBag.MDCategoria = new SelectList(ListarCatBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListMediosDifusion = new SelectList(ListaMediosDifusion(), "Codigo", "Descripcion");
            ViewBag.MDTipoEntrada = new SelectList(ListarTipoEntrada(), "Codigo", "Descripcion");
            ViewBag.MDmedioDifusion = new SelectList(DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo), "Codigo", "Descripcion");
            ViewBag.ListaEntradas = ListarConfiguracionVentaBeneficio(Convert.ToInt32(pPromocion));
            ViewBag.MedioDifusionxBeneficio = DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo);
            _ListaMedios.Clear();
            listaConfig.Clear();
            foreach (var item in ViewBag.ListaEntradas)
            {
                ConfiguracionVentaBeneficio config = new ConfiguracionVentaBeneficio();

                config.Cod_TipoEntrada = item.Cod_TipoEntrada;
                config.Cantidad = item.Cantidad;
                config.Precio = item.Precio;
                config.Comision = item.Comision;
                config.Descripcion = item.Descripcion;
                listaConfig.Add(config);
            }
            beneficio.DatosTicketBeneficio = listaConfig;

            //beneficio.TipoEntrada = ViewBag.ListaEntradas.ToList();
            if (beneficio.MediosDifusion.Count != 0)
            {
                if (beneficio.MediosDifusion[0].Contenido.imagen != null)
                {
                    if (beneficio.MediosDifusion[0].Contenido.imagen.ValorImagen == null)
                        beneficio.MediosDifusion[0].Contenido.imagen = DataService.ObtenerImagenByArry(beneficio.MediosDifusion[0].Contenido.imagen.Codigo);
                    ViewBag.MediosDifusionExistentes = DataService.ObtenerImagenByArry(beneficio.MediosDifusion[0].Contenido.imagen.Codigo);
                }
            }
            ViewBag.Filtro = Filtro(pPromocion);//ListaCampoFiltro(pPromocion);



            return View(beneficio);
        }

        [HttpPost]
        public ActionResult ModificarPromocionPost(Beneficio beneficio, int CodEmpresa, int CantidadBenf, cTempInfoVentas2 celdas, string Inicio, string Fin, string FechaEvento)
        {

            List<string> listaCodigo = new List<string>();

            List<Konecta.Modelo.Konectado> listKonectado = new List<Konectado>();
            for (int i = 0; i < CantidadBenf; i++)
            {
                listaCodigo.Add(string.Empty);

            }


            //Transformo la fecha
            DateTime dt = Convert.ToDateTime(Inicio);
            string fechaNew = dt.ToString("yyyy-MM-dd hh:mm:ss");
            DateTime dt1 = DateTime.ParseExact(fechaNew, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));
            //Asigno la fecha
            beneficio.FechaInicio = dt1;

            //Transformo la fecha
            DateTime dtFin = Convert.ToDateTime(Fin);
            string fechaNewFin = dtFin.ToString("yyyy-MM-dd hh:mm:ss");
            DateTime dtFin1 = DateTime.ParseExact(fechaNewFin, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));
            //Asigno la fecha
            beneficio.FechaVencimiento = dtFin1;

            if (FechaEvento.ToString() != "")
            {
                DateTime dtFHE = Convert.ToDateTime(FechaEvento);
                string fechaeventoNueva = dtFHE.ToString("yyyy-MM-dd hh:mm:ss");
                DateTime dtFHE1 = DateTime.ParseExact(fechaeventoNueva, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));
                beneficio.FechaEvento = dtFHE1;
            }
            else
            {
                beneficio.FechaEvento = new DateTime();
            }


            beneficio.Empresa = new Empresa() { Codigo = CodEmpresa };
            beneficio.CantidadBeneficiados = CantidadBenf;


            if (beneficio.MediosDifusion.First().Codigo == 0)
            {

            }
            ViewBag.VerificarMediosExistentes = ViewBag.MedioDifusionxBeneficio = DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo);
            List<MedioDifusion> ListMediosExistentes = ViewBag.VerificarMediosExistentes;
            if (ViewBag.VerificarMediosExistentes != null && _ListaMedios.Count > 0)
            {
                foreach (var item in ListMediosExistentes)
                {
                    foreach (var item_Lista in _ListaMedios)
                    {
                        if (item_Lista.Codigo == item.Codigo)
                        {
                            _ListaMedios.Remove(item);
                        }
                    }
                }
            }
            beneficio.Descripcion = beneficio.Descripcion.ToUpper();
            beneficio.MediosDifusion = _ListaMedios;

            DataService.ActualizarBeneficio(beneficio, listaCodigo, listKonectado);
            return Json("OK", JsonRequestBehavior.DenyGet);
        }
        #endregion

        #region Data

        private List<ConfiguracionVentaBeneficio> ListarConfiguracionVentaBeneficio(int pCodBeneficio)
        {
            List<ConfiguracionVentaBeneficio> lista = new List<ConfiguracionVentaBeneficio>();
            lista = DataService.ListarConfiguracionVentaPorBeneficio(pCodBeneficio);
            return lista;
        }
        private List<CategoriaBeneficio> ListarCatBeneficio()
        {
            List<CategoriaBeneficio> listCate = new List<CategoriaBeneficio>();
            listCate = DataService.ObtenerCategoriasBeneficio();
            return listCate;
        }

        private void CargarBeneficio(long pPromocion)
        {
            beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion);
            beneficio.Beneficiados = DataService.ObtenerKonectadosBeneficio(pPromocion);
            beneficio.Empresa = DataService.ObtenerEmpresa(int.Parse(beneficio.Empresa.Codigo.ToString()));
            beneficio.MediosDifusion = DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo);

        }

        public List<Empresa> CargarEmpresa()
        {

            List<Konecta.Modelo.Empresa> ListEmpresas = new List<Empresa>();
            ListEmpresas.Add(new Konecta.Modelo.Empresa() { Codigo = -1, Descripcion = "Todas" });
            ListEmpresas = DataService.ObtenerListaEmpresasActivas();
            return ListEmpresas;
        }

        public List<TipoBeneficio> CargarTipoBeneficio()
        {
            List<Konecta.Modelo.TipoBeneficio> lstBeneficios = DataService.ObtenerListaTiposBeneficio();
            Konecta.Modelo.TipoBeneficio tb = new Konecta.Modelo.TipoBeneficio() { Codigo = -1, Descripcion = "Todas" };
            return lstBeneficios;
        }
        public List<Estatus> CargarEstatu()
        {
            List<Konecta.Modelo.Estatus> listestatus = DataService.ObtenerListaEstatus();
            Konecta.Modelo.Estatus est = new Konecta.Modelo.Estatus() { Codigo = -1, Descripcion = "Todas" };
            return listestatus;
        }

        public List<MedioDifusion> ListaMediosDifusion()
        {
            List<MedioDifusion> pLista = new List<MedioDifusion>();
            pLista = DataService.ObtenerListaMedioDifusion(0, string.Empty);
            if (pLista != null)
            {
                foreach (var p in pLista)
                {
                    p.Descripcion = p.Descripcion.Trim();
                }
            }
            return pLista;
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

        public List<Categoria> ListaDetalleFechas()
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista.Add(new Categoria { Codigo = 1, Descripcion = "Último Mes", Padre = null });
            pLista.Add(new Categoria { Codigo = 2, Descripcion = "Últimos Tres (3) Meses", Padre = null });
            pLista.Add(new Categoria { Codigo = 3, Descripcion = "Últimos Seis (6) Meses", Padre = null });
            pLista.Add(new Categoria { Codigo = 4, Descripcion = "Último Año", Padre = null });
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

        public List<TipoEntrada> ListarTipoEntrada()
        {
            List<TipoEntrada> pLista = new List<TipoEntrada>();
            pLista = DataService.ListarTipoEntrada();
            return pLista;
        }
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

        public List<SolicitudBeneficio> ListaSolicitudBeneficio()
        {
            //List<SolicitudBeneficio> pLista = DataService.ObtenerSolicitudBeneficio(0, 0, string.Empty,SolicitudBeneficio.Actualizada, 0);
            List<SolicitudBeneficio> pLista = DataService.ObtenerSolicitudBeneficio(0, 0, "", 0, 0);

            foreach (var p in pLista)
            {
                p.Descipcion = p.Descipcion.Trim();
                p.Estatus.Descripcion = DataService.ObtenerEstatus(int.Parse(p.Estatus.Codigo.ToString())).Descripcion;
            }
            return pLista;
        }

        public Beneficio ObtenerBeneficio(long pPromocion)
        {
            Beneficio beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion);

            //List<MedioDifusion> a = DataService.ObtenerMediosDifusionxBeneficio(pPromocion);
            return beneficio;

        }

        public /*List<CampoFiltro>*/string Filtro(long pPromocion)
        {
            List<CampoFiltro> pLista = new List<CampoFiltro>();
            Beneficio beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion);
            beneficio.Regla.Filtros = DataService.ObtenerFiltrosReglasBeneficio(int.Parse(beneficio.Regla.Codigo.ToString()));
            //foreach (var f in beneficio.Regla.Filtros)
            //{
            //    pLista.Add(new CampoFiltro { Campo = f.Campo.Campo, Tabla = f.Campo.Tabla });
            //}
            //return pLista;
            //return beneficio.Regla.Filtros[0].Des_FiltroRegla;
            return string.Empty;
        }
        public SolicitudBeneficio ObtenerSolicitudBeneficio(long pCodigoSolicitudPromocion)
        {
            SolicitudBeneficio beneficio = null;
            if (pCodigoSolicitudPromocion != 0)
            {
                //beneficio = DataService.ObtenerSolicitudBeneficio(pCodigoSolicitudPromocion, 0, string.Empty,SolicitudBeneficio.Creada, 0)[0];
                beneficio = DataService.ObtenerSolicitudBeneficio(pCodigoSolicitudPromocion, 0, string.Empty, 0, 0)[0];

            }
            return beneficio;
        }
        #endregion

        //  codigo para filtrar beneficios de empresas
        public List<Beneficio> ObtenerBeneficioEmpresa(string CodEmpresa, string CodTipoBeneficio, string CodEstatus, DateTime fecha1, DateTime fecha2)
        {
            List<Konecta.Modelo.Beneficio> beneficios = new List<Konecta.Modelo.Beneficio>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Empresa> empresasActivas = DataService.ObtenerListaEmpresasActivas();

            if (!String.IsNullOrEmpty(CodEmpresa))
            {
                var listaResultado = from itEmpresa in empresasActivas
                                     where itEmpresa.Codigo == long.Parse(CodEmpresa.ToString())
                                     select itEmpresa;

                List<Konecta.Modelo.Empresa> emprTemp = new List<Konecta.Modelo.Empresa>();

                foreach (Konecta.Modelo.Empresa empre in listaResultado)
                {
                    emprTemp.Add(empre);
                }

                empresasActivas = emprTemp;
            }
            foreach (Konecta.Modelo.Empresa empresa in empresasActivas)
            {
                beneficios = DataService.ObtenerBeneficioMesEmpresa(empresa.Codigo);

                ///codigo para filtrar el beneficio////
                if (!String.IsNullOrEmpty(CodTipoBeneficio))
                {

                    var listaResultados = from itBeneficio in beneficios
                                          where itBeneficio.TipoBeneficio.Codigo == long.Parse(CodTipoBeneficio.ToString())
                                          select itBeneficio;



                    List<Konecta.Modelo.Beneficio> beneTemp = new List<Konecta.Modelo.Beneficio>();

                    foreach (Konecta.Modelo.Beneficio empre in listaResultados)
                    {
                        beneTemp.Add(empre);
                    }

                    beneficios = beneTemp;

                }

                ///codigo  para filtrar por el estatus//// 
                if (!String.IsNullOrEmpty(CodEstatus))
                {

                    var listaResultados = from itestatus in beneficios
                                          where itestatus.Estatus.Codigo == long.Parse(CodEstatus.ToString())
                                          select itestatus;



                    List<Konecta.Modelo.Beneficio> estatusTemp = new List<Konecta.Modelo.Beneficio>();

                    foreach (Konecta.Modelo.Beneficio empre in listaResultados)
                    {
                        estatusTemp.Add(empre);
                    }

                    beneficios = estatusTemp;

                }
                ///codigo para validar las fechas/////
                ///
                if ((fecha1 != null) && (fecha2 != null))
                {
                    if (fecha1 <= fecha2)
                    {
                        var listaresultados = from itfechas in beneficios
                                              where (itfechas.FechaInicio >= fecha1 && itfechas.FechaInicio <= fecha2)
                                              || (itfechas.FechaVencimiento >= fecha1 && itfechas.FechaVencimiento <= fecha2)
                                              || (fecha1 >= itfechas.FechaInicio && fecha1 <= itfechas.FechaVencimiento)
                                              || (fecha2 >= itfechas.FechaInicio && fecha2 <= itfechas.FechaVencimiento)
                                              select itfechas;

                        List<Konecta.Modelo.Beneficio> fechaTemp = new List<Konecta.Modelo.Beneficio>();

                        foreach (Konecta.Modelo.Beneficio empre in listaresultados)
                        {
                            fechaTemp.Add(empre);
                        }

                        beneficios = fechaTemp;

                    }
                }
                //if (beneficios.Count == 0)
                //{
                //    ViewBag.Message = "Lo sentimos,No existe el beneficio solicitado";
                //}

            }

            return beneficios;

        }

        #region CrearPromociones
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LlenarCategoriasKonecta(int pCodigoCategoria)
        {
            List<Categoria> pLista = new List<Categoria>();
            pLista = DataService.ObtenerCategoria(0, string.Empty, pCodigoCategoria, true);
            foreach (var p in pLista)
            {
                p.Descripcion = p.Descripcion.Trim();
            }

            return Json(pLista, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AgregarMedio(HttpPostedFileBase ImagenMedio, int CodigoMedio, string DescripcionMedio, String MensajeMedio)
        {

            Konecta.Modelo.MedioDifusion medio = new MedioDifusion();
            bool existe = false;
            medio.Codigo = CodigoMedio;
            medio.Descripcion = DescripcionMedio;


            //if (VerificarExisteMedio(medio))
            //{
            Konecta.Modelo.Contenido contenido = new Konecta.Modelo.Contenido();
            contenido.Descripcion = MensajeMedio;
            contenido.CantidadKonects = 0;
            var NombreFirma = Path.GetFileName(ImagenMedio.FileName);
            WebImage img = new WebImage(ImagenMedio.InputStream);
            img.Resize(250, 250);
            byte[] binData = img.GetBytes();
            //BinaryReader binaryReader = new BinaryReader(ImagenMedio.InputStream);
            //byte[] binData = binaryReader.ReadBytes(Int32.Parse(ImagenMedio.InputStream.Length.ToString()));
            contenido.byImagen = binData;
            if (VerificarTipoMedio(medio, contenido.byImagen) == true)
            {

                medio.Contenido = contenido;
                _ListaMedios.Add(medio);
            }
            else
            {
                return Json(1, JsonRequestBehavior.DenyGet);// { msg = "Debe ingresar una imagen." }); //debe Ingresar una imagen
            }

            return Json(0, JsonRequestBehavior.DenyGet);// { msg = "Medio Agregado" }); Exito

            //}
            //else
            //{
            //    return Json(2,JsonRequestBehavior.DenyGet);//Medio Duplicado
            //}

        }
        [HttpPost]
        public ActionResult GetImagen(int CodMedio, int pPromocion)
        {
            string res = "";
            string URL = "";
            Imagen TempImg = new Imagen();
            string Mensaje = "";
            Contenido cont = new Contenido();




            if (beneficio.MediosDifusion.Count > 0)
            {
                foreach (var item in beneficio.MediosDifusion)
                {
                    if (item.Codigo == CodMedio)
                    {
                        TempImg = DataService.ObtenerImagenByArry(item.Contenido.imagen.Codigo);
                        Mensaje = item.Contenido.Descripcion.ToUpper();
                        break;
                    }
                }
                if (TempImg.ValorImagen != null)
                {
                    URL = "data:image/jpeg;base64," + Convert.ToBase64String(TempImg.ValorImagen);
                    cont.Descripcion = Mensaje;
                    cont.URL = URL;
                    res = "Encontrado";
                }
            }

            if (res == "")
            {
                foreach (var item in _ListaMedios)
                {
                    if (item.Codigo == CodMedio)
                    {
                        res = "data:image/jpeg;base64," + Convert.ToBase64String(item.Contenido.byImagen);
                        Mensaje = item.Contenido.Descripcion.ToUpper();
                        URL = res;
                        cont.Descripcion = Mensaje;
                        cont.URL = URL;
                        break;
                    }
                }
            }
            return Json(cont);
        }
        [HttpPost]
        public JsonResult GetImagenNuevaPromocion(int CodMedio)
        {
            string res = "";
            Contenido cont = new Contenido();
            foreach (var item in _ListaMedios)
            {
                if (item.Codigo == CodMedio)
                {
                    cont.URL = "data:image/jpeg;base64," + Convert.ToBase64String(item.Contenido.byImagen);
                    cont.Descripcion = item.Contenido.Descripcion.ToUpper();
                    break;
                }

            }

            return Json(cont, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult EliminarMedio(int CodigoMedio, int codBenef)
        {
            bool existe = false;
            int res = 1;
            foreach (var item in _ListaMedios)
            {
                if (item.Codigo == CodigoMedio)
                {
                    _ListaMedios.RemoveAll((x) => x.Codigo == CodigoMedio);
                    res = 0;
                    existe = true;
                    break;
                }
            }
            if (!existe)
            {
                var Eliminar = DataService.EliminarMedio(CodigoMedio, codBenef);
                if (Eliminar == 0)
                {
                    res = Convert.ToInt32(Eliminar);
                }
                else
                {
                    res = 1;
                }
            }
            return Json(res, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult EliminarMedioNuevaPromocion(int CodMedio)
        {

            int res = 1;
            foreach (var item in _ListaMedios)
            {
                if (item.Codigo == CodMedio)
                {
                    _ListaMedios.RemoveAll((x) => x.Codigo == CodMedio);
                    res = 0;
                    break;
                }
            }

            return Json(res, JsonRequestBehavior.DenyGet);
        }

        private bool VerificarTipoMedio(Konecta.Modelo.MedioDifusion pMedio, byte[] pImagen)
        {
            if (pMedio.Descripcion == "Pagina WEB" || pMedio.Descripcion == "Aplicación Móvil")
            {
                if (pImagen == null || pImagen.Count() <= 1)
                    return false;
                else
                    return true;
            }
            else
            {
                return true;
            }
        }

        private bool VerificarExisteMedio(Konecta.Modelo.MedioDifusion pMedio)
        {
            List<Konecta.Modelo.MedioDifusion> ListaMediosExistentes = DataService.ObtenerMedioDifusionxBeneficio(CodigoBeneficioModificarAgregarMedio);
            foreach (Konecta.Modelo.MedioDifusion m in ListaMediosExistentes)
            {
                if (m.Codigo == pMedio.Codigo)
                    return true;
            }
            return false;
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AJAX_POST_URL(string name, string age)
        {
            try
            {

                return Json(JsonRequestBehavior.DenyGet);


            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }


        [HttpPost]
        public async Task<JsonResult> UploadHomeReport(string id)
        {
            try
            {
                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        // get a stream
                        var stream = fileContent.InputStream;
                        // and optionally write the file to disk
                        var fileName = Path.GetFileName(file);
                        var path = Path.Combine(Server.MapPath("~/App_Data/Images"), fileName);
                        //using (var fileStream = File.Create(path))
                        //{
                        //    stream.CopyTo(fileStream);
                        //}
                    }
                }
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Upload failed");
            }

            return Json("File uploaded successfully");
        }

        [HttpPost]
        public JsonResult CargarExcel(List<string> data)
        {
            try
            {
                CodigosExcel = data;
                return Json(true);

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }


        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<JsonResult> CrearPromociones(string pNombre, string[] CodExcel, string pFechaInicio, string pFechaFin, int pCantidad, int pCodEmpresa, int pCodTipoBeneficio, int pCodCategoria, string pValorFechaHoraEvento)//string pNombre, string pDescripcion, string pFechaInicio, string pFechaFin, string pSolicitud/*, string pCantidad, byte pImagen, List<MedioDifusion> lMediosDifusion, List<CampoFiltro> lReglas/*,List<Konectado> lKonectados*/)
        {

            try
            {
                List<string> listCodigos = new List<string>();

                if (CodExcel[0] == "null")
                {
                    listCodigos.Clear();
                    for (int i = 0; i <= pCantidad - 1; i++)
                    {
                        listCodigos.Add(string.Empty);
                    }
                }
                else
                {
                    listCodigos = CodExcel[0].Split(',').ToList();
                }


                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                Konecta.Modelo.Beneficio beneficio = new Konecta.Modelo.Beneficio();

                //Numero de Intentos
                beneficio.MaximosIntentos = 0;//txtBoxNumeroIntentos.Text == string.Empty ? 0 : int.Parse(txtBoxNumeroIntentos.Text);

                //Numero de Intentos
                beneficio.CantidadDisponible = pCantidad;

                //Empresa
                beneficio.Empresa = new Konecta.Modelo.Empresa();
                beneficio.Empresa.Codigo = pCodEmpresa;
                //Estatus
                beneficio.Estatus = new Konecta.Modelo.Estatus();
                beneficio.Estatus.Codigo = Konecta.Modelo.Beneficio.Activo;//int.Parse(cmbEmpresa.SelectedValue.ToString());

                //Codigos de Barra
                if (listCodigos == null)
                    listCodigos = null;

                //Tipo Beneficio
                beneficio.TipoBeneficio = new Konecta.Modelo.TipoBeneficio();
                beneficio.TipoBeneficio.Codigo = pCodTipoBeneficio;
                TipoCodigoBeneficio = pCodTipoBeneficio;
                //Transformo la fecha
                DateTime dt = Convert.ToDateTime(pFechaInicio);
                string fechaNew = dt.ToString("yyyy-MM-dd hh:mm:ss");
                DateTime dt1 = DateTime.ParseExact(fechaNew, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));
                //Asigno la fecha
                beneficio.FechaInicio = dt1;


                if (pValorFechaHoraEvento != "")
                {
                    DateTime dtFHE = Convert.ToDateTime(pValorFechaHoraEvento);
                    string fechaHoraEvento = dtFHE.ToString("yyyy-MM-dd hh:mm:ss");
                    DateTime dtFHE1 = DateTime.ParseExact(fechaHoraEvento, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));
                    beneficio.FechaEvento = dtFHE1;
                }
                else
                {
                    beneficio.FechaEvento = new DateTime();

                }





                //Transformo la fecha
                DateTime dtFin = Convert.ToDateTime(pFechaFin);
                string fechaNewFin = dtFin.ToString("yyyy-MM-dd hh:mm:ss");
                DateTime dtFin2 = DateTime.ParseExact(fechaNewFin, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));


                //Asigno la fecha
                beneficio.FechaVencimiento = dtFin2;
                //Tiytulo Beneficio
                beneficio.Titulo = pNombre.ToUpper();
                //Descripcion Beneficio
                beneficio.Descripcion = pNombre.ToUpper();
                //Fecha creacion 
                beneficio.FechaCreacion = DateTime.Today;


                //Categoria Beneficio
                beneficio.Categoria = pCodCategoria;

                //Regla del beneficio
                beneficio.Regla = new Konecta.Modelo.Regla();
                beneficio.Regla.Descripcion = "BFN-" + pNombre;
                beneficio.Regla.Fecha = DateTime.Today;

                //USUARIO DE SESION 
                HttpCookie authCookie = System.Web.HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName];

                UsuarioController UserControl = new UsuarioController();
                Usuario _Usuario = null;
                if (authCookie != null)
                {
                    //Extract the forms authentication cookie
                    if (!string.IsNullOrEmpty(authCookie.Value))
                    {
                        FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                        _Usuario = UserControl.GetUsuario(authTicket.Name, authTicket.UserData);
                        beneficio.UsuarioCreador = _Usuario;
                        beneficio.Regla.Operador = _Usuario;
                    }
                }
                //FILTROS DE LA CONSULTA
                List<Konecta.Modelo.Filtro> filtros = new List<Konecta.Modelo.Filtro>();
                beneficio.Regla.Filtros = filtros;

                //Medios de difusión
                beneficio.MediosDifusion = _ListaMedios;

                //Beneficiados
                beneficio.Beneficiados = _ListaBeneficiados;


                Beneficio obj = new Beneficio();
                var cod = obj;
                var codigo = 0;
                try
                {


                    if (_Listacedulas != null)
                        if (_Listacedulas.Count == 0) _Listacedulas = null;

                    await Task.Run(() =>
                    {
                        cod = reglaNegocio.InsertarBeneficio(beneficio, _SolicitudBeneficio, listCodigos, _Listacedulas);
                        codigo = Convert.ToInt32(cod.Codigo);
                        //return Json(codigo.Codigo, JsonRequestBehavior.DenyGet);
                    });

                    await Task.WhenAll();
                    //if (codigo > 1)
                    //{

                    //}

                }
                catch (Exception ex)
                {
                    throw;
                }


                return Json(codigo, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public JsonResult InsertarVentaBeneficio(cTempInfoVentas2 celdas, int pCodBenef, cArrayTipoEntrada2 CodigosEntradas)
        {
            bool res = false;
            try
            {
                int exito = 0;
                List<string> numberList = new List<string>();
                ReglasNegocio.LogicaNegocio ln = new ReglasNegocio.LogicaNegocio();
                foreach (var item in celdas.Datos)
                {
                    InformacionVenta infVenta = new InformacionVenta();
                    infVenta.CodigoEntrada = item.tipo;
                    infVenta.Cantidad = item.cantidad;
                    infVenta.Precio = item.precio;
                    infVenta.CodBeneficio = pCodBenef;
                    infVenta.Comision = 0;
                    numberList.Clear();
                    //var codigo = pCodBenef;
                    if (TipoCodigoBeneficio == 5 && CodigosEntradas.ListaArrayTipoEntrada == null)
                    {
                        for (int i = 1; i <= infVenta.Cantidad; i++)
                        {
                            numberList.Add("EVK-" + DateTimeOffset.Now.Month + DateTimeOffset.Now.Year + "000" + i);
                        }
                    }
                    else if (TipoCodigoBeneficio == 9 && CodigosEntradas.ListaArrayTipoEntrada == null)
                    {
                        for (int i = 1; i <= infVenta.Cantidad; i++)
                        {
                            numberList.Add("PDK-" + +DateTimeOffset.Now.Month + DateTimeOffset.Now.Year + "000" + i);
                        }
                    }
                    else if (CodigosEntradas.ListaArrayTipoEntrada.Count > 0)
                    {
                        foreach (var itemTipoCodigo in CodigosEntradas.ListaArrayTipoEntrada)
                        {
                            if (item.tipo == itemTipoCodigo.CodigoTipo)
                            {
                                foreach (var listCodigos in itemTipoCodigo.ValorCodigo)
                                {
                                    numberList.Add(listCodigos);
                                }
                            }
                        }
                    }

                    infVenta.ListaTickets = numberList;
                    ln.LgInsertarDatosVentaBeneficio(infVenta);
                    exito++;
                }
                if (exito == celdas.Datos.Count)
                    res = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(res, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult EliminarDeArray(cTempInfoVentas2 plista, int pindice)
        {
            if (plista.Datos == null)
            {
                return Json("0", JsonRequestBehavior.DenyGet);
            }
            else
            {
                foreach (var item in plista.Datos)
                {
                    if (item.tipo == pindice)
                    {
                        plista.Datos.Remove(item);
                        break;
                    }
                }
                return Json(plista.Datos, JsonRequestBehavior.DenyGet);
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ObtenerParalel(string Categorias)
        {
            if (Categorias.EndsWith(",")) Categorias = Categorias.Substring(0, Categorias.Length - 1);

            DataSet xls = DataService.ObtenerListaJsonPeronasPatron(Categorias);
            List<ClasesAux> variable = new List<ClasesAux>();

            foreach (DataRow dr in xls.Tables[0].Rows)
            {
                variable.Add(new ClasesAux { campo1 = dr[0].ToString(), campo2 = dr[1].ToString() });

            }

            return Json(variable.ToArray(), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region MetodosAuxiliares

        private List<Filtro> CrearFiltros(List<CampoFiltro> lReglas)
        {
            List<Filtro> filtros = new List<Filtro>();
            Filtro filtro = new Filtro();
            foreach (var l in lReglas)
            {
                if (ObtenerCodigoCampoFiltro(l.Tabla) == 4)
                {
                    if (filtro.Campo == null)
                    {
                        filtro.Campo = new CampoFiltro { Cod_CampoFiltroReglas = ObtenerCodigoCampoFiltro(l.Tabla) };
                        filtro.Des_FiltroRegla = "Filtro de " + l.Tabla + " con campo(s) " + l.Campo;
                        filtro.ValorInicial = l.Cod_CampoFiltroReglas.ToString();
                    }
                    else
                    {
                        filtro.Des_FiltroRegla += "," + l.Campo;
                        filtro.ValorInicial += "," + l.Cod_CampoFiltroReglas.ToString();
                    }
                    filtro.ValorFinal = "no disponible";
                    filtro.Condicion = "IN";
                }
            }
            filtros.Add(filtro);
            return filtros;
        }

        private int ObtenerCodigoCampoFiltro(string campo)
        {
            switch (campo)
            {
                case "Fecha":
                    return 1;
                case "TipoConsumo":
                    return 2;
                case "Marcas":
                    return 3;
                default:
                    return 4;
            }
        }

        #endregion

        [HttpPost]
        public ActionResult CancelarBeneficio(int pCodBeneficio, int CodtipoBenef)
        {
            int res = 1;
            Usuario _Usuario2 = null;
            int CodOperador = 0;
            try
            {
                    HttpCookie authCookie = System.Web.HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName];

                    UsuarioController UserControl = new UsuarioController();

                    if (authCookie != null)
                    {
                        //Extract the forms authentication cookie
                        if (!string.IsNullOrEmpty(authCookie.Value))
                        {
                            FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                            _Usuario2 = UserControl.GetUsuario(authTicket.Name, authTicket.UserData);
                            //beneficio.UsuarioCreador = _Usuario2;
                            //beneficio.Regla.Operador = _Usuario2;
                        }
                    }
                    CodOperador = Convert.ToInt32(_Usuario2.Codigo);
                    DataService.CancelarBeneficio(pCodBeneficio, CodOperador);
                    res = 0;
               
            }
            catch (Exception ex)
            {

                throw ex;
            }

            //return RedirectToAction("PartialTipoBeneficio", "Default", new { id = CodtipoBenef });
            return Json(res, JsonRequestBehavior.DenyGet);
        }



    }
}
