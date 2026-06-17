using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace KonectaMobileService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IServiceKonecta
    {
        #region Login
        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "VerificarExistenciaKonectado",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        Konectado.Resumen VerificarExistenciaKonectado(string pCorreo);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "LoginKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        Konecta.Modelo.Konectado LoginKonectado(string Email, string Contrasenia, string pTokenOauth, int pIdSocial, string pKey);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "UsuarioKonecta",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        Konecta.Modelo.Konectado UsuarioKonecta(long Codigo);

        //Metodos de JUAN
        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "VerificarKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        long VerificarKonectado(string Cedula);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "ObtenerPreguntaAleatoriaKonectado",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        CodigoDescripcion ObtenerPreguntaAleatoriaKonectado(string pCorreo);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "VerificarRespuestaSecreta",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        string VerificarRespuestaSecreta(string pCorreo, int pCodPregunta, string pValorRespuesta);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ReestablecerContrasenia",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ReestablecerContrasenia(string Email);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "GenerarBeneficioVP",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool GenerarBeneficioVP(string CodigoBeneficio, string Cedula);

        //metodos para las imagenes
        [OperationContract]
        [WebGet(UriTemplate = "ObtenerImagen/{codigo}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Bare)]
        Stream ObtenerImagen(string codigo);

        

        //[OperationContract]
        //[WebGet(UriTemplate = "ProbarImagen/{nombreArchivo}",
        //        ResponseFormat = WebMessageFormat.Json,
        //        BodyStyle = WebMessageBodyStyle.Bare)]
        //Stream ProbarImagen(string nombrearchivo);


        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "RegistrarKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        string RegistrarKonectado(string correo, string contrasenia, string fechaNacimiento, string nombre, string apellido, string numerotelefonico, string cedula);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "RegistroKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        string RegistroKonectado(string correo, string contrasenia, string nombre, string apellido, int pCodCiudad, int pIdSocial, string pTokenOauth);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "CompletarPerfilKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        Konectado CompletarPerfilKonectado(string pCorreo, string pNumeroDocumento, long pFechaNacimiento, char pSexo, string pTelefono, int pCodCiudad, List<CodigoDescripcion> pRespuestas);

        //[OperationContract]
        //[WebGet(UriTemplate = "ActivarKonectado/{pTokenTmp}",
        //ResponseFormat = WebMessageFormat.Json,
        //BodyStyle = WebMessageBodyStyle.Wrapped)]
        //string ActivarKonectado(String pTokenTmp);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ValidarCodigoVerificacion",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool ValidarCodigoVerificacion(long Cod_Konectado, string CodigoVerificacion);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "GeneraryEnviarCodigoVerificacion",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        string GeneraryEnviarCodigoVerificacion(string Correo, int TipoEvento);


        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "ActualizarDatosPersonalesKonectado",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ActualizarDatosPersonalesKonectado(long pCodKonectado, string pNombre, string pApellido, string pNumeroDocumento, long pFechaNacimiento, char pSexo);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "ActualizarDatosContactoKonectado",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ActualizarDatosContactoKonectado(long pCodKonectado, string pEmail, string pTelefono, long pTerritorio);
            
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ActualizarDatosUbicacionKonectado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ActualizarDatosUbicacionKonectado(long pCodKonectado, long pCodTerritorio);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "ActualizarDatosSeguridadKonectado",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ActualizarDatosSeguridadKonectado(long pCodKonectado, string pContraseniaActual, string pNuevaContrasenia, List<CodigoDescripcion> pRespuestas);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "RecuperarContrasenia",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool RecuperarContrasenia(string pCorreo, string pContraseniaNueva, string pTokenContrasenia);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //Konecta.Modelo.SeguridadKonectado ObtenerCamposxActualizar(long CodigoKonectado);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //void ActualizarDatosKonectado(string Konectado);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //bool CambiarContrasenia(string user, string ContraseniaNueva, string ContraseniaActual);

        #endregion

        #region Beneficios Nuevos

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerCodigosBeneficiosActivosNuevosKonecta",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<long> ObtenerCodigosBeneficiosActivosNuevosKonecta(long CodigoTipoBeneficio, long CodigoKonectado);

        [OperationContract]
        [WebInvoke(Method = "POST",
           UriTemplate = "ObtenerBeneficiosActivosNuevosKonecta",
           ResponseFormat = WebMessageFormat.Json,
           RequestFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Wrapped)]
        List <long> ObtenerBeneficiosActivosNuevosKonecta(long CodigoTipoBeneficio);
        #endregion

        #region Beneficios Pantalla Inicial

        [OperationContract]
        [WebInvoke(Method = "POST",
                           UriTemplate = "ObtenerPreguntasSecretas",
                           ResponseFormat = WebMessageFormat.Json,
                           RequestFormat = WebMessageFormat.Json,
                           BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<CodigoDescripcion> ObtenerPreguntasSecretas();

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficiosActivosKonecta",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long CodigoTipoBeneficio, long CodigoKonectado);

        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "ObtenerBeneficiosActivosKonectaOptimizados",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioMobile> ObtenerBeneficiosActivosKonectaOptimizados(long pCodigoTipoBeneficio, long pCodigoKonectado);

        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "ObtenerInformacionVentaBeneficio",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.InformacionVenta> ObtenerInformacionVentaBeneficio(long pCodBeneficio);

        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "ComprarBeneficios",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ComprarBeneficios(List<Konecta.Modelo.InformacionVenta> pListCompra, long pCodKonectado, bool fromCarrito = false);
        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "ReiniciarCompraBeneficios",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ReiniciarCompraBeneficios(List<Konecta.Modelo.InformacionVenta> pListCompra, long pCodKonectado, string pPreviousToken);
        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "CancelarCompraBeneficio",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        int CancelarCompraBeneficio(long pCodKonectado, string pTokenCompra);
        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "ObtenerVouchersCompraKonectadoxbeneficio",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<string> ObtenerVouchersCompraKonectadoxbeneficio(long pCodKonectado, long pCodBeneficio, long pCodTipoEntrada);

        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "VerificarComprasPendientes",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        string VerificarComprasPendientes();

        [OperationContract]
        [WebInvoke(Method = "POST",
                    UriTemplate = "FinalizarTransaccionCompraBeneficio",
                    ResponseFormat = WebMessageFormat.Json,
                    RequestFormat = WebMessageFormat.Json,
                    BodyStyle = WebMessageBodyStyle.Wrapped)]
        string FinalizarTransaccionCompraBeneficio(long pCodKonectado, string pTokenCompra);
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerItemsCarritoCompraKonectado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodigoKonectado, long pTipoBeneficio);

        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "InsertarItemCarritoCompraKonectado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        int InsertarItemCarritoCompraKonectado(Konecta.Modelo.InformacionVenta pVenta, long pCodKonectado);
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ActualizarItemCarritoCompraKonectado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        int ActualizarItemCarritoCompraKonectado(Konecta.Modelo.InformacionVenta pVenta, long pCodKonectado);
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerComprasKonectado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodKonectado, string pTokenCompra);


        #endregion

        #region Beneficios Perfil

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficiosActivosKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.Beneficio> ObtenerBeneficiosActivosKonectado(long CodigoKonectado, long CodigoTipoBeneficio);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "EliminarBeneficioFavorito",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool EliminarBeneficioFavorito(long codigoBeneficio, long codigoKonectado);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ActivarBeneficio",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        string ActivarBeneficio(long codigoBeneficio, long codigoKonectado);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficiosFavoritosKonectado",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.Beneficio> ObtenerBeneficiosFavoritosKonectado(long CodigoKonectado, long CodigoTipoBeneficio);
       
        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficiosFavoritosKonectadoOptimizados",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioMobile> ObtenerBeneficiosFavoritosKonectadoOptimizados(long pCodigoKonectado, long pCodigoTipoBeneficio);
        
        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerActividadMisKonexiones",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.Konectado> ObtenerActividadMisKonexiones(long CodigoKonectado);


        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficioKonectadoFavoritos",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioKonectado> ObtenerBeneficioKonectadoFavoritos(long CodigoKonectado, long CodigoTipoBeneficio);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficioKonectadoFavoritosOptimizados",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.BeneficioKonectadoMobile> ObtenerBeneficioKonectadoFavoritosOptimizados(long pCodigoKonectado, long pCodigoTipoBeneficio);

        #endregion

        #region BeneficiosMapa
        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerSucursalBeneficio",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Sucursal> ObtenerSucursalBeneficio(int CodigoKonectado);
       

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObtenerBeneficiosxSucursal",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Beneficio> ObtenerBeneficiosxSucursal(int CodigoKonectado, int CodigoSucursal);

        #endregion

        #region   Beneficio o Publicación

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "GuardarTokenGCM",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool GuardarTokenGCM(long CodigoKonectado, string TokenGCM);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "GuardarPublicacion",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool GuardarPublicacion(long CodigoKonectado, long CodigoMedioDifusion, long CodigoContenido, int CodigoTipoBeneficio);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "NoMegustaPublicacion",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool NoMeGustaPublicacion(long CodigoKonectado, long CodigoMedioDifusion, long CodigoContenido);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "CompartirPublicacion",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool CompartirPublicacion(long CodigoKonectado, long CodigoKonectadoComparte, long CodigoMedioDifusion, long Cod_Contenido, long CodigoMedioComparte);

        [OperationContract]
        [WebInvoke(Method = "POST",
                   UriTemplate = "ObsequiarBeneficio",
                   ResponseFormat = WebMessageFormat.Json,
                   RequestFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Wrapped)]
        bool ObsequiarBeneficio(long CodigoKonectado, long CodigoKonectadoObsequiar, long CodigoMedioDifusion, long CodigoBeneficio);
        #endregion

        #region Artículo

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //void CompartirArticulo(long CodigoKonectado, long CodigoKonectadoCompartir, long CodigoMedioDifusion, long CodigoContenido, long CodigoMedioComparte);

        #endregion

        #region Controlador de Versiones
        [OperationContract]
        [WebInvoke(Method = "POST",
                UriTemplate = "VerificarVersion",
                ResponseFormat = WebMessageFormat.Json,
                RequestFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Wrapped)]
        int VerificarVersion(int NumeroVersion);
        #endregion

        #region  Konexiones

        //[OperationContract]
        //[WebGet(BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
        //List<Konecta.Modelo.Konexiones> ObtenerTodasMisKonexiones(ref string konectadoEnvia);

        //[OperationContract]
        //[WebGet(BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
        //List<Konecta.Modelo.Konexiones> ObtenerKonexionesPorAprobar(ref string konectadoRecibe);

        //[OperationContract]
        //[WebGet(BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
        //List<Konecta.Modelo.Konexiones> ObtenerKonexionesPendientes(ref string konectadoEnvia);

        //[OperationContract]
        //[WebGet(BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
        //Konecta.Modelo.Konexiones InsertarSolicitudKonexion(string konectadoEnvia, string konexionNueva);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //bool AceptarSolicitudKonexion(string konexionAceptar);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //bool RechazarSolicitudKonexion(string konexionRechazar);

        //[OperationContract]
        //[WebGet(ResponseFormat = WebMessageFormat.Json)]
        //bool CancelarSolicitudKonexion(string konexionCancelar);
        #endregion

        #region Aliados

        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerPerfilAliado",
            ResponseFormat = WebMessageFormat.Json,
            RequestFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        Konecta.Modelo.PerfilAliado ObtenerPerfilAliado(long pCodEmpresa);

        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerAliados",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.PerfilAliado> ObtenerAliados(long pCodKonectado);
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerUbicacionesDisponibles",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.Pais> ObtenerUbicacionesDisponibles();
        [OperationContract]
        [WebInvoke(Method = "GET",
            UriTemplate = "ObtenerTerritorios",
            ResponseFormat = WebMessageFormat.Json)]
        List<Konecta.Modelo.CodigoDescripcion> ObtenerTerritorios();
        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerServicios",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.PerfilAliado> ObtenerServicios(long pCodServicio, long pCodSubDivison);

        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerListaServicios",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Servicio> ObtenerListaServicios(long codIteracion, long pCodTerritorio);

        [OperationContract]
        [WebInvoke(Method = "POST",
            UriTemplate = "ObtenerPublicidadAliados",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Wrapped)]
        List<Konecta.Modelo.PublicidadAliado> ObtenerPublicidadAliados(long pEmpresa, long pTerritorio);
        #endregion
    }

}
