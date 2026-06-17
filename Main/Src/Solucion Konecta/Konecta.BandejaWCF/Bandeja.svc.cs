using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace Konecta.BandejaWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Bandeja : IBandeja
    {
        public string GetData(DataSet pData)
        {
            DataSet orders= new DataSet();
            

            return string.Format("You entered: {0}", pData.ToString());
        }

        
    }
}
