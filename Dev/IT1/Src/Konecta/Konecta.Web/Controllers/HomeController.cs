using Facebook;
using Konecta.Web.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Konecta.Web.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/

        public ActionResult Index()
        {
            ViewBag.Konecta = "Konect@";
            return View();
        }

        public ActionResult Registrarse()
        {
            
            ViewBag.Konecta = "Konect@";
            return View();
        }

        public ActionResult CompletarDatos(string id ){

            var client = new FacebookClient(id);
            dynamic amigos = client.Get("/me/friends?fields=id,name,first_name,last_name,birthday,picture");
            List<string> usrFields = new List<string>();
            dynamic yo = client.Get("/me?fields=id,email,first_name,last_name,gender,locale,link,timezone,location,significant_other,birthday,age_range,picture");
            yo.peliculas = client.Get("/me/movies");
            yo.libros = client.Get("/me/books");
            //dynamic yo = client.Get("/me");
            JObject Usuario = JObject.Parse(yo.ToString());
            usrFields.Add(Usuario["id"].ToString());
            usrFields.Add(Usuario["email"].ToString());
            usrFields.Add(Usuario["first_name"].ToString());
            usrFields.Add(Usuario["last_name"].ToString());
            usrFields.Add(Usuario["gender"].ToString());
            try
            {

                var jlist2 = Usuario.SelectToken("location").Children<JProperty>().Select(p => p.Value).ToList();
                usrFields.Add(jlist2[1].ToString());
            }
            catch (Exception)
            {

                usrFields.Add("");
            } 
            
            ViewBag.Usuario = usrFields;
            JObject friendListJson = JObject.Parse(amigos.ToString());
            List<fbUser> FbUser = new List<fbUser>();

            foreach (var friend in friendListJson["data"].Children())
            {
                fbUser User2 = new fbUser();
                User2.id = friend["id"].ToString().Replace("\"", "");
                var name = friend["first_name"].ToString().Replace("\"", "");
                User2.name = name + " " + friend["last_name"].ToString().Replace("\"", "");
                var pic = friend["picture"];
                User2.foto = pic.SelectToken("data").SelectToken("url").ToString();
                
                FbUser.Add(User2);

            }

                   
            ViewBag.Konecta = "Konect@";
            ViewBag.ListaAmigos = FbUser;
            return View();
        }


    }
}
