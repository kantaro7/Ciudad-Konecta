package com.aragmedia.apps.norkut.app.api;

/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class ServerApiUrl {
    /**Aragmedia*/
    // public static final String URL = "http://konectamobileservices.azurewebsites.net/konectamobileservice.svc";
    /**Calidad*/
    //public static final String URL = "http://mobileservices.konecta.com.ve/calidad/konectamobileservice.svc";
    /**Produccion*/
    public static final String URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc";
    /**LocalHost*/
    //public static final String URL = "http://10.0.2.2:21778/KonectaMobileService.svc";
    /**Direccion Directa*/
    //public static final String URL = "http://192.168.56.1:21778/KonectaMobileService.svc";
    public static final String LOGIN = "/LoginKonectado";
    public static final String BENEFICIOS_KONECTADO = "/ObtenerBeneficiosActivosKonecta";
    public static final String BENEFICIOS_FAVORITOS_KONECTADO="/ObtenerBeneficiosFavoritosKonectado";
    public static final String BENEFICIOS_FAVORITO_WITHCODE="/ObtenerBeneficioKonectadoFavoritos";
    public static final String GUARDAR_PUBLICACION = "/GuardarPublicacion";
    public static final String ELIMINAR_PUBLICACION = "/NoMeGustaPublicacion";
    public static final String REGISTRAR = "/RegistrarKonectado";
    public static final String ACTIVIDAD_CONEXIONES = "/ObtenerActividadMisKonexiones";
    public static final String ELIMINAR_DEL_PERFIL = "/EliminarBeneficioFavorito";
    public static final String ACTIVAR_BENEFICIO = "/ActivarBeneficio";
    public static final String RECUPERAR_CONTRASENIA = "/ReestablecerContrasenia";
    public static final String OBTENER_BENEFICIOS_NUEVOS = "/ObtenerCodigosBeneficiosActivosNuevosKonecta";
    public static final String VERIFICAR_ACTUALIZACION = "/VerificarVersion";
}
