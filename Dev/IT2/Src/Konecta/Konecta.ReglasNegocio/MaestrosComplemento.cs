using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {

        #region Marcas 
        // MARCAS --------------
        public List<Modelo.Marca> ObtenerListaMarca(string NombreMarca = "")
        {
            List<Modelo.Marca> lstMarcas = AD.ObtenerMarca(0, NombreMarca);
            return lstMarcas;
        }

        public Modelo.Marca ObtenerMarcaPorCodigo(int CodigoMarca)
        {
            List<Modelo.Marca> lista = ObtenerListaMarca(string.Empty);

            var marks = from mark in lista
                       where mark.Codigo == CodigoMarca
                       select mark;

            if (marks.Count() == 0)
                throw new KeyNotFoundException("No se encontró la marca con este código [ObtenerMarcaPorCodigo]");

            if (marks.Count() == 1)
                return marks.First();
            else
                throw new NotFiniteNumberException("Más de una coincidencia");
        }

        #endregion

        #region Ramos Empresas

        public List<Modelo.Ramo> ObtenerListaRamoEmpresa(long Codigo, string Descripcion)
        {
            List<Modelo.Ramo> lstRet = new List<Modelo.Ramo>();

            lstRet = AD.ObtenerListaRamo(0, "");

            return lstRet;
        }

        public Modelo.Ramo ObtenerRamoEmpresa(long CodigoRamoEmpresa, string NombreRamo = "")
        {
            List<Modelo.Ramo> lista = ObtenerListaRamoEmpresa(CodigoRamoEmpresa, NombreRamo);
            if (lista.Count == 1)
                return lista.First<Modelo.Ramo>();
            else
                throw new NotFiniteNumberException("Más de una coincidencia");
        }

        public Modelo.Ramo ObtenerRamo(long pCodRamo,string Descripcion="")
        {
            Modelo.Ramo ramo = new Modelo.Ramo();
            var listaRamos = ObtenerListaRamoEmpresa(pCodRamo, Descripcion);
            listaRamos.Where(x=>x.Codigo==pCodRamo).ToList();

            foreach (var item in listaRamos)
            {
                item.Codigo = ramo.Codigo;
                item.Descripcion = ramo.Descripcion;
            }
                return ramo; 

        }

        #endregion

        #region TiposBeneficio

        public List<Modelo.TipoBeneficio> ObtenerListaTiposBeneficio()
        {
            List<Modelo.TipoBeneficio> lstRet = AD.ObtenerTipoBeneficio(0, "");
            return lstRet;
        }

        public Modelo.TipoBeneficio ObtenerTipoBeneficioPorCodigo(int CodigoTipo)
        {
            List<Modelo.TipoBeneficio> lista = ObtenerListaTiposBeneficio();
            var tiposBens = from tipoBenef in lista
                        where (CodigoTipo > 0 ? tipoBenef.Codigo.Equals(CodigoTipo) : true) 
                        select tipoBenef;

            if (tiposBens.Count() == 1)
                return tiposBens.First();
            else
                throw new NotFiniteNumberException("Más de una coincidencia");
        }

        #endregion

        #region TipoCategoria

        public List<Modelo.TipoCategoria> ObtenerListaTiposCategoria()
        {
            List<Modelo.TipoCategoria> lstRet = new List<Modelo.TipoCategoria>();

            //System.Data.DataSet dsret = AD.ObtenerMaestro("Cod_TipoCategoria", "Des_TipoCategoria", "Maestro.TiposCategorias", null);

            //foreach (System.Data.DataRow rowEstatus in dsret.Tables[0].Rows)
            //{
            //    lstRet.Add(new Modelo.TipoCategoria()
            //    {
            //        Codigo = int.Parse(rowEstatus["Cod_TipoCategoria"].ToString()),
            //        Descripcion = rowEstatus["Des_TipoCategoria"].ToString()
            //    });
            //}

            return lstRet;
        }

        public Modelo.TipoCategoria ObtenerTipoCategoriaPorCodigo(int CodigoTipo)
        {
            List<Modelo.TipoCategoria> lista = ObtenerListaTiposCategoria();
            var tipCategs = from categ in lista
                            where (CodigoTipo > 0 ? categ.Codigo.Equals(CodigoTipo) : true)
                            select categ;

            if (tipCategs.Count() == 1)
                return tipCategs.First();
            else
                throw new NotFiniteNumberException("Más de una coincidencia");
        }

        #endregion

        public List<Modelo.CategoriaBeneficio> ObtenerCategoriasBeneficio()
        {
            List<Modelo.CategoriaBeneficio> listcategorias = AD.ObtenerCategoriasBeneficio();
            return listcategorias.OrderBy(x=>x.Descripcion).ToList();
        }

        public List<Modelo.Banco> ObtenerListaBanco()
        {
            List<Modelo.Banco> lstRet = new List<Modelo.Banco>();
            return lstRet;
        }
        public Modelo.Banco ObtenerBancoPorCodigo(int CodigoBanco)
        {
            List<Modelo.Banco> banks = ObtenerListaBanco();
            return new Modelo.Banco();
        }

        public List<Modelo.Pais> ObtenerListaPais(string NombrePais = "")
        {
            List<Modelo.Pais> lstPais = AD.ObtenerPais(0,NombrePais).OrderBy(x => x.Descripcion).ToList();
            return lstPais;
        }

        public List<Modelo.Ciudad> ObtenerListaCiudad(string NombreCiudad = "")
        {
            List<Modelo.Ciudad> lstCiudad = AD.ObtenerCiudad(0,0, NombreCiudad);
            return lstCiudad;
        }

        public Modelo.Ciudad ObtenerCiudadParaModificar(long pCod_Ciudad)
        {
            return AD.ObtenerCiudad(pCod_Ciudad, 0, "").FirstOrDefault();
        }

        public Modelo.Pais ObneterPaisPorCodigo(long pPais)
        {
            List<Modelo.Pais> lstPais = AD.ObtenerPais(pPais, "");
            return lstPais == null ? new Modelo.Pais() : lstPais.First();
        }

        public List<Modelo.Profesion> ObtenerListaProfesion(string NombreProfesion = "")
        {
            throw new NotImplementedException();
        }

        public Modelo.Profesion ObneterProfesionPorCodigo()
        {
            throw new NotImplementedException();
        }

        public List<Modelo.TipoEvento> ObtenerListaTipoEvento(string NombreTipoEvento = "")
        {
            throw new NotImplementedException();
        }

        public Modelo.TipoEvento ObneterTipoEventoPorCodigo()
        {
            throw new NotImplementedException();
        }

        public Modelo.Empresa ObtenerEmpresa(int CodigoEmpresa, long pSubdivision = 0)
        {
            if (CodigoEmpresa == 0)
                throw new InvalidCastException("Debe especificar el código de la empresa a buscar");

            return AD.ObtenerEmpresa(CodigoEmpresa,null, pSubdivision,false)[0];

        }

        public List<Modelo.Empresa> ObtenerListaEmpresasActivas()
        {
            return AD.ObtenerEmpresa(0, true,0,false);
        }

        public List<Modelo.Empresa> ObtenerListaEmpresasActivasLight()
        {
            return AD.ObtenerEmpresaLight(0, true);
        }

        public List<Modelo.Empresa> ObtenerListaEmpresas(long pTerritorio = 0)
        {
            return AD.ObtenerEmpresa(0,null,pTerritorio,false);
        }

        public List<Modelo.MedioDifusion> ObtenerListaMedioDifusion(long Codigo, string Descripcion)
        {
            //if (Codigo == 0 && Descripcion == string.Empty)
            //    throw new ArgumentNullException("Debe especificar al menos un parametro de búsqueda");

            return AD.ObtenerListaMediosDifusion(Codigo, Descripcion);

        }

        public List<Modelo.MedioDifusion> ObtenerMedioDifusionxBeneficio(long Codigo)
        {
            //if (Codigo == 0 && Descripcion == string.Empty)
            //    throw new ArgumentNullException("Debe especificar al menos un parametro de búsqueda");

            return AD.ObtenerMediosDifusionxBeneficio(Codigo);

        }

        public List<Modelo.MedioDifusion> ObtenerMedioDifusionxBeneficioVP(long Codigo)
        {
            //if (Codigo == 0 && Descripcion == string.Empty)
            //    throw new ArgumentNullException("Debe especificar al menos un parametro de búsqueda");

            return AD.ObtenerMediosDifusionxBeneficioVP(Codigo);

        }


        public List<Modelo.TipoEvento> ObtenerListaTipoEvento(long lCodigoEvento, string sDescripcion)
        {
            try
            {

                List<Modelo.TipoEvento> lstEvn = AD.ObtenerTipoEvento(lCodigoEvento, sDescripcion);
                return lstEvn;

            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Error obteniendo lista de eventos", ex);
            }
        }

        #region INSERTS

        public Modelo.Estatus InsertarEstatus(Modelo.Estatus estatusNuevo)
        {
            if (estatusNuevo == null)
                throw new InvalidCastException("Debe especificar el ESTATUS a ingresar");

            estatusNuevo.Codigo = AD.InsertarEstatus(estatusNuevo);
            return estatusNuevo;

        }
         
        public Modelo.Ramo InsertarRamo(Modelo.Ramo ramoNuevo)
        {
            if (ramoNuevo == null)
                throw new Exception("Debe especificar el RAMO a ingresar");

            ramoNuevo.Codigo = AD.InsertarRamo(ramoNuevo);
            return ramoNuevo;
        }

        public Modelo.TipoBeneficio InsertarTipoBeneficio(Modelo.TipoBeneficio tipoBNuevo)
        {
            if (tipoBNuevo == null)
                throw new Exception("Debe especificar el TIPO DE BENEFICIO a ingresar");

            tipoBNuevo.Codigo = AD.InsertarTipoBeneficio(tipoBNuevo);
            return tipoBNuevo;
        }

        public Modelo.TipoCategoria InsertarTipoCategoria(Modelo.TipoCategoria tipoCatNuevo)
        {
            if (tipoCatNuevo == null)
                throw new Exception("Debe especificar el TIPO DE BENEFICIO a ingresar");

            tipoCatNuevo.Codigo = AD.InsertarTipoCategoria(tipoCatNuevo);
            return tipoCatNuevo;
        }

        public Modelo.Profesion InsertarProfesion(Modelo.Profesion profesionNuevo)
        {
            if (profesionNuevo == null)
                throw new Exception("Debe especificar la Profesion a ingresar");

            profesionNuevo.Codigo = AD.InsertarProfesion(profesionNuevo);
            return profesionNuevo;
        }

        public Modelo.Ciudad InsertarCiudad(Modelo.Ciudad ciudadNuevo, int codigoEstado)
        {
            if (ciudadNuevo == null)
                throw new Exception("Debe especificar la Ciudad a ingresar");

            ciudadNuevo.Codigo = AD.InsertarCiudad(ciudadNuevo, codigoEstado);
            return ciudadNuevo;
        }

        public Modelo.Marca InsertarMarca(Modelo.Marca marcaNuevo, int idDistribuido)
        {
            if (marcaNuevo == null)
                throw new Exception("Debe especificar la Marca a ingresar");

            marcaNuevo.Codigo = AD.InsertarMarca(marcaNuevo, idDistribuido);
            return marcaNuevo;
        }

        public Modelo.TipoEvento InsertarTipoEvento(Modelo.TipoEvento tipoEvNuevo)
        {
            if (tipoEvNuevo == null)
                throw new Exception("Debe especificar el TIPO DE EVENTO a ingresar");

            tipoEvNuevo.Codigo = AD.InsertarTipoEvento(tipoEvNuevo);
            return tipoEvNuevo;


        }

        public long InsertarTipoRamo(int cRamo, String pDescripcion)
        {
            long codigo = new long();

            if (pDescripcion == null)
                throw new Exception("Debe especificar el TIPO DE EVENTO a ingresar");

            codigo = AD.InsertarTipoRamo(cRamo, pDescripcion);

            return codigo; 

        } 

        public Modelo.Empresa InsertarEmpresa(Modelo.Empresa empresa)
        {
            if (empresa == null)
                throw new ArgumentNullException("Debe especificar los datos de la EMPRESA");

            empresa.Codigo = AD.InsertarEmpresa(empresa);

            return empresa;

        }

        public Modelo.MedioDifusion InsertarMedioDifusion(Modelo.MedioDifusion medioDif)
        {
            if (medioDif != null)
            {
                //medioDif.Contenido = InsertarContenido(medioDif.Contenido);
                medioDif.Codigo = AD.InsertarMeDifusion(medioDif);
            }
            return medioDif;
        }

        public Modelo.Sucursal InsertarSucursal(Modelo.Sucursal sucursal, long codEmpresa)
        {
            if (sucursal == null && codEmpresa == 0)
                throw new ArgumentNullException("Debe especificar los datos de la SUCURSAL");

            sucursal.Codigo = int.Parse(AD.InsertarSucursal(sucursal, codEmpresa).ToString());

            return sucursal;
        }

        public Modelo.Empresa ActualizarEmpresa(Modelo.Empresa pEmpresa)
        {
            if (pEmpresa == null)
                throw new ArgumentNullException("Debe especificar los datos de la SUCURSAL");
            pEmpresa.Codigo = AD.ActualizarEmpresa(pEmpresa);
            return pEmpresa;
        }

        public Modelo.Estatus ActualizarEstatus(Modelo.Estatus pEstatus)
        {
            if (pEstatus == null)
                throw new ArgumentNullException("Debe especificar los datos del estatus");
            pEstatus.Codigo = AD.ActualizarEstatus(pEstatus);
            return pEstatus;
        }

        public Modelo.Ciudad ActualizarCiudad(Modelo.Ciudad pCiudad, int codEstado)
        {
            if (pCiudad == null)
                throw new ArgumentNullException("Debe especificar los datos de la ciudad");
            pCiudad.Codigo = AD.ActualizarCiudad(pCiudad, codEstado);
            return pCiudad;
        }

        public Modelo.Marca ActualizarMarca(Modelo.Marca pMarca, int IdDistribuidorxMarca)
        {
            if (pMarca == null)
                throw new ArgumentNullException("Debe especificar los datos de la marca");
            pMarca.Codigo = AD.ActualizarMarca(pMarca, IdDistribuidorxMarca);
            return pMarca;
        }

        public Modelo.Rol ActualizarRol(Modelo.Rol pRol)
        {
            if (pRol == null)
                throw new ArgumentNullException("Debe especificar los datos de Rol");
            AD.ActualizarRol(pRol);

            return pRol;
        }


        public Modelo.Ramo ActualizarRamo(Modelo.Ramo pRamo)
        {
            if (pRamo == null)
                throw new ArgumentNullException("Debe especificar los datos de Ramo");
            pRamo.Codigo = AD.ActualizarRamo(pRamo);
            return pRamo;
        }

        public long ActualizarTipoRamo(int cRamo, String pDescripcion, int codIndex)
        {
            long codigo = new long();

            if (pDescripcion == null)
                throw new Exception("Debe especificar los datos de Tipo de Ramo");

            codigo = AD.ActualizarTipoRamo(cRamo, pDescripcion, codIndex);

            return codigo;

        } 

        public Modelo.Profesion ActualizarProfesion(Modelo.Profesion pProfesion)
        {
            if (pProfesion == null)
                throw new ArgumentNullException("Debe especificar los datos de la profesion");
            pProfesion.Codigo = AD.ActualizarProfesion(pProfesion);
            return pProfesion;
        }

        public Modelo.TipoBeneficio ActualizarTipoBeneficio(Modelo.TipoBeneficio pBeneficio)
        {
            if (pBeneficio == null)
                throw new ArgumentNullException("Debe especificar los datos del Tipo de Beneficio");
            pBeneficio.Codigo = AD.ActualizarTipoBeneficio(pBeneficio);
            return pBeneficio;
        }

        public Modelo.TipoEntrada ActualizarTipoEntrada(Modelo.TipoEntrada pTipoEntrada)
        {
            if (pTipoEntrada == null)
                throw new ArgumentNullException("Debe especificar los datos del Tipo de Beneficio");
            pTipoEntrada.Codigo = AD.ActualizarTipoEntrada(pTipoEntrada);
         
            return pTipoEntrada;
        }

        public Modelo.TipoEvento ActualizarTipoEvento(Modelo.TipoEvento pEvento)
        {
            if (pEvento == null)
                throw new ArgumentNullException("Debe especificar los datos del Tipo de Beneficio");
            pEvento.Codigo = AD.ActualizarTipoEvento(pEvento);
            return pEvento;
        }
        

        public Modelo.TipoCategoria ActualizarTipoCategoria(Modelo.TipoCategoria pCategoria)
        {
            if (pCategoria == null)
                throw new ArgumentNullException("Debe especificar los datos del Tipo de Beneficio");
            pCategoria.Codigo = AD.ActualizarTipoCategoria(pCategoria);
            return pCategoria;
        }
         public Modelo.TipoRol ActualizarTipoRol(Modelo.TipoRol pTipoRol)
        {
            if (pTipoRol == null)
                throw new ArgumentNullException("Debe especificar los datos del Tipo de Rol");
            pTipoRol.Codigo = AD.ActualizarTipoRol(pTipoRol);
            return pTipoRol; ;
        }
         //public Modelo.TipoEntrada ActualizarTipoEntrada(Modelo.TipoEntrada pTipoEntrada)
         //{
         //    if (pTipoEntrada == null)
         //        throw new ArgumentNullException("Debe especificar los datos del Tipo de Rol");
         //    pTipoEntrada.Codigo = AD.ActualizarTipoEntrada(pTipoEntrada);
         //    return pTipoEntrada; ;
         //}
        public Modelo.Sucursal ObtenerSucursal(int codSucursal)
        {
            if (codSucursal == 0)
                throw new InvalidCastException("Debe especificar el código de la sucursal a buscar");

            return AD.ObtenerSucursal(codSucursal)[0];
        }

        public Modelo.Sucursal ActualizarSucursal(Modelo.Sucursal pSucursal)
        {
            if (pSucursal == null)
                throw new ArgumentNullException("Debe especificar los datos de la SUCURSAL");

            pSucursal.Codigo = AD.ActualizarSucursal(pSucursal);

            return pSucursal;
        }
        #endregion
        
    }
}
