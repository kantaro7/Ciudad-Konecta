package com.aragmedia.apps.norkut.app.notification.notificationservices;

import android.app.IntentService;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.preference.PreferenceManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.notification.ConectivityListener;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.data.Usuario;


/**
 * Created by Ervin.LaRosa on 16/06/2015.
 */
public class NewBenefitService extends IntentService implements Loader.OnLoadCompleteListener<Cursor>{

    public NewBenefitService() {
        super("RemindService");
    }
    CursorLoader mCursorLoader;


    @Override
    public void onCreate() {
        super.onCreate();
        SharedPreferences sharedPreferences = PreferenceManager.getDefaultSharedPreferences(this);
        Log.i("Alarma ", "Inicia Carga del ContentProvider");
        if ((Usuario.getUserFromDefaultUsing(this).getName()!=null) &&
                (sharedPreferences.getBoolean(getString(R.string.pref_NewBenefit_Notifications), true))){
            mCursorLoader = new CursorLoader(this, Contract.GET_NEW_BENEFITS_URI, null, null, null, null);
            mCursorLoader.registerListener(AlarmInitializer.NEW_BENEFIT_ALARM_ID, this);
            mCursorLoader.startLoading();
        }else{
            Log.i("Alarma ", "Notificaciones Nuevo Beneficio Desactivadas");
            this.stopSelf();
        }
    }




    @Override
    protected void onHandleIntent(Intent intent) {

    }

    @Override
    public void onDestroy() {
        if (mCursorLoader!=null){
    //        mCursorLoader.unregisterListener(this);
    //        mCursorLoader.cancelLoad();
    //        mCursorLoader.stopLoading();
        }
        super.onDestroy();
    }

    @Override
    public void onLoadComplete(Loader<Cursor> loader, Cursor data) {
        Log.i("Alarma", "Informacion Cargada Correctamente:");
        if (data==null) {
            Log.i("Cargador segudo plano", "Data Nula");
            if (!MainFragment.isNetworkAvailable(this)){
               // NotificationHelper.saveConectivityNotification(this, ConectivityListener.NEW_BENEFIT, true, 0);
            }
            this.stopSelf();
        }
        else {
            Log.i("Alarma ", "Beneficios Nuevos Cargados al Servicio");
            for (int i = 0; i < data.getCount(); i++)
                if (data.moveToPosition(i)) {
                    NotificationHelper.showNotification(getString(R.string.app_name),
                            getString(R.string.new_benefit, data.getString(data.getColumnIndex(Contract.COLUMN_TITLE))),
                            data.getInt(data.getColumnIndex(Contract.COLUMN_ID)), AlarmInitializer.NEW_BENEFIT_ALARM_ID,
                            data.getInt(data.getColumnIndex(Contract.COLUMN_AVAILABLE)));
                }
            this.stopSelf();
        }
    }
}
