using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Modelo;

namespace Konecta.CuidadKonecta.Web.Controllers
{
    /// <summary>
    /// @Autor: Madelyn Leos
    /// Fecha Creacion:10/11/2014
    /// Descripcion: Controlador que permite mostrar la vista Default 
    /// donde se muestran todos los beneficios que ofrece konecta
    /// </summary>
    public class DefaultController : Controller
    {
        #region Variables
        enum TipoBeneficio
        {
            Obsequio=1,
              Promocion=2,
             Noticia=3,
            Cupones=4,          
            Eventos=5,
            Trivia=6
        }
        #endregion
        //
        // GET: /Default/
        #region Servicios
        public ReglasNegocio.LogicaNegocio _objLogicaNegocio = new ReglasNegocio.LogicaNegocio();
        KonectaMobileService.ServiceKonecta _svcKonectaMobile;// = new svcKonectaService.KonectaMobileServiceClient();
        #endregion

        /// <summary>
        /// Autor:William Servigna
        /// Fecha:
        /// Descripcion:Vista donde se cargan todas las promociones, noticias, eventos y cupones disponibles en konecta para movil
        /// Modificado Por: madelyn Leos
        /// Fecha:27/11/2014
        /// </summary>
        /// <param name="pCodUsuarioKonecta">codigo del usuario konectado</param>
        /// <returns></returns>
        public ActionResult Index(long pCodKonectado)
        {
            var pCodKonectado2 = ControllerContext.HttpContext.Request.Cookies["CodKonectado"];
            if (pCodKonectado2 != null)
            {
                pCodKonectado = long.Parse(pCodKonectado2.Value.ToString());
            }
            else
            {
                //login
            }
           List<Modelo.Beneficio> ListaBeneficiosKonectaEvento = new List<Modelo.Beneficio>();
            List<Modelo.Beneficio> ListaBeneficiosKonectaPromocion = new List<Modelo.Beneficio>();
            List<Modelo.Beneficio> ListaBeneficiosKonectaNoticias = new List<Modelo.Beneficio>();
            List<Modelo.BeneficioKonectado> ListaMisBeneficiosNBO = new List<BeneficioKonectado>();
            List<BeneficioKonectado> ListaBeneficiosFavoritos = new List<BeneficioKonectado>();
            List<BeneficioKonectado> ListaBeneficiosUsados = new List<BeneficioKonectado>();
            Konectado _Konectado = new Konectado();
            _Konectado.Codigo = pCodKonectado;
            
            try
            {
                //Obtencion de los beneficios completos que ofrece konecta
                //Mis beneficios asignados por NBO
                  
                ViewBag.CodKonectado = pCodKonectado;
                ListaBeneficiosFavoritos = _objLogicaNegocio.ObtenerBeneficioKonectadoDeFavorito(pCodKonectado);
                ViewBag.CantidadFavoritos = ListaBeneficiosFavoritos.Count();
                ViewBag.Listafavoritos = ListaBeneficiosFavoritos;
                ListaMisBeneficiosNBO = _objLogicaNegocio.ObtenerBeneficios(_Konectado, 0,5);
                //List<BeneficioKonectado> ListaUsados = new List<BeneficioKonectado>();
                //foreach (BeneficioKonectado item in ListaMisBeneficiosNBO)
                //{
                //    if(item.Estatus.Codigo==7)//
                //        ListaUsados.Add(item);
                //}
                //Lista = _objLogicaNegocio.ObtenerBeneficios(_Konectado, 0, 5).Where(x => x.Beneficio.Codigo == pBeneficioKonectado.Beneficio.Codigo && (x.Estatus.Codigo == 7)).ToList<BeneficioKonectado>();
              http://localhost:49654/Default?pCodKonectado=1713408#
                
                //ObtenerBeneficiosActivosKonectado(pCodKonectado, 0, 0, 5);
                //Modelo.MedioDifusion mds = ListaMisBeneficiosNBO[0].Beneficio.MediosDifusion.Find(x => x.Codigo == 5);
                //ListaMisBeneficiosNBO[0].Beneficio.MediosDifusion[0].Codigo

                //if (mds == null)
                //{
                //    ViewBag.MedioMobile = mds;
                //}


              //Cupones disonibles en konecta
                ListaBeneficiosKonectaPromocion = _objLogicaNegocio.ObtenerBeneficiosActivosKonecta((long)Modelo.TipoBeneficio.PostAsignacion, 5, 0);

                
                 ListaBeneficiosKonectaEvento = _objLogicaNegocio.ObtenerBeneficiosActivosKonecta((long)TipoBeneficio.Eventos, 5, 1);//_svcKonectaMobile.ObtenerBeneficiosActivosKonecta((long)TipoBeneficio.Eventos).ToList<Beneficio>();//eventos
                 ListaBeneficiosKonectaNoticias = _objLogicaNegocio.ObtenerBeneficiosActivosKonecta((long)TipoBeneficio.Noticia, 5, 2);//_svcKonectaMobile.ObtenerBeneficiosActivosKonecta((long)TipoBeneficio.Noticia).ToList<Beneficio>();//Noticias
                
                //asignacion de variables viewbag 
                 if (ListaMisBeneficiosNBO.Count() > 0)
                 {

                     //ViewBag.BeneficiosUsados = ListaMisBeneficiosNBO.Where(x=>x.Estatus==;
                     ViewBag.ListaMisBeneficiosNBO = ListaMisBeneficiosNBO.Where(x=>x.Estatus.Codigo==6).ToList<BeneficioKonectado>();
                     foreach (BeneficioKonectado item in ListaMisBeneficiosNBO)
                     {
                         if ((item.Estatus.Codigo != 21)&&(item.Estatus.Codigo != 22))
                             ListaBeneficiosUsados.Add(item);
                     }
                     ViewBag.BeneficiosUsados = ListaBeneficiosUsados;
                 }
                ViewBag.ListaEventos = ListaBeneficiosKonectaEvento;
                ViewBag.ListaNoticias = ListaBeneficiosKonectaNoticias;
                ViewBag.ListaPromociones = ListaBeneficiosKonectaPromocion;
            }
            catch (Exception ex)
            {

            }
            finally
            {
                _svcKonectaMobile = null; 
            }
            
            return View();
        }


     
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AsignarBeneficioFavorito(long pCodKonectado,BeneficioKonectado pBeneficioKonectado)
        {
            bool Resultado = false;
            BeneficioKonectado BeneK = new BeneficioKonectado();

            try
            {
                if (pCodKonectado > 0)
                {
                    
                     _objLogicaNegocio.NotificarBeneficioKonectado(pBeneficioKonectado);
                    Resultado=_objLogicaNegocio.GuardarPublicacion(pCodKonectado, 0, pBeneficioKonectado.Beneficio.Codigo);
                    //Resultado = true;
                    if (Resultado == false)
                    {   
                        BeneK.Estatus.Codigo=6;
                        _objLogicaNegocio.ActualizarBeneficioKonectado((int)pCodKonectado, BeneK);

                    }

                }
                else
                {
                    Resultado = false;
                }

            }
            catch (Exception ex)
            {
                Resultado = false;

            }

            return Json(Resultado, JsonRequestBehavior.DenyGet); //return resultado;

        }



