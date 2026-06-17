using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        public List<Modelo.DiccionarioProducto> ObtenerDiccionarioProducto(int Cod_DiccionarioProducto, int Cod_Empresa, bool? Relacionado)
        {
            List<Modelo.DiccionarioProducto> lista = AD.ObtenerDiccionarioProducto(Cod_DiccionarioProducto, Cod_Empresa, Relacionado).ToList<Modelo.DiccionarioProducto>();
            return lista;
        }

        public List<Modelo.Diccionario> ObtenerDiccionarioCategoria(int Cod_DiccionarioCategoria, int Cod_Empresa, bool? Relacionado)
        {
            List<Modelo.Diccionario> lista = AD.ObtenerDiccionarioCategoria(Cod_DiccionarioCategoria, Cod_Empresa, Relacionado).ToList<Modelo.Diccionario>();
            return lista;
        }

        public List<Modelo.Diccionario> ObtenerDiccionarioMarca(int Cod_DiccionarioMarca, int Cod_Empresa, bool? Relacionado)
        {
            List<Modelo.Diccionario> listaMarca = AD.ObtenerDiccionarioMarca(Cod_DiccionarioMarca, Cod_Empresa, Relacionado).ToList<Modelo.Diccionario>();
            return listaMarca;
        }

        public List<Modelo.Diccionario> ObtenerDiccionarioCiudad(int Cod_DiccionarioCiudad, int Cod_Empresa, bool? Relacionado)
        {
            List<Modelo.Diccionario> listaCiudad = AD.ObtenerDiccionarioCiudad(Cod_DiccionarioCiudad, Cod_Empresa, Relacionado).ToList<Modelo.Diccionario>();
            return listaCiudad;
        }

        public List<Modelo.Diccionario> ObtenerDiccionarioPais(int Cod_DiccionarioPais, int Cod_Empresa, bool? Relacionado)
        {
            List<Modelo.Diccionario> listaPais = AD.ObtenerDiccionarioPais(Cod_DiccionarioPais, Cod_Empresa, Relacionado).ToList<Modelo.Diccionario>();
            return listaPais;
        }

        public List<Modelo.Configuracion> ObtenerListaMaestroDiccionarios()
        {
            List<Modelo.Configuracion> listaMaestro = AD.ObtenerDiccionario();
            return listaMaestro;
        }

        public void ActualizarDiccionarioCategoria(List<Modelo.Diccionario> pListaDiccionarioCategoria)
        {
            if (pListaDiccionarioCategoria == null)
                throw new ArgumentNullException("No se envió la asociación de campos");
            AD.ActualizarDiccionarioCategoria(pListaDiccionarioCategoria);
        }

        public void ActualizarDiccionarioMarca(List<Modelo.Diccionario> pListaDiccionarioMarca)
        {
            if (pListaDiccionarioMarca == null)
                throw new ArgumentNullException("No se envió la asociación de campos");
            AD.ActualizarDiccionarioMarca(pListaDiccionarioMarca);
        }

        public void ActualizarDiccionarioProducto(List<Modelo.Diccionario> pListaDiccionarioProducto)
        {
            if (pListaDiccionarioProducto == null)
                throw new ArgumentNullException("No se envió la asociación de campos");
            AD.ActualizarDiccionarioProductos(pListaDiccionarioProducto);
        }

        public void ActualizarDiccionarioCiudad(List<Modelo.Diccionario> pListaDiccionarioCiudad)
        {
            if (pListaDiccionarioCiudad == null)
                throw new ArgumentNullException("No se envió la asociación de campos");
            AD.ActualizarDiccionarioCiudades(pListaDiccionarioCiudad);
        }

        public void ActualizarDiccionarioPais(List<Modelo.Diccionario> pListaDiccionarioPais)
        {
            if (pListaDiccionarioPais == null)
                throw new ArgumentNullException("No se envió la asociación de campos");
            AD.ActualizarDiccionarioPaises(pListaDiccionarioPais);
        }

    }
}
