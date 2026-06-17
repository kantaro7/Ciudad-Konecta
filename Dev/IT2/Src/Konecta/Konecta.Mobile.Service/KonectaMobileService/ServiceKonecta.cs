using System;
using System.Dynamic;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Web.Script.Serialization;
using Konecta.Modelo;
using System.IO;
using System.Reflection;
using System.Web;
using Facebook;
using Newtonsoft.Json.Linq;

namespace KonectaMobileService
{
    /// <summary>
    /// @Autor: Hugo Fernandez
    /// @Fecha Creacion: 01/12/2014
    /// @Versión: 
    /// @Descripción:
    /// </summary>
    public class ServiceKonecta : IServiceKonecta
    {


        #region Campos

        #endregion



        #region Propiedades

        #endregion



        #region Constructores

        #endregion



        #region Métodos


        #region Consultar

        public Konectado.Resumen VerificarExistenciaKonectado(string pCorreo)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                Konectado knTmp = reglaNegocio.ObtenerKonectado(pCorreo, string.Empty);

                return Konectado.Resumen.ResumirKonectado((knTmp != null) ? knTmp : new Konectado());
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: MÉTODO ME PERMITE EL INICIO DE SESIÓN EN CIUDAD KONECTA
        /// </summary>
        /// <param name="Email"></param>
        /// <param name="Contrasenia"></param>
        /// <param name="pTokenOauth"></param>
        /// <param name="pIdSocial"></param>
        /// <param name="pKey"></param>
        /// <returns></returns>
        public Konecta.Modelo.Konectado LoginKonectado(string Email, string Contrasenia, string pTokenOauth, int pIdSocial, string pKey)
        {

            Konecta.Modelo.Konectado konectado = new Konectado();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            MedioDifusion medio = new MedioDifusion()
            {
                Codigo = 5
            };
            
            try
            {
                //if ((pTokenOauth != null) && (pIdSocial != 0))
                //{

                    switch (pIdSocial)
                    {
                        case Redes.Konecta:
                            konectado = reglaNegocio.LoginKonectado(Email, Contrasenia, medio);
                            break;
                        case Redes.Facebook:
                            konectado = LoginFacebook(pTokenOauth);
                            if (Email.Equals(konectado.Correo))
                            {
                                konectado = reglaNegocio.ObtenerKonectado(Email, "", "", 0);
                                if (konectado == null)
                                    throw new WebFaultException<string>("El correo electrónico que has introducido no pertenece a ninguna cuenta. Vuelve a intentarlo o regístrate con esos datos", System.Net.HttpStatusCode.NotFound);
                        }
                            break;
                        case Redes.Google:
                            konectado = LoginGoogle(pTokenOauth);
                            if (Email.Equals(konectado.Correo))
                            {
                                konectado = reglaNegocio.ObtenerKonectado(Email, "", "", 0);
                                if (konectado == null)
                                    throw new WebFaultException<string>("El correo electrónico que has introducido no pertenece a ninguna cuenta. Vuelve a intentarlo o regístrate con esos datos", System.Net.HttpStatusCode.NotFound);
                            //throw new KeyNotFoundException("El usuario no está registrado");

                        }
                            break;
                        default:
                            break;
                    }
                //}
            }
            catch (AccessViolationException)
            {
                throw new WebFaultException<string>("La contraseña que ingresaste es incorrecta. Vuelve a intentarlo", System.Net.HttpStatusCode.Conflict);
            }
            catch (KeyNotFoundException)
            {
                throw new WebFaultException<string>("El correo electrónico que has introducido no pertenece a ninguna cuenta. Vuelve a intentarlo", System.Net.HttpStatusCode.Conflict);
            }
            catch (Exception ex)
            {
                if (ex is WebFaultException<string>)
                    throw new WebFaultException<string>(ex.Message, ((WebFaultException<string>)ex).StatusCode);
                else
                    throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.Conflict);
            }

