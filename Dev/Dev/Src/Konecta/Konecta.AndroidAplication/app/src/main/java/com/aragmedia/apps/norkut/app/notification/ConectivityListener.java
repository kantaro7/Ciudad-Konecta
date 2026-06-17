package com.aragmedia.apps.norkut.app.notification;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.notification.notificationservices.OldBenefitsService;
import com.aragmedia.apps.norkut.app.notification.notificationservices.OldEventsService;

/**
 * Created by Ervin.LaRosa on 21-07-2015.
 */
public class ConectivityListener extends BroadcastReceiver {
    public static final String NEW_BENEFIT = "new_benefit";
    public static final String NEW_BENEFIT_CODE = "new_benefit_code";
    public static final String NEW_EVENT = "new_event";
    public static final String OLD_BENEFIT = "old_benefit";
    public static final String OLD_EVENT = "old_event";
    @Override
    public void onReceive(Context context, Intent intent) {

        SharedPreferences AttempService = context.getSharedPreferences(context.getString(R.string.service_preferences), Context.MODE_PRIVATE);
        if (MainFragment.isNetworkAvailable(context)) {
         /*   if (AttempService.getBoolean(NEW_BENEFIT, false)) {
                Log.i("Alarma ", "Iniciando Alarma Nuevo Beneficio Pendiente");
                Intent mIntent = new Intent(context, NewBenefitGCMService.class);
                if (AttempService.getLong(NEW_BENEFIT_CODE, 0) != 0) mIntent.putExtra(NEW_BENEFIT_CODE, AttempService.getLong(NEW_BENEFIT_CODE, 0));
                context.startService(mIntent);
                NotificationHelper.saveConectivityNotification(context, ConectivityListener.NEW_BENEFIT, false, 0);
            }*/
            if (AttempService.getBoolean(OLD_BENEFIT, false)) {
                Log.i("Alarma ", "Iniciando Alarma Viejo Beneficio Pendiente");
                context.startService(new Intent(context, OldBenefitsService.class));
                NotificationHelper.saveConectivityNotification(context, ConectivityListener.OLD_BENEFIT, false);
            }
            if (AttempService.getBoolean(OLD_EVENT, false)) {
                Log.i("Alarma ", "Iniciando Alarma Viejo Evento Pendiente");
                context.startService(new Intent(context, OldEventsService.class));
                NotificationHelper.saveConectivityNotification(context, ConectivityListener.OLD_EVENT, false);
            }
        }
    }
}
