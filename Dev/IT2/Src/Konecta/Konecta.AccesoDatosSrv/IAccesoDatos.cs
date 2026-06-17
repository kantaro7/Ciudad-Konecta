using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace Konecta.AccesoDatosSrv
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public partial interface IAccesoDatos
    {

        #region Konectado

        [OperationContract]
        Konectado ObtenerKonectado(long pCodKonectado, string pNumeroDocumento, string pCorreo);

        [OperationContract]
        void ActualizarBeneficioKonectado(int pCodKonectado, Modelo.BeneficioKonectado pBeneficioKonectado);

        [OperationContract]
        List<Modelo.BeneficioKonectado> ObtenerBeneficiosKonectado(long pCodKonectado, int pCodEmpresa, int pCodigoMedioDifusion);

        [OperationContract]
        List<Modelo.BeneficioKonectado> ObtenerBeneficiosKonectadoSinMedio(long pCodKonectado, int pCodEmpresa);

        [OperationContract]
        void ActualizarEstatusBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado);

        [OperationContract]
        void ActualizarBeneficioAplicadoKonectado(Modelo.BeneficioKonectado pBeneficioKonectado);
        [OperationContract]
        List<InformacionVenta> ObtenerDatosCompraBeneficio(long pCodigoBeneficio);
        [OperationContract]
        long InsertarItemCarritoCompra(InformacionVenta pVenta, long pCodKonectado);
        [OperationContract]
        void ActualizarItemCarritoCompra(InformacionVenta pVenta, long pCodKonectado);
        [OperationContract]
        void EliminarItemCarritoCompra(InformacionVenta pVenta, long pCodKonectado);
        [OperationContract]
        List<Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodKonectado, long pCodDetalleCompra, int pEstatusTickets);

        [OperationContract]
        List<string> ObtenerVouchersCompraKonectadoxBeneficio(long pCodKonectado, long pCodBeneficio, long pTipoEntrada);

        [OperationContract]
        List<Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodKonectado, int pTipoBeneficio = 0);
        [OperationContract]
        Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectado(long pCodKonectado);

        [OperationContract]
        Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectadoTemporal(long pCodKonectado);

        [OperationContract]
        bool ValidarRespuestaSecretaKonectado(long pCodKonectado, int pCodPregunta, string pValorRespuesta);

        [OperationContract]
        string InsertarKonectadoTemporal(Konectado pKonectado);

        [OperationContract]
        void ActivarKonectadoTemporal(string pTokenUsuarioTmp);

        [OperationContract]
        long InsertarKonectado(Modelo.Konectado pKonectado);

        [OperationContract]
        void InsertarCodigoVerificacion(long pCodKonectado, Modelo.SeguridadKonectado pSeguridad);

        [OperationContract]
        void ActualizarContraseniaKonectado(Modelo.Konectado pKonectado);

        [OperationContract]
        List<Pais> ObtenerUbicacionesDisponibles();

        [OperationContract]
        List<CodigoDescripcion> obtenerTerritorio(int pTerritorioID, bool pIndActivos);

        [OperationContract]
        List<CodigoDescripcion> ObtenerPreguntasSecretas();

        [OperationContract]
        bool ActualizarPreguntaRespuestaKonectado(Modelo.Konectado pKonectado);

        [OperationContract]
        void ActualizarKonectado(Modelo.Konectado pKonectado);


        [OperationContract]
        long GuardarTransaccionInstaPago(long pCodKonectado, InstaPagoRS pTransaccion);
        [OperationContract]
        string ObtenerVaucherInstaPago(string pTokenKonectado);


        #endregion Konectado



        #region Reglas
        [OperationContract]
        long InsertarRegla(Modelo.Regla pRegla);

        [OperationContract]
        Konecta.Modelo.Regla ObtenerRegla(long pCodRegla);

        [OperationContract]
        List<Konecta.Modelo.Filtro> ObtenerFiltrosRegla(long pCodRegla);


        #endregion



        #region Beneficios




        [OperationContract]
        List<Beneficio> ObtenerBeneficio(long pCodBeneficio, long pCodEstatus, long pCodEmpresa, long pCodTipoBeneficio, long pTerritorio);
       
        [OperationContract]
        List<Beneficio> ObtenerBeneficioUltimoMesEmpresa(long pCodEmpresa);

        [OperationContract]
        List<Modelo.Konectado> ObtenerKonectadosBeneficio(long pCodBeneficio);

        [OperationContract]
        List<Modelo.Konectado> ObtenerPersonasxFiltro(string pCodCategoria, string pIdRamo, string pIdMarca, int pPeriodoTiempo);

        [OperationContract]
        string ConvertidorKonectaCodigo(Konectado var);

        [OperationContract]
        DataSet DataSetCodigosXML(List<string> codigos, bool barra);

        [OperationContract]
        DataSet[] DataSetVentasXML(List<InformacionVenta> ventas);

        [OperationContract]
        long InsertarBeneficioCompleto(Beneficio pBeneficio, List<string> plstCodigosBarra, List<Konectado> listKonectado);

        [OperationContract]
        long InsertarBeneficio(Beneficio pBeneficio, List<string> plstCodigosBarra, List<Konectado> listKonectado);

        [OperationContract]
        void ActualizarBeneficio(Beneficio pBeneficio, int pCantidadBeneficiosAdicionales);

        [OperationContract]
        void ActualizarBeneficioActivoKonecta(Beneficio pBeneficio);

        [OperationContract]
        void CancelarBeneficio(long pCodBeneficio, long pCodOperador);

        [OperationContract]
        void InsertarMedioDifusionBeneficio(long pCodBeneficio, long pCodMedioDifusion, long pCodContenido);

        [OperationContract]
        long InsertarBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado, long pCodBeneficio, List<string> pCodigos);

        [OperationContract]
        long InsertarDatosVentaBeneficio(InformacionVenta pVenta, long pBeneficio);

        [OperationContract]
        void InsertarTicketVentaBeneficio(string pCodigoTicket, long CodBeneficio, long CodTipoEntrada);

        [OperationContract]
        List<ConfiguracionVentaBeneficio> ListarConfiguracionVentaPorBeneficio(int pCodBeneficio);

        [OperationContract]
        List<Beneficio> BuscarBeneficio(string pDescripcionBeneficio, long pCodEstatus, long pCodEmpresa, long pCodTipoBeneficio, long pSubDivision);


        [OperationContract]
        void ActualizarBeneficioKonectadoPostAsignacion(long pCodigoKonectado, long pCodBeneficioKonectado);

        [OperationContract]
        Modelo.BeneficioKonectado ObtenerBeneficiosKonectadoxAsignar(long pCodBeneficio);

        

        

        

        [OperationContract]
        List<Modelo.TipoEntrada> ListarTipoEntrada();

        

        [OperationContract]
        int EliminarMedio(int CodigoMedio, int CodBeneficio);


        //[OperationContract]
        //Modelo.MedioDifusion ObtenerMediosDifusionxBeneficioFirstOrDefault(long pCodBeneficio);


        #endregion Beneficios

        #region SolicitudBeneficio
        [OperationContract]
        void AprobarSolicitud(long pSolicitud);

        [OperationContract]
        void RechazarSolicitud(long pSolicitud, string pComentario);

        [OperationContract]
        void InsertarVentaSolicitudBeneficio(InformacionVenta pVenta, long pSolicitud);

        [OperationContract]
        void InsertarTicketSolicitudVentaBeneficio(string pCodigoTicket, long CodBeneficio);

        
        [OperationContract]
        void InsertarSolicitudBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado, long codigoSolicitud, List<string> codigos, int pTipo);

        [OperationContract]
        long InsertarSolicitudBeneficio(Modelo.SolicitudBeneficio pSolicitud, List<string> codigos, List<Konectado> konectados);

        [OperationContract]
        void ActualizarSolicitudBeneficio(Modelo.SolicitudBeneficio pSolicitud);

        
        [OperationContract]
        List<Modelo.Konectado> ObtenerKonectadoSolicitudBeneficio(long pCodigoProducto, long pCodigoPatron, int pCodigoPeriodo);

        

        [OperationContract]
        List<Modelo.Konectado> ObtenerPoblacionSolicitudBeneficio(long pCodSolicitudBeneficio);

        [OperationContract]
        List<Modelo.SolicitudBeneficio> ObtenerSolicitudBeneficio(long pCodSolicitudBeneficio, long pCodEmpresa, string pTitulo, long pCodEstatus, long pCodTipoBeneficio);


        #endregion SolicitudBeneficio

        #region eventos

        [OperationContract]
        long InsertarEventoKonectado(Modelo.Evento pEventoKonectado, long pCodKonectado, long pIdSubDivisionKonectado);


        [OperationContract]
        List<Modelo.Evento> ObtenerEventosKonectado(long pCodKonectado);

        #endregion eventos

        #region Contenido
        [OperationContract]
        long InsertarImagen(byte[] pImagen);

        [OperationContract]
        List<Modelo.Contenido> ObtenerContenido(long pCodContenido);

        [OperationContract]
        Modelo.Contenido ObtenerContenidoBeneficio(long pCodBeneficio, long pCodMedioDifusion);

        [OperationContract]
        long InsertarContenido(Modelo.Contenido pContenido);

        [OperationContract]
        void ActualizarContenido(Modelo.Contenido pContenido);
        
        #endregion Contenido

        #region Operador

        [OperationContract]
        Modelo.Usuario ObtenerOperador(long pCodOperador, string pNombreUsuario, string pCorreo, string pCedula);

        [OperationContract]
        long InsertarOperador(Modelo.Usuario pOperador);

        [OperationContract]
        bool ActualizarContraseniaOperador(Modelo.Usuario pUser, string pPasswordNew);

        #endregion Operador

        #region Socio
        [OperationContract]
        Modelo.Usuario ObtenerSocio(long pCodigoSocio, string pCorreo, string pUsuario, string pCedula);

        [OperationContract]
        long InsertarSocio(Modelo.Usuario pSocio, int pTerritorio);
        #endregion

        #region Diccionarios

        [OperationContract]
        List<Konecta.Modelo.DiccionarioProducto> ObtenerDiccionarioProducto(int pCodDiccionarioProducto, int pCodEmpresa, bool? pRelacionado);

        [OperationContract]
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioCategoria(int pCodDiccionarioCategoria, int pCodEmpresa, bool? pRelacionado);


        [OperationContract]
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioMarca(int pCodDiccionarioMarca, int pCodEmpresa, bool? pRelacionado);

        [OperationContract]
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioCiudad(int pCodDiccionarioCiudad, int pCodEmpresa, bool? pRelacionado);

        [OperationContract]
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioPais(int pCodDiccionarioPais, int pCodEmpresa, bool? pRelacionado);

        [OperationContract]
        List<Modelo.Configuracion> ObtenerDiccionario();

        [OperationContract]
        void ActualizarDiccionarioCategoria(List<Modelo.Diccionario> pListaDiccionarioCategoria);

        [OperationContract]
        void ActualizarDiccionarioMarca(List<Modelo.Diccionario> pListaDiccionarioMarca);

        [OperationContract]
        void ActualizarDiccionarioProductos(List<Modelo.Diccionario> pListaDiccionarioProductos);

        [OperationContract]
        void ActualizarDiccionarioCiudades(List<Modelo.Diccionario> pListaDiccionarioCiudades);

        [OperationContract]
        void ActualizarDiccionarioPaises(List<Modelo.Diccionario> pListaDiccionarioPaises);

        #endregion Diccionarios

        #region Maestros
        [OperationContract]
        List<DivisionTerritorial> ObtenerDivisionesTerritoriales(long pCodigoPais);
        [OperationContract]
        List<DivisionTerritorial> ObtDivTerritorialesConSubdiv(long pCodigoPais);
        [OperationContract]
        List<SubDivisionTerritorial> ObtenerSubDivisionesTerritoriales(long pCodigoSubDivision, long pCodigoDivision);
        [OperationContract]
        List<SubDivisionTerritorial> ObtenerSubDivisionesTxTerritorio(int pId, int pTerritorio);
        [OperationContract]
        void ActualizarSubDivision(SubDivisionTerritorial pSubDivision);
        [OperationContract]
        long InsertarSubDivision(SubDivisionTerritorial pSubDivision);
        [OperationContract]
        long GuardarSubDivisionXKonecta(SubDivisionTerritorial pSubDivision);
        [OperationContract]
        List<SubDivisionTerritorial> ObtnenerSubdivicionesKonectadasxEmpresa(long pEmpresa, long pIdDiv);
        [OperationContract]
        DataSet ObtenerDataMaestro(string NombreTabla);

        [OperationContract]
        long EliminarFilaMaestro(string pNombreTabla, string nColumna, int Codigo);

        
        [OperationContract]
        //List<T> ObtenerMaestro<T>(long Codigo, string Descripcion) where T : class, new();
        List<Modelo.Estatus> ObtenerEstatus(long pCodEstatus, string pDesEstatus);

        [OperationContract]
        List<String> ObtenerNombresMaestros();
        [OperationContract]
        long ActualizarTipoEntrada(Modelo.TipoEntrada pTipoEntrada);
        [OperationContract]
        List<Modelo.TipoBeneficio> ObtenerTipoBeneficio(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Konecta.Modelo.Producto> ObtenerProducto(int pCodProducto, string pDesProducto, string pReferencia, int pCodCategoria, long pCodMarca);

        [OperationContract]
        List<Konecta.Modelo.Categoria> ObtenerCategoria(int pCodCategoria, string pDesCategoria, int pCodCategoriaPadre, bool? pHoja);

        [OperationContract]
        //Konecta.Modelo.Empresa ObtenerEmpresa(int Cod_Empresa);
        List<Konecta.Modelo.Empresa> ObtenerEmpresa(int pCodEmpresa, bool? pIndActiva, long pTerritorio, bool pDetalles);

        [OperationContract]
        List<Konecta.Modelo.Empresa> ObtenerEmpresaLight(int pCodEmpresa, bool? pIndActiva);

        [OperationContract]
        List<Modelo.PerfilAliado> ObtenerPerfilAliado(long codigoAliado);
        [OperationContract]
        List<Rol> ObtenerRoles(long pUsuario);

        [OperationContract]
        long InsertarPerfilAliado(Modelo.PerfilAliado pPerfil);

        [OperationContract]
        List<Modelo.PerfilAliado> ObtenerServicios(long TipoID, long pTerritorio);

        [OperationContract]
        long InsertarServicio(Modelo.PerfilAliado pServicio);

        [OperationContract]
        long AcutalizarServicio(Modelo.PerfilAliado pServicio);

        [OperationContract]
        long InsertarTipoServicio(Modelo.TipoServicio pServicio);
        //SEGURIDAD OPERADOR
        [OperationContract]
        List<Modelo.Acciones> ObtenerAccion(long pCodigo, string pDescripcion);

        //SEGURIDAD OPERADOR
        [OperationContract]
        List<Modelo.Rol> ObtenerRol(long pCodigo, string pDescripcion);

        //SEGURIDAD OPERADOR           
        [OperationContract]
        List<Modelo.Acciones> ObtenerAccionesRol(long pCodRol);

        [OperationContract]
        List<Modelo.Marca> ObtenerMarca(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Modelo.CategoriaBeneficio> ObtenerCategoriasBeneficio();

        [OperationContract]
        List<Modelo.MedioDifusion> ObtenerMediosDifusionxBeneficio(long pCodBeneficio);

        [OperationContract]
        List<Modelo.MedioDifusion> ObtenerMediosDifusionxBeneficioVP(long pCodBeneficio);

        [OperationContract]
        List<Modelo.MedioDifusion> ObtenerListaMediosDifusion(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Modelo.Ramo> ObtenerListaRamo(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Modelo.Profesion> ObtenerProfesion(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Modelo.Pais> ObtenerPais(long pCodigo, string pDescripcion);
        [OperationContract]
        List<Modelo.Pais> ObtenerPaises(long pCodigo, string pDescripcion);

        [OperationContract]
        List<Modelo.Ciudad> ObtenerCiudad(long pCod_Ciudad, long pCod_Estado, string pDes_Ciudad);

        [OperationContract]
        List<Modelo.TipoEvento> ObtenerTipoEvento(long pCodigo, string pDescripcion);

        [OperationContract]
        long InsertarMeDifusion(Modelo.MedioDifusion pMedio);

        [OperationContract]
        long InsertarTipoBeneficio(Modelo.TipoBeneficio pBeneficio);

        [OperationContract]
        long InsertarTipoCategoria(Modelo.TipoCategoria pCategoria);

        [OperationContract]
        long InsertarProfesion(Modelo.Profesion pProfesion);

        [OperationContract]
        long InsertarRamo(Modelo.Ramo pRamo);

        [OperationContract]
        long InsertarEstatus(Modelo.Estatus pEstatus);

        [OperationContract]
        long InsertarCiudad(Modelo.Ciudad pCiudad, int cEstado);

        [OperationContract]
        long InsertarMarca(Modelo.Marca pMarca, int idDistribuido);

        [OperationContract]
        long InsertarTipoRamo(int cRamo, String pDescripcion); 

        [OperationContract]
        long InsertarRol(Modelo.Rol pRol);

        [OperationContract]
        long InsertarTipoEvento(Modelo.TipoEvento pTipoEvento);

        [OperationContract]
        long InsertarTipoRol(Modelo.TipoRol pTipoRol);

        [OperationContract]
        long InsertarEmpresa(Modelo.Empresa pEmpresa);

        [OperationContract]
        long InsertarTipoEntrada(Modelo.TipoEntrada pTipoEntrada);

        [OperationContract]
        long InsertarAccion(Modelo.Acciones pAccion);

        [OperationContract]
        long InsertarReporteOLAP(Modelo.ReporteOLAP pReporteNuevo);

        [OperationContract]
        long EditarReporteOLAP(Modelo.ReporteOLAP pReporteActualizar);

        [OperationContract]
        long EliminarReporteOLAP(Modelo.ReporteOLAP pReporteEliminar);

        [OperationContract]
        List<Modelo.ReporteOLAP> ObtenerListaReporteOLAP(int CodUsuario);

        [OperationContract]
        int InsertarSucursal(Modelo.Sucursal pSucursal, long CodEmpresa);

        [OperationContract]
        List<Modelo.Sucursal> ObtenerSucursal(int codSucursal);

        [OperationContract]
        int ActualizarSucursal(Modelo.Sucursal pSucursal);

        [OperationContract]
        long ActualizarEmpresa(Modelo.Empresa pEmpresa);

        [OperationContract]
        long ActualizarEstatus(Modelo.Estatus pEstatus);

        [OperationContract]
        long ActualizarProfesion(Modelo.Profesion pProfesion);

        [OperationContract]
        long ActualizarTipoBeneficio(Modelo.TipoBeneficio pBeneficio);

        [OperationContract]
        long ActualizarTipoCategoria(Modelo.TipoCategoria pCategoria);

        [OperationContract]
        long ActualizarTipoEvento(Modelo.TipoEvento pEvento);

        [OperationContract]
        long ActualizarRamo(Modelo.Ramo pRamo);
        [OperationContract]
        long ActualizarTipoRamo(int cRamo, String pDescripcion, int codIndex);

        [OperationContract]
        long ActualizarCiudad(Modelo.Ciudad pCiudad, int codEstado);

        [OperationContract]
        long ActualizarMarca(Modelo.Marca pMarca, int IdDistribuidorxMarca);
        [OperationContract]
        long ActualizarTipoRol(Modelo.TipoRol pTipoRol);
        //[OperationContract]
        //long ActualizarTipoEntrada(Modelo.TipoRol pTipoEntrada);


        #endregion Maestros


        #region Seguridad
        [OperationContract]
        Modelo.Usuario LoginUsuario(string pUsuario, string pClave);

        [OperationContract]
        Modelo.Rol ObtenerRolOperadorEmpresa(long pCodOperador, long pCodEmpresa);

        [OperationContract]
        void InsertarRolesOperador(long pCodOperador, long pCodEmpresa, List<Modelo.Rol> pRoles);

        //[OperationContract]
        //long InsertarRolUsuarioCompania (long Cod_Operador, Modelo.Rol Rol);

        [OperationContract]
        void EliminarRolUsuarioCompania(long pCodOperador, long pCodEmpresa, Modelo.Rol pRol);

        [OperationContract]
        void ActualizarRol(Modelo.Rol pRol);

        [OperationContract]
        long InsertarAccionRol(long pCodAccion, long pCodRol);

        [OperationContract]
        string ObtenerCodigoVerificacion(long pCodKonectado);

        [OperationContract]
        int VerificarNumeroVersion(long NumeroVersion);

        #endregion Seguridad

        #region patrones de consumo
        [OperationContract]
        DataSet ObtenerPatronesConsumoxProducto(DateTime pFechaInicio, DateTime pFechaFin, long pCodProducto, int pPeriodo);

        [OperationContract]
        DataSet ObtenerProductosMarcasDistribuidoras(int pIdMarcaDistribuidora);

        [OperationContract]
        DataSet ObtenerMarcasxDistribuidor(int pIdMarcaDistribuidora);

        [OperationContract]
        DataSet ObtenerDetalleCategorias(int pCodcategoria, int pPeriodo, int pIdproducto, int pIdpatron);

        [OperationContract]
        DataSet ObtenerClienteMicrosegmentacion(string pCodCategorias);

        [OperationContract]
        DataSet ObtenerPatrones(int pPeriodo, int pTop);

        [OperationContract]
        DataSet ObtenerPatronesDetalleCategoria(int pCodcategoria, int pPeriodo, int pIdpatron);

        #endregion

        
        #region Correo
        [OperationContract]
        void EnviarCorreo(string pDestinatario, string pAsunto, string pContenidoHTML);
        #endregion Correo

        [OperationContract]
        long EliminarPerfilEmpresa(int pCodEmpresa);

        [OperationContract]
        long EliminarSucursal(int pCodSuc);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca1Semana(int pCodigoMarca, string pFechaSemana, string pValorMedido);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca2Semanas(int pCodigoMarca, string pFechaSemana1, string pFechaSemana2, string pValorMedido);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca1Mes(int pCodigoMarca, string pFechaMes, string pValorMedido);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio1Semana(int pCodigoSocio, string pFechaSemana, string pValorMedido);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio2Semanas(int pCodigoSocio, string pFechaSemana1, string pFechaSemana2, string pValorMedido);

        [OperationContract]
        List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio1Mes(int pCodigoSocio, string pFechaMes, string pValorMedido);

        [OperationContract]
        void ActualizarImagen(long pCodigo, byte[] pImagenbyte);

        [OperationContract]
        long ActualizarPerfilAliado(Modelo.Empresa pEmpresa);

        [OperationContract]
         List<Modelo.Sucursal> VerificarSucPerfilAliado(int pCodEmpresa, List<Modelo.Sucursal> ListSucursal);
        #region Territorio
        [OperationContract]
        List<Territorio> ObtenerTerritorios(int pTerritorio);
        [OperationContract]
        int InsertarTerritorio(Territorio pTerritorio);
        [OperationContract]
        void ActualizarTerritorio(Territorio pTerritorio);
        #endregion

    }



    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class CompositeType
    {
        //bool boolValue = true;
        //string stringValue = "Hello ";

        //[DataMember]
        //public bool BoolValue
        //{
        //    get { return boolValue; }
        //    set { boolValue = value; }
        //}

        //[DataMember]
        //public string StringValue
        //{
        //    get { return stringValue; }
        //    set { stringValue = value; }
        //}
    }
}
