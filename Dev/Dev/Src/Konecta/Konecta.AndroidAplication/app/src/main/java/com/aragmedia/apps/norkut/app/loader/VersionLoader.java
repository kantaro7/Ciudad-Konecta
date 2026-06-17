package com.aragmedia.apps.norkut.app.loader;

import android.content.AsyncTaskLoader;
import android.content.Context;
import android.content.pm.PackageManager;
import android.database.MatrixCursor;
import android.os.Handler;
import android.os.Looper;

import com.aragmedia.apps.norkut.BuildConfig;
import com.aragmedia.apps.norkut.app.api.ControlVersioner;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.RequestUpdate;
import com.aragmedia.apps.norkut.data.ResponseUpdate;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.Date;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 10-10-2015. to ciudadKonecta-Norkut
 */
public class VersionLoader extends AsyncTaskLoader<Integer> {

    private ServiceApi mApi;

    public VersionLoader(Context context) {
        super(context);
        Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
        mApi  = new RestAdapter.Builder()
                .setLogLevel(RestAdapter.LogLevel.FULL)
                .setEndpoint(ServerApiUrl.URL)
                .setConverter(new GsonConverter(gson))
                .build()
                .create(ServiceApi.class);
    }

    @Override
    protected void onStartLoading() {
        forceLoad();
    }

    @Override
    public Integer loadInBackground() {
        ResponseUpdate responseUpdate = null;
        if (ControlVersioner.isNecesaryVerify()) {
            try {
                try {
                    responseUpdate = mApi
                            .needUpdate(new RequestUpdate(getContext().getPackageManager().getPackageInfo(getContext().getPackageName(), 0).versionCode));
                } catch (PackageManager.NameNotFoundException e) {
                    responseUpdate = mApi
                            .needUpdate(new RequestUpdate(BuildConfig.VERSION_CODE));
                }
            }catch (Exception e) {
                if (!MainFragment.isNetworkAvailable(getContext())) {
                    return -1;
                } else {
                    return ControlVersioner.CANNOT_DETERMINATE_VERSION;
                }
            }

            //responseUpdate.setCodigoRespuesta(responseUpdate.getCodigoRespuesta());
            return responseUpdate.getCodigoRespuesta();
        }else
            return ControlVersioner.CURRENT_VERSION;
    }
}
