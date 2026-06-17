package com.aragmedia.apps.norkut.app.loader;


import android.content.Context;
import android.os.Handler;
import android.os.Looper;
import android.support.v4.content.AsyncTaskLoader;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.PublicidadAliado;
import com.aragmedia.apps.norkut.data.RequestObtenerPublicidad;
import com.aragmedia.apps.norkut.data.ResponseObtenerPublicidad;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.ArrayList;
import java.util.Date;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;

/**
 * Created by Ervin.LaRosa on 14-06-2016. to CiudadKonecta-Norkut
 */
public class PublicityLoader extends AsyncTaskLoader<ArrayList<PublicidadAliado>> {

    protected ArrayList<PublicidadAliado> mData;
    protected ServiceApi mService;
    protected Handler mHandler;
    protected long mCode;

    public PublicityLoader(Context context, long pCode) {
        super(context);
        mCode = pCode;
        Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
        mHandler=new Handler(Looper.getMainLooper());
        mService  = new RestAdapter.Builder()
                .setLogLevel(RestAdapter.LogLevel.FULL)
                .setEndpoint(ServerApiUrl.URL)
                .setConverter(new GsonConverter(gson))
                .build()
                .create(ServiceApi.class);
    }


    public ArrayList<PublicidadAliado> loadData() throws Exception {
        try{
            ResponseObtenerPublicidad mPublicity = mService.getPublicity(new RequestObtenerPublicidad(mCode));
            if (mPublicity != null)
                return mPublicity.getResult();
            else
                return null;
        }catch (Exception ex) {
            return null;
        }
    }
    @Override
    public ArrayList<PublicidadAliado> loadInBackground() {
        ArrayList<PublicidadAliado> data=null;
        try{
            data = loadData();
        }catch (Exception e){

        }
        return data;
    }
    @Override
    protected void onStartLoading() {
        if (mData != null)
            deliverResult(mData);

        if (takeContentChanged() || mData == null)
            forceLoad();
    }

}
