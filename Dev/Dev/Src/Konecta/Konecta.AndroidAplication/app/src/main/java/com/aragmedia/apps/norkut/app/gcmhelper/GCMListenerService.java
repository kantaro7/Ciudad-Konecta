package com.aragmedia.apps.norkut.app.gcmhelper;

import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.media.RingtoneManager;
import android.net.Uri;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.preference.PreferenceManager;
import android.support.v4.app.NotificationCompat;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.MainActivity;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.RequestBeneficiosKonectado;
import com.aragmedia.apps.norkut.data.ResponseBeneficioKonectado;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.android.gms.gcm.GcmListenerService;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.Date;
import java.util.List;
import java.util.concurrent.ExecutorService;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 28-04-2016. to ciudadKonecta-Norkut
 */
public class GCMListenerService extends GcmListenerService{
    private static final String TAG = "MyGcmListenerService";

    private static final String SCHEME = "istodevelopscheme";
    private static final String MSG_TYPE = "msgtype";
    private static final String MSG_CONTENT = "msgcontent";

    private static final int NEW_BENEFITS = 0;
    private static final int CUSTOM_MSG = 1;
    @SuppressWarnings("ConstantConditions")
    @Override
    public void onMessageReceived(String from, Bundle data) {
        //super.onMessageReceived(from, data);
        boolean DevelopScheme = true;
        if (data.getString(SCHEME) != null && data.getString(MSG_TYPE) != null
                && data.getString(MSG_CONTENT) != null) {
            DevelopScheme = Integer.valueOf(data.getString(SCHEME)) == 0;
            int TipoMsg = Integer.valueOf(data.getString(MSG_TYPE));
            String Contenido = data.getString(MSG_CONTENT);
            Log.d(TAG, "From: " + from);
            Log.d(TAG, "Datos: " + "" + DevelopScheme + " " + TipoMsg + " " + Contenido);
            if (DevelopScheme == ServerApiUrl.isDevelopScheme) {
                switch (TipoMsg) {
                    case NEW_BENEFITS:
                        long pCodBeneficio = Long.valueOf(Contenido);
                        onNewBenefitReceived(pCodBeneficio);
                        break;
                    case CUSTOM_MSG:
                        onNewMsgReceived(Contenido);
                        break;
                }

            }
        }
    }
    private void onNewBenefitReceived(long pCodBeneficio) {
        SharedPreferences sharedPreferences = PreferenceManager.getDefaultSharedPreferences(this);
        Log.i(TAG, "Inicia Carga del ContentProvider");
        if ((Usuario.getUserFromDefaultUsing(this).getName()!=null) &&
                (sharedPreferences.getBoolean(getString(R.string.pref_NewBenefit_Notifications), true))){
            new getBenefits(pCodBeneficio).execute();
        }else{
            Log.i(TAG, "Notificaciones Nuevo Beneficio Desactivadas");
            this.stopSelf();
        }
    }
    private void onNewMsgReceived(String pMsg){
        NotificationHelper.showNotification(getString(R.string.app_name),
                pMsg,
                0,
                AlarmInitializer.NEW_GCMMESSAGE,
                0);
    }

    public class getBenefits extends AsyncTask<Void, Boolean, Boolean>{
        private ServiceApi mApi;
        private List<Beneficio> mList;
        private long CodBeneficioNuevo;

        public getBenefits(long pCodBeneficio) {
            super();
            CodBeneficioNuevo = pCodBeneficio;
        }

        @Override
        protected void onPreExecute() {
            super.onPreExecute();
            Gson gson = new GsonBuilder().registerTypeAdapter(Date.class,
                    new DateJSonDeserializer()).create();
            mApi  = new RestAdapter.Builder()
                    .setLogLevel(RestAdapter.LogLevel.FULL)
                    .setEndpoint(ServerApiUrl.URL)
                    .setConverter(new GsonConverter(gson))
                    .build()
                    .create(ServiceApi.class);
        }

        @Override
        protected Boolean doInBackground(Void... params) {
            ResponseBeneficioKonectado response = mApi
                    .getBeneficiosKonectado(new RequestBeneficiosKonectado(Usuario.getUserFromDefault().getCodigo(),
                            2));
            if (response.getData() != null){
                mList = response.getData();
                return true;
            }
            return false;
        }

        @Override
        protected void onPostExecute(Boolean aBoolean) {
            super.onPostExecute(aBoolean);
            for (Beneficio x : mList){
                if (x.getCodigo() == CodBeneficioNuevo)
                    NotificationHelper.showNotification(getString(R.string.app_name),
                            getString(R.string.new_benefit, x.getTitulo()),
                            x.getCodigo(), AlarmInitializer.NEW_BENEFIT_ALARM_ID,
                            x.getCantidadDisponible());
            }
        }
    }
}