        [AcceptVerbs(HttpVerbs.Post)]
      
        public JsonResult AsignarBeneficio(BeneficioKonectado pBeneficioKonectado, string pNumeroDocumento,long pCodKonectado)
        {
            bool Resultado = false;
            //BeneficioKonectado BeneK = new BeneficioKonectado();
            Konectado _Konectado = new Konectado();
            List<BeneficioKonectado>Lista=new List<BeneficioKonectado>();
            _Konectado.Codigo = pCodKonectado;
            var NumeroDocumento = ControllerContext.HttpContext.Request.Cookies["NumeroDocumento"];
            if (NumeroDocumento != null)
            {
                pNumeroDocumento = NumeroDocumento.Value.ToString();
            }
            else
            {
                //login
            }

            try
            {
                //pNumeroDocumento = Session["NumeroDocumento"].ToString();
               
                if (pNumeroDocumento !=string.Empty)
                {
                    //pBeneficioKonectado.Evento.Codigo
                    if (Lista.Count() == 0)
                    {

                        //BeneK = _objLogicaNegocio.InsertarBeneficioKonectado(pBeneficioKonectado, pNumeroDocumento);
                        Resultado=_objLogicaNegocio.GuardarPublicacion(pCodKonectado, 5, pBeneficioKonectado.Beneficio.Codigo);
                        Resultado = true;
                    }
                    else
                        Resultado = false;

                }
                else
                {
                    Resultado = false;
                }
               
            }
            catch (Exception ex)
            {
                Resultado =false;

            }

            return Json(Resultado, JsonRequestBehavior.DenyGet); //return resultado;
        
        }

    }
}
