package com.aragmedia.apps.norkut.app.api;

/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class ServerApiUrl {
    /**Aragmedia*/
    // public static final String URL = "http://konectamobileservices.azurewebsites.net/konectamobileservice.svc";
    /**Calidad*/
    public static final String URL = "http://mobileservices.konecta.com.ve/calidad/konectamobileservice.svc";
    /**Produccion*/
    //public static final String URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc";
    /**LocalHost*/
    //public static final String URL = "http://10.0.2.2:21778/KonectaMobileService.svc";
    /**Direccion Directa*/
    public static final boolean isDevelopScheme = true;
    //public static final String URL = "http://192.168.216.139:21778/KonectaMobileService.svc";
    public static final String LOGIN = "/LoginKonectado";
    public static final String BENEFICIOS_KONECTADO = "/ObtenerBeneficiosActivosKonectaOptimizados";
    public static final String BENEFICIOS_FAVORITOS_KONECTADO="/ObtenerBeneficiosFavoritosKonectadoOptimizados";
    public static final String BENEFICIOS_FAVORITO_WITHCODE="/ObtenerBeneficioKonectadoFavoritosOptimizados";
    public static final String GUARDAR_PUBLICACION = "/GuardarPublicacion";
    public static final String ELIMINAR_PUBLICACION = "/NoMeGustaPublicacion";
    public static final String REGISTRAR = "/RegistrarKonectado";
    public static final String ACTIVIDAD_CONEXIONES = "/ObtenerActividadMisKonexiones";
    public static final String ELIMINAR_DEL_PERFIL = "/EliminarBeneficioFavorito";
    public static final String ACTIVAR_BENEFICIO = "/ActivarBeneficio";
    public static final String RECUPERAR_CONTRASENIA = "/ReestablecerContrasenia";
    public static final String OBTENER_BENEFICIOS_NUEVOS = "/ObtenerCodigosBeneficiosActivosNuevosKonecta";
    public static final String VERIFICAR_ACTUALIZACION = "/VerificarVersion";
    public static final String OBTENER_ALIADOS = "/ObtenerAliados";
    public static final String OBTENER_PERFIL_ALIADO = "/ObtenerPerfilAliado";
    public static final String OBTENER_LISTA_SERVICIOS = "/ObtenerListaServicios";
    public static final String OBTENER_DATOS_VENTA_BENEFICIO = "/ObtenerInformacionVentaBeneficio";
    public static final String COMPRAR_BENEFICIOS = "/ComprarBeneficios";
    public static final String RECOMPRAR_BENEFICIOS = "/ReiniciarCompraBeneficios";
    public static final String FINALIZAR_COMPRA_BENEFICIO = "/FinalizarTransaccionCompraBeneficio";
    public static final String CANCELAR_COMPRA_BENEFICIO = "/CancelarCompraBeneficio";
    public static final String OBTENER_ITEMS_CARRITOCOMPRA = "/ObtenerItemsCarritoCompraKonectado";
    public static final String INSERTAR_ITEM_CARRITOCOMPRA = "/InsertarItemCarritoCompraKonectado";
    public static final String ACTUALIZAR_ITEM_CARRITOCOMPRA = "/ActualizarItemCarritoCompraKonectado";
    public static final String OBTENER_COMPRAS = "/ObtenerComprasKonectado";
    public static final String OBTENER_COMPRAS_PENNDIENTES = "/ObtenerComprasPendientesKonectado";
    public static final String OBTENER_SERVICIOS = "/ObtenerServicios";
    public static final String OBTENER_PUBLICIDAD = "/ObtenerPublicidadAliados";

    public static final String PAGAR = "/CK";
}

