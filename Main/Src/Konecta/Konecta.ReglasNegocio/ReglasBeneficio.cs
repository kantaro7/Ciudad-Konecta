using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        public List<Modelo.Filtro> ObtenerFiltrosReglasBeneficio(long CodigoRegla)
        {

            List<Modelo.Filtro> lstRet = new List<Modelo.Filtro>();

            lstRet = AD.ObtenerFiltrosRegla(CodigoRegla);

            return lstRet;
                        
        }


        public Modelo.Regla ObtenerRegla(long CodigoRegla)
        {
            if(CodigoRegla == 0) throw new InvalidCastException("Debe enviar el codigo sde la regla a buscar");

            Modelo.Regla regreturn = AD.ObtenerRegla(CodigoRegla);

            return regreturn;
        }

        public Modelo.Regla InsertarRegla(Modelo.Regla reglaNueva)
        {
            if (reglaNueva == null)
                throw new InvalidCastException("Debe especificar la REGLA a ingresar");

            reglaNueva.Codigo = AD.InsertarRegla(reglaNueva);
            return reglaNueva;

        }
    }
}
