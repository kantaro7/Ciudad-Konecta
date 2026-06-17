package com.aragmedia.apps.norkut.app.loader;

import android.content.Context;
import android.os.Handler;
import android.os.Looper;
import android.support.v4.content.AsyncTaskLoader;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.RequestBeneficiosKonectado;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

import retrofit.RestAdapter;
import retrofit.RetrofitError;
import retrofit.converter.GsonConverter;

/**
 * Created by 1 on 04-11-2014.
 */
public class BeneficiosKonectadoLoader extends AsyncTaskLoader<List<Beneficio>> {

    private RequestBeneficiosKonectado mRequest;
    private ServiceApi mService;
    private List<Beneficio> mData;
    private Handler mHandler;

    public BeneficiosKonectadoLoader(Context context, Long userId, int type) {
        super(context);
        mRequest = new RequestBeneficiosKonectado(userId, type);
        Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
        mService = new RestAdapter.Builder()
                .setLogLevel(RestAdapter.LogLevel.FULL)
                .setEndpoint(ServerApiUrl.URL)
                .setConverter(new GsonConverter(gson))
                .build()
                .create(ServiceApi.class);
        mHandler = new Handler(Looper.getMainLooper());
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
    public void deliverResult(List<Beneficio> result) {
        if (isReset()) {
            return;
        }
        List<Beneficio> old = mData;
        mData = result;
        if (isStarted())
            super.deliverResult(result);
        if (old != null && old != result)
            old = null;
    }


    @Override
    public List<Beneficio> loadInBackground() {
        List<Beneficio> data = null;
        boolean flag = true;
        try {
            data = mService.getBeneficiosKonectado(mRequest).getData();
        } catch (Exception e) {
            if (e instanceof RetrofitError) {
                if (((RetrofitError) e).getKind() == RetrofitError.Kind.NETWORK) {
                    mHandler.postDelayed(new Runnable() {
                        @Override
                        public void run() {
                            BeneficiosKonectadoLoader.this.forceLoad();
                        }
                    }, 500);
                }
            }
            flag = false;
        }
        if(flag && (data == null))
            data = new ArrayList<Beneficio>();
        return data;
    }


}