            if (konectado.MiImagen.URL == null)
            {
                konectado.MiImagen.URL = string.Empty; // si no tiene una imagen de perfil devolver vacio para que se coloque la imagen por defecto
            }
            konectado.FechaNacimientoUniversal = long.Parse(new TimeSpan((konectado.FechaNacimiento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
            
            return konectado;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: MÉTODO QUE PERMITE REVISAR LAS CREDENCIALES DE FACEBOOK POR MEDIO DE UN TOKEN DE INICIO DE SESION, NECESARIO PARA INCIAR SESION POR FACEBOOK
        /// </summary>
        /// <param name="pUser"></param>
        /// <param name="pTokenOauth"></param>
        /// <returns></returns>
        private Konecta.Modelo.Konectado LoginFacebook(string pTokenOauth)
        {
            Konectado pUser = new Konectado();
            try
            {
                var client = new FacebookClient(pTokenOauth);
                dynamic yo = client.Get("/me?fields=id,email,first_name,last_name");
                JObject usuario = JObject.Parse(yo.ToString());
                //pUser.Activo = true;
                pUser.Codigo = 1;
                pUser.NombreUsuario = usuario["first_name"].ToString();
                pUser.Apellidos = usuario["last_name"].ToString();
                pUser.Correo = usuario["email"].ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return pUser;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: MÉTODO QUE PERMITE REVISAR LAS CREDENCIALES DE GOOGLE POR MEDIO DE UN TOKEN DE INICIO DE SESION, NECESARIO PARA INCIAR SESION POR GOOGLE
        /// </summary>
        /// <param name="pUser"></param>
        /// <param name="pTokenOauth"></param>
        /// <returns></returns>
        private Konecta.Modelo.Konectado LoginGoogle(string pTokenOauth)
        {
            Konectado pUser = new Konectado();
            try
            {
                string BASE_URL = "https://www.googleapis.com/oauth2/v3/tokeninfo?id_token=" + pTokenOauth;
                System.Net.HttpWebRequest httpRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(BASE_URL);
                httpRequest.Method = "GET";
                var response = (System.Net.HttpWebResponse)httpRequest.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                JObject usuario = JObject.Parse(responseString);
                //pUser.Activo = true;
                pUser.Codigo = 1;
                pUser.NombreUsuario = usuario["given_name"].ToString();
                pUser.Apellidos = usuario["family_name"].ToString();
                pUser.Correo = usuario["email"].ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return pUser;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: MÉTODO QUE OBTIENE LOS DATOS DEL KONECTADO EN CIUDAD KONECTA
        /// </summary>
        /// <param name="Codigo"></param>
        /// <returns></returns>
        public Konecta.Modelo.Konectado UsuarioKonecta(long Codigo)
        {
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                konectado = reglaNegocio.ObtenerKonectado(string.Empty, string.Empty, string.Empty, Codigo);
            }
            catch (Exception)
            {
                throw;
            }

            return konectado;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO QUE SE USA PARA ENVIAR POR CORREO LA CONTRASEÑA DE LOS KONECTADOS DE CIUDAD KONECTA
        /// </summary>
        /// <param name="Email"></param>
        /// <returns></returns>
        public string ReestablecerContrasenia(string Email)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konecta.Modelo.Konectado kn = reglaNegocio.ObtenerKonectado(Email, "", "", 0);
                if (reglaNegocio.ReestablecerContraseniaKonectado(kn, string.Empty) == true)
                {
                    return "Hemos enviado un correo electrónico a " + Email + "  con la contraseña asociada a tu cuenta.";
                }
                else
                {
                    return "Error al restablecer contraseña.";
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        /// <summary>
        /// Author: Ervin La Rosa
        /// Description: Obtiene una pregunta aleatoria de un konectado
        /// </summary>
        /// <param name="pCorreo"></param>
        /// <returns></returns>
        public CodigoDescripcion ObtenerPreguntaAleatoriaKonectado(string pCorreo)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konectado kon = reglaNegocio.ObtenerKonectado(pCorreo, string.Empty);

                if (kon == null)
                    throw new WebFaultException<string>("El correo electronico no pertenece a ningun usuario", System.Net.HttpStatusCode.NotFound);

                kon.DatosSeguridad = reglaNegocio.ObtenerDatosSeguridadKonectado(kon.Codigo);
                if (kon.DatosSeguridad == null || kon.DatosSeguridad.PreguntaSecreta.Count <= 0)
                    throw new WebFaultException<string>("No fueron especificadas las preguntas de seguridad para este usuario", System.Net.HttpStatusCode.NotFound);

                Random random = new Random();
                int randomNumber = random.Next(0, 2);
                if (randomNumber != 0) randomNumber = 1; 
                return new CodigoDescripcion()
                {
                    Codigo = kon.DatosSeguridad.PreguntaSecreta.ElementAt(randomNumber).CodPregunta,
                    Descripcion = kon.DatosSeguridad.PreguntaSecreta.ElementAt(randomNumber).DesPregunta
                };
            }
            catch (Exception ex)
            {
                if (ex is WebFaultException<string>)
                    throw new WebFaultException<string>(ex.Message, ((WebFaultException<string>)ex).StatusCode);
                else
                    throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.Conflict);
            }
        }

        public string VerificarRespuestaSecreta(string pCorreo, int pCodPregunta, string pValorRespuesta)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                long codKonectado = reglaNegocio.ValidarRespuestaSecretaKonectado(pCorreo, pCodPregunta, pValorRespuesta);
                if (codKonectado > 0)
                {
                    SeguridadKonectado seguridad = reglaNegocio.ObtenerDatosSeguridadKonectado(codKonectado);
                    if (seguridad != null)
                        return seguridad.Contrasenia;
                    else
                        return "Error: Contraseña no encontrada";
                }
                else
                {
                    return "Error: La respuesta indicada no es correcta. Vuelve a intentarlo";
                }
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO DE JUAN PARA EL JUEGO
        /// </summary>
        /// <param name="Cedula"></param>
        /// <returns></returns>
        public long VerificarKonectado(string Cedula)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado();
            
            if (Cedula != null)
            {
                try
                {
                    konectado = reglaNegocio.ObtenerKonectado(string.Empty, Cedula, string.Empty, 0);
                }
                catch (Exception)
                {

                    throw;
                }

            }

            return konectado.Codigo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO PARA OBTENER LA IIMAGEN BINARIA DE BASE DE DATOS
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public Stream ObtenerImagen(string codigo)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            MemoryStream imagen = null;

            try
            {
                Konecta.Modelo.Imagen img = reglaNegocio.ObtenerImagenByArry(long.Parse(codigo));

                WebOperationContext.Current.OutgoingResponse.ContentType = "image/jpg";
                WebOperationContext.Current.OutgoingResponse.Headers.Add("Cache-Control:no-transform,public,max-age=31536000");

                imagen = new MemoryStream(img.ValorImagen);

                //string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"\images\profile\" + nombreArchivo + ".png");
                //FileStream fs = File.OpenRead();//HttpRuntime.AppDomainAppPath + path);
                //WebOperationContext.Current.OutgoingResponse.ContentType = "image/png";
            }
            catch (Exception)
            {
                throw;
            }

            return imagen;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="Cod_Konectado"></param>
        /// <param name="CodigoVerificacion"></param>
        /// <returns></returns>
        public bool ValidarCodigoVerificacion(long Cod_Konectado, string CodigoVerificacion)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            if (Cod_Konectado != 0 && CodigoVerificacion != null)
            {
                try
                {
                    return reglaNegocio.ValidarCodigoVerificacion(Cod_Konectado, CodigoVerificacion);
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <returns></returns>
        public Konecta.Modelo.SeguridadKonectado ObtenerCamposxActualizar(long CodigoKonectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                return reglaNegocio.ObtenerCamposxActualizar(CodigoKonectado);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<CodigoDescripcion> ObtenerPreguntasSecretas()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                return reglaNegocio.ObtenerPreguntasSecretas();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO QUE OBTIENE TODOS LOS BENEFICIOS ACTIVOS EN CIUDAD KONECTA
        /// </summary>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <param name="CodigoKonectado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long CodigoTipoBeneficio, long CodigoKonectado)
        {
            List<Konecta.Modelo.Beneficio> beneficios = new List<Konecta.Modelo.Beneficio>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                switch (CodigoTipoBeneficio)
                {
                    case 1:
                        //beneficios = reglaNegocio.ObtenerBeneficiosActivosKonecta(4,5);
                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonectado(CodigoKonectado, 2, 0, MedioDifusion.AplicacionMovil));
                        beneficios = beneficios.Where(x => x.TipoBeneficio.Codigo == 2).ToList<Beneficio>();//el beneficio tiene que ser igual a una promocion
                        break;

                    case 2:
                        List<Konecta.Modelo.Beneficio> lista = new List<Beneficio>();
                        //lista.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonectado(CodigoKonectado, CodigoTipoBeneficio, 0, MedioDifusion.AplicacionMovil));
                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.PostAsignacion, MedioDifusion.AplicacionMovil, CodigoKonectado));
                        beneficios = beneficios.OrderByDescending(x => x.FechaInicio).ToList();
                        //foreach (Konecta.Modelo.Beneficio ben in lista)
                        //{
                        //    foreach (Konecta.Modelo.Beneficio ben2 in beneficios)
                        //        if (ben2.Codigo == ben.Codigo)
                        //            beneficios.Remove(ben2);
                        //}
                        //beneficios.RemoveAll(x => lista.Contains(x));

                        break;
                    case 3:
                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Evento, MedioDifusion.AplicacionMovil, CodigoKonectado));
                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Producto, MedioDifusion.AplicacionMovil, CodigoKonectado));
                        beneficios = beneficios.OrderBy(x => x.FechaVencimiento).ToList();
                        break;
                    case 4:

                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Articulo, MedioDifusion.AplicacionMovil, 0));
                        beneficios.AddRange(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Publicidad, MedioDifusion.AplicacionMovil, 0));
                        break;

                }
                //beneficios = reglaNegocio.ObtenerBeneficiosActivosKonecta(CodigoTipoBeneficio, 5).ToList();
            }
            catch (Exception ee)
            {
                throw new Exception("Error " + ee.Message);
            }

            byte[] fileStream = new byte[0];
            foreach (var item in beneficios)
            {
                item.FechaCreacioUniversal = long.Parse(new TimeSpan((item.FechaCreacion - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaInicioUniversal = long.Parse(new TimeSpan((item.FechaInicio - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaVencimientoUniversal = long.Parse(new TimeSpan((item.FechaVencimiento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaEventoUniversal = long.Parse(new TimeSpan((item.FechaEvento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());

                foreach (var i in item.MediosDifusion)
                {
                    i.Contenido.URL = i.Contenido.imagen.URL;
                    i.Contenido.imagen.ValorImagen = fileStream;
                }
            }

            return beneficios;
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 29/01/2016
        /// @Descripción: METODO QUE OBTIENE LOS BENEFICIOS ACTIVOS Y TRANSFORMA A UNA CLASE MAS LIGERA
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// </summary>
        public List<Konecta.Modelo.BeneficioMobile> ObtenerBeneficiosActivosKonectaOptimizados(long pCodigoTipoBeneficio, long pCodigoKonectado)
        {
             List<Konecta.Modelo.BeneficioMobile> beneficios = new List<Konecta.Modelo.BeneficioMobile>();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                switch (pCodigoTipoBeneficio)
                {
                    case 1:
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonectado(pCodigoKonectado, 2, 0, MedioDifusion.AplicacionMovil)));
                        beneficios = beneficios.Where(x => x.TipoBeneficio.Codigo == 2).ToList<BeneficioMobile>();//el beneficio tiene que ser igual a una promocion
                        break;

                    case 2:
                        List<Konecta.Modelo.Beneficio> lista = new List<Beneficio>();
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.PostAsignacion, MedioDifusion.AplicacionMovil, pCodigoKonectado)));
                        beneficios = beneficios.OrderByDescending(x => x.FechaInicioUniversal).ToList();
                        break;
                    case 3:
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Evento, MedioDifusion.AplicacionMovil, pCodigoKonectado)));
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Producto, MedioDifusion.AplicacionMovil, pCodigoKonectado)));
                        beneficios = beneficios.OrderBy(x => x.FechaVencimientoUniversal).ToList();
                        break;
                    case 4:
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Articulo, MedioDifusion.AplicacionMovil, pCodigoKonectado)));
                        beneficios.AddRange(reglaNegocio.OptmizarBeneficio(reglaNegocio.ObtenerBeneficiosActivosKonecta(TipoBeneficio.Publicidad, MedioDifusion.AplicacionMovil, pCodigoKonectado)));
                        break;

                }
            }
            catch (Exception ee)
            {
                throw new Exception("Error " + ee.Message);
            }
            return beneficios;
        }
        #region Venta de Beneficios

        public List<Konecta.Modelo.InformacionVenta> ObtenerInformacionVentaBeneficio(long pCodBeneficio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                if (pCodBeneficio > 0)
                {
                    List<Konecta.Modelo.InformacionVenta> mList = reglaNegocio.ObtenerInformacionVentaBeneficio(pCodBeneficio);
                    return mList;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 09/04/2016
        /// @Descripción: INICIA EL PROCESO DE PEDIDO DE COMPRA DE UNA LISTA DE BENEFICIOS
        /// </summary>
        public string ComprarBeneficios(List<Konecta.Modelo.InformacionVenta> pListCompra, long pCodKonectado, bool fromCarrito = false)
        {
            try
            {
                //String token = "000000000-0000000000-00000000001";//ObtenerTokenCompra();
                if (pListCompra.Any(x => x.Cantidad <= 0))
                    return "Error: Cantidades de items especificadas incorrectamente";
                if (pListCompra.Count <= 0)
                    return "Error: No envio ningun item de la lista";

                String token = ObtenerTokenCompra();
                if (token != string.Empty)
                {
                    if (token.Contains("Error:"))
                        throw new Exception("Hubo un problema al generar token de compra");
                    //List<Konecta.Modelo.InformacionVenta> xListCompra = new List<InformacionVenta>();
                    //xListCompra.Add(pListCompra);
                    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                    long CodDetalleCompra = reglaNegocio.InsertarDetalleCompraBeneficio(token, pCodKonectado, pListCompra.Sum(x => x.Cantidad), pListCompra.Sum(x => x.Precio));

                    if (reglaNegocio.IniciarVenta(pListCompra, pCodKonectado, CodDetalleCompra, fromCarrito))
                    {    
                        if (CodDetalleCompra > 0)
                            return token;
                        else
                            return "Error: al insertar detalle compra del beneficio";
                    }
                    else
                    {
                        return "Error: Ocurrio un problema al reservar el beneficio";
                    }
                }
                else
                    return "Error: No Se Obtuvo Token de Registro Para la Compra";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
            
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 26/04/2016
        /// @Descripción: REINICIA EL PROCESO DE COMPRA DE UNA LISTA DE BENEFICIOS ELIMINANDO UNA COMPRA PREVIAMENTE INTENTADA
        /// </summary>
        public string ReiniciarCompraBeneficios(List<Konecta.Modelo.InformacionVenta> pListCompra, long pCodKonectado, string pPreviousToken)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                reglaNegocio.CancelarVentaBeneficio(pCodKonectado, pPreviousToken);
                return ComprarBeneficios(pListCompra, pCodKonectado);
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 09/04/2016
        /// @Descripción: FINALIZAR EL PROCESO DE COMPRA DE UNA LISTA DE BENEFICIOS
        /// </summary>
        public string FinalizarTransaccionCompraBeneficio(long pCodKonectado, string pTokenCompra)
        {
            const int CodigoPagado = 201;
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            PGCalidad2.Service1Client PaymentG = new PGCalidad2.Service1Client();
            try
            {
                //String jsonresponse = PaymentG.GetTransacciones(pTokenCompra);
                
                //DataContractJsonSerializer ser = new DataContractJsonSerializer();
                //Konecta.Modelo.RespuestaPG Response = new JavaScriptSerializer().Deserialize<Konecta.Modelo.RespuestaPG>(jsonresponse);
                int CodigoRespuesta = 0;
                var jsonresponse = new JavaScriptSerializer().Deserialize<dynamic>(PaymentG.GetTransacciones(pTokenCompra));
                CodigoRespuesta = int.Parse(jsonresponse["Voucher"]["Codigo"]);

                /*Konecta.Modelo.VoucherPG Response = new Konecta.Modelo.VoucherPG()
                {
                    Id = "0",
                    Confirmacion = true,
                    MensajeRespuesta = "Confirmado",
                    CodigoRespuesta = 0,
                    Referencia = 1111,
                    Comprobante = "<p>Finalizado bien</p>"
                };*/
                
                switch (CodigoRespuesta)
                {
                    case CodigoPagado:
                       /* Konecta.Modelo.VoucherPG Response = new Konecta.Modelo.VoucherPG()
                        {
                            Id = Convert.ToString(jsonresponse["Id"]),
                            Confirmacion = Convert.ToBoolean(jsonresponse["Voucher"]["Confirmacion"]),
                            MensajeRespuesta = jsonresponse["Voucher"]["Mensaje"],
                            CodigoRespuesta = int.Parse(jsonresponse["Voucher"]["Codigo"]),
                            Referencia = long.Parse(jsonresponse["Voucher"]["Referencia"]),
                            Comprobante = jsonresponse["Voucher"]["Comprobante"]
                        };*/
                        reglaNegocio.FinalizarCompraBeneficio(pCodKonectado, pTokenCompra, jsonresponse["Voucher"]["Comprobante"]);
                        return jsonresponse["Voucher"]["Comprobante"];
                    default:
                        reglaNegocio.CancelarVentaBeneficio(pCodKonectado, pTokenCompra);
                        return "Fallido: " + jsonresponse["Voucher"]["Mensaje"];
                }
            }
            catch (Exception ex)
            {
                reglaNegocio.CancelarVentaBeneficio(pCodKonectado, pTokenCompra);
                return "Error: " + ex.Message;
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 26/04/2016
        /// @Descripción: CANCELA LA COMPRA DE UN BENEFICIO REFERENCIADO POR EL TOKEN DE COMPRA
        /// </summary>
        public int CancelarCompraBeneficio(long pCodKonectado, string pTokenCompra)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                reglaNegocio.CancelarVentaBeneficio(pCodKonectado, pTokenCompra);
                return 0;
            }
            catch (Exception ex)
            {
                return 5;
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 26/04/2016
        /// @Descripción: OBTIENE LOS VOUCHER DE UNA COMPRA POR BENEFICIO
        /// </summary>
        public List<string> ObtenerVouchersCompraKonectadoxbeneficio(long pCodKonectado, long pCodBeneficio, long pCodTipoEntrada)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return logicaNegocio.ObtenerVouchersCompraKonectadoxbeneficio(pCodKonectado, pCodBeneficio, pCodTipoEntrada);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 17/06/2016
        /// @Descripción: VERIFICA LAS COMPRAS QUE FUERON INICIADAS Y NO TERMINADAS PARA ESTABLECER UNA ACCION SEGUN EL RESULTADO DE LA TRANSACCION
        /// </summary>
        public string VerificarComprasPendientes()
        {
            int ComprasProcesadas = 0;
            string Errores = string.Empty;
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                List<Konecta.Modelo.TokenCompra> mComprasPendientes = reglaNegocio.ObtenerComprasPendientes();
                if (mComprasPendientes.Count > 0)
                {
                    foreach (Konecta.Modelo.TokenCompra compra in mComprasPendientes)
                    {
                        try
                        {
                            String result = FinalizarTransaccionCompraBeneficio(compra.CodigoKonectado, compra.CodigoToken);
                            if (result.Contains("Error:") || result.Contains("Fallido:"))
                                Errores += result;
                            ComprasProcesadas++;
                        }
                        catch (Exception ex)
                        {
                            Errores += "\n Error en Token: " + compra.CodigoToken + " Error reportado: " + ex.Message;
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Fallido, ocurrio el siguiente error: " + ex.Message;
            }
            return "Exito, Compras Verificadas: " + ComprasProcesadas + Errores;
        }

        #endregion

        #region Carrito de Compras
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 09/04/2016
        /// @Descripción: OBTENER LOS ITEMS DEL CARRITO DE COMPRAS DEL KONECTADO
        /// </summary>
        public List<Konecta.Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodigoKonectado, long pTipoBeneficio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                List<Konecta.Modelo.BeneficioCompra> ListCarritoCompra = reglaNegocio.ObtenerItemsCarritoCompraKonectado(pCodigoKonectado);
                return ListCarritoCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 09/04/2016
        /// @Descripción: INSERTA UN ITEM EN EL CARRITO DE COMPRAS DEL KONECTADO
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// </summary>
        public int InsertarItemCarritoCompraKonectado(Konecta.Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                long id = reglaNegocio.InsertarItemCarritoCompraKonectado(pVenta, pCodKonectado);
                if (id > 0)
                    return 0;
                else
                    return 1;

            }
            catch (InvalidOperationException eix)
            {
                return 2;
            }
            catch (Exception ex)
            {
                return 5;
            }
        }
        public int ActualizarItemCarritoCompraKonectado(Konecta.Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                reglaNegocio.ActualizarItemCarritoCompraKonectado(pVenta, pCodKonectado);
                return 0;
            }
            catch (InvalidOperationException eix)
            {
                return 2;
            }
            catch (Exception ex)
            {
                return 5;
            }
        }

        #endregion
        public String ObtenerTokenCompra()
        {
            String Guid = "5ce08720-7752-4a2c-8b03-4bdda93000d1";
            PGCalidad2.Service1Client PaymentG = new PGCalidad2.Service1Client();
            return PaymentG.GetToken(Guid);
        }
        public List<Konecta.Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodKonectado, string pTokenCompra)
        {
            Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                List<Konecta.Modelo.BeneficioCompra> listCompra = logicaNegocio.ObtenerComprasKonectado(pCodKonectado, pTokenCompra);
                return listCompra;
            }
            catch (InvalidOperationException eix)
            {
                return new List<Konecta.Modelo.BeneficioCompra>();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 29/01/2016
        /// @Descripción: METODO QUE OBTIENE EL PERFIL DE UN ALIADO
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// </summary>
        public Konecta.Modelo.PerfilAliado ObtenerPerfilAliado(long pCodEmpresa)
        {
            if (pCodEmpresa > 0)
            {
                try 
                {
                    Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                    List<Konecta.Modelo.PerfilAliado> Perfiles = logicaNegocio.ObtenerPerfilAliado(pCodEmpresa);
                    if (Perfiles != null && Perfiles.Count > 0)
                        return Perfiles.First();
                    else
                        return new Konecta.Modelo.PerfilAliado();
                }
                catch (Exception ex)
                {
                    throw new Exception("Se ha presentado el siguiente error: " + ex.Message);
                }
            }else{
                throw new Exception("Codigo de Empresa no especificado");
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 29/01/2016
        /// @Descripción: METODO QUE OBTIENE EL PERFIL DE UN ALIADO
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// </summary>
        public List<Konecta.Modelo.PerfilAliado> ObtenerAliados(long pCodKonectado)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return logicaNegocio.ObtenerPerfilAliado(0);
            }
            catch(Exception ex)
            {
                throw new Exception("Se ha presentado el siguiente error: " + ex.Message);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 29/01/2016
        /// @Descripción: METODO QUE OBTIENE LAS UBICACIONES DISPONIBLES EN CIUDADKONECTA
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// </summary>
        public List<Konecta.Modelo.Pais> ObtenerUbicacionesDisponibles()
        {
            List<Pais> ubicaciones = new List<Pais>();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                ubicaciones = reglaNegocio.ObtenerUbicacionesDisponibles();
                return ubicaciones;
            }
            catch (Exception ex)
            {
                if (ex is WebFaultException<string>)
                    throw new WebFaultException<string>(ex.Message, ((WebFaultException<string>)ex).StatusCode);
                else
                    throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.Conflict);
            }
        }

        public List<Konecta.Modelo.CodigoDescripcion> ObtenerTerritorios()
        {
            List<CodigoDescripcion> territorios = new List<CodigoDescripcion>();
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                territorios = reglaNegocio.ObtenerTerritoriosActivos();
                return territorios;
            }
            catch (Exception ex)
            {
                if (ex is WebFaultException<string>)
                    throw new WebFaultException<string>(ex.Message, ((WebFaultException<string>)ex).StatusCode);
                else
                    throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.Conflict);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 15/03/2016
        /// @Descripción: METODO QUE OBTIENE LA LISTA DE SERVICIOS DISPONIBLES
        /// </summary>
        public List<Konecta.Modelo.PerfilAliado> ObtenerServicios(long pCodServicio, long pCodTerritorio)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return logicaNegocio.ObtenerServicios(pCodServicio, pCodTerritorio);
                //return logicaNegocio.ObtenerPerfilAliado(0);
            }
            catch (Exception ex)
            {
                throw new Exception("Se ha presentado el siguiente error: " + ex.Message);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 15/03/2016
        /// @Descripción: METODO QUE OBTIENE LA LISTA DE SERVICIOS DISPONIBLES DESDE EL CODIGO DE ITERACION RECIBIDO
        /// LA CLASE A UNA MAS LIVIANA ANTES DE ENVIARLA
        /// /// </summary>
        public List<Servicio> ObtenerListaServicios(long codIteracion, long pCodTerritorio)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                List<PerfilAliado> lServicios = logicaNegocio.ObtenerServicios(0, pCodTerritorio).OrderBy(z => z.Nombre).ToList();
                List<PerfilAliado> subList;
                List<Servicio> listaLigera = new List<Servicio>();
                if (codIteracion != 0)
                {
                    int index = lServicios.FindIndex(x => x.Codigo == codIteracion);
                    if (codIteracion == lServicios.Last().Codigo || index < 0)
                    {
                        listaLigera.Add(new Servicio() { Codigo = 0, Categoria = 0, Nombre = (index < 0) ? "No se encontro el indice" : "No hay mas elementos" });
                        return listaLigera;
                    }
                    //subList = lServicios.GetRange(index, (lServicios.Count - 1)).ToList();
                    subList = lServicios.GetRange(index, (lServicios.Count - index)).ToList();
                    if (subList.Count > 50)
                        subList = subList.GetRange(0, 50);

                }
                else
                {
                    if (lServicios.Count > 50)
                        subList = lServicios.GetRange(0, 50);
                    else
                        subList = lServicios;
                }




                subList.ForEach(x => listaLigera.Add(new Servicio
                {
                    Codigo = x.Codigo,
                    Nombre = x.Nombre,
                    Categoria = x.Categoria
                }));
                return listaLigera;
            }
            catch (Exception ex)
            {
                throw new Exception("Se ha presentado el siguiente error: " + ex.Message);
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 11/06/2016
        /// @Descripción: METODO QUE OBTIENE LA LISTA DE PUBLICIDADES DE LOS ALIADOS
        /// </summary>
        public List<Konecta.Modelo.PublicidadAliado> ObtenerPublicidadAliados(long pEmpresa, long pTerritorio)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio logicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return logicaNegocio.ObtenerPublicidadAliados(pEmpresa, pTerritorio);
                //return logicaNegocio.ObtenerPerfilAliado(0);
            }
            catch (Exception ex)
            {
                throw new Exception("Se ha presentado el siguiente error: " + ex.Message);
            }
        }

        /// <summary>
        /// @Autor: Marisla Vásquez
        /// @Fecha Creacion: 13/07/2015
        /// @Descripción: METODO QUE OBTIENE TODOS LOS CODIGOS DE BENEFICIOS ACTIVOS (REEMPLAZADO POR GOOGLE PLAY MESSAGE)
        /// NUEVOS PARA EL KONECTADO EN CIUDAD KONECTA
        /// </summary>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <param name="CodigoKonectado"></param>
        /// <returns>List<long></returns>
        public List<long> ObtenerCodigosBeneficiosActivosNuevosKonecta(long CodigoTipoBeneficio, long CodigoKonectado)
        {
            //CODIGO MOVIDO AL METODO ObtenerBeneficiosActivosNuevosKonecta() Usado por WindowsService
            return new List<long>();
        }

        /// <summary>
        /// @Autor: Marisla Vásquez
        /// @Edited: Ervin La Rosa
        /// @Fecha Creacion: 20/07/2016
        /// @Descripción: METODO QUE OBTIENE TODOS LOS CODIGOS DE BENEFICIOS ACTIVOS
        /// NUEVOS PARA EL KONECTADO EN CIUDAD KONECTA
        /// </summary>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <returns>List<long></returns>
        public List<long> ObtenerBeneficiosActivosNuevosKonecta(long CodigoTipoBeneficio)
        {
            List<long> codigosBeneficios = new List<long>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                switch (CodigoTipoBeneficio)
                {
                    case 2:
                        codigosBeneficios = reglaNegocio.ObtenerCodigosBeneficiosActivosKonecta(TipoBeneficio.PostAsignacion, 0);
                        break;
                }
            }
            catch (Exception ee)
            {
                throw new Exception("Error " + ee.Message);
            }
            return codigosBeneficios;
        }


        //<summary>
        //@Autor: Ervin La Rosa
        //@Fecha Creación: 16-09-2015
        //@Descripción: METODO PARA VERIFICAR SI LA VERSIÓN DE ANDROID EN EL DISPOSITIVO ES LA ACTUALMENTE ACTIVA
        //</summary>
        //<param name="NumeroVersion"></param>
        //<returns>int</returns>
        public int VerificarVersion(int NumeroVersion)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                return reglaNegocio.VerificarCodigoVersion(NumeroVersion);
            }
            catch (Exception)
            {
                return 3;
            }
        }
        #region Beneficios Mapa

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción: METODO QUE OBTIENE TODAS LAS SUCUSALES CON SU LATITUDES Y LONGITUDES 
        ///               DONDE EL KONECTADO TIENE ALGUN BENEFICIO EN SUS FAVORITOS
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <returns></returns>
        public List<Sucursal> ObtenerSucursalBeneficio(int CodigoKonectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Sucursal> beneficios = new List<Sucursal>();

            try
            {
                beneficios = reglaNegocio.ObtenerSucursalesBeneficioKonectado(CodigoKonectado);
            }
            catch (Exception)
            {

                throw;
            }

            return beneficios;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoSucursal"></param>
        /// <returns></returns>
        public List<Beneficio> ObtenerBeneficiosxSucursal(int CodigoKonectado, int CodigoSucursal)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Beneficio> beneficios = new List<Beneficio>();

            try
            {
                beneficios = reglaNegocio.ObtenerBeneficiosxSucursal(CodigoKonectado, CodigoSucursal);
            }
            catch (Exception)
            {

                throw;
            }

            return beneficios;
        }
        #endregion


        #endregion



        #region Insertar

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO QUE SE USA EN LA APLICACION MOVIL PARA EL REGISTRO DE LOS USUARIOS DE CIUDAD KONECTA
        /// </summary>
        /// <param name="correo"></param>
        /// <param name="contrasenia"></param>
        /// <param name="fechaNacimiento"></param>
        /// <param name="nombre"></param>
        /// <param name="apellido"></param>
        /// <param name="numerotelefonico"></param>
        /// <param name="cedula"></param>
        /// <returns></returns>
        public string RegistrarKonectado(string correo, string contrasenia, string fechaNacimiento, string nombre, string apellido, string numerotelefonico, string cedula)
        {
            string resultado = string.Empty;
            bool resultadoCorreo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Konecta.Modelo.Konectado kn = new Konectado();

            if (correo != null && contrasenia != null && nombre != null && apellido != null && numerotelefonico != null && cedula != null)
            {
                //verifica que el konectado ya exista
                try
                {
                    kn = reglaNegocio.ObtenerKonectado(correo.ToLower(), "", "", 0);
                    if (kn != null)
                    {
                        if (kn.EstatusKonecta.Codigo == 3) return "Correo Electrónico ya registrado";
                    }

                    kn = reglaNegocio.ObtenerKonectado("", cedula, "", 0);
                    if (kn != null)
                    {
                        if (kn.EstatusKonecta.Codigo == 3) return "Konectado ya existe";

                        // ACTUALIZA LOS VALORES NUEVOS DEL KONECTADO
                        kn.Correo = correo.ToLower();
                        kn.NombreUsuario = nombre.ToUpper();
                        kn.Apellidos = apellido.ToUpper();
                        kn.Telefono = numerotelefonico;
                        kn.DatosSeguridad = reglaNegocio.ObtenerDatosSeguridadKonectado(kn.Codigo);
                        kn.EstatusKonecta = new CodigoDescripcion() { Codigo = 3 };
                        //LLAMAS LA ACTUALIZACION DE DATOS
                        reglaNegocio.ActualizarDatosKonectado(kn);
                        //CAMBIAS LA CONTRASEÑA POR LA ESCRITA EN LA INTERFAZ
                        reglaNegocio.CambiarContraseniaKonectado(kn, contrasenia);
                        resultadoCorreo = reglaNegocio.EnviarCorreoBienvenida(kn);
                        resultado = "true"; // en la aplicacion mobile es necesario que responda true para que una vez registrado haga login
                    }
                    else  //insertar un nuevo konectado
                    {
                        kn = new Konectado();
                        //es un usuario sin registrarse
                        kn.Correo = correo;
                        kn.DatosSeguridad = new SeguridadKonectado() { Contrasenia = contrasenia };
                        kn.NombreUsuario = nombre;
                        kn.Apellidos = apellido;
                        kn.Telefono = numerotelefonico;
                        kn.NumeroDocumento = cedula;
                        kn.EstatusKonecta = new CodigoDescripcion() { Codigo = 3 };
                        //konectado.FechaNacimiento = DateTime.Parse(fechaNacimiento);

                        try
                        {
                            resultado = reglaNegocio.RegistrarKonectado(kn).ToString();
                            resultadoCorreo = reglaNegocio.EnviarCorreoBienvenida(kn);
                            resultado = "true";// en la aplicacion mobile es necesario que responda true para que una vez registrado haga login
                        }
                        catch (Exception)
                        {
                            resultado = "Error al registrar el Konectado";
                        }

                    }
                }
                catch (Exception e)
                {
                    return e.Message;
                }
            }

            return resultado;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha: 04/08/2016
        /// @Descripción: Primer paso para el registro de un usuario de ciudad konecta (Konectado)
        /// </summary>
        /// <returns></returns>
        public string RegistroKonectado(string correo, string contrasenia, string nombre, string apellido, int pCodCiudad, int pIdSocial, string pTokenOauth)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konectado kon = new Konectado();
            try
            {
                kon = reglaNegocio.ObtenerKonectado(correo, "");
                if (kon != null)
                    throw new Exception("El correo electrónico que has introducido ya se encuentra registrado en Ciudad Konecta. Vuelve a intentarlo");

                kon = new Konectado();
                kon.Correo = correo;
                kon.DatosSeguridad = new SeguridadKonectado() { Contrasenia = contrasenia };
                kon.NombreUsuario = nombre;
                kon.Apellidos = apellido;
                kon.EstatusKonecta = new CodigoDescripcion() { Codigo = 3 };
                kon.TerritorioActual = new CodigoDescripcion() { Codigo = pCodCiudad };
                string tknUsarioTmp = string.Empty;
                switch (pIdSocial)
                {
                    case Redes.Konecta:
                        tknUsarioTmp = reglaNegocio.RegistroKonectado(kon);
                        if (!string.IsNullOrWhiteSpace(tknUsarioTmp))
                            if (reglaNegocio.EnviarCorreoActivacion(kon, tknUsarioTmp))
                                return true.ToString();
                            else
                                return "Error: El correo no fue enviado";
                        else
                            return "Error: No se pudo registrar el konectado";
                    case Redes.Facebook:
                        Konectado fbKnTmp = LoginFacebook(pTokenOauth);
                        if (fbKnTmp.Correo.Equals(kon.Correo))
                        {
                            tknUsarioTmp = reglaNegocio.RegistroKonectado(kon);
                            ActivarKonectado(tknUsarioTmp);
                            return true.ToString();
                        }
                        else
                            return "Error: No se obtuvo informacion de Facebook, o los datos ingresados fueron invalidos";
                    case Redes.Google:
                        Konectado gKnTmp = LoginGoogle(pTokenOauth);
                        if (gKnTmp.Correo.Equals(kon.Correo))
                        {
                            tknUsarioTmp = reglaNegocio.RegistroKonectado(kon);
                            ActivarKonectado(tknUsarioTmp);
                            return true.ToString();
                        }else
                            return "Error: No se obtuvo informacion de Google, o los datos ingresados fueron invalidos";
                    default:
                        return "Error: Opcion de Login incorrecta";
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha: 21/07/2016
        /// Descripción: Activa un usuario previamente registrado
        /// </summary>
        public string ActivarKonectado(String pTokenTmp)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                reglaNegocio.ActivarKonectado(pTokenTmp);
                return "Activacion de Cuenta Exitosa";
            }
            catch (Exception ex)
            {
                //throw new Exception("Error: " + ex.Message);
                return ex.Message;
            }
        }
        
        //public bool ReenviarCorreoConfirmacionKonectado(string pCorreo)
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //}

        public Konectado CompletarPerfilKonectado(string pCorreo, string pNumeroDocumento, long pFechaNacimiento, char pSexo, string pTelefono, int pCodCiudad, List<CodigoDescripcion> pRespuestas)
        {

            Konectado knTmp = null;
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                knTmp = reglaNegocio.ObtenerKonectado(pCorreo, String.Empty, String.Empty, 0);
                if (knTmp == null)
                    throw new Exception("Debe registrarse para poder completar su perfil");

                //ToDo revisar esta vaina
                knTmp.DatosSeguridad = reglaNegocio.ObtenerDatosSeguridadKonectadoTemporal(knTmp.Codigo);
                if (knTmp.EstatusKonecta.Codigo != Konectado.CompletoActivo)
                    throw new Exception("Debe Activar su cuenta antes de Completar su Perfil");

                knTmp.NumeroDocumento = pNumeroDocumento;
                //var time = TimeSpan.FromMilliseconds(pFechaNacimiento);
                knTmp.FechaNacimiento = new DateTime(TimeSpan.FromMilliseconds(pFechaNacimiento).Ticks + new DateTime(1970, 1, 1).Ticks);
                //new DateTime(1970, 1, 1) + time;
                //long.Parse(new TimeSpan(((item.FechaCreacion - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString())
                knTmp.Sexo = pSexo;
                knTmp.Telefono = pTelefono;
                knTmp.EstatusKonecta = new CodigoDescripcion()
                {
                    Codigo = Konectado.CompletoActivo
                };
                knTmp.TerritorioActual = new CodigoDescripcion()
                {
                    Codigo = pCodCiudad
                };



                if (pRespuestas != null && pRespuestas.Count == 2)
                {
                    knTmp.DatosSeguridad = new SeguridadKonectado() { PreguntaSecreta = new List<RespuestaSecreta>() };
                    foreach (CodigoDescripcion resp in pRespuestas)
                    {
                        knTmp.DatosSeguridad.PreguntaSecreta.Add(new RespuestaSecreta()
                        {
                            CodPregunta = resp.Codigo,
                            Respuesta = resp.Descripcion
                        });
                    }
                    reglaNegocio.CambiarPreguntaRespuestaKonectado(knTmp);
                }


                knTmp.MiImagen = null;

                reglaNegocio.ActualizarDatosKonectado(knTmp);
                return reglaNegocio.ObtenerKonectado(String.Empty, String.Empty, String.Empty, knTmp.Codigo);
            }
            catch (Exception ex)
            {
                throw new WebFaultException<string>("Error: " + ex.Message, System.Net.HttpStatusCode.Conflict);
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha: 21/07/2016
        /// Descripción: GUARDA EL CODIGO DE GOOGLE CLOUD MESSAGE ASOCIADO AL USUARIO
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="TokenGCM"></param>
        /// <returns></returns>
        public bool GuardarTokenGCM(long CodigoKonectado, string TokenGCM)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                reglaNegocio.InsertarTokenGCM(CodigoKonectado, TokenGCM);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO QUE PERMITE GUARDAR UN BENEFICIO EN LOS FAVORITOS DE UN KONECTADO
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoMedioDifusion"></param>
        /// <param name="CodigoContenido"></param>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <returns></returns>
        public bool GuardarPublicacion(long CodigoKonectado, long CodigoMedioDifusion, long CodigoContenido, int CodigoTipoBeneficio)
        {

            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                resultadoEsPositivo = reglaNegocio.GuardarPublicacion(CodigoKonectado, CodigoMedioDifusion, CodigoContenido, CodigoTipoBeneficio);

            }
            catch (Exception)
            {
                resultadoEsPositivo = false;
            }

            return resultadoEsPositivo;

        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO QUE SE USA PARA MARCAR UN BENEFICIO QUE NO ES DEL AGRADO DEL KONECTADO, 
        ///               LO CUAL SIRVE PARA QUITARLO DE LA LISTA DE BENEFICIOS QUE EL KONECTADO VE EN LA 
        ///               PANTALLA PRINCIPAL DE LA APLICACIÓN.
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoMedioDifusion"></param>
        /// <param name="CodigoContenido"></param>
        /// <returns></returns>
        public bool NoMeGustaPublicacion(long CodigoKonectado, long CodigoMedioDifusion, long CodigoContenido)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                resultadoEsPositivo = reglaNegocio.NoMeGustaPublicacion(CodigoKonectado, CodigoMedioDifusion, CodigoContenido);
            }
            catch (Exception)
            {

                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoKonectadoComparte"></param>
        /// <param name="CodigoMedioDifusion"></param>
        /// <param name="Cod_Contenido"></param>
        /// <param name="CodigoMedioComparte"></param>
        /// <returns></returns>
        public bool CompartirPublicacion(long CodigoKonectado, long CodigoKonectadoComparte, long CodigoMedioDifusion, long Cod_Contenido, long CodigoMedioComparte)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                reglaNegocio.CompartirPublicacion(CodigoKonectado, CodigoKonectadoComparte, CodigoMedioDifusion, Cod_Contenido);

                resultadoEsPositivo = true;
            }
            catch (Exception)
            {

                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoKonectadoObsequiar"></param>
        /// <param name="CodigoMedioDifusion"></param>
        /// <param name="CodigoBeneficio"></param>
        /// <returns></returns>
        public bool ObsequiarBeneficio(long CodigoKonectado, long CodigoKonectadoObsequiar, long CodigoMedioDifusion, long CodigoBeneficio)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                reglaNegocio.ObsequiarBeneficio(CodigoKonectado, CodigoKonectadoObsequiar, CodigoMedioDifusion, CodigoBeneficio);

                resultadoEsPositivo = true;
            }
            catch (Exception)
            {

                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoKonectadoCompartir"></param>
        /// <param name="CodigoMedioDifusion"></param>
        /// <param name="CodigoContenido"></param>
        /// <param name="CodigoMedioComparte"></param>
        /// <returns></returns>
        public bool CompartirArticulo(long CodigoKonectado, long CodigoKonectadoCompartir, long CodigoMedioDifusion, long CodigoContenido, long CodigoMedioComparte)
        {
            bool resultadoEsPositivo = false;
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                reglaNegocio.CompartirArticulo(CodigoKonectado, CodigoKonectadoCompartir, CodigoMedioDifusion, CodigoContenido, CodigoMedioComparte);
                resultadoEsPositivo = true;
            }
            catch (Exception)
            {
                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="CodigoBeneficio"></param>
        /// <param name="Cedula"></param>
        /// <returns></returns>
        public bool GenerarBeneficioVP(string CodigoBeneficio, string Cedula)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado();
            long codigo = long.Parse(CodigoBeneficio);

            long resultado = 0;

            if (Cedula != null)
            {
                konectado = reglaNegocio.ObtenerKonectado("", Cedula, "", 0);
                if (konectado != null)
                {
                    try
                    {
                        resultado = reglaNegocio.InsertarBeneficioKonectado(codigo, konectado.Codigo);
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                }
            }

            return resultado != 0 ? true : false;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="Correo"></param>
        /// <param name="TipoEvento"></param>
        /// <returns></returns>
        public string GeneraryEnviarCodigoVerificacion(string Correo, int TipoEvento)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            string codigo = string.Empty;

            if (Correo != null && TipoEvento == int.Parse(Konecta.Modelo.TipoEvento.RegistroKonecta.ToString()))
            {
                try
                {
                    codigo = reglaNegocio.GeneraryEnviarCodigoVerificacion(Correo, TipoEvento);
                }
                catch (Exception)
                {

                    throw;
                }
            }

            return codigo;
        }

        #endregion



        #region Modificar

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 23/08/2016
        /// @Descripción: Actualiza los datos personales de un konectado
        /// </summary>
        /// <returns></returns>
        public string ActualizarDatosPersonalesKonectado(long pCodKonectado, string pNombre, string pApellido, string pNumeroDocumento, long pFechaNacimiento, char pSexo)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konectado newKon = new Konectado()
                {
                    Codigo = pCodKonectado,
                    NombreUsuario = pNombre,
                    Apellidos = pApellido,
                    NumeroDocumento = pNumeroDocumento,
                    FechaNacimiento = new DateTime(TimeSpan.FromMilliseconds(pFechaNacimiento).Ticks + new DateTime(1970, 1, 1).Ticks),
                    Sexo = pSexo
                };
                reglaNegocio.ActualizarDatosKonectado(newKon);
                return true.ToString();
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 23/08/2016
        /// @Descripción: Actualiza los datos de contacto de un konectado
        /// </summary>
        /// <returns></returns>
        public string ActualizarDatosContactoKonectado(long pCodKonectado, string pEmail, string pTelefono, long pTerritorio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konectado newKon = new Konectado()
                {
                    Codigo = pCodKonectado,
                    Correo = pEmail,
                    Telefono = pTelefono,
                    TerritorioActual = new CodigoDescripcion(){
                        Codigo = pTerritorio
                    }
                };
                reglaNegocio.ActualizarDatosKonectado(newKon);
                return true.ToString();
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public string ActualizarDatosUbicacionKonectado(long pCodKonectado, long pCodTerritorio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konectado newKon = new Konectado()
                {
                    Codigo = pCodKonectado,
                    TerritorioActual = new CodigoDescripcion()
                    {
                        Codigo = pCodTerritorio
                    }
                };
                reglaNegocio.ActualizarDatosKonectado(newKon);
                return true.ToString();
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 23/08/2016
        /// @Descripción: Actualiza los datos de seguridad de un konectado
        /// </summary>
        /// <returns></returns>
        public string ActualizarDatosSeguridadKonectado(long pCodKonectado, string pContraseniaActual, string pNuevaContrasenia, List<CodigoDescripcion> pRespuestas)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                if (String.IsNullOrWhiteSpace(pContraseniaActual))
                    throw new NullReferenceException("Debe especificar la contraseña");

                Konectado newKon = reglaNegocio.ObtenerKonectado(string.Empty, string.Empty, string.Empty, pCodKonectado);
                if (!reglaNegocio.ValidarContraseniaKonectado(newKon, pContraseniaActual))
                    throw new AccessViolationException("Contraseña Incorrecta");


                if (!String.IsNullOrWhiteSpace(pNuevaContrasenia))
                    reglaNegocio.CambiarContraseniaKonectado(newKon, pNuevaContrasenia, pContraseniaActual);

                if (pRespuestas != null && pRespuestas.Count == 2)
                {
                    newKon.DatosSeguridad = new SeguridadKonectado() { PreguntaSecreta = new List<RespuestaSecreta>() };
                    foreach (CodigoDescripcion resp in pRespuestas)
                    {
                        newKon.DatosSeguridad.PreguntaSecreta.Add(new RespuestaSecreta()
                        {
                            CodPregunta = resp.Codigo,
                            Respuesta = resp.Descripcion
                        });
                    }

                    reglaNegocio.CambiarPreguntaRespuestaKonectado(newKon);
                }
                
                return true.ToString();
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="user"></param>
        /// <param name="ContraseniaNueva"></param>
        /// <param name="ContraseniaActual"></param>
        /// <returns></returns>
        public bool CambiarContrasenia(Konecta.Modelo.Usuario user, string ContraseniaNueva, string ContraseniaActual)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            if (user != null && ContraseniaNueva != null && ContraseniaActual != null)
            {
                try
                {
                    reglaNegocio.CambiarContrasenia(user, ContraseniaNueva, ContraseniaActual);
                    resultadoEsPositivo = true;
                }
                catch (Exception)
                {
                    throw;
                }
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="user"></param>
        /// <param name="ContraseniaNueva"></param>
        /// <param name="ContraseniaActual"></param>
        /// <returns></returns>
        public bool RecuperarContrasenia(string pCorreo, string pContraseniaNueva, string pTokenContrasenia)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                Konectado kon = reglaNegocio.ObtenerKonectado(pCorreo, string.Empty);

                if (kon != null)
                {
                    kon.DatosSeguridad = reglaNegocio.ObtenerDatosSeguridadKonectado(kon.Codigo);
                    if (kon.DatosSeguridad != null)
                    {
                        if (pTokenContrasenia.Equals(kon.DatosSeguridad.Contrasenia))
                            reglaNegocio.CambiarContraseniaKonectado(kon, pContraseniaNueva);
                        resultadoEsPositivo = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WebFaultException<string>(ex.Message, System.Net.HttpStatusCode.Conflict);
            }
            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="Konectado"></param>
        public void ActualizarDatosKonectado(Konecta.Modelo.Konectado Konectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                if (Konectado.FechaNacimientoUniversal > 340000000000)
                    Konectado.FechaNacimiento = new DateTime(TimeSpan.FromMilliseconds(Konectado.FechaNacimientoUniversal).Ticks + new DateTime(1970, 1, 1).Ticks);
                else
                    Konectado.FechaNacimiento = DateTime.Parse(System.Data.SqlTypes.SqlDateTime.MinValue.ToString());
                reglaNegocio.ActualizarDatosKonectado(Konectado);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion



        #region Eliminar

        #endregion



        #endregion



        #region Beneficios Perfil

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción: METODO PARA OBTENER TODOS LOS TIPOS DE BENEFICIOS (CUPONES, EVENTOS, ARTICULOS ETC.)
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Beneficio> ObtenerBeneficiosActivosKonectado(long CodigoKonectado, long CodigoTipoBeneficio)
        {
            List<Konecta.Modelo.Beneficio> beneficios = new List<Beneficio>();
            List<Konecta.Modelo.Beneficio> beneficiosValidos = new List<Beneficio>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                beneficios = reglaNegocio.ObtenerBeneficiosActivosKonectado(CodigoKonectado, CodigoTipoBeneficio).ToList();

            }
            catch (Exception)
            {
                throw;
            }

            byte[] fileStream = new byte[0];
            foreach (var item in beneficios)
            {
                foreach (var i in item.MediosDifusion)
                {
                    i.Contenido.URL = i.Contenido.imagen.URL;
                    i.Contenido.imagen.ValorImagen = fileStream;
                }
            }


            return beneficios;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="codigoBeneficio"></param>
        /// <param name="numeroDocumento"></param>
        /// <returns></returns>
        public long InsertarBeneficioKonectado(long codigoBeneficio, string numeroDocumento)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Konectado konectado = reglaNegocio.ObtenerKonectado("", numeroDocumento, "", 0);
            if (konectado == null) 
            {
                return 0;
            }
                
            long respuesta = 0;

            try
            {
                var favoritos = reglaNegocio.ObtenerBeneficiosFavoritosKonectado(reglaNegocio.ObtenerKonectado("", numeroDocumento, "", 0).Codigo);
                var lista = favoritos.Where(x => x.Codigo != codigoBeneficio).ToList<Beneficio>();

                if (favoritos.Count < 6 && lista.Count == 0)
                {
                    respuesta = reglaNegocio.InsertarBeneficioKonectado(codigoBeneficio, konectado.Codigo);
                }

            }
            catch (Exception)
            {
                throw;
            }

            return respuesta;
        }


        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción: METODO QUE ACTIVA UN BENEFICIO SELECCIONADO POR UN KONECTADO
        /// </summary>
        /// <param name="codigoBeneficio"></param>
        /// <param name="codigoKonectado"></param>
        /// <returns>CODIGO DE BENEFICIO ACTIVO</returns>
        public string ActivarBeneficio(long codigoBeneficio, long codigoKonectado)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            string respuesta = string.Empty;

            try
            {
                respuesta = reglaNegocio.UtilizarbeneficioKonectadoMovil(codigoBeneficio, codigoKonectado, 5);
                reglaNegocio.EliminarBeneficioFavorito(codigoBeneficio, codigoKonectado, false);
            }
            catch (Exception)
            {
                throw;
            }


            return respuesta;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción: METODO QUE ELIMINA EL BENEFICIO DE LOS FAVORITOS DE UN KONECTADO
        /// </summary>
        /// <param name="codigoBeneficio"></param>
        /// <param name="codigoKonectado"></param>
        /// <returns></returns>
        public bool EliminarBeneficioFavorito(long codigoBeneficio, long codigoKonectado)
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            bool resultadoEsPositivo = false;

            if (codigoBeneficio != 0 && codigoKonectado != 0)
            {

                try
                {
                    resultadoEsPositivo = reglaNegocio.EliminarBeneficioFavorito(codigoBeneficio, codigoKonectado, true);
                }
                catch (Exception)
                {

                    throw;
                }
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción: METODO PARA OBTENER LOS BENEFICIOS FAVORITOS DE UN KONECTAD ( URUARIO )
        /// SI EL CODIGO DEL BENEFICIO ES CERO EL METODO TRAE LOS BENEFICIOS TIPO CUPON / DESCUENTO
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoTipoBeneficio"></param>
        /// EL CODIGOTIPOBENEFICIO ES EL QUE ESPECIFICA QUE TIPO BENEFICIO ES (CUPON, EVENTO, ARTICULO, POST ASIGNAION)
        /// <returns></returns>
        public List<Konecta.Modelo.Beneficio> ObtenerBeneficiosFavoritosKonectado(long CodigoKonectado, long CodigoTipoBeneficio)
        {
            List<Konecta.Modelo.Beneficio> beneficios = new List<Konecta.Modelo.Beneficio>();
            List<Konecta.Modelo.Beneficio> beneficiosValidos = new List<Konecta.Modelo.Beneficio>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                beneficios = reglaNegocio.ObtenerBeneficiosFavoritosKonectado(CodigoKonectado, 0, int.Parse(CodigoTipoBeneficio.ToString()));
                if (CodigoTipoBeneficio == 0)
                {
                    beneficios = beneficios.Take(6).ToList<Beneficio>();
                }
                else {
                    beneficios = beneficios.OrderBy(x => x.FechaVencimiento).ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
            byte[] fileStream = new byte[0];
            foreach (var item in beneficios)
            {
                item.FechaCreacioUniversal = long.Parse(new TimeSpan((item.FechaCreacion - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaInicioUniversal = long.Parse(new TimeSpan((item.FechaInicio - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaVencimientoUniversal = long.Parse(new TimeSpan((item.FechaVencimiento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaEventoUniversal = long.Parse(new TimeSpan((item.FechaEvento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());

                if (item.MediosDifusion != null)
                {
                    foreach (var i in item.MediosDifusion)
                    {
                        i.Contenido.URL = i.Contenido.imagen.URL;
                        i.Contenido.imagen.ValorImagen = fileStream;
                    }
                }
                else
                {
                    EliminarBeneficioFavorito(item.Codigo, CodigoKonectado);
                }
                
            }
            if (CodigoTipoBeneficio == 1)
            {

                foreach (var item in beneficios)
                {
                    if (item.TipoBeneficio.Codigo == 5)
                    {
                        beneficiosValidos.Add(item);
                    }
                }
                beneficios = beneficiosValidos;

            }

            while (beneficios.Count < 6 && CodigoTipoBeneficio==0)
            {

                beneficios.Add(new Beneficio
                {
                    Codigo = 0,
                    Titulo = "Espacio Disponible",
                    Descripcion = "Tienes un Espacio para agregar los beneficios que mas te gusten",
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { 
                        new MedioDifusion() {
                            Codigo = 1, Descripcion = "Ciudad Konecta Mobile",
                            Contenido = new Contenido() { 
                                Descripcion="",
                                URL = "http://ciudadkonecta.azurewebsites.net/Content/img/disponible2.fw.png" 
                            } 
                        }
                    }
                }
                );
            }
            return beneficios;
        }

        public List<Konecta.Modelo.BeneficioMobile> ObtenerBeneficiosFavoritosKonectadoOptimizados(long pCodigoKonectado, long pCodigoTipoBeneficio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.BeneficioMobile> BenOpt;
            try
            {
                if (pCodigoKonectado != 0)
                {
                    BenOpt = reglaNegocio.OptmizarBeneficio(ObtenerBeneficiosFavoritosKonectado(pCodigoKonectado, pCodigoTipoBeneficio));
                    if (BenOpt == null)
                        throw new Exception("No se pudo cargar los datos");
                    return BenOpt;
                }else{
                    throw new Exception("Codigo Konectado Incorrecto");
                }
                
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion:01/12/2014
        /// @Descripción: 
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Konectado> ObtenerActividadMisKonexiones(long CodigoKonectado)
        {
            List<Konecta.Modelo.Konexiones> konexiones = new List<Konecta.Modelo.Konexiones>();

            List<Konecta.Modelo.Konectado> konectados = new List<Konecta.Modelo.Konectado>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                konexiones = reglaNegocio.ObtenerActividadMisKonexiones(CodigoKonectado);

                foreach (var item in konexiones)
                {
                    konectados.Add(item.KonectadoRelacion);
                }
            }
            catch (Exception)
            {

                throw;
            }

            return konectados;
        }
        /// <summary>
        /// @Autor: Marisla Vásquez
        /// @Fecha Creacion:06/07/2015
        /// @Descripción: Funcion que retorna los beneficios favoritos con su código de barra.
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// /// <param name="CodigoTipoBeneficio"></param>
        /// <returns><Konecta.Modelo.BeneficioKonectado></returns>
        public List<Konecta.Modelo.BeneficioKonectado> ObtenerBeneficioKonectadoFavoritos(long CodigoKonectado, long CodigoTipoBeneficio)
        {

            List<Konecta.Modelo.Beneficio> beneficios = new List<Konecta.Modelo.Beneficio>();
            List<Konecta.Modelo.Beneficio> beneficiosValidos = new List<Konecta.Modelo.Beneficio>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                beneficios = reglaNegocio.ObtenerBeneficiosFavoritosKonectado(CodigoKonectado, 0, int.Parse(CodigoTipoBeneficio.ToString()));
                if (CodigoTipoBeneficio == 0)
                {
                    beneficios = beneficios.Take(6).ToList<Beneficio>();
                }
                else
                {
                    beneficios = beneficios.OrderBy(x => x.FechaVencimiento).ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
            byte[] fileStream = new byte[0];
            foreach (var item in beneficios)
            {
                item.FechaCreacioUniversal = long.Parse(new TimeSpan((item.FechaCreacion - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaInicioUniversal = long.Parse(new TimeSpan((item.FechaInicio - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaVencimientoUniversal = long.Parse(new TimeSpan((item.FechaVencimiento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());
                item.FechaEventoUniversal = long.Parse(new TimeSpan((item.FechaEvento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString());

                foreach (var i in item.MediosDifusion)
                {
                    i.Contenido.URL = i.Contenido.imagen.URL;
                    i.Contenido.imagen.ValorImagen = fileStream;
                }
            }
            if (CodigoTipoBeneficio == 1)
            {

                foreach (var item in beneficios)
                {
                    if (item.TipoBeneficio.Codigo == 5)
                    {
                        beneficiosValidos.Add(item);
                    }
                }
                beneficios = beneficiosValidos;

            }
            List<Konecta.Modelo.BeneficioKonectado> BeneficioKonectado = new List<Konecta.Modelo.BeneficioKonectado>();
            List<Konecta.Modelo.BeneficioKonectado> BeneficiosKonectadoValido = new List<Konecta.Modelo.BeneficioKonectado>();

            //
            try
            {
                Konecta.Modelo.Konectado kn = new Konectado();
                kn = reglaNegocio.ObtenerKonectado("", "", "", CodigoKonectado);

                BeneficioKonectado = reglaNegocio.ObtenerBeneficios(kn, 0, 5);
                BeneficioKonectado = BeneficioKonectado.Where(x => x.Estatus.Codigo == 6).ToList();
         
            }
            catch (Exception)
            {

                throw;
            }

            foreach (var i in beneficios)
            {
                foreach (var item in BeneficioKonectado)
                {
                    if (i.Codigo==item.Beneficio.Codigo)
                    {
                        item.Beneficio = i;
                        BeneficiosKonectadoValido.Add(item);
                        break;
                    }
                  
                }
            }

            BeneficioKonectado = BeneficiosKonectadoValido;
            while (BeneficioKonectado.Count < 6 && CodigoTipoBeneficio == 7)
            {
                BeneficioKonectado.Add(new BeneficioKonectado
                {
                    Aplicado= false,
                    Beneficio = new Konecta.Modelo.Beneficio()
                    {
                        Codigo = 0,
                        Titulo = "Espacio Disponible",
                        Descripcion = "Tienes un Espacio para agregar los beneficios que mas te gusten",
                        MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { 
                            new MedioDifusion() {
                                Codigo = 1, Descripcion = "Ciudad Konecta Mobile",
                                Contenido = new Contenido() { 
                                    Descripcion="",
                                    URL = "http://ciudadkonecta.azurewebsites.net/Content/img/disponible2.fw.png" 
                                } 
                            }
                        }
                    },
                    Codigo= 0,
                    CodigoBarra= null,
                    Estatus= new Konecta.Modelo.Estatus() 
                        {
                        Codigo= 0,
                        Descripcion= null
                        },
                    Evento= null,
                    FechaAplicado= new DateTime(),
                    IntentosRestantes= 0
                    
                }
              );
            }


        return BeneficioKonectado;

         }

        /// <summary>
        /// @Author: Ervin La Rosa
        /// @Description: Funcion para retornar beneficios favoritos con codigo de barra y estructura optimizada de beneficios
        /// </summary>
        /// <param name="CodigoKonectado"></param>
        /// <param name="CodigoTipoBeneficio"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.BeneficioKonectadoMobile> ObtenerBeneficioKonectadoFavoritosOptimizados(long pCodigoKonectado, long pCodigoTipoBeneficio)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.BeneficioKonectadoMobile> ListOpt = new List<BeneficioKonectadoMobile>();
            List<Konecta.Modelo.BeneficioKonectado> ListFavoritos = ObtenerBeneficioKonectadoFavoritos(pCodigoKonectado, pCodigoTipoBeneficio);
            List<Konecta.Modelo.Beneficio> beneficioOptimizar = new List<Konecta.Modelo.Beneficio>();
            Konecta.Modelo.BeneficioKonectadoMobile beneficio;

            if (ListFavoritos != null && ListFavoritos.Count > 0)
            {
                foreach (Konecta.Modelo.BeneficioKonectado ben in ListFavoritos)
                {
                    beneficioOptimizar.Clear();
                    beneficioOptimizar.Add(ben.Beneficio);
                    beneficio = new Konecta.Modelo.BeneficioKonectadoMobile() 
                    {
                        Aplicado = ben.Aplicado,
                        Codigo = ben.Codigo,
                        CodigoBarra = ben.CodigoBarra,
                        Estatus = ben.Estatus,
                        Evento = ben.Evento,
                        FechaAplicado = ben.FechaAplicado,
                        IntentosRestantes = ben.IntentosRestantes,
                        Beneficio = reglaNegocio.OptmizarBeneficio(beneficioOptimizar).First()
                    };
                   ListOpt.Add(beneficio); 
                }
            }
            return ListOpt;
        }
        #endregion



        #region  Konexiones

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konectadoEnvia"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Konexiones> ObtenerTodasMisKonexiones(ref Konecta.Modelo.Konectado konectadoEnvia)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Konecta.Modelo.Konexiones> konexiones = new List<Konexiones>();

            try
            {
                konexiones = reglaNegocio.ObtenerTodasMisKonexiones(ref konectadoEnvia);
            }
            catch (Exception)
            {
                throw;
            }

            return konexiones;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konectadoRecibe"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Konexiones> ObtenerKonexionesPorAprobar(ref Konecta.Modelo.Konectado konectadoRecibe)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Konecta.Modelo.Konexiones> konexiones = new List<Konexiones>();

            try
            {
                konexiones = reglaNegocio.ObtenerKonexionesPorAprobar(ref konectadoRecibe);
            }
            catch (Exception)
            {
                throw;
            }

            return konexiones;
        }


        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konectadoEnvia"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Konexiones> ObtenerKonexionesPendientes(ref Konecta.Modelo.Konectado konectadoEnvia)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Konecta.Modelo.Konexiones> konexiones = new List<Konexiones>();

            try
            {
                konexiones = reglaNegocio.ObtenerKonexionesPendientes(ref konectadoEnvia);
            }
            catch (Exception)
            {
                throw;
            }

            return konexiones;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha Creacion: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konectadoEnvia"></param>
        /// <param name="konexionNueva"></param>
        /// <returns></returns>
        public Konecta.Modelo.Konexiones InsertarSolicitudKonexion(Konecta.Modelo.Konectado konectadoEnvia, Konecta.Modelo.Konexiones konexionNueva)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Konecta.Modelo.Konexiones konexiones = new Konexiones();

            try
            {
                konexiones = reglaNegocio.InsertarSolicitudKonexion(konectadoEnvia, konexionNueva);
            }
            catch (Exception)
            {
                throw;
            }

            return konexiones;
        }

        /// <summary>
        /// @Autor: Hugo Fernandez
        /// @Fecha: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konexionAceptar"></param>
        /// <returns></returns>
        public bool AceptarSolicitudKonexion(Konecta.Modelo.Konexiones konexionAceptar)
        {

            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                resultadoEsPositivo = reglaNegocio.AceptarSolicitudKonexion(konexionAceptar);
            }
            catch (Exception)
            {
                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: HUGO FERNANDEZ
        /// @Fecha: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konexionRechazar"></param>
        /// <returns>TRUE/FALSE</returns>
        public bool RechazarSolicitudKonexion(Konecta.Modelo.Konexiones konexionRechazar)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                resultadoEsPositivo = reglaNegocio.RechazarSolicitudKonexion(konexionRechazar);
            }
            catch (Exception)
            {
                throw;
            }

            return resultadoEsPositivo;
        }

        /// <summary>
        /// @Autor: HUGO FERNANDEZ
        /// @Fecha: 01/12/2014
        /// @Descripción:
        /// </summary>
        /// <param name="konexionCancelar"></param>
        /// <returns>TRUE/FALSE</returns>
        public bool CancelarSolicitudKonexion(Konecta.Modelo.Konexiones konexionCancelar)
        {
            bool resultadoEsPositivo = false;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            try
            {
                resultadoEsPositivo = reglaNegocio.CancelarSolicitudKonexion(konexionCancelar);
            }
            catch (Exception)
            {
                throw;
            }

            return resultadoEsPositivo;
        }

        #endregion
    }
}
