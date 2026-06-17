using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Mercadeo.Models;
using Konecta.Modelo;
using System.Data;
using System.Dynamic;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using Konecta.Mercadeo.Helpers;
using System.Web.Security;
using System.Globalization;
using System.Security.Principal;
using System.Web.Helpers;
using System.Net;

/*
     CREADO
     @Autor: SERGIO HERNANDEZ
     @Versión:1
     @Fecha:29/03/2016
     @Descripcion: CREACIÓN DEl CONTROLADOR ALIADO 
     */

namespace Konecta.Mercadeo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AliadoController : Controller
    {

        public static List<Konecta.Modelo.Sucursal> sucursales = new List<Konecta.Modelo.Sucursal>();
        private ReglasNegocio.LogicaNegocio DataService = new ReglasNegocio.LogicaNegocio();
        public static List<Konecta.Modelo.Sucursal> sucursalesEdit = new List<Sucursal>();
        public static List<Konecta.Modelo.Sucursal> sucursalesEditBD = new List<Sucursal>();
        public Empresa empresa;
        public Sucursal sucursal;
        long pCodEmpresa;
        int EnPerfilAliado;
        public static byte[] ImagenByte = null;

        // GET: /Aliado/


        #region Vistas
        //controlador que muestra  los aliados
        public ActionResult Index()
        {
            sucursales = new List<Sucursal>();
            sucursalesEdit = new List<Sucursal>();
            sucursalesEditBD = new List<Sucursal>();
            ViewBag.Listaempresas = CargarAliados().OrderBy(x => x.Descripcion);
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> IndexActualizar()
        {
            var model = await this.GetFullAndPartialViewModel();
            return this.View(model);
        }
        [HttpGet]
        public async Task<ActionResult> ObtSucursales()
        {
            var model = await this.GetFullAndPartialViewModel();
            return PartialView("ListaSucursales", model);
        }

        private async Task<Empresa> GetFullAndPartialViewModel()
        {
            await Task.Delay(1000);
            return empresa;
        }

        // controlador para la vista editar aliados
        public ActionResult EditarAliados(long pEmpresa)
        {
            sucursales = new List<Sucursal>();
            sucursalesEdit = new List<Sucursal>();
            sucursalesEditBD = new List<Sucursal>();
            CargarEmpresa(pEmpresa);
            ViewBag.Empresa = empresa;
            ViewBag.Listaramo = cargarlistaramo(pEmpresa);
            cargarSucursalEmpresa(pEmpresa);
            sucursales = empresa.Sucursales;
            ViewBag.LastSuc = sucursales == null ? 0 : sucursales.Count == 0 ? 0 : sucursales.Last().Codigo;
            if (sucursales != null)
                sucursales.ForEach(x => { x.CodigoTemporal = x.Codigo; });
            ViewBag.empresa.Sucursales = sucursales;
            empresa.Sucursales = cargarSucursalEmpresa(pEmpresa);
            sucursalesEditBD = sucursales;
            sucursalesEdit = new List<Sucursal>();

            //if (empresa.guiaurbana)
            //{
            //    empresa.MiPerfilAliado = DataService.ObtenerPerfilAliado(pEmpresa).FirstOrDefault();
            //}
            //else
                if (empresa.MiPerfilAliado.InformacionContacto == null)
            {
                empresa.MiPerfilAliado.InformacionContacto = new ContactoAliado();
            }



            ViewBag.TelefonosAliado = empresa.MiPerfilAliado.InformacionContacto.Telefonos;
            if (sucursales != null)
                ViewBag.SucPrincipal = sucursales.Exists(x => x.EsPrincipal) ? sucursales.First(x => x.EsPrincipal).Codigo : 0;
                    else
                ViewBag.SucPrincipal = 0;
            //ImagenByte = null;
            return View(empresa);
        }
        // controlador para la vist editar aliados via post Guardar
        [HttpPost]
        public ActionResult EditarAliados(int pRamo, string pNombre, string pRif, string pTelefono, string pDireccion, string pEsactiva, string pWeb, string pCorreo, string pTwitter, string pDescripcionAliado, string pFacebook, string pInstagram, string pPublicidad, int pCodEmpresa, string pGuiaUrbana, string InfEmpresa, cArrayListTelefono2 Datos)
        {
            bool MiPA = false; //Si es perfil Aliado
            bool eliminarPA = false;
            bool NoPerfil = false; //No hay sucursal PorDefecto
            Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
            Empresa empresa2 = new Konecta.Modelo.Empresa();
            CultureInfo Cultura = new CultureInfo("en-US");
            try
            {

                if (ModelState.IsValid)
                {
                    CargarEmpresa(pCodEmpresa);
                    //empresa.Sucursales = cargarSucursalEmpresa(pCodEmpresa);
                    //sucursalesEditBD = empresa.Sucursales;
                    //ramo
                    empresa2.Ramo = new Konecta.Modelo.CodigoDescripcion();
                    empresa2.Ramo.Codigo = pRamo;
                    //descripcion
                    empresa2.Descripcion = pNombre;
                    //rif
                    empresa2.Rif = pRif;
                    // es activa
                    empresa2.EsActiva = true;// bool.Parse(pEsactiva);
                    //telefono
                    empresa2.Telefono = pTelefono;
                    // direccion
                    empresa2.Direccion = pDireccion;

                    empresa2.Codigo = pCodEmpresa;

                    //empresa2.infempresa = InfEmpresa;

                    empresa2.Sucursales = new List<Sucursal>();

                    //Viejas Sucursales las que se actualizaran
                    empresa2.Sucursales = sucursalesEditBD;
                    empresa2.IdSubdivision = sucursales == null ? 0 : sucursales.Count > 0 ? (sucursales.Where(x => x.EsPrincipal).ToList().Count > 0 ? sucursales.Where(x => x.EsPrincipal).First().Ciudad.Codigo : sucursales.First().Ciudad.Codigo) : 0;

                    bool banderaSuc = false;
                    PerfilAliado pf = new PerfilAliado();
                    pf.Principal = new Sucursal();
                    if (bool.Parse(pGuiaUrbana) == true)
                    {
                        pf.Nombre = empresa2.Descripcion;
                        pf.Direccion = empresa2.Direccion;
                        pf.Descripcion = InfEmpresa;

                        //NUEVAS SUCURSALES
                        foreach (var item in sucursalesEdit)
                        {
                            if (item.EsPrincipal == true)
                            {
                                pf.Principal.Ciudad = item.Ciudad;
                                pf.Principal.CodFormato = item.CodFormato;
                                pf.Principal.Descripcion = item.Descripcion;
                                pf.Principal.EsActiva = true;// item.EsActiva;
                                pf.Principal.EsPrincipal = item.EsPrincipal;
                                pf.Principal.Latitud = item.Latitud;
                                pf.Principal.Longitud = item.Longitud;
                                pf.Principal.EsPrincipal = true;
                                //pf.Descripcion = InfEmpresa;


                                //pf.URL = DataService.InsertarImagen(binData).ToString();
                                // pf.URL = DataService.ObtenerImagen(Convert.ToInt32(empresa.MiPerfilAliado.URL));
                                if (ImagenByte == null)
                                {

                                    string DirImagen = empresa.MiPerfilAliado.URL;
                                    string[] words = DirImagen.Split('/');
                                    pf.URL = words[words.Length - 1];
                                }
                                else
                                {
                                    //var NombreFirma = Path.GetFileName(Imagen.FileName);
                                    //BinaryReader binaryReader = new BinaryReader(Imagen.InputStream);
                                    //byte[] binData = binaryReader.ReadBytes(Int32.Parse(Imagen.InputStream.Length.ToString()));
                                    //pf.URL = DataService.InsertarImagen(binData).ToString();
                                    pf.URL = DataService.InsertarImagen(ImagenByte).ToString();

                                }
                                pf.InformacionContacto = new ContactoAliado();
                                pf.InformacionContacto.Facebook = pFacebook;
                                pf.InformacionContacto.Instagram = pInstagram;


                                List<string> Telefonos = new List<string>();

                                pf.InformacionContacto.Correo = pCorreo;
                                pf.InformacionContacto.SitioWeb = pWeb;
                                pf.InformacionContacto.Twitter = pTwitter;


                                if (Datos.Datos != null)
                                {
                                    foreach (var itemTelefonos in Datos.Datos)
                                    {
                                        Telefonos.Add(itemTelefonos.Telefono);
                                    }
                                }

                                pf.InformacionContacto.Telefonos = Telefonos;
                                pf.Publicidad = bool.Parse(pPublicidad);
                                banderaSuc = true;

                                NoPerfil = true;
                                MiPA = true;
                                break;
                            }
                        }

                        if (!banderaSuc)
                        {
                            foreach (var item in sucursalesEditBD)
                            {
                                if (item.EsPrincipal == true)
                                {
                                    pf.Codigo = item.Codigo;
                                    pf.Principal.Codigo = item.Codigo;
                                    pf.Principal.Ciudad = item.Ciudad;
                                    pf.Principal.CodFormato = item.CodFormato;
                                    pf.Principal.Descripcion = item.Descripcion;
                                    pf.Principal.EsActiva = true;// item.EsActiva;
                                    pf.Principal.EsPrincipal = item.EsPrincipal;
                                    pf.Principal.Latitud = item.Latitud;
                                    pf.Principal.Longitud = item.Longitud;
                                    //pf.Principal.EnPerfilAliado = true;
                                    //pf.Descripcion = pDescripcionAliado;
                                    //var NombreFirma = Path.GetFileName(Imagen.FileName);
                                    //BinaryReader binaryReader = new BinaryReader(Imagen.InputStream);
                                    //byte[] binData = binaryReader.ReadBytes(Int32.Parse(Imagen.InputStream.Length.ToString()));
                                    //pf.URL = DataService.InsertarImagen(binData).ToString();

                                    //pf.URL = DataService.ObtenerImagen(Convert.ToInt32(empresa.MiPerfilAliado.URL));
                                    //DataService.ObtenerPerfilAliado(pCodEmpresa);
                                    if (ImagenByte == null)
                                    {
                                        string DirImagen = empresa.MiPerfilAliado.URL;
                                        if(DirImagen != null)
                                        {
                                            string[] words = DirImagen.Split('/');
                                            pf.URL = words[words.Length - 1];
                                        }
                                        
                                    }
                                    else
                                    {
                                        //var NombreFirma = Path.GetFileName(Imagen.FileName);
                                        //BinaryReader binaryReader = new BinaryReader(Imagen.InputStream);
                                        //byte[] binData = binaryReader.ReadBytes(Int32.Parse(Imagen.InputStream.Length.ToString()));
                                        //pf.URL = DataService.InsertarImagen(binData).ToString();
                                        pf.URL = DataService.InsertarImagen(ImagenByte).ToString();

                                    }

                                    pf.InformacionContacto = new ContactoAliado();
                                    pf.InformacionContacto.Facebook = pFacebook;
                                    pf.InformacionContacto.Instagram = pInstagram;
                                    List<string> Telefonos = new List<string>();
                                    if (Datos.Datos != null)
                                    {
                                        foreach (var itemTelefonos in Datos.Datos)
                                        {
                                            Telefonos.Add(itemTelefonos.Telefono);
                                        }
                                    }
                                    pf.InformacionContacto.Correo = pCorreo;
                                    pf.InformacionContacto.SitioWeb = pWeb;
                                    pf.InformacionContacto.Twitter = pTwitter;
                                    pf.InformacionContacto.Telefonos = Telefonos;
                                    pf.Publicidad = bool.Parse(pPublicidad);

                                    NoPerfil = true;
                                    banderaSuc = true;
                                    MiPA = true;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        empresa2.guiaurbana = false;
                        Ciudad c = new Ciudad();
                        c.Codigo = 0;
                        c.Descripcion = "";
                        pf.Principal.Ciudad = c;
                        pf.Principal.CodFormato = 0;
                        pf.Principal.Descripcion = "";
                        pf.Principal.EsActiva = true;
                        pf.Principal.EsPrincipal = false;
                        pf.Principal.Latitud = 0;
                        pf.Principal.Longitud = 0;
                        pf.Principal.EsPrincipal = false;
                        pf.URL = "";
                        pf.InformacionContacto = new ContactoAliado();
                        pf.InformacionContacto.Facebook = "";
                        pf.InformacionContacto.Instagram = "";
                        List<string> Telefonos = new List<string>();
                        pf.InformacionContacto.Correo = "";
                        pf.InformacionContacto.SitioWeb = "";
                        pf.InformacionContacto.Twitter = "";
                        pf.InformacionContacto.Telefonos = Telefonos;
                        pf.Publicidad = bool.Parse(pPublicidad);
                        MiPA = true;
                        if (sucursalesEditBD.Count > 0)
                        {
                            foreach (var item in sucursalesEditBD)
                            {
                                if (item.EsPrincipal == true)
                                {
                                    pf.Principal.Codigo = item.Codigo;
                                }
                            }
                        }

                        DataService.EliminarPerfilEmpresa(Convert.ToInt32(empresa2.Codigo));
                        eliminarPA = true;
                        NoPerfil = true;
                    }



                    if (NoPerfil)
                    {
                        empresa2.MiPerfilAliado = pf;
                        //Nuevas Sucursales
                        if (sucursalesEdit.Count > 0)
                        {
                            Sucursal suc = new Sucursal();
                            foreach (var item in sucursalesEdit)
                            {
                                suc = DataService.InsertarSucursal(item, pCodEmpresa);
                                if (item.EsPrincipal)
                                {
                                    empresa2.MiPerfilAliado.Codigo = Convert.ToInt32(suc.Codigo);
                                }
                            }
                        }


                        empresa2.Codigo = pCodEmpresa;
                        if (!eliminarPA)
                        {
                            DataService.ActualizarPerfilAliado(empresa2);
                        }


                        DataService.ActualizarEmpresa(empresa2);
                    }
                    else
                    {
                        return Json("5", JsonRequestBehavior.DenyGet);//5= No seleccionaron por defecto ninguna sucursal.
                    }

                }



                return Json("1", JsonRequestBehavior.DenyGet);

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        // controlador para agregar sucursal
        public ActionResult AgregarSucursal(long pEmpresa)
        {
            ViewBag.ListaCiudad = CargarCiudad();
            return PartialView();
        }
        // controlador para agregar sucursal via post
        [HttpPost]
        public ActionResult AgregarSucursal(long pCodEmpresas, int pCodCiudad, string pNombre, string pLatitud, string pLongitud, string PorDefecto)
        {
            CultureInfo CI = new CultureInfo("en-US");
            try
            {
                List<string> NombreValor2 = new List<string>();

                if (sucursalesEdit.Count > 0)
                {
                    foreach (var item in sucursalesEdit)
                    {
                        if (item.EsPrincipal && bool.Parse(PorDefecto))
                        {
                            NombreValor2.Add("NoPuede");//NoPuede significa que ya hay una sucursal En el perfil.
                            break;
                        }

                    }
                }
                if (NombreValor2.Count == 0)
                {
                    if (sucursalesEditBD.Count > 0)
                    {
                        foreach (var item in sucursalesEditBD)
                        {
                            if (item.EsPrincipal && bool.Parse(PorDefecto))
                            {
                                NombreValor2.Add("NoPuede");//NoPuede significa que ya hay una sucursal En el perfil.
                                break;
                            }
                        }
                    }
                }


                if (NombreValor2.Count == 0)
                {
                    Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                    Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
                    //ciudad
                    sucursal.Ciudad = new Konecta.Modelo.Ciudad();
                    sucursal.Ciudad.Codigo = pCodCiudad;
                    //codigo formato
                    sucursal.CodFormato = 1;
                    //descripcion
                    sucursal.Descripcion = pNombre;
                    //latitud
                    sucursal.Latitud = decimal.Parse(pLatitud, CI);
                    //longitud
                    sucursal.Longitud = decimal.Parse(pLongitud, CI);

                    NombreValor2.Add(pNombre);
                    NombreValor2.Add(pCodCiudad.ToString());

                    sucursal.EsPrincipal = bool.Parse(PorDefecto);

                    sucursalesEdit.Add(sucursal);
                }
                return Json(NombreValor2, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        //controlador  par agrgar un nuevo aliado
        public ActionResult NuevoAliado()
        {
            sucursales = new List<Sucursal>();
            sucursalesEdit = new List<Sucursal>();
            sucursalesEditBD = new List<Sucursal>();
            ViewBag.listaRamo = cargarlistaramo(0);
            return View();
        }

        [HttpPost]
        public ActionResult NuevoAliado(int pRamo, string pNombre, string pRif, string pTelefono, string pDireccion, string pEsactiva, string pGuiaUrbana, string pCorreo, string pTwitter, string pWeb, string pDescripcionAliado, string pFacebook, string pInstagram, string pPublicidad, string InfEmpresa, cArrayListTelefono2 Datos)
        {
            try
            {
                bool BanderaPerfilAliado = false;

                if (sucursales.Count > 0)
                {
                    foreach (var item in sucursales)
                    {
                        if (item.EsPrincipal)
                        {
                            BanderaPerfilAliado = true;
                            break;
                        }
                    }
                }
                else if (sucursalesEdit.Count > 0)
                {
                    foreach (var item in sucursalesEdit)
                    {
                        if (item.EsPrincipal)
                        {
                            BanderaPerfilAliado = true;
                            break;
                        }
                    }
                }
                else if (sucursalesEditBD.Count > 0)
                {
                    foreach (var item in sucursalesEditBD)
                    {
                        if (item.EsPrincipal)
                        {
                            BanderaPerfilAliado = true;
                            break;
                        }
                    }
                }
                if (BanderaPerfilAliado)
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                    Empresa empresa = new Konecta.Modelo.Empresa();
                    //sucursales = new List<Sucursal>();
                    //ramo
                    empresa.Ramo = new Konecta.Modelo.CodigoDescripcion();
                    var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
                    empresa.IdSubdivision = sucursales == null ? 0 : sucursales.Count > 0 ? (sucursales.Where(x => x.EsPrincipal).ToList().Count > 0 ? sucursales.Where(x => x.EsPrincipal).First().Codigo : sucursales.First().Codigo) : 0; 

                    empresa.Ramo.Codigo = pRamo;
                    //descripcion
                    empresa.Descripcion = pNombre;
                    //rif
                    empresa.Rif = pRif;
                    // es activa
                    empresa.EsActiva = true;//bool.Parse(pEsactiva);
                    //telefono
                    empresa.Telefono = pTelefono;
                    // direccion
                    empresa.Direccion = pDireccion;

                    empresa.guiaurbana = bool.Parse(pGuiaUrbana);
                    //Sucursales
                    empresa.Sucursales = sucursales;
                    empresa.IdSubdivision = sucursales == null ? 0 : sucursales.Count > 0 ? (sucursales.Where(x => x.EsPrincipal).ToList().Count > 0 ? sucursales.Where(x => x.EsPrincipal).First().Ciudad.Codigo : sucursales.First().Ciudad.Codigo) : 0; 
                    //empresa.infempresa = InfEmpresa;
                    //Codigo_OperadorContacto
                    empresa.OperadorContacto = new Usuario();
                    empresa.OperadorContacto.Codigo = 0;



                    PerfilAliado pf = new PerfilAliado();
                    if (bool.Parse(pGuiaUrbana) == true)
                    {
                        if (ImagenByte == null)
                        {
                            return Json("2", JsonRequestBehavior.DenyGet);//No tiene Imagen 
                        }
                        else
                        {


                            pf.Nombre = empresa.Descripcion;
                            pf.Direccion = empresa.Direccion;
                            pf.Descripcion = InfEmpresa;
                            pf.Principal = new Sucursal();
                            foreach (var item in sucursales)
                            {
                                if (item.EsPrincipal == true)
                                {

                                    pf.Principal.Ciudad = item.Ciudad;
                                    pf.Principal.CodFormato = item.CodFormato;
                                    pf.Principal.Descripcion = item.Descripcion;
                                    pf.Principal.EsActiva = true;// item.EsActiva;
                                    pf.Principal.Latitud = item.Latitud;
                                    pf.Principal.Longitud = item.Longitud;
                                    pf.Principal.EsPrincipal = true;
                                    //pf.Descripcion = pDescripcionAliado;
                                    //var NombreFirma = Path.GetFileName(Imagen.FileName);
                                    //BinaryReader binaryReader = new BinaryReader(Imagen.InputStream);
                                    //byte[] binData = binaryReader.ReadBytes(Int32.Parse(Imagen.InputStream.Length.ToString()));
                                    pf.URL = DataService.InsertarImagen(ImagenByte).ToString();
                                    pf.InformacionContacto = new ContactoAliado();
                                    pf.InformacionContacto.Facebook = pFacebook;
                                    pf.InformacionContacto.Instagram = pInstagram;
                                    pf.Publicidad = bool.Parse(pPublicidad);
                                    break;
                                }
                            }
                            List<string> Telefonos = new List<string>();

                            pf.InformacionContacto.Correo = pCorreo;
                            pf.InformacionContacto.SitioWeb = pWeb;
                            pf.InformacionContacto.Twitter = pTwitter;

                            if (Datos.Datos != null)
                            {
                                foreach (var item in Datos.Datos)
                                {
                                    Telefonos.Add(item.Telefono);
                                }
                            }

                            pf.InformacionContacto.Telefonos = Telefonos;

                            empresa.MiPerfilAliado = pf;
                            DataService.InsertarEmpresa(empresa);
                            return Json(empresa.Codigo, JsonRequestBehavior.DenyGet);
                        }
                    }
                    else
                    {
                        empresa.MiPerfilAliado = pf;
                        DataService.InsertarEmpresa(empresa);
                        return Json(empresa.Codigo, JsonRequestBehavior.DenyGet);
                    }

                }
                else
                {
                    return Json("5", JsonRequestBehavior.DenyGet); // No hay sucursal Por defecto.
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
                throw ex;
            }
        }

        [HttpPost]
        public ActionResult CargarImagenAliado(HttpPostedFileBase Imagen)
        {
            string res = "";
            ImagenByte = null;
            try
            {
                if (Imagen == null)
                {
                    res = "1";//No Hay imagen
                }
                else
                {
                    var NombreFirma = Path.GetFileName(Imagen.FileName);
                    BinaryReader binaryReader = new BinaryReader(Imagen.InputStream);
                    ImagenByte = binaryReader.ReadBytes(Int32.Parse(Imagen.InputStream.Length.ToString()));
                    res = "0";
                }
                return Json(res, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //controlador para grgar un asucursal nueva a un nuevo aliado
        public ActionResult NuevaSucursalPop()
        {
            var id = 0;
            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion != null)
                id = pConfiguracion.Codigo;

                ViewBag.ListaCiudad = DataService.ObtSubdivisionesxTerritorio(id).Where(x => x.Konectada).ToList();
            return PartialView();
        }
        [HttpPost]
        public ActionResult NuevaSucursalPop(int pCodCiudad, string pNombre, string pLatitud, string pLongitud, string pEnPerfilAliado, int pCodigo)
        {
            try
            {
                List<string> NombreValor = new List<string>();
                bool VerificarPerfil = false;
                CultureInfo CultInfo = new CultureInfo("en-US");
                Konecta.ReglasNegocio.LogicaNegocio DataService = new Konecta.ReglasNegocio.LogicaNegocio();
                Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
                //ciudad
                sucursal.Ciudad = new Konecta.Modelo.Ciudad();

                sucursal.Ciudad.Codigo = pCodCiudad;
                sucursal.CodigoTemporal = pCodigo;
                //codigo formato
                sucursal.CodFormato = 1;
                //descripcion
                sucursal.Descripcion = pNombre;
                //latitud
                sucursal.Latitud = decimal.Parse(pLatitud, CultInfo);
                //longitud
                sucursal.Longitud = decimal.Parse(pLongitud, CultInfo);

                sucursal.EsPrincipal = bool.Parse(pEnPerfilAliado);

                //Verifico si ya existe una sucursal con PerfilAliado en tru (Pordefecto)
                if (sucursales.Count > 0)
                {
                    foreach (var item in sucursales)
                    {
                        if (item.EsPrincipal && bool.Parse(pEnPerfilAliado.ToString()))
                        {
                            VerificarPerfil = true;
                            NombreValor.Add("NoPuede");
                            return Json(NombreValor, JsonRequestBehavior.DenyGet);
                        }
                    }
                }
                if (!VerificarPerfil)
                {
                    sucursales.Add(sucursal);
                    sucursalesEdit.Add(sucursal);
                    NombreValor.Add(pNombre);
                    NombreValor.Add(pCodCiudad.ToString());
                }
                return Json(sucursal.EsPrincipal, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        //Quitar SUCURSAL DE ALIADO EDITARALIADO
        [HttpPost]
        public JsonResult EliminarSucursalEditMode(int pCiudad, string pNombre)
        {
            long res = 1;
            if (sucursalesEdit.Count > 0)
            {
                foreach (var item in sucursalesEdit)
                {
                    if (item.Ciudad.Codigo == pCiudad && item.Descripcion == pNombre)
                    {
                        sucursalesEdit.RemoveAll((x) => x.Ciudad.Codigo == pCiudad && x.Descripcion == pNombre);
                        res = 0;
                        break;
                    }
                }
            }


            return Json(res, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult EliminarSucursalBD(int codSuc)
        {
            long res = 1;
            try
            {
                res = DataService.EliminarSucursal(codSuc);
                res = 0;
            }
            catch (Exception)
            {

                throw;
            }

            return Json(res, JsonRequestBehavior.DenyGet);
        }
        //Quitar Aliado de la Lista NUEVOALIADO.
        public JsonResult EliminarSucursal(string pNombreSuc, int pCodCiudad)
        {
            int res = 1;
            if (sucursales != null)
            {
                foreach (var item in sucursales)
                {
                    if (item.Descripcion == pNombreSuc && item.Ciudad.Codigo == pCodCiudad)
                    {
                        sucursales.RemoveAll((x) => x.Descripcion == pNombreSuc && x.Ciudad.Codigo == pCodCiudad);
                        res = 0;
                        break;
                    }
                }
            }
            else
            {
                return Json("Debe agregar por lo menos una sucursal.", JsonRequestBehavior.DenyGet);
            }

            return Json(res, JsonRequestBehavior.DenyGet);
        }

        //controlador para actualizar sucursal
        public ActionResult ActualizarSucursal(int pEmpresa, int pSucursal)
        {
            CultureInfo culterES = new CultureInfo("es-VE");
            //ViewBag.sucursal = null;
            //ViewBag.ListaCiudad = null;
            //cargarSucursal(pSucursal);
            Sucursal suc = new Sucursal();
            if (sucursalesEdit.Count() > 0)
            {
                //sucursalesEdit = DataService.VerificarSucPerfilAliado(pEmpresa, sucursalesEdit);
                foreach (var item in sucursalesEdit)
                {

                    if (item.Ciudad.Codigo == pSucursal)
                    {
                        suc.EsPrincipal = item.EsPrincipal;
                        suc.Codigo = item.Codigo;
                        suc.CodFormato = item.CodFormato;
                        suc.Ciudad = new Ciudad();
                        suc.Ciudad.Codigo = item.Ciudad.Codigo;
                        suc.Descripcion = item.Descripcion;
                        suc.EsActiva = true;// item.EsActiva;
                        suc.Longitud = Convert.ToDecimal(item.Longitud, culterES);
                        suc.Latitud = Convert.ToDecimal(item.Latitud, culterES);
                    }
                }
            }
            else
            {
                //sucursalesEditBD = DataService.VerificarSucPerfilAliado(pEmpresa, sucursalesEditBD);
                foreach (var item in sucursalesEditBD)
                {
                    if (item.Codigo == pSucursal)
                    {

                        suc.EsPrincipal = item.EsPrincipal;
                        suc.Codigo = item.Codigo;
                        suc.CodFormato = item.CodFormato;
                        suc.Ciudad = new Ciudad();
                        suc.Ciudad.Codigo = item.Ciudad.Codigo;
                        suc.Descripcion = item.Descripcion;
                        suc.EsActiva = true;// item.EsActiva;
                        suc.Longitud = item.Longitud;
                        suc.Latitud = item.Latitud;
                        break;
                    }
                }
            }

            ViewBag.sucursal = suc;
            var Conf = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (Conf == null)
                Conf = new ConfiguracionSubDivision();

            ViewBag.ListaCiudad = new SelectList(DataService.ObtSubdivisionesxTerritorio(Conf.Codigo).Where(x => x.Konectada).ToList(), "Codigo", "Descripcion");
            //ViewBag.PorDefecto =
            return PartialView(suc);

        }
        public ActionResult ActSucursalNuevoAliado(string pNombreSuc, int pCodCiudad, int pCantidadSuc, int pCodSuc = 0)
        {
            //ViewBag.MDCategoria = new SelectList(ListarCatBeneficio(), "Codigo", "Descripcion");
            ViewBag.sucursal = null;
            ViewBag.ListaCiudad = null;
            //sucursales.RemoveAll((x) => x.Ciudad.Codigo != pCodCiudad && x.Descripcion != pNombreSuc);
            ViewBag.sucursal = sucursales;
            var Conf = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (Conf == null)
                Conf = new ConfiguracionSubDivision();

            ViewBag.ListaCiudad = new SelectList(DataService.ObtSubdivisionesxTerritorio(Conf.Codigo).Where(x => x.Konectada).ToList(), "Codigo", "Descripcion");
            Sucursal objSUc = new Sucursal();
            ViewBag.cantidad = pCantidadSuc;
            ViewBag.SucuCod = pCodSuc;

            if (sucursales == null || sucursales.Count == 0)
            {
                sucursales = sucursalesEdit;
                if (sucursalesEditBD != null)
                {
                    sucursales = sucursalesEditBD;
                    sucursales.ForEach(x => x.CodigoTemporal = x.Codigo);
                }
                   

            }

            var suc = sucursales.Find(x => x.CodigoTemporal.Equals(pCodSuc));

            return PartialView("ActualizarSucursal", suc);
        }
        [HttpPost]
        public ActionResult ActualizarSucursal(string pNombre, string pEsactiva, string pLatitud, string pLongitud, int pCodCiudad, string pEnPerfilAliado, int pCodSuc)
        {
            CultureInfo cul = new CultureInfo("en-US");
            try
            {
                bool bar = false;
                if (sucursalesEdit.Count > 0)
                {
                    foreach (var itemEdit in sucursalesEdit)
                    {
                        if (itemEdit.EsPrincipal == true && bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString()))
                        {
                            bar = true;
                            break;
                        }
                    }
                    if (!bar)
                        foreach (var itemEdit2 in sucursalesEdit)
                        {
                            if (itemEdit2.Descripcion == pNombre && itemEdit2.Ciudad.Codigo == pCodCiudad) //Pregunto si el codigo de la ciudad es igual al valod de la sucursa, porque cuando se agrega al textarea el valor del item = codigo de la ciudad que se manda por el modal
                            {
                                //itemEdit.Ciudad.Codigo = pCodCiudad;
                                //itemEdit.Codigo = pCodSuc;
                                itemEdit2.Descripcion = pNombre;
                                itemEdit2.EsActiva = true;
                                itemEdit2.EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString());
                                itemEdit2.Latitud = decimal.Parse(pLatitud, cul);
                                itemEdit2.Longitud = decimal.Parse(pLongitud, cul);
                                bar = true;
                            }
                        }
                }
                else
                {
                    int CodSucPorDefecto = 0;
                    if (sucursalesEditBD.Count > 0)
                    {
                        //Obtener el numero de la sucursal por defecto, para que permita modificarla
                        foreach (var itemx in sucursalesEditBD)
                        {
                            if (itemx.EsPrincipal && itemx.Codigo == pCodSuc)
                            {
                                CodSucPorDefecto = itemx.Codigo;
                                break;
                            }
                        }


                        if (CodSucPorDefecto != 0)
                        {
                            if (!bar)
                                foreach (var itemEditBD2 in sucursalesEditBD)
                                {
                                    if (itemEditBD2.Codigo == pCodSuc)
                                    {

                                        itemEditBD2.Ciudad.Codigo = pCodCiudad;
                                        //itemEditBD.Codigo = pCodSuc;
                                        itemEditBD2.Descripcion = pNombre;
                                        itemEditBD2.EsActiva = true;
                                        itemEditBD2.EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString());
                                        itemEditBD2.Latitud = decimal.Parse(pLatitud, cul);
                                        itemEditBD2.Longitud = decimal.Parse(pLongitud, cul);
                                        bar = true;
                                    }
                                }
                        }
                        else
                        {
                            foreach (var itemEditBD in sucursalesEditBD)
                            {
                                if (itemEditBD.EsPrincipal == true && bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString()))
                                {
                                    bar = true;
                                    break;
                                }
                            }

                            if (!bar)
                                foreach (var itemEditBD2 in sucursalesEditBD)
                                {
                                    if (itemEditBD2.Codigo == pCodSuc)
                                    {
                                        itemEditBD2.Ciudad.Codigo = pCodCiudad;
                                        //itemEditBD.Codigo = pCodSuc;
                                        itemEditBD2.Descripcion = pNombre;
                                        itemEditBD2.EsActiva = true;
                                        itemEditBD2.EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString());
                                        itemEditBD2.Latitud = decimal.Parse(pLatitud, cul);
                                        itemEditBD2.Longitud = decimal.Parse(pLongitud, cul);
                                  
                                        bar = true;
                                    }
                                }
                        }
                       
                    }
                    else if (sucursales.Count > 0)
                    {
                        foreach (var itemSuc in sucursales)
                        {
                            if (itemSuc.EsPrincipal && bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString()) == true)
                            {
                                bar = true;
                                break;
                            }
                        }
                        if (!bar)
                            foreach (var itemSuc2 in sucursales)
                            {
                                if (itemSuc2.Descripcion == pNombre && itemSuc2.Ciudad.Codigo == pCodCiudad && bar == false)
                                {
                                    itemSuc2.Descripcion = pNombre;
                                    itemSuc2.EsActiva = true;
                                    itemSuc2.EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "true" : pEnPerfilAliado.ToString());
                                    itemSuc2.Latitud = decimal.Parse(pLatitud, cul);
                                    itemSuc2.Longitud = decimal.Parse(pLongitud, cul);
                                    
                                    bar = true;
                                }
                            }
                    }
                }

                if (!bar)
                    return Json("1", JsonRequestBehavior.DenyGet);

                return Json(pNombre, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public ActionResult ActualizarSucursalNuev(string pNombre, string pEsactiva, string pLatitud, string pLongitud, int pCodCiudad, string pEnPerfilAliado, int pCantidadSuc)
        {
            CultureInfo cul = new CultureInfo("en-US");
            try
            {
                bool bar = false;

                var principal = bool.Parse(pEnPerfilAliado == null ? "false" : pEnPerfilAliado.ToString());
                if (principal)
                {
                    if (sucursales != null)
                        sucursales.ForEach(x => x.EsPrincipal = false);
                    if (sucursalesEdit != null)
                        sucursalesEdit.ForEach(x => x.EsPrincipal = false);
                    if (sucursalesEditBD != null)
                        sucursalesEditBD.ForEach(x => x.EsPrincipal = false);
                }

                if (sucursales != null && sucursales.Count > 0)
                {
                    if (sucursales.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {
                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Descripcion = pNombre;
                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsActiva = true;//bool.Parse(pEsactiva == null ? "false" : pEsactiva);
                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "false" : pEnPerfilAliado.ToString());
                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Latitud = decimal.Parse(pLatitud, cul);
                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Longitud = decimal.Parse(pLongitud, cul);
                        //sucursalesEditBD = sucursalesEdit = sucursales;
                        bar = true;
                    }
                }
                if (sucursalesEdit != null && sucursalesEdit.Count > 0)
                {
                    if (sucursalesEdit.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {
                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Descripcion = pNombre;
                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsActiva = true;//bool.Parse(pEsactiva == null ? "false" : pEsactiva);
                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "false" : pEnPerfilAliado.ToString());
                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Latitud = decimal.Parse(pLatitud, cul);
                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Longitud = decimal.Parse(pLongitud, cul);
                        //sucursales = sucursalesEditBD = sucursalesEdit;
                        bar = true;
                    }
                }
                if (sucursalesEditBD != null && sucursalesEditBD.Count > 0)
                {
                    if (sucursalesEditBD.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {
                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Descripcion = pNombre;
                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsActiva = true;// bool.Parse(pEsactiva == null ? "false" : pEsactiva);
                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = bool.Parse(pEnPerfilAliado == null ? "false" : pEnPerfilAliado.ToString());
                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Latitud = decimal.Parse(pLatitud, cul);
                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).Longitud = decimal.Parse(pLongitud, cul);
                        //sucursales = sucursalesEdit = sucursalesEditBD;
                        bar = true;
                    }
                }

                if (!bar)
                    return Json("1", JsonRequestBehavior.DenyGet);

                return Json(sucursales, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        [HttpPost]
        public ActionResult ActualizarPrincipal(int pCantidadSuc)
        {
            CultureInfo cul = new CultureInfo("en-US");
            try
            {
                bool bar = false;


                if (sucursales != null && sucursales.Count > 0)
                {
                    if (sucursales.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {

                        sucursales.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = true;

                        //sucursalesEditBD = sucursalesEdit = sucursales;
                        bar = true;
                    }
                }
                if (sucursalesEdit != null && sucursalesEdit.Count > 0)
                {
                    if (sucursalesEdit.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {

                        sucursalesEdit.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = true;
                        sucursales = sucursalesEditBD = sucursalesEdit;
                        bar = true;
                    }
                }
                if (sucursalesEditBD != null && sucursalesEditBD.Count > 0)
                {
                    if (sucursalesEditBD.Exists(x => x.CodigoTemporal.Equals(pCantidadSuc)))
                    {

                        sucursalesEditBD.Find(x => x.CodigoTemporal.Equals(pCantidadSuc)).EsPrincipal = true;
                        //sucursales = sucursalesEdit = sucursalesEditBD;
                        bar = true;
                    }
                }

                if (!bar)
                    return Json("1", JsonRequestBehavior.DenyGet);

                return Json(sucursales, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
        }
        #endregion
        #region Data
        // cargar la lista de los aliados
        public List<Empresa> CargarAliados()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            var pConfiguracion = Session["configSubdivision"] as ConfiguracionSubDivision;
            if (pConfiguracion == null)
                pConfiguracion = new ConfiguracionSubDivision();
            //if (Session["Rolusuario"] != null)
            //{
            //    var lista = Session["Rolusuario"] as List<Rol>;
            //    todas = lista.Where(x => x.Codigo == (int)Modelo.Rol.roles.SuperAdministrador).ToList().Count > 0 ? true:false;
            //}
            List<Konecta.Modelo.Empresa> Listaempresas = DataService.ObtenerListaEmpresas(pConfiguracion.Codigo);
            return Listaempresas;
        }

        /// <summary>
        /// @autor: Joseph Hernández 
        /// @descripción: realiza una búsqueda de aliados de acuerdo a la inicial pasada o al texto
        /// </summary>
        /// <returns></returns>
        public List<Empresa> BuscarAliados(string inicial = "", string texto = "", List<Konecta.Modelo.Empresa> lista = null)
        {
            var listado = lista;
            var filtroInicial = inicial;
            var filtroTexto = texto;

            if (lista != null)
            {
                if (!string.IsNullOrEmpty(inicial.Trim()))
                    listado = lista.Where(x => x.Descripcion.First().Equals(inicial)).ToList();

                if (!string.IsNullOrEmpty(texto.Trim()))
                    listado = lista.Where(x => x.Descripcion.Contains(texto)).ToList();
            }

            return listado;
        }
        // obtener aliado por codigo
        private void CargarEmpresa(long pEmpresa)
        {
            empresa = DataService.ObtenerEmpresa(int.Parse(pEmpresa.ToString()));
            List<PerfilAliado> PF = new List<PerfilAliado>();
            PF = DataService.ObtenerPerfilAliado(int.Parse(pEmpresa.ToString()));
            if (empresa.MiPerfilAliado == null)
                empresa.MiPerfilAliado = new PerfilAliado();

            if (PF.Count > 0)
            {
                foreach (var item in PF)
                {
                    empresa.MiPerfilAliado.Categoria = item.Categoria;
                    empresa.MiPerfilAliado.Codigo = item.Codigo;
                    empresa.MiPerfilAliado.CodigoEmpresa = item.CodigoEmpresa;
                    empresa.MiPerfilAliado.Descripcion = item.Descripcion;
                    empresa.MiPerfilAliado.Direccion = item.Direccion;
                    empresa.MiPerfilAliado.InformacionContacto = item.InformacionContacto;
                    empresa.MiPerfilAliado.Nombre = item.Nombre;
                    empresa.MiPerfilAliado.Principal = item.Principal;
                    empresa.MiPerfilAliado.Publicidad = item.Publicidad;
                    empresa.MiPerfilAliado.URL = item.URL;

                    if (empresa.MiPerfilAliado.URL != null)
                    {
                        Imagen imagen = DataService.ObtenerImagenByArry(Convert.ToInt32(empresa.MiPerfilAliado.URL));
                        empresa.MiPerfilAliado.img = imagen;
                    }


                }
            }
            List<Ramo> listaRamo = DataService.ObtenerListaRamoEmpresa(pEmpresa, "");
      
        }
        // cargar la lista de ramo a la cual pertenece el aliado
        public List<Konecta.Modelo.Ramo> cargarlistaramo(long Pempresa)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Ramo> listaRamo = new List<Konecta.Modelo.Ramo>();
            //listaRamo.Add(new Konecta.Modelo.Ramo() { Codigo = 0, Descripcion = "<-- Seleccione una Opción -->" });
            var Ramos = DataService.ObtenerListaRamoEmpresa(0, "");
            Ramos.ForEach(x => listaRamo.Add(x));
            return listaRamo;
        }
        //obtener la lista de sucursales del aliado
        public List<Sucursal> cargarSucursalEmpresa(long pEmpresa)
        {
            
            //empresa = DataService.ObtenerEmpresa(int.Parse(pEmpresa.ToString()));
            empresa.Sucursales = DataService.ObtenerSucursalesEmpresa(int.Parse(pEmpresa.ToString()));
            // empresa.Sucursales = DataService.VerificarSucPerfilAliado(Convert.ToInt32(pEmpresa), empresa.Sucursales);
            //List<PerfilAliado> ListP = new List<PerfilAliado>();
           // ListP = DataService.ObtenerPerfilAliado(pEmpresa);
            //if (ListP.Count == 0)
            //{
                //empresa.MiPerfilAliado = new PerfilAliado();
                //empresa.MiPerfilAliado.InformacionContacto = new ContactoAliado();
                //Verificar en la Vista EditarAliado si consigui algun perfil, si no lo trae valido en la vista mediante .Codigo = 0
                //empresa.MiPerfilAliado.Codigo = 0;
                //empresa.MiPerfilAliado.
                //Imagen img = new Imagen();
                //img = DataService.ObtenerImagenByArry(Convert.ToInt32(empresa.MiPerfilAliado.URL));
                //empresa.MiPerfilAliado
            //}
            foreach (var p in empresa.Sucursales)
            {
                p.Latitud = p.Latitud;
                p.Longitud = p.Longitud;

            }
            Imagen img = new Imagen();

            if (empresa.MiPerfilAliado.URL == null)
            {
                img = null;
            }
            else
            {
                string DirImagen = empresa.MiPerfilAliado.URL;
                string[] words = DirImagen.Split('/');
                string CodUrl = words[words.Length - 1];

                img = DataService.ObtenerImagenByArry(Convert.ToInt32(CodUrl));
                empresa.MiPerfilAliado.img = img;
            }
            return empresa.Sucursales;
        }
        //carga de datos para actualizar la sucursal del aliado
        public void CargarActualizarSucursal(int CodSucursal)
        {
            Konecta.ReglasNegocio.LogicaNegocio Dataservice = new Konecta.ReglasNegocio.LogicaNegocio();
            sucursal = DataService.ObtenerSucursal(int.Parse(CodSucursal.ToString()));
            List<Konecta.Modelo.Ciudad> listaCiudade = Dataservice.ObtenerListaCiudad();
        }
        // obtener la lista de ciudades
        public List<Konecta.Modelo.Ciudad> CargarCiudad()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Ciudad> ListaCiudad = new List<Konecta.Modelo.Ciudad>();
            ListaCiudad.Add(new Konecta.Modelo.Ciudad() { Codigo = 0, Descripcion = "No Asignado" });
            ListaCiudad = DataService.ObtenerListaCiudad();
            return ListaCiudad;
        }
        // metodo par obtener los datos a actualizar de la sucursal
        public void cargarSucursal(int pSucursal)
        {
            Konecta.ReglasNegocio.LogicaNegocio Dataservice = new Konecta.ReglasNegocio.LogicaNegocio();
            sucursal = DataService.ObtenerSucursal(int.Parse(pSucursal.ToString()));
        }
        #endregion

    }
}