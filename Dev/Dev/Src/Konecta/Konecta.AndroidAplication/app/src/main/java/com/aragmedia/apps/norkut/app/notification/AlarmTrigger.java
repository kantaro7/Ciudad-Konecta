package com.aragmedia.apps.norkut.app.notification;

import android.app.AlarmManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.util.Log;

import java.util.Calendar;

/**
 * Created by Ervin.LaRosa on 16/06/2015.
 */
public class AlarmTrigger {
    /**
     * Create a schedule the alarms
     */
    public static final String ID_ALARM = "alarm_extra";
    private Context mContext;
    private AlarmManager mAlarmManager;

    public AlarmTrigger(Context context){
        mContext = context;
        mAlarmManager = (AlarmManager) context.getSystemService(Context.ALARM_SERVICE);
    }
    public void setReminder (int idTask, Calendar when){
        Intent i = new Intent(mContext, AlarmReceiver.class);
        i.putExtra(ID_ALARM, idTask);

        PendingIntent pendingIntent = PendingIntent.getBroadcast(mContext, idTask, i, PendingIntent.FLAG_UPDATE_CURRENT);
        //long time =System.currentTimeMillis()+60000;//+2100000;
        Log.d("Time", "Miliseconds: " + when.getTimeInMillis());
        when.setTimeInMillis(when.getTimeInMillis());// - 1800000L);
        Log.i("Alarma ", "Alarma Inicio en: " + when.getTime());
        mAlarmManager.setInexactRepeating(AlarmManager.RTC_WAKEUP, (when.getTimeInMillis()), /*interval*/ AlarmManager.INTERVAL_DAY, pendingIntent);
    }
}
