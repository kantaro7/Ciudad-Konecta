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
        /// <summary>
        /// @Autor: Joseph Hernández 
        /// @Descripción: Obtiene las divisiones territoriales correspondientes a un pais, o por default todas. 
        /// @Fecha: 07/03/2017
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <returns></returns>
        public List<Modelo.DivisionTerritorial> ObtDivisionTerritorial(long pCodigo=0)
        {
            try
            {
                var divisiones = AD.ObtenerDivisionesTerritoriales(pCodigo).OrderBy(x => x.Descripcion).ToList();
                return divisiones;
            }
            catch (Exception e)
            {

                throw new Exception("Error en ObtDivisionTerritorial()", e);
            }
        }
        /// <summary>
        /// @Autor: Joseph Hernández 
        /// @Descripción: Obtiene las Subdivisiones territoriales correspondientes a una Divisi'on, o por default todas. 
        /// @Fecha: 07/03/2017
        /// </summary>
        /// <param name="pCodSubDivision"></param>
        /// <param name="pCodDivision"></param>
        /// <returns></returns>
        public List<Modelo.SubDivisionTerritorial> ObtSubDivisiones(long pCodSubDivision = 0, long pCodDivision = 0)
        {
            try
            {
                return AD.ObtenerSubDivisionesTerritoriales(pCodSubDivision, pCodDivision).OrderBy(x => x.Descripcion).ToList();
            }
            catch (Exception e)
            {

                throw new Exception("Error en ObtSubDivisiones()", e);
            }
        }

        public void GuardarSubDivision(Modelo.SubDivisionTerritorial pSubDivision)
        {
            try
            {
                if (pSubDivision.Codigo > 0)
                    AD.ActualizarSubDivision(pSubDivision);
                else
                    AD.InsertarSubDivision(pSubDivision);
            }
            catch (Exception e)
            {

                throw new Exception("Error en GuardarSubDivision()", e);
            }
        }
        public long GuardarSubDivisionKonectada(Modelo.SubDivisionTerritorial pSubDivision)
        {
            try
            {
                   return  AD.GuardarSubDivisionXKonecta(pSubDivision);
             
            }
            catch (Exception e)
            {

                throw new Exception("Error en GuardarSubDivisionKonectada()", e);
            }
        }
        public List<Modelo.SubDivisionTerritorial> ObtSubdivisionesxEmpresa(long pEmpresa = 0, long pIdDiv = 0)
        {
            try
            {
                return AD.ObtnenerSubdivicionesKonectadasxEmpresa(pEmpresa, pIdDiv);
            }
            catch (Exception e)
            {

                throw new Exception("Error en ObtSubdivisionesxEmpresa", e);
            }
        }
        public List<Modelo.SubDivisionTerritorial> ObtSubdivisionesxTerritorio(int pTerritorio)
        {
            try
            {
              return AD.ObtenerSubDivisionesTxTerritorio(0,pTerritorio);
            }
            catch (Exception e)
            {

                throw new Exception("Error en ObtSubdivisionesxEmpresa", e);
            }
        }
        public List<Modelo.Rol> ObtenerRolesxUsuario(long pUsuario = 0)
        {
            try
            {
                return AD.ObtenerRoles(pUsuario);
            }
            catch (Exception e)
            {

                throw new Exception("Error en ObtenerRolesxUsuario", e);
            }
        }

        #region Territorios
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 27/04/2017
        /// @Descripción: Método que obtiene los terrirotios disponibles
        /// </summary>
        /// <returns></returns>
        public List<Modelo.Territorio> ObtenerTerritorios(int pTerritorio = 0)
        {
            try
            {
                return AD.ObtenerTerritorios(pTerritorio).OrderBy(x => x.Descripcion).ToList();
            }
            catch (Exception e)
            {
                throw new Exception("Error: " + e.Message);
            }
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 28/04/2017
        /// @Descripción: Método de guardado de territorio
        /// </summary>
        /// <param name="pTerritorio"></param>
        /// <returns></returns>
        public int GuardarTerritorio(Modelo.Territorio pTerritorio)
        {
            try
            {
                if (pTerritorio.Codigo > 0)
                    AD.ActualizarTerritorio(pTerritorio);
                else
                    pTerritorio.Codigo = AD.InsertarTerritorio(pTerritorio);

                return pTerritorio.Codigo;
            }
            catch (Exception e)
            {

                throw new Exception("Error: " + e.Message);
            }
        }
        #endregion

        #region País
        public List<Modelo.Pais> ObtenerPaises(long pCodigo, string pDescripcion)
        {
            try
            {
                return AD.ObtenerPaises(pCodigo,pDescripcion).OrderBy(x => x.Descripcion).ToList();
            }
            catch (Exception e) 
            {

                throw new Exception("Error: ",e);
            }
        }
        #endregion
        #region Divisiones
        public List<Modelo.DivisionTerritorial> ObtenerDivisionesTerritoriales(long pCodigoPais = 0)
        {
            try
            {
                return AD.ObtDivTerritorialesConSubdiv(pCodigoPais).OrderBy(x => x.Descripcion).ToList();
            }
            catch (Exception e)
            {

                throw new Exception("Error: ",e);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pCodigoPais"></param>
        /// <returns></returns>
        public List<Modelo.DivisionTerritorial> ObtenerDivisiones(long pCodigoPais = 0)
        {
            try
            {
                return AD.ObtenerDivisionesTerritoriales(pCodigoPais).OrderBy(x => x.Descripcion).ToList();
            }
            catch (Exception e)
            {

                throw new Exception("Error: ", e);
            }
        }
        #endregion
    }
}
