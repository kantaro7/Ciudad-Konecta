package com.aragmedia.apps.norkut.app.api;

import com.aragmedia.apps.norkut.app.fragment.LoginAsyncFragment;
import com.aragmedia.apps.norkut.data.ActivarBeneficioRequest;
import com.aragmedia.apps.norkut.data.ActivarBeneficioResult;
import com.aragmedia.apps.norkut.data.AddRemoveRequest;
import com.aragmedia.apps.norkut.data.DeleteResponse;
import com.aragmedia.apps.norkut.data.EliminarBeneficioFavoritoResult;
import com.aragmedia.apps.norkut.data.LoginResponse;
import com.aragmedia.apps.norkut.data.RegisterRequest;
import com.aragmedia.apps.norkut.data.RegisterRequestResponse;
import com.aragmedia.apps.norkut.data.RequestActividadKonexiones;
import com.aragmedia.apps.norkut.data.RequestBeneficiosKonectado;
import com.aragmedia.apps.norkut.data.RequestFavoritesKonectado;
import com.aragmedia.apps.norkut.data.RequestRecuperarContrasenia;
import com.aragmedia.apps.norkut.data.RequestUpdate;
import com.aragmedia.apps.norkut.data.ResponseActividadKonectados;
import com.aragmedia.apps.norkut.data.ResponseBeneficioKonectado;
import com.aragmedia.apps.norkut.data.ResponseBeneficiosFavoritosKonectado;
import com.aragmedia.apps.norkut.data.ResponseFavoritesKonectado;
import com.aragmedia.apps.norkut.data.ResponseNewBenefits;
import com.aragmedia.apps.norkut.data.ResponseRecuperarContrasenia;
import com.aragmedia.apps.norkut.data.ResponseUpdate;
import com.aragmedia.apps.norkut.data.SaveResponse;

import retrofit.http.Body;
import retrofit.http.POST;

/**
 * Created by RafaelAgustin on 27-10-2014.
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
}
