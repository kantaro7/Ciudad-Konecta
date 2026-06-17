package com.aragmedia.apps.norkut.app.loader;

import android.content.Context;
import android.os.Handler;

import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.RequestBeneficiosKonectado;
import com.aragmedia.apps.norkut.data.ResponseBeneficiosFavoritosKonectado;

import java.util.List;

/**
 * Created by Rafael on 12/11/2014.
 */
public class ProfileFavoritesLoader extends BaseLoader<ResponseBeneficiosFavoritosKonectado> {

    public static final int TIPO_FAVORITO = 0;
    public static final int TIPO_EVENTO = 0;

    private RequestBeneficiosKonectado mRequest;


    public ProfileFavoritesLoader(Context context, int tipoFavorito) {
        super(context);
        mRequest=new RequestBeneficiosKonectado(getsUser().getCodigo(), tipoFavorito);
    }

    @Override
    public ResponseBeneficiosFavoritosKonectado loadData() throws Exception {

        ResponseBeneficiosFavoritosKonectado response = getServiceApi().getFavoritosBeneficioKonectado(mRequest);

        return response;
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {
        mainThreadHandler.postDelayed(new Runnable() {
            @Override
            public void run() {
                ProfileFavoritesLoader.this.forceLoad();
            }
        },1000);
    }
}
