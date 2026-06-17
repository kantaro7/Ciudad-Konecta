package com.aragmedia.apps.norkut.app.loader;

import android.content.Context;
import android.os.Handler;
import android.util.Log;

import com.aragmedia.apps.norkut.data.PerfilAliado;
import com.aragmedia.apps.norkut.data.RequestObtenerServicio;

/**
 * Created by Ervin.LaRosa on 23-05-2016. to CiudadKonecta-Norkut
 */
public class ServiceProfileLoader extends BaseLoaderWithCode<PerfilAliado> {

    public ServiceProfileLoader(Context context, long pCode) {
        super(context, pCode);
    }

    @Override
    public PerfilAliado loadData() throws Exception {
        try{
            if (mCode == 0)
                throw new Exception("Codigo de Servicio Incorrecto");
            mData = getServiceApi().getService(new RequestObtenerServicio(mCode)).getResult();
            return (mData != null) ? mData : null;
        }catch (Exception ex){
            return null;
        }
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {

    }
}
