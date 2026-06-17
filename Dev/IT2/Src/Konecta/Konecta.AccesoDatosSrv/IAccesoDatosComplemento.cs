using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;

namespace Konecta.AccesoDatosSrv
{
    public partial interface IAccesoDatos
    {
        #region Konexiones

        [OperationContract]
        List<Modelo.Konexiones> ObtenerKonexionesEnviadas(Modelo.Konectado pKonSolicita, Modelo.Konexiones.EstatusKonexionFiltro pFiltroKonexiones);

        [OperationContract]
        Modelo.Konexiones InsertarKonexion(Modelo.Konectado pKonectadoEnvia, Modelo.Konexiones pKonexionNueva);

        [OperationContract]
        bool ActualizarEstatusKonexion(Modelo.Konexiones pKonexionEditar, Modelo.Konexiones.EstatusKonexionFiltro pEstatusNuevo);

        #endregion

        //[OperationContract]
        //List<Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long CodigoTipoBeneficio);

        [OperationContract]
        List<Modelo.Beneficio> ObtenerBeneficiosKonectadoSucursal(long pKnKonectado, int pSucConsulta);

        [OperationContract]
        //List<Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long Cod_TipoBeneficio, long Cod_MedioDifusion);
        List<Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long pCodTipoBeneficio, long pCodMedioDifusion, long pCodKonectado);

        [OperationContract]
        List<Modelo.Beneficio> ObtenerBeneficiosAliado(long pCodAliado, long pCodTipoBeneficio, int pMedioDifusion, long pCodKonectado);

        [OperationContract]
        List<Modelo.PublicidadAliado> ObtenerPublicidadAliado(long pCodEmpresa, long pIdTerritorio);

        [OperationContract]
        void ActualizarEstatusPublicidadAliado(long pCodEmpresa, bool pMostrarPublicidad);

        [OperationContract]
        bool InicializarVentaBeneficio(List<Modelo.InformacionVenta> pListCompra, long pCodKonectado, long pCodDetalleCompra, bool pFromCarrito);
        [OperationContract]
        long InsertarDetalleCompra(string ptokenCompra, long pCodKonectado, int pCantidadElementos, decimal pMontoCompra);
        [OperationContract]
        long ObtenerDetalleCompraxToken(string pToken, bool pValidarFecha);
        [OperationContract]
        void FinalizarCompraBeneficio(string ptoken, string pVoucherCompra);
        [OperationContract]
        void CancelarCompraBeneficio(string ptoken, long pCodKonectado);
        [OperationContract]
        List<Modelo.TokenCompra> ObtenerComprasPendientes();
        [OperationContract]
        void InsertarTokenGCMUsuario(long pCodKonectado, string pTokenGCM);
        [OperationContract]
        List<Modelo.Beneficio> ObtenerBeneficiosActivosDelKonectado(long pCodKonectado, long pCodEmpresa);

        [OperationContract]
        List<Modelo.Beneficio> ObtenerBeneficiosFavoritos(long pCodKonectado, long pCodEmpresa);

        /// <summary>
        /// Obtiene un objeto del tip Beneficio a partir del codigo de un contenido (Interface)
        /// </summary>
        /// <param name="pContent">Objteto contenido desde el cual se buscará</param>
        /// <returns>Objeto Modelo.Beneficio</returns>
        [OperationContract]
        Modelo.Beneficio ObtenerBeneficioDesdeContenido(Modelo.Contenido pContent);

        [OperationContract]
        bool InsertarBeneficioFavorito(Modelo.Beneficio pBenef, Modelo.Konectado pKon, Modelo.MedioDifusion pMedioDifusion);

        [OperationContract]
        bool EliminarBeneficioFavorito(long pBenef, long pKon, bool pSumarDisponibilidad);

        [OperationContract]
        
        Modelo.Imagen ObtenerImagen(long pCodImagen);

        [OperationContract]
        Modelo.Imagen ObtenerImagenbyArray(long pCodImagen);

        [OperationContract]
        long InsertarSolicitudConsultoria(Modelo.SolicitudConsultoria pSolicitud);

        [OperationContract]
        void ActualizarSolicitudConsultoria(Modelo.SolicitudConsultoria pSolicitud);

        [OperationContract]
        List<Modelo.SolicitudConsultoria> ObtenerSolicitudConsultoria(long pCodSolicitudConsultoria, long pCodEmpresa, long pCodOperador, long pCodEstatus);

        [OperationContract]
        List<Modelo.Sucursal> ObtenerSucursalesEmpresa(int pCodEmpresa);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax1Semana(int pCodMarca, string pValorMedido, string pfecha);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax2Semanas(int pCodMarca, string pValor, string pSemana1, string pSemana2);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax1Mes(int pCodMarca, string pValor, string pMes);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax1Semana(int pCodEmpresa, string pValor, string pSemana);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax2Semanas(int pCodEmpresa, string pValor, string pSemana1, string pSemana2);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax1Mes(int pCodEmpresa, string pValor, string pMes);

        [OperationContract]
        List<Modelo.BeneficioKonectado> ObtenerBeneficioKonectadoFavorito(long pCodKonectado);

        [OperationContract]
        List<Modelo.Konectado> ObtenerPersonasSeleccionadas_MDX(string pConsulta);
        
        [OperationContract]
        List <long> ObtenerCodigosBeneficiosActivosKonecta(long pCodTipoBeneficio, long pCodKonectado);

        [OperationContract]
        List<Modelo.Reportes> ObtenerListaReportes();

        [OperationContract]
        List<Modelo.Reportes> ObtenerPath(string nombre);

 

    }
}