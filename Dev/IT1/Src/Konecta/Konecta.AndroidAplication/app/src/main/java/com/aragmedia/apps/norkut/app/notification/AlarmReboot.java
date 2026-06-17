package com.aragmedia.apps.norkut.app.notification;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;

import com.aragmedia.apps.norkut.app.App;

/**
 * Created by Ervin.LaRosa on 20-07-2015.
 */
public class AlarmReboot extends BroadcastReceiver {
    @Override
    public void onReceive(Context context, Intent intent) {
        if (intent.getAction().equals("android.intent.action.BOOT_COMPLETED")){
            new AlarmInitializer().ActiveAlarm(App.getInstance());
        }
    }
}
