using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Web.Controllers
{
    public class EmpresasController : Controller
    {
        //
        // GET: /Empresas/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FiltrosSimulador()
        {
            return View();
        }

        public ActionResult Simulador(string Valor, string Parametros)
        {
            //string text = string.Empty;
            //Random ran = new Random();
            //int sex = 0;
            //var val = Request.QueryString["val"].ToString();
            //var max = Convert.ToInt32(Request.QueryString["max"].ToString());
            //var split = val.Split(new[] { ',' });

            //List<string> lCategoria = split.ToList();
            //text = "[";
            //for (int i = 1; i <= max; i++)
            //{
            //    sex = ran.Next(0, 2);
            //    text = text + " {'name': 'Usuario" + i + "', 'group':'Membresia " + ran.Next(1, 10) + "'";
            //    foreach (var item in lCategoria)
            //    {
            //        if (item.Equals("Edad") || item.Equals("Sexo"))
            //        {
            //            if (item.Equals("Edad")) text = text + ",'" + item.ToString() + "':'" + ran.Next(18, 60) + "'";
            //            if (item.Equals("Sexo")) text = text + ",'" + item.ToString() + "':'" + ran.Next(0, 2) + "'";
            //        }
            //        else
            //        {
            //            text = text + ",'" + item.ToString() + "':'" + ran.Next(0, 11) + "'";
            //        }

            //    }

            //    text = text + "},";

            //};

            //text = text + "];";
            //text = text.Replace("&#39;", "");
            //ViewBag.Text = text;
            return View();
        }
        

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GenerarSimulador(string value,string max) {
            //Request.QueryString["Name"];

            value = value.Replace("\n","");
            value = value.Replace(", ", ",");
            value = value.Replace(" ,", ",");
            value = value.Replace(" ", "");
            value = value.Remove(value.Length - 1);
            List<string> lCategoria = new List<string>();
            //return RedirectToAction("Simulador", "Empresa", new { Valor = max, Parametros = value });
            return Json(new { url = "Simulador?max="+max+"&val=" + value });
            

            //var joined = string.Join(",", lCategoria.Select(u => u.ToString()));

        
        }


    }
}
