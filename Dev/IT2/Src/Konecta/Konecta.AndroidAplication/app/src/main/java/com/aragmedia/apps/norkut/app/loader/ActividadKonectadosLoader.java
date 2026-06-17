package com.aragmedia.apps.norkut.app.loader;

import android.content.Context;
import android.os.Handler;
import android.util.Log;

import com.aragmedia.apps.norkut.data.RequestActividadKonexiones;
import com.aragmedia.apps.norkut.data.ResponseActividadKonectados;

/**
 * Created by Rafael on 03/12/2014.
 */
public class ActividadKonectadosLoader extends BaseLoader<ResponseActividadKonectados> {

    public ActividadKonectadosLoader(Context context) {
        super(context);
    }

    @Override
    public ResponseActividadKonectados loadData() throws Exception {
        final RequestActividadKonexiones requestActividadKonexiones = new RequestActividadKonexiones(0L , 0L);
        requestActividadKonexiones.setId(getsUser().getCodigo());
        return getServiceApi().getFriendsFeed(requestActividadKonexiones);
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {
        Log.i("Error","error");
    }
}
