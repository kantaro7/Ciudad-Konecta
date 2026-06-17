package com.aragmedia.apps.norkut.app.api;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.SharedPreferences;
import android.net.Uri;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.MainActivity;

import java.util.concurrent.TimeUnit;

/**
 * Created by Ervin.LaRosa on 02-09-2015. to ciudadKonecta-Norkut
 */
public class ControlVersioner {
    public final static int CURRENT_VERSION = 0;
    public final static int RECOMENT_UPDATE_VERSION = 1;
    public final static int FORCE_UPDATE_VERSION = 2;
    public final static int CANNOT_DETERMINATE_VERSION = 3;
    public final static String VERSTION_TIME = "version_time";
    public final static String VERSTION_VERIFIED = "version_verified";
    public final static String appName = "com.aragmedia.apps.norkut";
    public static Dialog ForceUpgrade(final Activity activity) {
        return new AlertDialog.Builder(activity).setPositiveButton(R.string.ok, new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                activity.startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse("market://details?id=" + appName)));
            }
        }).setNegativeButton("Salir", new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                activity.finish();
            }
        }).setTitle(R.string.update)
                .setMessage(R.string.force_update_title)
                .create();
    }
    public static Dialog RecomentUpgrade (final Activity activity) {
        return new AlertDialog.Builder(activity).setPositiveButton(R.string.ok, new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                activity.startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse("market://details?id=" + appName)));
            }
        }).setNegativeButton("Luego", new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                activity.startActivity(new Intent(activity, MainActivity.class));
                activity.finish();
            }
        }).setTitle("Actualizacion")
                .setMessage(R.string.recoment_update)
                .setCancelable(false)
                .create();
    }
    public static Boolean isNecesaryVerify(){
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("VERSIONER", Context.MODE_PRIVATE);
        return (TimeUnit.MILLISECONDS.toMinutes(System.currentTimeMillis() - preferences.getLong(VERSTION_TIME, 0)) > 30);
    }
    public static Boolean NeedToUpdate(){
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("VERSIONER", Context.MODE_PRIVATE);
        return (preferences.getBoolean(VERSTION_VERIFIED, false));
    }
    public static void SaveTimeToVerify(long time){
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("VERSIONER", Context.MODE_PRIVATE);
        SharedPreferences.Editor editor = preferences.edit();
        editor.putLong(VERSTION_TIME, time);
        editor.commit();
    }
    public static void SaveForceUpdate(Boolean value){
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("VERSIONER", Context.MODE_PRIVATE);
        SharedPreferences.Editor editor = preferences.edit();
        editor.putBoolean(VERSTION_VERIFIED, value);
        editor.commit();
    }
}
