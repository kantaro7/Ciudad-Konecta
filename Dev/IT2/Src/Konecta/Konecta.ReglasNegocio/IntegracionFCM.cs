using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Konecta.ReglasNegocio
{
    public class IntegracionFCM
    {
        public bool FCMPushNotification(string pNombre, string _message, string _topic)
        {
            FCMPushNotification result = new FCMPushNotification();
            try
            {
                //result.Successful = true;
                //result.Error = null;
                // var value = message;
                var requestUri = "https://fcm.googleapis.com/fcm/send";

                WebRequest webRequest = WebRequest.Create(requestUri);
                webRequest.Method = "POST";
                webRequest.Headers.Add(string.Format("Authorization: key={0}", "AAAAEYlyVh4:APA91bEXKN0s8szbDgB6Cc8C9nLMumAnw3lsp6_GCG-6Mw0aV8Xk4u5rCiNzjmUovU9in4vDzsY--ShAEpjZ3u-oQJBPx9zvh4SVha7DK3UqUxc-UG15fzdCy85HUPL88RgpxeykgB37"));
                webRequest.Headers.Add(string.Format("Sender: id={0}", 75320415774));
                webRequest.ContentType = "application/json";

                var data = new
                {
                    to = "elgc4FwlTiA:APA91bHhrSORI1Kb6D0ETajTwmy-ziGGbS7CKJhCsv2uQL4nmk2p13aw0sgUDZka2wKdja3lzDyNGgahqJjnqa42y9S85wZtDPgmRhaOTxdiWjKKsVAgoke8XKw5Bg947yIPf2YSDvf8B2JeBHAIt-ezIBb2LV4_eA", // Uncoment this if you want to test for single device
                    //to = "/topics/" + _topic, // this is for topic 
                    notification = new
                    {
                        title = "Hay un beneficio nuevo",
                        body = pNombre
                        //icon="myicon"
                    }
                };
                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(data);

                Byte[] byteArray = Encoding.UTF8.GetBytes(json);

                webRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = webRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);

                    using (WebResponse webResponse = webRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = webResponse.GetResponseStream())
                        {
                            using (StreamReader tReader = new StreamReader(dataStreamResponse))
                            {
                                String sResponseFromServer = tReader.ReadToEnd();
                                result.Response = sResponseFromServer;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                result.Successful = false;
                result.Response = null;
                result.Error = ex;
                return false;
            }
            return true;
        }
    }
    public class FCMPushNotification
    {
        public bool Successful
        {
            get;
            set;
        }

        public string Response
        {
            get;
            set;
        }
        public Exception Error
        {
            get;
            set;
        }


    }
}
