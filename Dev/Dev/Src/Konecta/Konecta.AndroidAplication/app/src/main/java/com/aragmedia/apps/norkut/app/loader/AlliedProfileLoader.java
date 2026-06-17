package com.aragmedia.apps.norkut.app.loader;

import android.content.AsyncTaskLoader;
import android.content.Context;
import android.os.Handler;
import android.os.Looper;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.PerfilAliado;
import com.aragmedia.apps.norkut.data.RequestPerfilAliado;
import com.aragmedia.apps.norkut.data.ResponsePerfilAliado;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.ArrayList;
import java.util.Date;



/**
 * Created by Ervin.LaRosa on 04-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class AlliedProfileLoader extends BaseLoaderWithCode<PerfilAliado> {


    public AlliedProfileLoader(Context context, long pCode) {
        super(context, pCode);
    }

    @Override
    public PerfilAliado loadData() throws Exception {
        try{
            mData = getServiceApi().getAlliedProfile(new RequestPerfilAliado(mCode)).getmResult();
            return (mData != null) ? mData : null;
        }catch (Exception ex){
            return null;
        }
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {

    }
}
