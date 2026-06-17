
using DotNetOpenAuth.AspNet;
using Facebook;
using Konecta.Web.Models;
using Microsoft.Web.WebPages.OAuth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Konecta.Web.Controllers
{
    public class AutenticacionController : Controller
    {
        //
        // GET: /Autenticacion/

        public ActionResult OAuth(string Provider)
        {
            LoginExterno(Provider, null);
            return View();
        }

        public ActionResult RegistroOAuth(string Provider)
        {
            RegistroExterno(Provider, null);
            return View();
        }

        #region Login con OAuth
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public void LoginExterno(string provider, string returnUrl)
        {
            OAuthWebSecurity.RequestAuthentication(provider, Url.Action("LoginExternoCallback", new { ReturnUrl = returnUrl }));
        }

        [AllowAnonymous]
        public ActionResult LoginExternoCallback(string returnUrl = "")
        {
        
            AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("LoginExternoCallback", new { ReturnUrl = returnUrl }));
                              
            if (!result.IsSuccessful)
            {
                return RedirectToAction("ExternalLoginFailure");
            }
            if (!User.Identity.IsAuthenticated)
            {
                // User is new, ask for their desired membership name
                //string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
                //var extraData = OAuthWebSecurity.GetOAuthClientData(result.Provider).ExtraData;
                //string usuario = OAuthWebSecurity.GetUserName(result.Provider,result.ProviderUserId);


                ViewBag.ReturnUrl = returnUrl;
                OAuthAccount oAuthAccount = new OAuthAccount(result.Provider, result.ProviderUserId);
            }                    
            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region Registro con OAuth

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public void RegistroExterno(string provider, string returnUrl)
        {


            OAuthWebSecurity.RequestAuthentication(provider, Url.Action("RegistroExternoCallback", new { ReturnUrl = returnUrl }));
        }

        
        [AllowAnonymous]
        public ActionResult RegistroExternoCallback(string returnUrl = "")
        {
            AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("RegistroExternoCallback", new { ReturnUrl = returnUrl }));
            
            var extra = result.ExtraData.ToList();
            var token=extra[5].Value;
            var accessToken = token;
            return RedirectToAction("CompletarDatos","Home", new { id = token });

            if (!result.IsSuccessful)
            {
                return RedirectToAction("ExternalLoginFailure");
            }
            if (!User.Identity.IsAuthenticated)
            {
                // User is new, ask for their desired membership name
                //string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
                //var extraData = OAuthWebSecurity.GetOAuthClientData(result.Provider).ExtraData;
                //string usuario = OAuthWebSecurity.GetUserName(result.Provider,result.ProviderUserId);
                
              
                ViewBag.ReturnUrl = returnUrl;
                OAuthAccount oAuthAccount = new OAuthAccount(result.Provider, result.ProviderUserId);
            }


            return RedirectToAction("Index", "Home");

        }

        #endregion

        

    }
}
