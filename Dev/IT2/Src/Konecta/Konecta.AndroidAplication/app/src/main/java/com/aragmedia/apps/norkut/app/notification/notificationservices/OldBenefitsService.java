package com.aragmedia.apps.norkut.app.notification.notificationservices;

import android.app.IntentService;
import android.content.Intent;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.preference.PreferenceManager;
import android.provider.Settings;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.CacheHelper;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.notification.ConectivityListener;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.data.Usuario;

import java.util.Calendar;
import java.util.TimeZone;
import java.util.concurrent.TimeUnit;

/**
 * Created by Ervin.LaRosa on 15-07-2015.
 */
public class OldBenefitsService extends IntentService implements CursorLoader.OnLoadCompleteListener<Cursor>{

    CursorLoader mCursorLoader;
    public OldBenefitsService() {
        super("ReminderService");
    }

    @Override
    public void onCreate() {
        super.onCreate();
        SharedPreferences sharedPreferences = PreferenceManager.getDefaultSharedPreferences(this);
        Log.i("Alarma ", "Old Event Service");
        if (Usuario.getUserFromDefaultUsing(this).getName()!=null &&
                sharedPreferences.getBoolean(getString(R.string.pref_OldFavoriteBenefits_Notifications), true)){
            mCursorLoader = new CursorLoader(this, Contract.NET_FAVORITES_URI, null, null, null, null);
            mCursorLoader.registerListener(AlarmInitializer.OLD_FAVORITE_BENEFIT_ALARM_ID, this);
            mCursorLoader.startLoading();
        }else{
            Log.i("Alarma ", "Notificaciones Beneficios Viejos Desactivadas");
        }
    }

    @Override
    protected void onHandleIntent(Intent intent) {

    }

    @Override
    public void onLoadComplete(Loader<Cursor> loader, Cursor data) {
        if (data==null){
            if (!MainFragment.isNetworkAvailable(this)){
                NotificationHelper.saveConectivityNotification(this, ConectivityListener.OLD_BENEFIT, true);
            }
        }else {
            data.moveToFirst();
            for (int i = 0; i < data.getCount(); i++) {
                if (data.moveToPosition(i)) {
                    Log.i("Alarma ", "Si " + TimeUnit.MILLISECONDS.toDays(data.getLong(data.getColumnIndex(Contract.COLUMN_END))) + " - " + TimeUnit.MILLISECONDS.toDays(System.currentTimeMillis()) +
                            " = " + TimeUnit.MILLISECONDS.toDays((data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - System.currentTimeMillis())));
                    if (TimeUnit.MILLISECONDS.toDays(data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - System.currentTimeMillis()) == 6) {
                        try {
                            if (CacheHelper.checkCodeinCache(data.getInt(data.getColumnIndex(Contract.COLUMN_ID)))) {
                                NotificationHelper.showNotification(getString(R.string.app_name),
                                        getString(R.string.old_benefit, data.getString(data.getColumnIndex(Contract.COLUMN_TITLE))),
                                        data.getInt(data.getColumnIndex(Contract.COLUMN_ID)), AlarmInitializer.OLD_FAVORITE_BENEFIT_ALARM_ID, i);
                                CacheHelper.saveCodetoCache(data.getInt(data.getColumnIndex(Contract.COLUMN_ID)));
                            }
                        } catch (Exception ex) {
                            NotificationHelper.showNotification(getString(R.string.app_name),
                                    getString(R.string.old_benefit, data.getString(data.getColumnIndex(Contract.COLUMN_TITLE))),
                                    data.getInt(data.getColumnIndex(Contract.COLUMN_ID)), AlarmInitializer.OLD_FAVORITE_BENEFIT_ALARM_ID, i);
                            Log.i("Alarma ", "No se pudo Guardar el Codigo en el Archivo Motivo: " + ex);
                        }
                    }
                }
            }
        }
        /**for (int i = 0; i < data.getCount(); i++) {
         if (data.moveToPosition(i)) {
         // if (System.currentTimeMillis() < data.getLong(data.getColumnIndex(Contract.COLUMN_END))) {
         showNotification(data.getString(data.getColumnIndex(Contract.COLUMN_TITLE)),
         data.getString(data.getColumnIndex(Contract.COLUMN_DESCRIPTION)),
         data.getInt(data.getColumnIndex(Contract.COLUMN_ID)));
         //   }
         }
         }**/
    }
}
