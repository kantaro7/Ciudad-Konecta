package com.aragmedia.apps.norkut.app.loader;

import android.content.AsyncTaskLoader;
import android.content.Context;
import android.os.Handler;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.RequestKonectadoToken;
import com.aragmedia.apps.norkut.data.ResponseObtenerCompras;
import com.aragmedia.apps.norkut.data.ResponseObtenerComprasPendientes;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.ArrayList;
import java.util.Date;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 22-04-2016. to ciudadKonecta-Norkut
 */
public class PendingBuyLoader extends AsyncTaskLoader<ArrayList<Compra>> {
    String mToken;
    ServiceApi mService;
    ArrayList<Compra> mData;
    public PendingBuyLoader(Context context, String pToken) {
        super(context);
        this.mToken = pToken;
    }

    @Override
    protected void onStartLoading() {
        super.onStartLoading();
        Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
        mService  = new RestAdapter.Builder()
                .setLogLevel(RestAdapter.LogLevel.FULL)
                .setEndpoint(ServerApiUrl.URL)
                .setConverter(new GsonConverter(gson))
                .build()
                .create(ServiceApi.class);
        if (mData != null)
            deliverResult(mData);

        if (takeContentChanged() || mData == null)
            forceLoad();
    }

    @Override
    public ArrayList<Compra> loadInBackground() {
        try{
           // ResponseObtenerComprasPendientes result = mService.getMyPendingsBuys(new RequestKonectadoToken(mToken, Usuario.getUserFromDefault().getCodigo()));
            mData = PaymentOperationsHelper.getBackUpBuy();
            return mData;
            //return (result != null) ? result.getResult() : null;
        }catch (Exception ex){
            return null;
        }
    }

    @Override
    public void deliverResult(ArrayList<Compra> data) {
        super.deliverResult(data);
    }

}
