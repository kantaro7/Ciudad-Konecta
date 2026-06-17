using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public interface ILogicaNegocio
    {

        #region Seguridad

        List<Modelo.Rol> ObtenerListaRoles(string NombreRol = "");
        Modelo.Usuario ObtenerUsuarioOperador(long CodigoUsuario, string NombreUsuario, string Correo, string cedula);
        Modelo.Rol ObtenerRolPorCodigo(long CodigoRol);
        List<Modelo.Acciones> ObtenerAcciones(long CodigoRol = 0);

        Modelo.TipoRol InsertTipoRol(Modelo.TipoRol tipoRol);

        List<Modelo.Rol> ObtenerRolesUsuario(long CodigoUsuario, long CodEmpresa);
        List<Modelo.Usuario> ObtenerUsuariosDelRol(long CodigoRol);

        bool AsignarRolUsuario(long CodigoUsuario, long CodigoRol, long CodEmpresa);
        bool EliminarRolUsuario(long CodigoUsuario, long CodigoRol, long CodCompania);
        bool InactivarRol(long CodigoRol);

        List<Modelo.Usuario> ObtenerUsuariosRol(Modelo.Rol rolBuscar);

        long InsertarSolicitudBeneficio(Modelo.Beneficio beneficioNuevo, List<string> ListaCodigoBarra, List<Konecta.Modelo.Konectado> listKonectado);
        Modelo.Acciones InsertarAccion(Modelo.Acciones accion);
        bool AsignarAccionARol(Modelo.Acciones accion, Modelo.Rol rol);

        Modelo.Usuario LoginUser(string Usuario, string Contrasenia);

        bool CambiarContrasenia(Modelo.Usuario user, string ContraseniaNueva, string ContraseniaActual);

        long ValidarRespuestaSecretaKonectado(string pCorreo, int pCodPregunta, string pValorRespuesta);

        string GeneraryEnviarCodigoVerificacion(string Correo, long TipoEvento);

        bool ReestablecerContraseniaKonectado(Modelo.Konectado pKonectado, string pContrasenia);

        bool EnviarCorreoBienvenida(Modelo.Konectado pKonectado);

        int VerificarCodigoVersion(int NumeroVersion);

        #endregion

        #region Konectado

        Modelo.Konectado ObtenerKonectado(string Correo, string nDocumento, string Contrasenia, string ID_OAUTH = "", bool LlenarListas = false);
        
        //Modelo.Konectado ObtenerKonectado(string Correo, string nDocumento, string ID_OAUTH, long CodigoUsuario = 0);
        Modelo.Konectado ObtenerKonectado(string Correo, string nDocumento, string ID_OAUTH = "", long CodigoKonectado = 0);

        bool VerificarCorreoRegistrado(string Correo);

        //Konecta.Modelo.Konectado InsertKonectado(Konecta.Modelo.Konectado NuevoKonectado);
        long RegistrarKonectado(Modelo.Konectado NuevoKonectado);

        Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectado(long CodigoKonectado);
        List<Modelo.Pais> ObtenerUbicacionesDisponibles();
        List<Modelo.CodigoDescripcion> ObtenerTerritoriosActivos();
        void LlenarAutenticacionesUsuario(Konecta.Modelo.Konectado KonectadoConsultar);
        Konecta.Modelo.AutenticacionRS InsertarAutenticacionRS(double CodigoUsuario, Konecta.Modelo.AutenticacionRS Autenticacion);
        //Konecta.Modelo.Konectado ActualizarKonectado(Konecta.Modelo.Konectado KonectadoActualizar);
        void ActualizarDatosKonectado(Modelo.Konectado Konectado);
        Konecta.Modelo.AutenticacionRS ActualizarAutenticacionRS(double CodigoUsuario, Konecta.Modelo.AutenticacionRS AutenticacionRSActualizar);
        List<Modelo.BeneficioKonectado> ObtenerBeneficios(Modelo.Konectado konectado, int codEmpresa, int CodMedioDifusion);

        List<Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodKonectado, int pTipoBeneficio = 0);
        List<Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodigoKonectado, string pToken);
        List<string> ObtenerVouchersCompraKonectadoxbeneficio(long pCodigoKonectado, long pCodigoBeneficio, long pCodigoTipoEntrada);
        List<Modelo.BeneficioCompra> ObtenerCompraPendiente(long pCodigoKonectado, string pToken);
        long InsertarItemCarritoCompraKonectado(Modelo.InformacionVenta pVenta, long pCodKonectado);
        void ActualizarItemCarritoCompraKonectado(Modelo.InformacionVenta pVenta, long pCodKonectado);
        //Modelo.Konectado Login(string Usuario, string Contrasenia, long PlataformaLogin = Modelo.TipoEvento.LoginWeb);
        Modelo.Konectado LoginKonectado(string Usuario, string Contrasenia, Modelo.MedioDifusion PlataformaLogin);
        //Modelo.Konectado LoginKonectado(string Correo, string Contrasenia);

        #endregion

        #region Beneficios

        Modelo.Beneficio ObtenerEstatusbeneficio(Modelo.Beneficio benBeneficio);



        void AprobarSolicitud(long CodSolicitudBeneficio);
        void RechazarSolicitud(long CodSolicitudBeneficio, string Comentario);

        void ActualizarBeneficioKonectado(int codKonectado, Modelo.BeneficioKonectado beneficioKonectado);
        void NotificarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado);
        bool UtilizarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado);
        string UtilizarbeneficioKonectadoMovil(long codBeneficio, long codKonectado, int codMedioDifusion);

        bool ActualizarIntentoFallido(Modelo.BeneficioKonectado beneficioKOnectado);
        bool ActualizarRespuestaCorrecta(Modelo.BeneficioKonectado beneficioKonectado);

        void ObtenerEstatusBeneficioKonectado(ref Modelo.BeneficioKonectado miBeneficio);

        long InsertarDetalleCompraBeneficio(string pTokenCompra, long pCodKonectado, int pCantidadElementos, decimal pMonto);
        void CancelarVentaBeneficio(long pCodKonectado, string pTokenCompra);
        List<Modelo.TokenCompra> ObtenerComprasPendientes();
        //List<Modelo.Beneficio> ObtenerListaBeneficios();
        List<Modelo.Beneficio> ObtenerListaBeneficios(long CodEstatus, long pSubDiv);
         
        Modelo.Beneficio ObtenerBeneficioPorCodigo(long CodBeneficio, long pSubDiv);
        List<Modelo.Konectado> ObtenerKonectadosBeneficio(long CodBeneficio);
        Modelo.Contenido ObtenerContenidoPorCodigo(long CodContenido);
        Modelo.Contenido ObtenerContenidoBeneficio(Modelo.Beneficio benef, int CodMedioDifusion);
        //Modelo.Contenido ObtenerContenidoBneficio(Modelo.Beneficio benef, int CodMedioDifusion);
        List<Modelo.Beneficio> ObtenerBeneficioMesEmpresa(long CodEmpresa);

        //List<Modelo.SolicitudBeneficio> ObtenerSolicitudBeneficio(long CodSolicitudBeneficio, long CodEmpresa, string Titulo);
        List<Modelo.SolicitudBeneficio> ObtenerSolicitudBeneficio(long CodSolicitudBeneficio, long CodEmpresa, string Titulo, long CodEstatus, long CodTipoBeneficio);
        Modelo.SolicitudBeneficio InsertarSolicitudBeneficio(Modelo.SolicitudBeneficio sbNueva);

        List<Modelo.Sucursal> ObtenerSucursalesBeneficioKonectado(long codKonectado, long tipoBeneficio = 0, long codEmpresa = 0, int medioDofusion = 0);
        List<Modelo.Beneficio> ObtenerBeneficiosxSucursal(long codKonectado, int codSucursal);
        List<long> ObtenerCodigosBeneficiosActivosKonecta(long CodigoTipoBeneficio, long CodigoKonectado);
        long InsertarTipoEntrada(Modelo.TipoEntrada pTipoEntrada);
        List<Modelo.InformacionVenta> ObtenerInformacionVentaBeneficio(long pCodBeneficio);
        bool IniciarVenta(List<Modelo.InformacionVenta> pListCompra, long pCodKonectado, long pCodDetalleCompra, bool pfromCarrito);
        void InsertarMedioDifusionBeneficio2(long pCodBeneficio, long pCodMedioDifusion, long pCodContenido);
        #endregion

        #region Maestros

        List<Modelo.Estatus> ObtenerListaEstatus();
        Modelo.Estatus ObtenerEstatus(int CodigoEstatus);

        List<Modelo.Ramo> ObtenerListaRamoEmpresa(long Codigo, string Descripcion);
        Modelo.Ramo ObtenerRamoEmpresa(long CodigoRamoEmpresa, string NombreRamo = "");

        List<Modelo.TipoBeneficio> ObtenerListaTiposBeneficio();
        Modelo.TipoBeneficio ObtenerTipoBeneficioPorCodigo(int CodigoTipo);

        List<Modelo.TipoCategoria> ObtenerListaTiposCategoria();
        Modelo.TipoCategoria ObtenerTipoCategoriaPorCodigo(int CodigoTipo);
        Modelo.Pais ObneterPaisPorCodigo(long pPais);

        List<Modelo.Banco> ObtenerListaBanco();
        Modelo.Banco ObtenerBancoPorCodigo(int CodigoBanco);

        List<Modelo.Marca> ObtenerListaMarca(string NombreMarca = "");
        Modelo.Marca ObtenerMarcaPorCodigo(int CodigoMarca);

        List<Modelo.Pais> ObtenerListaPais(string NombrePais = "");

        List<Modelo.Profesion> ObtenerListaProfesion(string NombreProfesion = "");
        Modelo.Profesion ObneterProfesionPorCodigo();

        List<Modelo.TipoEvento> ObtenerListaTipoEvento(string NombreTipoEvento = "");
        Modelo.TipoEvento ObneterTipoEventoPorCodigo();

        List<Modelo.Empresa> ObtenerListaEmpresasActivas(); 
        Modelo.Empresa ObtenerEmpresa(int CodigoEmpresa, long pSubdivision = 0);
        List<Modelo.PerfilAliado> ObtenerPerfilAliado(long pCodEmpresa);
        List<Modelo.PerfilAliado> ObtenerServicios(long pCodServicio, long pSubdivision);
        List<Modelo.PublicidadAliado> ObtenerPublicidadAliados(long pCodEmpresa, long pIdTerritorio);
        void ActualizarMostrarPublicidad(long pCodEmpresa, bool pMostrarPublicidad);
        Modelo.Estatus InsertarEstatus(Modelo.Estatus estatusNuevo);
        Modelo.Estatus ActualizarEstatus(Modelo.Estatus estatus);
        
        Modelo.Ciudad ActualizarCiudad(Modelo.Ciudad ciudad, int codEstado);

        Modelo.Marca ActualizarMarca(Modelo.Marca marca, int IdDistribuidorxMarca);

        Modelo.Profesion ActualizarProfesion(Modelo.Profesion pProfesion);
        Modelo.TipoBeneficio ActualizarTipoBeneficio(Modelo.TipoBeneficio pBeneficio);

        Modelo.TipoEvento ActualizarTipoEvento(Modelo.TipoEvento pEvento);
        Modelo.Ramo ActualizarRamo(Modelo.Ramo pRamo);
        Modelo.Usuario InsertarusuarioApp(Modelo.Usuario usuarioNuevo);
        Modelo.Ramo InsertarRamo(Modelo.Ramo ramoNuevo);
        Modelo.Regla InsertarRegla(Modelo.Regla reglaNueva);
        Modelo.Rol InsertarRol(Modelo.Rol rolNuevo);
        Modelo.TipoBeneficio InsertarTipoBeneficio(Modelo.TipoBeneficio tipoBNuevo);
        Modelo.TipoRol ActualizarTipoRol(Modelo.TipoRol pTipoRol);
        //Modelo.TipoEntrada ActualizarTipoEntrada(Modelo.TipoEntrada pTipoEntrada);

        Modelo.TipoEvento InsertarTipoEvento(Modelo.TipoEvento tipoEvNuevo);

        Modelo.Empresa InsertarEmpresa(Modelo.Empresa empresa);
        Modelo.Empresa ActualizarEmpresa(Modelo.Empresa empresa);
        Modelo.Sucursal InsertarSucursal(Modelo.Sucursal sucursal, long codEmpresa);
        Modelo.Sucursal ObtenerSucursal(int codSucursal);
        Modelo.Sucursal ActualizarSucursal(Modelo.Sucursal sucursal);

        Modelo.Contenido InsertarContenido(Modelo.Contenido contenidoNuevo);
        //Modelo.BeneficioKonectado InsertarBeneficioKonectado(Modelo.BeneficioKonectado benkonNuevo, int CodigoConectado);
        //Modelo.BeneficioKonectado InsertarBeneficioKonectado(Modelo.BeneficioKonectado benkonNuevo, string NumeroDocumento);
        Modelo.BeneficioKonectado InsertarBeneficioKonectado(Modelo.BeneficioKonectado benkonNuevo, long CodigoKonectado, long TipoBeneficio = 0);
        void InsertarTokenGCM(long pCodigoUsuario, string pTokenGCM);
        //Modelo.Beneficio InsertarBeneficio(Modelo.Beneficio beneficioNuevo);
        long InsertarBeneficio(Modelo.Beneficio beneficioNuevo, List<string> ListaCodigoBarra, List<Konecta.Modelo.Konectado> listKonectado);

        List<Modelo.MedioDifusion> ObtenerListaMedioDifusion(long Codigo, string Descripcion);
        Modelo.MedioDifusion InsertarMedioDifusion(Modelo.MedioDifusion medioDif);

        List<Modelo.TipoEvento> ObtenerListaTipoEvento(long lCodigoEvento, string sDescripcion);

        #endregion

        #region Diccionarios

        List<Konecta.Modelo.DiccionarioProducto> ObtenerDiccionarioProducto(int Cod_DiccionarioProducto, int Cod_Empresa, bool? Relacionado);
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioCategoria(int Cod_DiccionarioCategoria, int Cod_Empresa, bool? Relacionado);
        List<Konecta.Modelo.Diccionario> ObtenerDiccionarioMarca(int Cod_DiccionarioMarca, int Cod_Empresa, bool? Relacionado);
        List<Modelo.Configuracion> ObtenerListaMaestroDiccionarios();

        #endregion

        #region Reglas

        List<Modelo.Filtro> ObtenerFiltrosReglasBeneficio(long CodigoRegla);
        Modelo.Regla ObtenerRegla(long CodigoRegla);

        #endregion

        #region Core
        List<Konecta.Modelo.Producto> ObtenerProducto(int Cod_Producto, string Des_Producto, string Referencia, int CodCategoria = 0, long CodMarca = 0);
        List<Konecta.Modelo.Categoria> ObtenerCategoria(int Cod_Categoria, string Des_Categoria, int Cod_CategoriaPadre, bool? contieneProds);
        
        #endregion

        #region Eventos
        
        long InsertarEventoKonectado(Modelo.Evento pEvento, Modelo.Konectado pKonectado);

        #endregion

        #region Konexiones

        List<Modelo.Konexiones> ObtenerTodasMisKonexiones(ref Modelo.Konectado konectadoEnvia);
        List<Modelo.Konexiones> ObtenerKonexionesPorAprobar(ref Modelo.Konectado konectadoRecibe);
        List<Modelo.Konexiones> ObtenerKonexionesPendientes(ref Modelo.Konectado konectadoEnvia);
        List<Modelo.Konexiones> ObtenerActividadMisKonexiones(long CodigoKonectado);

        Modelo.Konexiones InsertarSolicitudKonexion(Modelo.Konectado konectadoEnvia, Modelo.Konexiones konexionNueva);
        bool AceptarSolicitudKonexion(Modelo.Konexiones konexionAceptar);
        bool RechazarSolicitudKonexion(Modelo.Konexiones konexionRechazar);
        bool CancelarSolicitudKonexion(Modelo.Konexiones konexionCancelar);

        #endregion

        #region Empresas
        
        List<Modelo.Sucursal> ObtenerSucursalesEmpresa(int codEmpresa);

        long InsertarServicio(Modelo.PerfilAliado pServicio);

        long InsertarImagen(byte[] pImagen);

        bool ActualizarServicio(Modelo.PerfilAliado pServicio);
        #endregion


        Modelo.Imagen ObtenerImagenByArry(long Cod_Imagen);

        #region OLAP

        List<Modelo.ReporteOLAP> ObtenerListaReportesOLAP(int CodUsuario);

        Modelo.ReporteOLAP GuardarReporteOlap(Modelo.ReporteOLAP pReporteNuevo);

        Modelo.ReporteOLAP ActualizarReporteOlap(Modelo.ReporteOLAP pReporteEdit);

        Modelo.ReporteOLAP EliminarReporte(Modelo.ReporteOLAP pReporteBorrar);

        #endregion

    }
}
