package com.aragmedia.apps.norkut.app.loader;

import android.content.AsyncTaskLoader;
import android.content.Context;
import android.os.Handler;
import android.os.Looper;


import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.Date;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 08-04-2016. to ciudadKonecta-Norkut
 */
public abstract class BaseLoaderWithCode<T>  extends AsyncTaskLoader<T> {

    protected T mData;
    protected ServiceApi mService;
    protected Handler mHandler;
    protected long mCode;

    public BaseLoaderWithCode(Context context, long pCode) {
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


    @Override
    protected void onStartLoading() {
        if (mData != null)
            deliverResult(mData);

        if (takeContentChanged() || mData == null)
            forceLoad();
    }

    @Override
    protected void onStopLoading() {
        cancelLoad();
    }


    @Override
    protected void onReset() {
        onStopLoading();
        if (mData != null)
            mData = null;
    }

    @Override
    public void deliverResult(T result) {
        if (isReset()) {
            return;
        }
        mData = result;
        if (isStarted())
            super.deliverResult(result);
    }

    @Override
    public T loadInBackground() {
        T data=null;
        try{
            data = loadData();
        }catch (Exception e){
            onError(e,mHandler);
        }
        return data;
    }


    protected ServiceApi getServiceApi(){
        return mService;
    }

    protected Usuario getsUser(){
        return Usuario.getUserFromDefault();
    }

    public abstract T loadData() throws Exception;
    public abstract void onError(Exception e,Handler mainThreadHandler);
}
