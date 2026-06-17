package com.aragmedia.apps.norkut.app.notification;

import android.app.AlarmManager;
import android.content.Context;
import android.util.Log;

import java.util.Calendar;

/**
 * Created by Ervin.LaRosa on 17-06-2015.
 */
public class AlarmInitializer {
    /**
     * Using to initialize all alarms
     */

    public static final int NEW_BENEFIT_ALARM_ID = 0;
    public static final int NEW_EVENT_ALARM_ID = 1;
    public static final int OLD_FAVORITE_BENEFIT_ALARM_ID = 2;
    public static final int OLD_FAVORITE_EVENT_ALARM_ID = 3;
    public static final int NEW_GCMMESSAGE = 4;
    /**
     * Method to initialize the alarm
     * @param context
     */
    public void ActiveAlarm(Context context){
        ActiveNewEventAlarm(context);
        ActiveOldBenefitFavoriteAlarm(context);
        ActiveOldEventFavoriteAlarm(context);
    }
    private void ActiveNewEventAlarm(Context context){
        Calendar mCalendar = Calendar.getInstance();
        mCalendar.set(Calendar.HOUR_OF_DAY, 8);
        mCalendar.set(Calendar.MINUTE, 30);
        Log.i("Alarma ", "Alarma Nuevos Beneficios iniciada a: " + mCalendar.getTime());
        new AlarmTrigger(context).setReminder(NEW_BENEFIT_ALARM_ID, mCalendar);
    }
    private void ActiveOldBenefitFavoriteAlarm(Context context){
        Calendar mCalendar = Calendar.getInstance();
        mCalendar.set(Calendar.HOUR_OF_DAY, 12);
        mCalendar.set(Calendar.MINUTE, 30);
        Log.i("Alarma ", "Alarma Viejos Beneficios iniciada a: " + mCalendar.getTime());
        new AlarmTrigger(context).setReminder(OLD_FAVORITE_BENEFIT_ALARM_ID, mCalendar);
    }
    private void ActiveOldEventFavoriteAlarm(Context context){
        Calendar mCalendar = Calendar.getInstance();
        mCalendar.set(Calendar.HOUR_OF_DAY, 16);
        mCalendar.set(Calendar.MINUTE, 30);
        Log.i("Alarma ", "Alarma Viejos Eventos iniciada a: " + mCalendar.getTime());
        new AlarmTrigger(context).setReminder(OLD_FAVORITE_EVENT_ALARM_ID, mCalendar);
    }
}
