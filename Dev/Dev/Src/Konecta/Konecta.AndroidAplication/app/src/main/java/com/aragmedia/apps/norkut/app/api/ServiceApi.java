package com.aragmedia.apps.norkut.app.api;

import com.aragmedia.apps.norkut.app.fragment.LoginAsyncFragment;
import com.aragmedia.apps.norkut.data.*;

import retrofit.http.Body;
import retrofit.http.FormUrlEncoded;
import retrofit.http.POST;


/**
 * Created by RafaelAgustin on 27-10-2014.
 * Edited by ErvinLaRosa on 14/08/2015
 */
public interface ServiceApi {

    @POST(ServerApiUrl.LOGIN)
    public LoginResponse login(@Body LoginAsyncFragment.LoginData data);

    @POST(ServerApiUrl.BENEFICIOS_KONECTADO)
    public ResponseBeneficioKonectado getBeneficiosKonectado(@Body RequestBeneficiosKonectado request);

    @POST(ServerApiUrl.BENEFICIOS_FAVORITOS_KONECTADO)
    public ResponseBeneficiosFavoritosKonectado getFavoritosBeneficioKonectado(@Body RequestBeneficiosKonectado request);

    @POST(ServerApiUrl.BENEFICIOS_FAVORITO_WITHCODE)
    public ResponseFavoritesKonectado getFavoritosWithCode(@Body RequestFavoritesKonectado request);

    @POST(ServerApiUrl.GUARDAR_PUBLICACION)
    public SaveResponse saveBenefit(@Body AddRemoveRequest request);

    @POST(ServerApiUrl.ELIMINAR_PUBLICACION)
    public DeleteResponse deleteBenefit(@Body AddRemoveRequest request);

    @POST(ServerApiUrl.ELIMINAR_DEL_PERFIL)
    public EliminarBeneficioFavoritoResult deleteFromFavorites(@Body ActivarBeneficioRequest request);

    @POST(ServerApiUrl.ACTIVAR_BENEFICIO)
    public ActivarBeneficioResult useBenefit(@Body ActivarBeneficioRequest request);

    @POST(ServerApiUrl.REGISTRAR)
    public RegisterRequestResponse registerNewUser(@Body RegisterRequest request);

    @POST(ServerApiUrl.ACTIVIDAD_CONEXIONES)
    public ResponseActividadKonectados getFriendsFeed(@Body RequestActividadKonexiones request);

    @POST(ServerApiUrl.RECUPERAR_CONTRASENIA)
    public ResponseRecuperarContrasenia recoverPassword(@Body RequestRecuperarContrasenia request);

    @POST(ServerApiUrl.OBTENER_BENEFICIOS_NUEVOS)
    public ResponseNewBenefits getNewBenefitCode(@Body RequestActividadKonexiones request);

    @POST(ServerApiUrl.VERIFICAR_ACTUALIZACION)
    public ResponseUpdate needUpdate(@Body RequestUpdate request);

    @POST(ServerApiUrl.OBTENER_ALIADOS)
    public ResponseObtenerAliados getAllieds (@Body RequestObtenerAliados request);

    @POST(ServerApiUrl.OBTENER_PERFIL_ALIADO)
    public ResponsePerfilAliado getAlliedProfile (@Body RequestPerfilAliado request);

    @POST(ServerApiUrl.OBTENER_LISTA_SERVICIOS)
    public ResponseObtenerListaServicios getServicesList(@Body RequestObtenerListaServicios request);

    @POST(ServerApiUrl.OBTENER_DATOS_VENTA_BENEFICIO)
    public ResponseObtenerDatosVentaBeneficio getBuyInfo (@Body RequestObtenerDatosVentaBeneficio request);

    @POST(ServerApiUrl.COMPRAR_BENEFICIOS)
    public ResponseComprarBeneficio BuyBenefits (@Body RequestComprarBeneficio request);

    @POST(ServerApiUrl.RECOMPRAR_BENEFICIOS)
    public ResponseReComprarBeneficio ReBuyBenefits (@Body RequestReComprarBeneficios request);

    @POST(ServerApiUrl.FINALIZAR_COMPRA_BENEFICIO)
    public ResponseFinalizarCompra FinishBuy(@Body RequestKonectadoToken request);

    @POST(ServerApiUrl.CANCELAR_COMPRA_BENEFICIO)
    public ResponseCancelarCompra CancelBuy(@Body RequestKonectadoToken request);

    @POST(ServerApiUrl.OBTENER_ITEMS_CARRITOCOMPRA)
    public ResponseObtenerItemsCarrito getBuyCarItems(@Body RequestObtenerItemsCarrito request);

    @POST(ServerApiUrl.INSERTAR_ITEM_CARRITOCOMPRA)
    public ResponseInsertarItemCarrito InsertBuyCarItem(@Body RequestInsertarItemCarrito request);

    @POST(ServerApiUrl.ACTUALIZAR_ITEM_CARRITOCOMPRA)
    public ResponseActualizarItemCarrito UpdateBuyCarItem(@Body RequestInsertarItemCarrito request);

    @POST(ServerApiUrl.OBTENER_COMPRAS)
    public ResponseObtenerCompras getMyBuys (@Body RequestKonectadoToken request);

    @POST(ServerApiUrl.OBTENER_SERVICIOS)
    public ResponseObtenerServicio getService(@Body RequestObtenerServicio request);

    @POST(ServerApiUrl.PAGAR)
    public String makePay (@Body RequestMakePay request);

    @POST(ServerApiUrl.OBTENER_PUBLICIDAD)
    public ResponseObtenerPublicidad getPublicity (@Body RequestObtenerPublicidad request);

}
