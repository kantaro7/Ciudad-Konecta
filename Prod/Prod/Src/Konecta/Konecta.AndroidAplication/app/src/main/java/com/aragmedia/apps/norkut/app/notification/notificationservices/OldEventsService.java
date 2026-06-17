package com.aragmedia.apps.norkut.app.notification.notificationservices;

import android.app.IntentService;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.content.Intent;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.preference.PreferenceManager;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.notification.ConectivityListener;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.data.Usuario;

import java.util.concurrent.TimeUnit;

/**
 * Created by Ervin.LaRosa on 15-07-2015.
 */
public class OldEventsService extends IntentService implements Loader.OnLoadCompleteListener<Cursor>{

    CursorLoader mCursorLoader;

    public OldEventsService() {
        super("RemindService");
        Log.i("Alarma ", "New Benefit Service");
    }

    @Override
    public void onCreate() {
        super.onCreate();
        SharedPreferences sharedPreferences = PreferenceManager.getDefaultSharedPreferences(this);
        Log.i("Alarma ", "Old Event Service");
        if (Usuario.getUserFromDefaultUsing(this).getName()!=null &&
                sharedPreferences.getBoolean(getString(R.string.pref_OldFavoriteEvents_Notifications), true)){
            mCursorLoader = new CursorLoader(this, Contract.NET_PROFILE_EVENTS_URI, null, null, null, null);
            mCursorLoader.registerListener(AlarmInitializer.OLD_FAVORITE_EVENT_ALARM_ID, this);
            mCursorLoader.startLoading();
        }else{
            Log.i("Alarma ", "Notificaciones Eventos Viejos Desactivadas");
        }


    }

    @Override
    protected void onHandleIntent(Intent intent) {

    }

    @Override
    public void onLoadComplete(Loader<Cursor> loader, Cursor data) {
        if (data==null){
            if (!MainFragment.isNetworkAvailable(this)){
                NotificationHelper.saveConectivityNotification(this, ConectivityListener.OLD_EVENT, true);
            }
        }else {
            for (int i = 0; i < data.getCount(); i++) {
                if (data.moveToPosition(i)) {
                    long x = TimeUnit.MILLISECONDS.toDays(System.currentTimeMillis());
                    long t = TimeUnit.MILLISECONDS.toDays(data.getLong(data.getColumnIndex(Contract.COLUMN_END)));
                    long exactly = t-x;
                //long mmm = TimeUnit.MILLISECONDS.toHours(data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - System.currentTimeMillis());
                       //if (mmm <= 24 && mmm > 0){
                    if (exactly == 1){
             //       if (TimeUnit.HOURS.toHours(data.getLong(data.getColumnIndex(Contract.COLUMN_END)) -
             //               (data.getLong(data.getColumnIndex(Contract.COLUMN_END))) - 86300000L) <= 24) {

                        Log.i("Alarma ", "" + TimeUnit.HOURS.toHours(data.getLong(data.getColumnIndex(Contract.COLUMN_END))) + " - " + TimeUnit.HOURS.toHours(data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - 86300000L) + " = " +
                                TimeUnit.HOURS.toHours(data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - data.getLong(data.getColumnIndex(Contract.COLUMN_END)) - 86300000L));

                        NotificationHelper.showNotification(getString(R.string.app_name),
                                getString(R.string.old_event, data.getString(data.getColumnIndex(Contract.COLUMN_TITLE))),
                                data.getInt(data.getColumnIndex(Contract.COLUMN_ID)), AlarmInitializer.OLD_FAVORITE_EVENT_ALARM_ID, i);
                    }
                }
            }
        }
    }
}
