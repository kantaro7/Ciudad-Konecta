package com.aragmedia.apps.norkut.app.notification;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ComponentInfo;
import android.util.Log;

import com.aragmedia.apps.norkut.app.notification.notificationservices.NewBenefitService;
import com.aragmedia.apps.norkut.app.notification.notificationservices.OldBenefitsService;
import com.aragmedia.apps.norkut.app.notification.notificationservices.OldEventsService;

/**
 * Created by Ervin.LaRosa on 16/06/2015.
 */
public class AlarmReceiver extends BroadcastReceiver{
    /**
     * Using to receive when system trigger the alarm
     * trigger the service
     */
    private static final String TAG = ComponentInfo.class.getCanonicalName();

    @Override
    public void onReceive(Context context, Intent intent) {
        Log.d(TAG, "Recibio una alerta");

        //WakeReminderIntentService.acquireStaticLock(context);

        Intent iService;
        iService = new Intent(context, NewBenefitService.class);
        iService.putExtra(AlarmTrigger.ID_ALARM, intent.getIntExtra(AlarmTrigger.ID_ALARM, -1));
        Log.i("Alarma ", "Alarma Recibida");
        context.startService(getService(intent.getIntExtra(AlarmTrigger.ID_ALARM, -1), context));
    }
    private Intent getService (int which, Context context){
        switch (which){
            case AlarmInitializer.NEW_BENEFIT_ALARM_ID:
                Log.i("Alarma ", "Devuelve Nuevo Beneficio Service");
                return new Intent(context, NewBenefitService.class);
            case AlarmInitializer.NEW_EVENT_ALARM_ID:
                Log.i("Alarma ", "Devuelve Nuevo Evento Service");
                return null;
            case AlarmInitializer.OLD_FAVORITE_BENEFIT_ALARM_ID:
                Log.i("Alarma ", "Devuelve Viejo Beneficio Service");
                return new Intent(context, OldBenefitsService.class);
            case AlarmInitializer.OLD_FAVORITE_EVENT_ALARM_ID:
                Log.i("Alarma ", "Devuelve Viejo Evento Service");
                return new Intent(context, OldEventsService.class);
            default:
                return null;
        }
    }
}

