using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Konecta.Modelo;

namespace Konecta.CuidadKonecta.Web.Controllers
{
    public class PerfilController : Controller
    {
        //
        // GET: /Perfil/
        #region Servicios Utilizados

       public ReglasNegocio.LogicaNegocio _objLogicaNegocio = new ReglasNegocio.LogicaNegocio();
      
        #endregion

        public ActionResult PerfilUsuario(long pCodUsuarioKonectado)
        {
            var pCodKonectado2 = ControllerContext.HttpContext.Request.Cookies["CodKonectado"];
            if (pCodKonectado2 != null)
            {
                pCodUsuarioKonectado = long.Parse(pCodKonectado2.Value.ToString());
                ViewBag.CodusuarioKonectado = pCodUsuarioKonectado;
            }
            else
            {
                //login
            }

            //recuperar usuario
            List<Beneficio> ListaBeneficiosFavoritos = new List<Beneficio>();
              List<Beneficio> ListaBeneficiosEventos = new List<Beneficio>();
            Konectado UsuarioKonecta = new Konectado();
            List<Konexiones> ListaUsuariosKonectados = new List<Konexiones>();
            Contenido ContenidoBeneficio=new Contenido();
            List<MedioDifusion> ListaMedio=new List<MedioDifusion>();
            
            UsuarioKonecta=_objLogicaNegocio.ObtenerKonectado("", "", "", pCodUsuarioKonectado);
            ListaBeneficiosEventos = _objLogicaNegocio.ObtenerBeneficiosActivosKonectado(pCodUsuarioKonectado, 5, 0, 5);

            ListaBeneficiosFavoritos = _objLogicaNegocio.ObtenerBeneficiosFavoritosKonectado(pCodUsuarioKonectado, 0);
            ViewBag.CantidadBeneficiosF = ListaBeneficiosFavoritos.Count();
            // _objLogicaNegocio.ObtenerBeneficioKonectadoDeFavorito(pCodUsuarioKonectado);
         
         
          
            ViewBag.CantidadAmigos = ListaUsuariosKonectados.Count();
        
          
            ViewBag.UsuarioKonecta = UsuarioKonecta;//.Where(x=>x.Estatus.Codigo==7).ToList<BeneficioKonectado>();
            ViewBag.ListaBeneficiosFavoritos = ListaBeneficiosFavoritos;
            ViewBag.ListaEventos = ListaBeneficiosEventos;
            
            
            return View();
        }

     

        public ActionResult TeamKonecta()
        {
            return View();
        }

        //
        // GET: /Perfil/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Perfil/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // GET: /Perfil/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /Perfil/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Perfil/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Perfil/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UtilizarBeneficio(long pCodBeneficioKonectado, long pCodKonectado)
        {

            bool Resultado = false;
            string Barra = string.Empty;
            bool Respuesta = false;
           
            try
            {
                if (pCodBeneficioKonectado > 0)
                {

                    Barra = _objLogicaNegocio.UtilizarbeneficioKonectadoMovil(pCodBeneficioKonectado, pCodKonectado, 5);
                   
                    if (Barra != string.Empty)
                    {
                        Respuesta = _objLogicaNegocio.EliminarBeneficioFavorito(pCodBeneficioKonectado, pCodKonectado, false);
                        Resultado = true;
                    }
                    else
                    {
                        Resultado = false;
                    }
                }
               
            }
            catch (Exception ex)
            {
                Resultado =false;

            }

            return Json(Resultado, JsonRequestBehavior.DenyGet); //return resultado;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult EliminarBeneficioFavoritos(long pCodBeneficioKonectado, long pCodKonectado)
        {
            bool Respuesta = false;
            try
            {
                if (pCodBeneficioKonectado > 0)
                {
                    Respuesta = _objLogicaNegocio.EliminarBeneficioFavorito(pCodBeneficioKonectado, pCodKonectado, false);
                }

            }
            catch (Exception ex)
            {
                Respuesta = false;

            }

            return Json(Respuesta, JsonRequestBehavior.DenyGet); //return resultado;

        }


        public FileContentResult ObtenerImagen(Beneficio pBeneficio)
        {
            List<MedioDifusion> ContenidoMedio = pBeneficio.MediosDifusion.Where(x => x.Codigo == 4).ToList<MedioDifusion>(); //db.Categories.FirstOrDefault(c => c.CategoryID == CategoryID);
           
            if (ContenidoMedio != null)
            {

                string type = string.Empty;
                if (ContenidoMedio[0].Contenido.byImagen!=null)
                {
                    type = type = "image/jpeg"; 
                }
                //else
                //{
                //    type = "image/jpeg";
                //}

                return File(ContenidoMedio[0].Contenido.byImagen, type);
            }
            else
            {
                return null;
            }
        }

    }
}
