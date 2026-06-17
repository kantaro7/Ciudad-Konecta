using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        public List<Modelo.Estatus> ObtenerListaEstatus()
        {
            List<Modelo.Estatus> lstRet = null;
            try
            {
                lstRet = new List<Modelo.Estatus>();
                lstRet = AD.ObtenerEstatus(0, "");
            }
            catch (Exception ex)
            {
                throw new Exception("Error obteniendo lista de estatus", ex);
            }
            
            return lstRet;

        }

        public Modelo.Imagen ObtenerImagen(long Cod_Imagen) 
        {
            return AD.ObtenerImagen(Cod_Imagen);
        }

        public Modelo.Imagen ObtenerImagenByArry(long Cod_Imagen)
        {
            return AD.ObtenerImagenbyArray(Cod_Imagen);
        }

        public string ObtenerURL(long Cod_Imagen) 
        {
            return "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/ObtenerImagen/" + Cod_Imagen;
        }

        public Modelo.Estatus ObtenerEstatus(int CodigoEstatus)
        {
            List<Modelo.Estatus> lista = ObtenerListaEstatus();
            var esta = from estats in lista
                                  where estats.Codigo == CodigoEstatus
                                  select estats;

            if (esta.Count() == 1)
                return esta.First();
            else
                throw new NotFiniteNumberException("Más de una coincidencia");

        }

        /// <summary>
        /// Realiza búsqueda de reportes asociados al usuario
        /// </summary>
        /// <param name="CodUsuario">Codigo del usuario que ejecuta la consulta</param>
        /// <returns>Lista de objetos ReporteOLAP</returns>
        public List<Modelo.ReporteOLAP> ObtenerListaReportesOLAP(int CodUsuario)
        {

            List<Modelo.ReporteOLAP> listaRet = null;
            if (CodUsuario != 0)
            {
                listaRet = AD.ObtenerListaReporteOLAP(CodUsuario);
            }
            
            return listaRet;

        }

        public Modelo.ReporteOLAP GuardarReporteOlap(Modelo.ReporteOLAP pReporteNuevo)
        {

            pReporteNuevo.CodReporte = AD.InsertarReporteOLAP(pReporteNuevo);
            return pReporteNuevo;
            
        }

        public Modelo.ReporteOLAP ActualizarReporteOlap(Modelo.ReporteOLAP pReporteEdit)
        {
            pReporteEdit.CodReporte = AD.EditarReporteOLAP(pReporteEdit);
            return pReporteEdit;
        }

        public Modelo.ReporteOLAP EliminarReporte(Modelo.ReporteOLAP pReporteBorrar)
        {
            if (AD.EliminarReporteOLAP(pReporteBorrar) != 0)
                return pReporteBorrar;
            else
                return null;
        }
    }
}
