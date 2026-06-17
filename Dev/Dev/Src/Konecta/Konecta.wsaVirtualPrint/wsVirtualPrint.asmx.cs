using SIGOLib;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;

namespace Konecta.wsaVirtualPrint
{
    /// <summary>
    /// Summary description for wsVirtualPrint
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class wsVirtualPrint : System.Web.Services.WebService
    {
        public static string CNConsolidado
        {
            get
            {
                return SIGOGenerales.GetValueFromConfig("CNConsolidado");
            }
        }

        [WebMethod]
        public int CantidaBeneficioKonectado(string nDocumento)
        {
            //string CN = "Server=SIGOSQLTEST07;Initial Catalog=KONECTA;Application Name=Konecta.wsaVirtualPrint;Trusted_Connection=yes;";

            string sql = @"SELECT Cod_Konectado FROM Maestro.Konectados WHERE NumeroDocumento = '" + nDocumento + "'";

            int ret = 0;
            long CodKonectado = 0;
            try
            {
                CodKonectado = SIGODataBase.GetInt(sql, CNConsolidado);

                sql = @"SELECT Count([Cod_BeneficioKonectado]) FROM Transaccion.fnObtBeneficiosActivosKonectado (" + CodKonectado + ", 0, 1) where cod_estatus in (6)";

                ret = SIGODataBase.GetInt(sql, CNConsolidado);
            }
            catch (Exception ex) { string m = ex.Message; }
            return ret;
        }

       

    }
}

