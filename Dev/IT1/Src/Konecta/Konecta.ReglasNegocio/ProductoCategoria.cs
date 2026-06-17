using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {

        public List<Modelo.Producto> ObtenerProducto(int Cod_Producto, string Des_Producto, string Referencia, int CodCategoria = 0, long CodMarca = 0)
        {
            List<Modelo.Producto> lstRet = null;
            try
            {
                lstRet = AD.ObtenerProducto(Cod_Producto, Des_Producto, Referencia, CodCategoria, CodMarca).ToList<Modelo.Producto>();
                return lstRet;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
             
        }

        public List<Modelo.Categoria> ObtenerCategoria(int Cod_Categoria, string Des_Categoria, int Cod_CategoriaPadre, bool? contieneProds)
        {
            List<Modelo.Categoria> lstRet = null;
            try
            {
                lstRet = AD.ObtenerCategoria(Cod_Categoria, Des_Categoria, Cod_CategoriaPadre, contieneProds);
                return lstRet.OrderBy(x=>x.Descripcion).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
