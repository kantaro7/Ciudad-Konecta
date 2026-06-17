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
using System.Web.Script.Serialization;

namespace Konecta.Mercadeo.Controllers
{
    [Authorize]
    public class PromocionesController : Controller
    {
        //
        // GET: /Promociones/
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public static List<Konecta.Modelo.MedioDifusion> _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
        public List<Konecta.Modelo.Konectado> _ListaBeneficiados = new List<Konecta.Modelo.Konectado>();
        public static List<Konecta.Modelo.Konectado> _Listacedulas = new List<Konecta.Modelo.Konectado>();
        public static Beneficio beneficio = null;
        public Empresa empresa = null;
        public List<String> CodigosExcel;
        public static long TipoCodigoBeneficio = 0;
        public static long CodigoBeneficioModificarAgregarMedio = 0;

      

        #region Vistas

        public ActionResult Index()
        {
            List<Empresa> empresas = CargarAliados();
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
            ViewBag.ListEmpresas = CargarAliados();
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

        //public ActionResult NuevaPromocion()
        //{
        //    ViewBag.ListTipoBeneficio = DataService.ObtenerListaTiposBeneficio().OrderBy(x => x.Descripcion);
        //    ViewBag.ListCategoria = ListaCategoria().OrderBy(x => x.Descripcion);
        //    ViewBag.ListDetalleFechas = ListaDetalleFechas().OrderBy(x => x.Descripcion);
        //    ViewBag.ListDetalleDemograficos = ListaDetalleDemograficos().OrderBy(x => x.Descripcion);
        //    ViewBag.ListDetalleMarcas = ListaDetalleMarcas().OrderBy(x => x.Descripcion);
        //    ViewBag.ListDetalleTipoConsumo = ListaDetalleTipoConsumo().OrderBy(x => x.Descripcion);
        //    ViewBag.ListEmpresas = CargarAliados().OrderBy(x => x.Descripcion);
        //    _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
        //    ViewBag.CategoriaBeneficio = ListarCatBeneficio().OrderBy(x => x.Descripcion);
        //    ViewBag.ListMediosDifusion = ListaMediosDifusion().OrderBy(i => i.Descripcion);
        //    ViewBag.SolicitudBeneficio = ObtenerSolicitudBeneficio(0);
        //    ViewBag.TipoEntrada = ListarTipoEntrada().OrderBy(x => x.Descripcion);

        //    return View();
        //}




        public ActionResult EvaluarSolicitud(long pSolicitud, long pEmpresa)
        {
            

            int contador = 0;
            //ListaMediosExistentes.Clear();
            List<ConfiguracionVentaBeneficio> listaConfig = new List<ConfiguracionVentaBeneficio>();
            SolicitudBeneficio solicitud = DataService.ObtenerSolicitudBeneficio(pSolicitud, pEmpresa, string.Empty, 0, 0).FirstOrDefault();
            ViewBag.solicitud = solicitud;
            CodigoBeneficioModificarAgregarMedio = solicitud.Codigo;
            ViewBag.MDListTipoBeneficio = new SelectList(DataService.ObtenerListaTiposBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListEmpresa = new SelectList(CargarAliados(), "Codigo", "Descripcion");
            ViewBag.MDCategoria = new SelectList(ListarCatBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListMediosDifusion = new SelectList(ListaMediosDifusion(), "Codigo", "Descripcion", MedioDifusion.AplicacionMovil);
            ViewBag.MDTipoEntrada = new SelectList(ListarTipoEntrada(), "Codigo", "Descripcion");
            ViewBag.MDmedioDifusion = new SelectList(DataService.ObtenerMedioDifusionxBeneficio(solicitud.Codigo), "Codigo", "Descripcion");
            ViewBag.ListaEntradas = ListarConfiguracionVentaBeneficio(Convert.ToInt32(pSolicitud));
            ViewBag.MedioDifusionxBeneficio = DataService.ObtenerMedioDifusionxBeneficio(solicitud.Codigo);
            ViewBag.TipoEntrada = ListarTipoEntrada().OrderBy(x => x.Descripcion);

            foreach (var item in ViewBag.MedioDifusionxBeneficio)
            {
                if (contador == 0)
                {

                    ViewBag.MedioDifusionxBeneficioCodigo1 = item.Codigo;

                }

                if (contador == 1)
                {
                    ViewBag.MedioDifusionxBeneficioCodigo2 = item.Codigo;

                }


                contador++;
            }

            if (ViewBag.MedioDifusionxBeneficioCodigo1 == null)
            {
                ViewBag.MedioDifusionxBeneficioCodigo1 = 0;


            }
            if (ViewBag.MedioDifusionxBeneficioCodigo2 == null)
            {
                ViewBag.MedioDifusionxBeneficioCodigo2 = 0;
            }

            ViewBag.ListMediosDifusion = ListaMediosDifusion().OrderBy(i => i.Descripcion);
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
            solicitud.DatosTicketBeneficio = listaConfig;

            //beneficio.TipoEntrada = ViewBag.ListaEntradas.ToList();

                if (solicitud.Imagen != null)
                {
                    ViewBag.MediosDifusionExistentes = solicitud.Imagen;
                }
            
            ViewBag.Filtro = Filtro(pSolicitud);//ListaCampoFiltro(pPromocion);
            ViewBag.CodSolicitud = pSolicitud;
            return View(solicitud);


            

        }



        public ActionResult NuevaPromocion(long pPromocion)
        {
            if (pPromocion == 0)
            {
                ViewBag.ListTipoBeneficio = DataService.ObtenerListaTiposBeneficio().OrderBy(x => x.Descripcion);
                ViewBag.ListCategoria = ListaCategoria().OrderBy(x => x.Descripcion);
                ViewBag.ListDetalleFechas = ListaDetalleFechas().OrderBy(x => x.Descripcion);
                ViewBag.ListDetalleDemograficos = ListaDetalleDemograficos().OrderBy(x => x.Descripcion);
                ViewBag.ListDetalleMarcas = ListaDetalleMarcas().OrderBy(x => x.Descripcion);
                ViewBag.ListDetalleTipoConsumo = ListaDetalleTipoConsumo().OrderBy(x => x.Descripcion);
                ViewBag.ListEmpresas = CargarAliados().OrderBy(x => x.Descripcion);
                _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
                ViewBag.CategoriaBeneficio = ListarCatBeneficio().OrderBy(x => x.Descripcion);
                ViewBag.ListMediosDifusion = ListaMediosDifusion().OrderBy(i => i.Descripcion);
                ViewBag.SolicitudBeneficio = ObtenerSolicitudBeneficio(0);
                ViewBag.TipoEntrada = ListarTipoEntrada().OrderBy(x => x.Descripcion);
                ViewBag.CodBeneficio = pPromocion;
                beneficio = new Beneficio();
                beneficio.TipoBeneficio = new TipoBeneficio();
                beneficio.Empresa = new Empresa();
                beneficio.DatosTicketBeneficio = new List<ConfiguracionVentaBeneficio>();
                beneficio.Regla = new Regla();
                return View(beneficio);

            }
            else

            {

                int contador = 0;
                //ListaMediosExistentes.Clear();
                List<ConfiguracionVentaBeneficio> listaConfig = new List<ConfiguracionVentaBeneficio>();
                CargarBeneficio(pPromocion);
                ViewBag.Beneficio = beneficio; 
                CodigoBeneficioModificarAgregarMedio = beneficio.Codigo;
                ViewBag.MDListTipoBeneficio = new SelectList(DataService.ObtenerListaTiposBeneficio(), "Codigo", "Descripcion");
                ViewBag.MDListEmpresa = new SelectList(CargarAliados(), "Codigo", "Descripcion");
                ViewBag.MDCategoria = new SelectList(ListarCatBeneficio(), "Codigo", "Descripcion");
                ViewBag.MDListMediosDifusion = new SelectList(ListaMediosDifusion(), "Codigo", "Descripcion", MedioDifusion.AplicacionMovil);
                ViewBag.MDTipoEntrada = new SelectList(ListarTipoEntrada(), "Codigo", "Descripcion");
                ViewBag.MDmedioDifusion = new SelectList(DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo), "Codigo", "Descripcion");
                ViewBag.ListaEntradas = ListarConfiguracionVentaBeneficio(Convert.ToInt32(pPromocion));
                ViewBag.MedioDifusionxBeneficio = DataService.ObtenerMedioDifusionxBeneficio(beneficio.Codigo);
                ViewBag.TipoEntrada = ListarTipoEntrada().OrderBy(x => x.Descripcion);

                foreach (var item in ViewBag.MedioDifusionxBeneficio)
                {
                    if (contador == 0)
                    {
                        
                        ViewBag.MedioDifusionxBeneficioCodigo1 = item.Codigo;

                    }

                    if (contador == 1)
                    {
                        ViewBag.MedioDifusionxBeneficioCodigo2 = item.Codigo;

                    }


                    contador++;
                }

                if (ViewBag.MedioDifusionxBeneficioCodigo1 == null)
                {
                    ViewBag.MedioDifusionxBeneficioCodigo1 = 0;
                 

                }
                if (ViewBag.MedioDifusionxBeneficioCodigo2 == null)
                {
                    ViewBag.MedioDifusionxBeneficioCodigo2 = 0;
                }

                ViewBag.ListMediosDifusion = ListaMediosDifusion().OrderBy(i => i.Descripcion);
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
                ViewBag.CodBeneficio = pPromocion;
                return View(beneficio);


            }

        }








    public ActionResult ModificarPromocion(long pPromocion)
        {
            //ListaMediosExistentes.Clear();
            List<ConfiguracionVentaBeneficio> listaConfig = new List<ConfiguracionVentaBeneficio>();
            CargarBeneficio(pPromocion);
            ViewBag.Beneficio = beneficio;
            CodigoBeneficioModificarAgregarMedio = beneficio.Codigo;
            ViewBag.MDListTipoBeneficio = new SelectList(DataService.ObtenerListaTiposBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListEmpresa = new SelectList(CargarAliados(), "Codigo", "Descripcion");
            ViewBag.MDCategoria = new SelectList(ListarCatBeneficio(), "Codigo", "Descripcion");
            ViewBag.MDListMediosDifusion = new SelectList(ListaMediosDifusion(), "Codigo", "Descripcion", MedioDifusion.AplicacionMovil);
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


            ViewBag.CodBeneficio = pPromocion;
            return View(beneficio);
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
            ViewBag.ListEmpresas = CargarAliados();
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


        [HttpPost]
        public ActionResult ModificarPromocionPost(Beneficio beneficio, int CodEmpresa, int CantidadBenf, cTempInfoVentas2 celdas, cArrayTipoEntrada2 CodigosEntradas, string Inicio, string Fin, string FechaEvento, string[] pListaCodigosBeneficio)
        {
            List<string> listaCodigo = new List<string>();

            List<Konecta.Modelo.Konectado> listKonectado = new List<Konectado>();

            //if (beneficio.TipoBeneficio.Codigo == TipoBeneficio.PostAsignacion)
            //{
        //}
            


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


            var empresaelejida = DataService.ObtenerEmpresa(CodEmpresa, 0);
            beneficio.Empresa = empresaelejida == null ? new Empresa() { Codigo = CodEmpresa } : empresaelejida;

            //Subdivision 
            beneficio.IdSubdivision = beneficio.Empresa.IdSubdivision;

            beneficio.CantidadBeneficiados = CantidadBenf;


            //if (beneficio.MediosDifusion.First().Codigo == 0)
            //{

            //}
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







            ////CARGA DE CUPONES EXTRAS

            if (beneficio.TipoBeneficio.Codigo == TipoBeneficio.Evento || beneficio.TipoBeneficio.Codigo == TipoBeneficio.Producto)
            {

                List<string> numberList = new List<string>();
                ReglasNegocio.LogicaNegocio ln = new ReglasNegocio.LogicaNegocio();


                if (CodigosEntradas.ListaArrayTipoEntrada != null)
                {


                    foreach (var item in celdas.Datos)
                    {
                        InformacionVenta infVenta = new InformacionVenta();
                        infVenta.CodigoEntrada = item.tipo;
                        infVenta.Cantidad = item.cantidad;
                        infVenta.Precio = item.precio;
                        infVenta.CodBeneficio = beneficio.Codigo;
                        infVenta.Comision = 0;
                        numberList.Clear();
                        //var codigo = pCodBenef;
                        if (TipoCodigoBeneficio == TipoBeneficio.Evento && CodigosEntradas.ListaArrayTipoEntrada == null)
                        {
                            for (int i = 1; i <= infVenta.Cantidad; i++)
                            {
                                numberList.Add("EVK-" + DateTimeOffset.Now.Month + DateTimeOffset.Now.Year + "000" + i);
                            }
                        }
                        else if (TipoCodigoBeneficio == TipoBeneficio.Producto && CodigosEntradas.ListaArrayTipoEntrada == null)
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
                                //if (item.tipo == itemTipoCodigo.CodigoTipo)
                                //{
                                foreach (var listCodigos in itemTipoCodigo.ValorCodigo)
                                {
                                    numberList.Add(listCodigos);
                                }
                                //}
                            }
                        }

                        infVenta.ListaTickets = numberList;
                        //ln.LgInsertarDatosVentaBeneficio(infVenta);
                        //exito++;
                    }



                }
            }

            if (beneficio.TipoBeneficio.Codigo == TipoBeneficio.Cupon)
            {
                if (pListaCodigosBeneficio != null)
                { listaCodigo = pListaCodigosBeneficio.ToList(); }

                else
                {
                    for (int i = 0; i < CantidadBenf; i++)
                    {
                        listaCodigo.Add(string.Empty);

                    }
                }

            }

   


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

        private void CargarBeneficio(long pPromocion, long pSubDiv = 0)
        {
            beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion, pSubDiv);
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
        public List<Empresa> CargarAliados()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion == null)
                pConfiguracion = new ConfiguracionSubDivision();
            //if (Session["Rolusuario"] != null)
            //{
            //    var lista = Session["Rolusuario"] as Rol;
            //    todas = lista.Where(x => x.Codigo == (int)Modelo.Rol.roles.SuperAdministrador).ToList().Count > 0 ? true:false;
            //}
            var rolesusuario = Session["Rolusuario"] as Rol;
            var rolCorrecto = (rolesusuario.Codigo == Convert.ToInt32(Modelo.Rol.roles.Mercadeo)) ? true : (rolesusuario.Codigo == Convert.ToInt32(Modelo.Rol.roles.Socio)) ? true : false;
            List<Konecta.Modelo.Empresa> Listaempresas = new List<Konecta.Modelo.Empresa>();
            Listaempresas = DataService.ObtenerListaEmpresas(pConfiguracion.Codigo).OrderBy(x => x.Descripcion).ToList(); ;
  
            return Listaempresas;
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
            return pLista.Where(x => x.Codigo == 4 || x.Codigo == 5).ToList();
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

        public Beneficio ObtenerBeneficio(long pPromocion,long pSubDiv = 0)
        {
            Beneficio beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion, pSubDiv);

            //List<MedioDifusion> a = DataService.ObtenerMediosDifusionxBeneficio(pPromocion);
            return beneficio;

        }

        public /*List<CampoFiltro>*/string Filtro(long pPromocion, long pSubDiv=0)
        {
            List<CampoFiltro> pLista = new List<CampoFiltro>();
            Beneficio beneficio = DataService.ObtenerBeneficioPorCodigo(pPromocion, pSubDiv);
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
            img.Resize(590, 800);
            byte[] binData = img.GetBytes();
            //BinaryReader binaryReader = new BinaryReader(ImagenMedio.InputStream);
            //byte[] binData = binaryReader.ReadBytes(Int32.Parse(ImagenMedio.InputStream.Length.ToString()));
            contenido.byImagen = binData;
            contenido.imagen = new Imagen();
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

            //if (res == "") //Comente esta condicion para que siempre busque el medio en la variable _ListaMedios, por si acaso este medio ha sido modificado.
            //{
            //if (_ListaMedios != null)
            //{
            foreach (var item in _ListaMedios)
            {
                if (item.Codigo == CodMedio)
                {
                    //TempImg = DataService.ObtenerImagenByArry(item.Contenido.imagen.Codigo);
                    res = "data:image/jpeg;base64," + Convert.ToBase64String(item.Contenido.byImagen);
                    Mensaje = item.Contenido.Descripcion.ToUpper();
                    URL = res;
                    cont.Descripcion = Mensaje;
                    cont.URL = URL;
                    break;
                }
            }
            //}

            //}
            return Json(cont);
        }
        [HttpPost]
        public JsonResult GetImagenNuevaPromocion(int CodMedio, int pPromocion)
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
        public JsonResult EliminarMedio(int CodMedio, int codBenef)
        {
            bool existe = false;
            int res = 1;
            foreach (var item in _ListaMedios)
            {
                if (item.Codigo == CodMedio)
                {
                    _ListaMedios.RemoveAll((x) => x.Codigo == CodMedio);
                    res = 0;
                    existe = true;
                    break;
                }
            }
            if (!existe)
            {
                var Eliminar = DataService.EliminarMedio(CodMedio, codBenef);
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
        public JsonResult VerificarExisteTipoEntrada(int pCodTipoEntrada)
        {
           
            int res = 0;
            foreach (var item in beneficio.DatosTicketBeneficio)
            {
                if (item.Cod_TipoEntrada == pCodTipoEntrada)
                {
                    res = 1;
                    break;
                }
            }
          
            return Json(res, JsonRequestBehavior.DenyGet);
        }


        [HttpPost]
        public JsonResult VerificarAggMensajesDifusion(int id)
        {

            int res = 0;
         
                if (beneficio.MediosDifusion.Count > 0  || _ListaMedios.Count > 0)
                {
                    res = 1;
                
                }
            

            return Json(res, JsonRequestBehavior.DenyGet);
        }


        [HttpPost]
        public JsonResult VerificarAggTiposEntrada(int id)
        {

            int res = 0;
           
                if (beneficio.DatosTicketBeneficio.Count > 0)
                {
                    res = 1;
                  
                }
            


            return Json(res, JsonRequestBehavior.DenyGet);
        }






        [HttpPost]
        public JsonResult EliminarMedioNuevaPromocion(int CodMedio, int codBenef)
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

        private bool VerificarTipoMedio(MedioDifusion pMedio) //kml
        {
            if (pMedio.Codigo == MedioDifusion.PaginaWeb || pMedio.Codigo == MedioDifusion.AplicacionMovil)
            {
                if ((pMedio.Contenido.byImagen == null || pMedio.Contenido.byImagen.Count() <= 1) && pMedio.Contenido.imagen.Codigo == 0)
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

        [HttpPost]
        public async Task<JsonResult> CargarCedulas(string[] ListCedulas)
        {
            try
            {
                ReglasNegocio.LogicaNegocio logicaNegocio = new ReglasNegocio.LogicaNegocio();
                if (_Listacedulas != null)
                {
                    _Listacedulas.Clear();
                }
                else {
                    _Listacedulas = new List<Konecta.Modelo.Konectado>();
                }     
                
                List<string> listaCedulas = null;
                List<string> knNoEncontrado = new List<string>();
                Konectado konec = null;
                await Task.Run(() =>
                {
                    listaCedulas = ListCedulas[0].Split(',').ToList();
                    foreach (string Cedula in listaCedulas)
                    {
                        konec = null;
                        if (_Listacedulas.Find(kn => kn.NumeroDocumento == Cedula) == null)
                        {
                            konec = logicaNegocio.ObtenerKonectado(null, Cedula, null, 0);

                            if (konec != null)
                            {
                                _Listacedulas.Add(konec);
                            }
                            else
                            {
                                knNoEncontrado.Add(Cedula);
                            }
                        }
                    }
                    if (knNoEncontrado.Count > 0)
                    {
                        _Listacedulas.Clear();
                    }
                });

                await Task.WhenAll();
                return Json(knNoEncontrado, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        [HttpPost]
        public async Task<JsonResult> CancelarCedulas()
        {
            _Listacedulas.Clear();
            return Json("true", JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<JsonResult> SentenciarSolicitud(long pSolicitud, bool pAprobado, string pComentario)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                await Task.Run(() =>
                {

                    if (pAprobado)
                    {
                        reglaNegocio.AprobarSolicitud(pSolicitud);
                    }
                    else
                    {
                        reglaNegocio.RechazarSolicitud(pSolicitud, pComentario);
                    }

                    
                });

                await Task.WhenAll();
                return Json(true, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<JsonResult> CrearPromociones(string pNombre, string[] CodExcel, string pFechaInicio, string pFechaFin, int pCantidad, int pCodEmpresa, int pCodTipoBeneficio, int pCodCategoria, string pValorFechaHoraEvento, cTempInfoVentas2 celdas, cArrayTipoEntrada2 CodigosEntradas)//string pNombre, string pDescripcion, string pFechaInicio, string pFechaFin, string pSolicitud/*, string pCantidad, byte pImagen, List<MedioDifusion> lMediosDifusion, List<CampoFiltro> lReglas/*,List<Konectado> lKonectados*/)
        {

            try
            {

               

                List<string> listCodigos = new List<string>();

                if (CodExcel == null)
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
                var empresaelejida = DataService.ObtenerEmpresa(pCodEmpresa, 0);
                beneficio.Empresa = empresaelejida == null ? new Empresa() { Codigo = pCodEmpresa}:empresaelejida;

                //Subdivision 
                beneficio.IdSubdivision = beneficio.Empresa.IdSubdivision;

                //Estatus
                beneficio.Estatus = new Konecta.Modelo.Estatus()
                {
                    Codigo = Konecta.Modelo.Beneficio.Activo
                };


                //if (Convert.ToInt32(Session["Rol"]) > 2)
                //{
                //    beneficio.Estatus.Codigo = Konecta.Modelo.Beneficio.Activo;//int.Parse(cmbEmpresa.SelectedValue.ToString());
                //}
                //else
                //{
                //    beneficio.Estatus.Codigo = Konecta.Modelo.Beneficio.Enviado;
                //}
                
                

                //Codigos de Barra
                if (listCodigos == null)//Para que rayos es esto?????????
                    listCodigos = null;//Yo tampoco entiendo para que sirve esto JR :/

                //Tipo Beneficio
                beneficio.TipoBeneficio = new Konecta.Modelo.TipoBeneficio();
                beneficio.TipoBeneficio.Codigo = pCodTipoBeneficio;
                TipoCodigoBeneficio = pCodTipoBeneficio;
                //Transformo la fecha
                DateTime dt = Convert.ToDateTime(pFechaInicio);
                dt = dt.Date + (new TimeSpan(0, 0, 0));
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
                    beneficio.FechaEvento = new DateTime();
                

                //Transformo la fecha
                DateTime dtFin = Convert.ToDateTime(pFechaFin);
                dtFin = dtFin.Date + (new TimeSpan(23,59,0));
                string fechaNewFin = dtFin.ToString("yyyy-MM-dd hh:mm:ss");
                DateTime dtFin2 = DateTime.ParseExact(fechaNewFin, "yyyy-MM-dd hh:mm:ss", System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("en-US"));


                //Asigno la fecha
                beneficio.FechaVencimiento = dtFin2;
                //Titulo Beneficio
                beneficio.Titulo = pNombre.ToUpper();
                //Descripcion Beneficio
                beneficio.Descripcion = pNombre.ToUpper();
                //Fecha creacion 
                beneficio.FechaCreacion = DateTime.Today;


                //Categoria Beneficio
                beneficio.Categoria = pCodCategoria;

               

                //Regla del beneficio
                beneficio.Regla = new Konecta.Modelo.Regla();

                if (beneficio.TipoBeneficio.Codigo == 4)
                {
                ///////Posee excel adjunto?

                if (CodExcel[0] == "null")
                {
                    beneficio.Regla.Codigo = 0;
                       
                    }
                    else
                    {
                        beneficio.Regla.Codigo = 1;
                    }

                }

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


                //Ventas
                beneficio.ventas = new List<InformacionVenta>();
                if (celdas != null || null != CodigosEntradas)
                {
                    List<string> numberList = new List<string>();
                    ReglasNegocio.LogicaNegocio ln = new ReglasNegocio.LogicaNegocio();
                    foreach (var item in celdas.Datos)
                    {
                        InformacionVenta infVenta = new InformacionVenta
                        {
                            CodigoEntrada = item.tipo,
                            Cantidad = item.cantidad,
                            Precio = item.precio,
                            CodBeneficio = 0,
                            Comision = 0
                        };
                        numberList.Clear();
                        //var codigo = pCodBenef;
                        if (TipoCodigoBeneficio == TipoBeneficio.Evento && CodigosEntradas.ListaArrayTipoEntrada == null)
                        {
                            for (int i = 1; i <= infVenta.Cantidad; i++)
                            {
                                numberList.Add("EVK-" + DateTimeOffset.Now.Month + DateTimeOffset.Now.Year + "000" + i);
                            }
                        }
                        else if (TipoCodigoBeneficio == TipoBeneficio.Producto && CodigosEntradas.ListaArrayTipoEntrada == null)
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
                                //if (item.tipo == itemTipoCodigo.CodigoTipo)
                                //{
                                foreach (var listCodigos2 in itemTipoCodigo.ValorCodigo)
                                {
                                    numberList.Add(listCodigos2);
                                }
                                //}
                            }
                        }

                        infVenta.ListaTickets = numberList;
                        beneficio.ventas.Add(infVenta);
                        
                    }                   
                }




                long codigo = 0;
                try
                {


                    if (_Listacedulas != null)
                        if (_Listacedulas.Count == 0) _Listacedulas = null;

                    if (listCodigos.Count == 0)
                        listCodigos = null;

                    await Task.Run(() =>
                    {
                        
                        codigo = (Convert.ToInt32(Session["Rol"]) < 3) ? reglaNegocio.InsertarBeneficio(beneficio, listCodigos, _Listacedulas) : reglaNegocio.InsertarSolicitudBeneficio(beneficio, listCodigos, _Listacedulas);
                        
                        //return Json(codigo.Codigo, JsonRequestBehavior.DenyGet);
                    });

                    await Task.WhenAll();


                }
                catch (Exception ex)
                {
                    return Json(ex.Message, JsonRequestBehavior.DenyGet);
                }

                //integracion envio fcm logica de negocios en controlador - Isolde Ruano, Verónica Salazar
                if (codigo>0)
                {
                    Konecta.ReglasNegocio.IntegracionFCM FCM = new Konecta.ReglasNegocio.IntegracionFCM();
                    FCM.FCMPushNotification(pNombre, "Nuevo Beneficio", "");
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
                    if (TipoCodigoBeneficio == TipoBeneficio.Evento && CodigosEntradas.ListaArrayTipoEntrada == null)
                    {
                        for (int i = 1; i <= infVenta.Cantidad; i++)
                        {
                            numberList.Add("EVK-" + DateTimeOffset.Now.Month + DateTimeOffset.Now.Year + "000" + i);
                        }
                    }
                    else if (TipoCodigoBeneficio == TipoBeneficio.Producto && CodigosEntradas.ListaArrayTipoEntrada == null)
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
                            //if (item.tipo == itemTipoCodigo.CodigoTipo)
                            //{
                                foreach (var listCodigos in itemTipoCodigo.ValorCodigo)
                                {
                                    numberList.Add(listCodigos);
                                }
                            //}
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
                foreach (var item1 in beneficio.DatosTicketBeneficio.ToList())
                {
                    if (item1.Cod_TipoEntrada == pindice)
                    {
                        beneficio.DatosTicketBeneficio.Remove(item1);
                    }
                }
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

        [HttpPost]
        public ActionResult _ModificarMedioDifusion(int pCodigoMedio)
        {
            bool seEncontroMedio = false;
            MedioDifusion medioAModificar = null;

            //Primero busco si el medio a editar es nuevo o ya fue editado en la sesion actual.

            if (beneficio.MediosDifusion.Count > 0)
            {
                medioAModificar = beneficio.MediosDifusion.FirstOrDefault(medio => medio.Codigo == pCodigoMedio);

                if (medioAModificar != null)
                {
                    medioAModificar.Contenido.byImagen = medioAModificar.Contenido.imagen.ValorImagen;
                }
            }

            if (medioAModificar == null)
            {
                medioAModificar = _ListaMedios.FirstOrDefault(medio => medio.Codigo == pCodigoMedio);
            }



            if (medioAModificar != null && medioAModificar.Contenido != null && !String.IsNullOrWhiteSpace(medioAModificar.Contenido.Descripcion))
                seEncontroMedio = true;

            //si no es un beneficio nuevo y no se ha editado en la sesion actual.
            if (!seEncontroMedio)
            {
                medioAModificar = beneficio.MediosDifusion.FirstOrDefault(medio => medio.Codigo == pCodigoMedio);

                if (medioAModificar != null && medioAModificar.Contenido != null && !String.IsNullOrWhiteSpace(medioAModificar.Contenido.Descripcion))
                    seEncontroMedio = true;
            }

            if (seEncontroMedio)
                return PartialView(medioAModificar);
            else
                return Json(new cRequestResult() { MensajeError = "No se pudo cargar los datos del medio de difusión. recargue la página e inténtelo nuevamente." });
        }





        [HttpPost]
        public ActionResult _ModificarTipoDeEntrada(cTempInfoVentas2 plista, int pCodTipoEntrada)
        {
            bool seEncontroTipoEntrada = false;
            ConfiguracionVentaBeneficio TipoEntrada = new ConfiguracionVentaBeneficio
            {
              Cod_TipoEntrada = 0,
              Precio = 0,
              Cantidad = 0,
              Descripcion = ""
            };

            cTempInforVenta TipoEntrada2 = new cTempInforVenta();

            //Primero busco si el medio a editar es nuevo o ya fue editado en la sesion actual.

            if (beneficio.DatosTicketBeneficio.Count > 0)
            {
                TipoEntrada = beneficio.DatosTicketBeneficio.FirstOrDefault(tipo => tipo.Cod_TipoEntrada == pCodTipoEntrada);

                if (TipoEntrada == null)
                {
                    TipoEntrada = new ConfiguracionVentaBeneficio
                    {
                        Cod_TipoEntrada = 0,
                        Precio = 0,
                        Cantidad = 0,
                        Descripcion = ""
                    };
                }
            }

            if (TipoEntrada.Cod_TipoEntrada == 0)
            {
                TipoEntrada2 = plista.Datos.FirstOrDefault(tipo => tipo.tipo == pCodTipoEntrada);

                if (TipoEntrada2 != null)
                {
                    TipoEntrada.Cod_TipoEntrada = TipoEntrada2.tipo;
                    TipoEntrada.Precio = TipoEntrada2.precio;
                    TipoEntrada.Cantidad = TipoEntrada2.cantidad;
                    TipoEntrada.Descripcion = TipoEntrada2.descripcion;
                }

            
            }


            if (TipoEntrada != null)
            {
                seEncontroTipoEntrada = true;

             
           

                TipoEntrada.TipoEntrada = ListarTipoEntrada().ToList();


            }


            if (seEncontroTipoEntrada)
                return PartialView(TipoEntrada);
            else
                return Json(new cRequestResult() { MensajeError = "No se pudo cargar los datos del tipo de entrada. recargue la página e inténtelo nuevamente." });
        }









        [HttpPost]
        /// <summary>
        /// Modifica un medio difusion al agregar este a la variable _ListaMedios (al guardar el beneficio, se actualizan los medios de difusion basandose en esta lista).
        /// Cabe descatar que la modificacion solo se persiste cuando se guarda el beneficio.
        /// @Autor: Miguel Ramirez.
        /// @Fecha: 02/12/2016.
        /// </summary>
        /// <param nam/="ImagenMedio">Imagen del contenido.</param>
        /// <param name="pCodigoMedio">Codigo del medio de difusion.</param>
        /// <param name="pCodigoContenido">Codigo del contenido a modificar.</param>
        /// <param name="pDescripcionContenido">Descripcion del contenido modificado.</param>
        /// <returns></returns>
        public ActionResult ModificarMedioDifusion(HttpPostedFileBase pImagenMedio, int pCodigoMedio, int pCodigoContenido, int pCodigoImagen, string pDescripcionContenido)
        {
            if (pCodigoMedio == 0)
                return Json(new cRequestResult() { MensajeError = "No se obtuvo el código del medio de difusión." });

            //if (pCodigoContenido == 0)
            //    return Json(new cRequestResult() { MensajeError = "No se obtuvo el código del contenido." });

            //if (pCodigoImagen == 0)
            //    return Json(new cRequestResult() { MensajeError = "No se obtuvo el código de la imagen." });

            if (String.IsNullOrWhiteSpace(pDescripcionContenido))
                return Json(new cRequestResult() { MensajeValidacion = "Debe redactar una descripción para este medio de difusión." });

            MedioDifusion medioRecienModificado = new MedioDifusion();
            medioRecienModificado.Codigo = pCodigoMedio;
            medioRecienModificado.Contenido = new Contenido();
            medioRecienModificado.Contenido.Codigo = pCodigoContenido;
            medioRecienModificado.Contenido.Descripcion = pDescripcionContenido;
            medioRecienModificado.Contenido.imagen = new Imagen();

            //Si se esta modificando la imagen del medio.
            if (pImagenMedio != null)
            {
                WebImage imagen = new WebImage(pImagenMedio.InputStream);
                imagen.Resize(590, 800);
                medioRecienModificado.Contenido.byImagen = imagen.GetBytes();
            }
            //Si la imagen no se modifico.
            else
            {
                medioRecienModificado.Contenido.imagen.Codigo = pCodigoImagen;
            }

            //if (VerificarTipoMedio(medioRecienModificado))
            //{
                MedioDifusion medioModificadoAnteriormente = _ListaMedios.FirstOrDefault(medio => medio.Codigo == medioRecienModificado.Codigo);

                //si el medio ya fue modificado en la sesion actual, hacemos la modificacion a la modificacion hecha anteriormente.
                if (medioModificadoAnteriormente != null)
                {
                    medioModificadoAnteriormente.Contenido.Descripcion = medioRecienModificado.Contenido.Descripcion;

                    if (medioRecienModificado.Contenido.byImagen != null)
                        medioModificadoAnteriormente.Contenido.byImagen = medioRecienModificado.Contenido.byImagen;
                }
                else
                {
                    _ListaMedios.Add(medioRecienModificado);
                }

                return Json(new cRequestResult() { Resultado = true });
            //}
            //else
            //{
            //    return Json(new cRequestResult() { MensajeValidacion = "Debe seleccionar una imagen para este medio de difusión." });
            //}
        }







        [HttpPost]
   
        public ActionResult ModificartipoEntrada(cTempInfoVentas2 plista, int pTipoEntradaModificar, int pCantidadModificar, long pPrecioModificar, string pDescripcionModificar, int pIdentificador)
        {

            ConfiguracionVentaBeneficio TipoEntrada = null;
            cTempInforVenta TipoEntrada2 = null;
            List<ConfiguracionVentaBeneficio> Lista = new List<ConfiguracionVentaBeneficio>();


            ConfiguracionVentaBeneficio TipoEntrada3 = null;
            cTempInforVenta TipoEntrada4 = null;


            bool ModificarTipoEntradaTiempoReal = false;
            bool ModificarTipoEntradaGuardado = false;
            bool ModificarTipoEntradaNew = false;


            ConfiguracionVentaBeneficio ConfVenta = new ConfiguracionVentaBeneficio();
            cTempInforVenta ConfVenta2 = new cTempInforVenta();
            ConfiguracionVentaBeneficio ConfVenta3 = new ConfiguracionVentaBeneficio();

            if (pTipoEntradaModificar == 0)
                return Json(new cRequestResult() { MensajeError = "No se obtuvo el código del tipo de entrada." });

            //if (pCodigoContenido == 0)
            //    return Json(new cRequestResult() { MensajeError = "No se obtuvo el código del contenido." });

            //if (pCodigoImagen == 0)
            //    return Json(new cRequestResult() { MensajeError = "No se obtuvo el código de la imagen." });

            if (pCantidadModificar == 0)
                return Json(new cRequestResult() { MensajeValidacion = "Debe colocar una cantidad para este tipo de entrada." });

            if (pPrecioModificar == 0)
                return Json(new cRequestResult() { MensajeValidacion = "Debe colocar un precio para este tipo de entrada." });



            if (beneficio.DatosTicketBeneficio.ToList().Count > 0)
            {
                TipoEntrada = beneficio.DatosTicketBeneficio.ToList().FirstOrDefault(tipo => tipo.Cod_TipoEntrada == pTipoEntradaModificar);

              



                if (TipoEntrada != null)
                    {

                        beneficio.DatosTicketBeneficio.ToList().First(d => d.Cod_TipoEntrada == pTipoEntradaModificar).Precio = pPrecioModificar;
                        beneficio.DatosTicketBeneficio.ToList().First(d => d.Cod_TipoEntrada == pTipoEntradaModificar).Cantidad = pCantidadModificar;
                        beneficio.DatosTicketBeneficio.ToList().First(d => d.Cod_TipoEntrada == pTipoEntradaModificar).Descripcion = pDescripcionModificar;
                        beneficio.DatosTicketBeneficio.ToList().First(d => d.Cod_TipoEntrada == pTipoEntradaModificar).Cod_TipoEntrada = pTipoEntradaModificar;



                    ConfVenta.Precio = pPrecioModificar;
                    ConfVenta.Cantidad = pCantidadModificar;
                    ConfVenta.Descripcion = pDescripcionModificar;
                    ConfVenta.Cod_TipoEntrada = pTipoEntradaModificar;

                  
                        ModificarTipoEntradaGuardado = true;
                    }


                 
               

            }

            if (TipoEntrada == null)
            {
                if (plista.Datos != null)
                {
                    TipoEntrada2 = plista.Datos.FirstOrDefault(x => x.tipo == pTipoEntradaModificar);

                }

                if (TipoEntrada2 != null)
                {



                    plista.Datos.First(d => d.tipo == pTipoEntradaModificar).precio = pPrecioModificar;
                    plista.Datos.First(d => d.tipo == pTipoEntradaModificar).cantidad = pCantidadModificar;
                    plista.Datos.First(d => d.tipo == pTipoEntradaModificar).descripcion = pDescripcionModificar;
                    plista.Datos.First(d => d.tipo == pTipoEntradaModificar).tipo = pTipoEntradaModificar;

                    ConfVenta2.precio = pPrecioModificar;
                    ConfVenta2.cantidad = pCantidadModificar;
                    ConfVenta2.descripcion = pDescripcionModificar;
                    ConfVenta2.tipo = pTipoEntradaModificar;


                    ModificarTipoEntradaTiempoReal = true;



                }
                else
                {

                    TipoEntrada3 = beneficio.DatosTicketBeneficio.ToList().FirstOrDefault(tipo => tipo.Cod_TipoEntrada == pIdentificador);



                    if (TipoEntrada3 != null)
                    {
                     
                        foreach (var item1 in beneficio.DatosTicketBeneficio.ToList())
                        {
                            if (item1.Cod_TipoEntrada == pIdentificador)
                            {
                                beneficio.DatosTicketBeneficio.Remove(item1);
                            }
                        }


                     
                        foreach (var item in ListarTipoEntrada())
                        {
                            if (item.Codigo == pTipoEntradaModificar)
                            {
                                ConfVenta3.Descripcion = item.Descripcion;
                            }
                        }

                        ConfVenta3.Precio = pPrecioModificar;
                        ConfVenta3.Cantidad = pCantidadModificar;
                        ConfVenta3.Cod_TipoEntrada = pTipoEntradaModificar;
                        ConfVenta3.Comision = pIdentificador;

                        beneficio.DatosTicketBeneficio.Add(new Konecta.Modelo.ConfiguracionVentaBeneficio()
                        { Cod_TipoEntrada = ConfVenta3.Cod_TipoEntrada,
                            Descripcion = ConfVenta3.Descripcion,
                            Cantidad = ConfVenta3.Cantidad,
                            Precio = ConfVenta3.Precio
                        });

                        ModificarTipoEntradaNew = true;

                    }



                }




            }

            if (ModificarTipoEntradaNew)
            {
                return Json(new JsonResult() { Data = ConfVenta3 });
            }

            if (ModificarTipoEntradaTiempoReal)
            {
                return Json(new JsonResult() { Data = ConfVenta2 });
            }
            else
            {
                if (ModificarTipoEntradaGuardado)
                {
                    return Json(new JsonResult() { Data = ConfVenta });
                }
                else {

                    return Json(new JsonResult() { Data = null });
                }

              
            }
        
          











        }

        

}
}
