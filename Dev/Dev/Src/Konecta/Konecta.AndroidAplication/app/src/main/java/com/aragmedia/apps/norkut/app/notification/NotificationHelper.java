package com.aragmedia.apps.norkut.app.notification;

import android.app.Activity;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.graphics.BitmapFactory;
import android.media.RingtoneManager;
import android.net.Uri;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentManager;
import android.support.v4.app.FragmentTransaction;
import android.support.v4.app.NotificationCompat;
import android.support.v4.app.TaskStackBuilder;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.app.AppCompatActivity;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.MainActivity;
import com.aragmedia.apps.norkut.app.ProfileActivity;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;

/**
 * Created by Ervin.LaRosa on 15-07-2015.
 */
public class NotificationHelper {

    public static final String NOTIFICATION_URI = "notify_uri";
    public static final String NOTIFICATION_POS = "notify_pos";
    public static final String MSG_CONTENT = "contenido_gcm";

    public static void showNotification(String Title, String Description, long BenefitID, int TypeAction, int position){

        Log.i("Cargador segudo plano", "Mostrar Notificacion");
        Intent rsInt;
        TaskStackBuilder stackBuilder = TaskStackBuilder.create(App.getInstance());

        switch (TypeAction){
            case AlarmInitializer.NEW_BENEFIT_ALARM_ID:
                rsInt = new Intent(App.getInstance(), MainActivity.class);
                rsInt.putExtra(NOTIFICATION_URI, Contract.NET_BENEFIT_COUPONS_URI);
                rsInt.putExtra(NOTIFICATION_POS, position);
                stackBuilder.addParentStack(MainActivity.class);
                break;
            case AlarmInitializer.NEW_EVENT_ALARM_ID:
                rsInt = new Intent(App.getInstance(), MainActivity.class);
                break;
            case AlarmInitializer.OLD_FAVORITE_BENEFIT_ALARM_ID:
                rsInt = new Intent(App.getInstance(), ProfileActivity.class);
                rsInt.putExtra(NOTIFICATION_URI, Contract.NET_FAVORITES_URI);
                rsInt.putExtra(NOTIFICATION_POS, position);
                stackBuilder.addParentStack(ProfileActivity.class);
                break;
            case AlarmInitializer.OLD_FAVORITE_EVENT_ALARM_ID:
                rsInt = new Intent(App.getInstance(), ProfileActivity.class);
                rsInt.putExtra(NOTIFICATION_URI, Contract.NET_PROFILE_EVENTS_URI);
                rsInt.putExtra(NOTIFICATION_POS, position);
                stackBuilder.addParentStack(ProfileActivity.class);
                break;
            case AlarmInitializer.NEW_GCMMESSAGE:
                rsInt = new Intent(App.getInstance(), MainActivity.class);
                rsInt.putExtra(MSG_CONTENT, Description);
                break;
            default:
                rsInt = new Intent(App.getInstance(), ProfileActivity.class);
                break;
        }

        stackBuilder.addNextIntent(rsInt);
        PendingIntent pendingIntent = stackBuilder.getPendingIntent(position, PendingIntent.FLAG_UPDATE_CURRENT);
        Uri defaultSoundUri= RingtoneManager.getDefaultUri(RingtoneManager.TYPE_NOTIFICATION);
        NotificationCompat.Builder mNotificationBuilder = new NotificationCompat.Builder(App.getInstance())
                .setSmallIcon(R.drawable.ic_launcher)
                //.setLargeIcon(BitmapFactory.decodeResource(App.getInstance().getResources(), R.drawable.ic_launcher))
                .setContentTitle(Title)
                .setContentText(Description)
                .setAutoCancel(true)
                .setSound(defaultSoundUri)
                .setContentIntent(pendingIntent);


        NotificationManager notificationManager = (NotificationManager) App.getInstance().getSystemService(App.NOTIFICATION_SERVICE);
        notificationManager.notify((int)BenefitID, mNotificationBuilder.build());
    }
    public static void AutoOpenEvent(int position, Uri mUri, FragmentManager supportedFM, AppCompatActivity activity, int mContainerId){
        if(supportedFM.findFragmentByTag("details") != null)
            return;
        Fragment details = new DetailsFragment();
        Bundle args = new Bundle();
        args.putInt("current",position);
        args.putParcelable("uri", mUri);
        details.setArguments(args);
        FragmentTransaction transaction = supportedFM.beginTransaction()
                .setCustomAnimations(R.anim.abc_slide_in_bottom,R.anim.abc_fade_out)
                .add(mContainerId, details, "details");
        transaction.commitAllowingStateLoss();
        if(activity.getSupportActionBar()!=null)
            activity.getSupportActionBar().hide();
    }
    public static void saveConectivityNotification(Context context, String which, Boolean how){
        SharedPreferences sp = context.getSharedPreferences(context.getString(R.string.service_preferences), Context.MODE_PRIVATE);
        SharedPreferences.Editor edit = sp.edit();
        edit.putBoolean(which, how);
        edit.commit();
    }
}
