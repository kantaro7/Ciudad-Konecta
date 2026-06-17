using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Modelo;

namespace Konecta.CuidadKonecta.Web.Controllers
{
    public class MapaController : Controller
    {
       
        //
        // GET: /Mapa/
        public ReglasNegocio.LogicaNegocio _objLogicaNegocio = new ReglasNegocio.LogicaNegocio();
        //svcKonectaMobile.KonectaMobileServiceClient _svcKonectaMobile;// = new svcKonectaService.KonectaMobileServiceClient();

        public ActionResult Mapa(long pCodUsuarioKonectado)
        {
            var pCodKonectado2 = ControllerContext.HttpContext.Request.Cookies["CodKonectado"];
            if (pCodKonectado2 != null)
            {
                pCodUsuarioKonectado = long.Parse(pCodKonectado2.Value.ToString());
            }
            else
            {
                //login
            }
            //IList<Beneficio> ListaBeneficiosCupon1=null;
            try
            {
                
                //_svcKonectaMobile = new svcKonectaMobile.KonectaMobileServiceClient();
                // ListaBeneficiosCupon = _svcKonectaMobile.ObtenerBeneficiosActivosKonectado(pCodUsuarioKonectado, 4).ToList<Beneficio>();//cupones
                // ListaBeneficiosCupon1 = _svcKonectaMobile.ObtenerBeneficiosActivosKonectado(pCodUsuarioKonectado, 4).ToList<Beneficio>();//cupones
                // ListaBeneficiosCupon1 = _objLogicaNegocio.ObtenerBeneficiosActivosKonectado(pCodUsuarioKonectado, 4);
                 ViewBag.SucursalesBeneficios = _objLogicaNegocio.ObtenerSucursalesBeneficioKonectado(pCodUsuarioKonectado, 0, 0, 5);
                
               
              
            }
            catch (Exception ex)
            {
                //_svcKonectaMobile = null;
                //return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }
           

            return View();
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MostrarBeneficiosxSucursal(long pCodUsuarioKonectado,int pCodSucursal)
        {
            List<Beneficio> ListabeneficiosxSuc = new List<Beneficio>();
            try
            {
                ListabeneficiosxSuc = _objLogicaNegocio.ObtenerBeneficiosxSucursal(pCodUsuarioKonectado, pCodSucursal);
                foreach (Beneficio item in ListabeneficiosxSuc)
                {
                    item.MediosDifusion = _objLogicaNegocio.ObtenerMedioDifusionxBeneficio(item.Codigo).Where(x=>x.Codigo==5).ToList<MedioDifusion>();
                    if (item.Titulo == null)
                        item.Titulo = "";
                    //item.Empresa.Sucursales[0].Ciudad
                    
                    }
                
                return Json(new
                {
                    Beneficios = ListabeneficiosxSuc

                });
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.DenyGet);
            }

        }

      
       
    }
}
