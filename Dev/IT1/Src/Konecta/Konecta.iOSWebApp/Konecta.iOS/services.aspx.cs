using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Konecta.iOS
{

    public partial class services : Page
    {
        #region Login

        [WebMethod]
        public static Konectado Login(string Usuario, string Contrasena)
        {
            try
            {
                svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
                Modelo.Konectado Usr = DataServices.LoginKonectado(Usuario, Contrasena, "", 0, "");
                if (Usr.EstatusKonecta.Codigo ==3 )
                {

                    return Usr;
                }
            }
            catch (Exception e)
            {
                //return e.Message.ToString();
            }
            return null;
        }
        [WebMethod]
        public static string Registrar(string Usuario, string Contrasena, string Nombre, string Apellido, string Numero, string Cedula)
        {
            try
            {
                svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
                var Usr = DataServices.RegistrarKonectado(Usuario, Contrasena, DateTime.Now.ToString(), Nombre, Apellido, Numero, Cedula);
                return new JavaScriptSerializer().Serialize(Usr);

            }
            catch (Exception)
            {

            }

            return ("fail");

        }
        #endregion

        #region Mapa
        [WebMethod]
        public static List<Sucursal> ObtenerSucursal(string Usuario)
        {
            svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
            List<Sucursal> Beneficios = new List<Sucursal>();
            try
            {
                Beneficios = DataServices.ObtenerSucursalBeneficio(int.Parse(Usuario));
            }
            catch (Exception)
            {
                throw;
            }


            return Beneficios;
        }

        [WebMethod]
        public static List<Beneficio> ObtenerBeneficiosxSucursal(int Sucursal, string Usuario)
        {
            svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
            List<Beneficio> Beneficios = new List<Beneficio>();
            try
            {
                
                Beneficios = DataServices.ObtenerBeneficiosxSucursal(int.Parse(Usuario), Sucursal);
            }
            catch (Exception)
            {
                throw;
            }


            return Beneficios;
        }

        #endregion

        #region Restablecer Contrasena

        [WebMethod]
        public static string RestablecerContrasena(string Email)
        {
            try
            {
                svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
                return DataServices.ReestablecerContrasenia(Email);
            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
            
        }

        #endregion


        #region Public

        [WebMethod]
        public static List<Modelo.Beneficio> ObtenerBeneficios(string CodigoTipoBeneficio)
        {
            List<Beneficio> beneficios= new List<Beneficio>();
            svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
            switch (CodigoTipoBeneficio)
            {
                case "1":
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonecta(1,1));
                    break;
                
                case "2":
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonecta(2,1));
                    break;
                case "3":
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonecta(3,1));
                    break;
                case "4":
                    
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonecta(4,1));
                    break;
                
            }
            
           

            return beneficios;
        
        }
        [WebMethod]
        public static List<Modelo.Beneficio> ObtenerBeneficiosActivos(string Usuario, string CodigoTipoBeneficio)
        {
            List<Beneficio> beneficios = new List<Beneficio>();
            svMobile.ServiceKonectaClient DataServices = new svMobile.ServiceKonectaClient();
            switch (CodigoTipoBeneficio)
            {
                case "4":
                    beneficios = DataServices.ObtenerBeneficiosActivosKonectado(int.Parse(Usuario),int.Parse(CodigoTipoBeneficio));
                  
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonectado(int.Parse(Usuario), 4));
                    beneficios.AddRange(DataServices.ObtenerBeneficiosActivosKonectado(int.Parse(Usuario), 5));
                    break;

            }



            return beneficios;
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}