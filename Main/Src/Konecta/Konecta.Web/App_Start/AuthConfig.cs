using Microsoft.Web.WebPages.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Konecta.Web.App_Start
{
    public static class AuthConfig
    {
        public static void RegisterAuth()
        {
            // To let users of this site log in using their accounts from other sites such as Microsoft, Facebook, and Twitter,
            // you must update this site. For more information visit http://go.microsoft.com/fwlink/?LinkID=252166

            //OAuthWebSecurity.RegisterMicrosoftClient(
            //    clientId: "",
            //    clientSecret: "");

            OAuthWebSecurity.RegisterTwitterClient(
                consumerKey: "K5Q8yJOSBDNe2vN1ThOwVQ",
                consumerSecret: "HT1hxnnCZRP0J3QGTeR1nm7GIiY9QGdy1aYFn8TnJ4s");

            OAuthWebSecurity.RegisterFacebookClient(
                appId: "515394265220672",
                appSecret: "e9f8e6008773a835f7921d526438dc83");

            //OAuthWebSecurity.RegisterGoogleClient();
        }
    }
}