package com.aragmedia.apps.norkut.app.content;

import android.content.Context;
import android.content.SharedPreferences;
import android.util.Log;

import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.InformacionVenta;

import java.io.IOException;
import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.Locale;
import java.util.concurrent.TimeUnit;

/**
 * Created by Ervin.LaRosa on 21-04-2016. to ciudadKonecta-Norkut
 */
public class PaymentOperationsHelper {
    private static final String PREFERENCES_TOKEN = "IdToken";
    private static final String PREFERENCES_STATUS = "StatusToken";
    private static final String PREFERENCES_BACKUP_NAME = "BuyBackUp";
    private static final String PREFERENCES_NAME = "BUY_TOKEN";

    public static void initToken(String pToken){
        SharedPreferences preferences = App.getInstance().getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE);
        SharedPreferences.Editor edit = preferences.edit();
        edit.putString(PREFERENCES_TOKEN, pToken);
        edit.putBoolean(PREFERENCES_STATUS, false);
        edit.apply();
    }
    public static void backUpBuy(ArrayList<Compra> pInfo){
        try{
            CacheHelper.saveToCache(pInfo, PREFERENCES_BACKUP_NAME);
        }catch (IOException ex){
            Log.i("BackUp", ex.getMessage());
        }
    }
    public static ArrayList<Compra> getBackUpBuy(){
        try{
            ArrayList<Compra> mData = CacheHelper.getFromCache(PREFERENCES_BACKUP_NAME, Compra.TYPE_TOKEN.getType());
            return (mData != null) ? mData : new ArrayList<Compra>();
        }catch (IOException ex){
            Log.i("BackUp", ex.getMessage());
            return null;
        }
    }
    public static void saveStatusToken(boolean status){
        SharedPreferences preferences = App.getInstance().getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE);
        SharedPreferences.Editor edit = preferences.edit();
        edit.putBoolean(PREFERENCES_STATUS, status);
        edit.apply();
    }

    public static String getLastToken(){
        SharedPreferences preferences = App.getInstance().getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE);
        return (preferences.getString(PREFERENCES_TOKEN, null));
    }
    public static boolean getStatusToken(){
        SharedPreferences preferences = App.getInstance().getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE);
        return  (preferences.getBoolean(PREFERENCES_STATUS, true));
    }
    public static void finishLastToken(){
        backUpBuy(new ArrayList<Compra>());
        initToken("");
        saveStatusToken(true);
    }
    public static String ToMoneyString(float value){
        try{
            Locale locale = new Locale("es", "VE");
            NumberFormat currencyFormatter = NumberFormat.getCurrencyInstance(locale);
            return currencyFormatter.format(value);
        }catch (NumberFormatException ex){
            return String.valueOf(value);
        }

    }
    public static void saveBuyCarState(int itemCount){
        if (itemCount != -1) {
            SharedPreferences preferences = App.getInstance().getSharedPreferences("buyCarStatus", Context.MODE_PRIVATE);
            SharedPreferences.Editor edit = preferences.edit();
            if (itemCount > 0) {
                edit.putBoolean("buyCarStatus", true);
                edit.apply();
            } else {
                edit.putBoolean("buyCarStatus", false);
                edit.apply();
            }
        }
    }
    public static boolean getBuyCarState(){
        SharedPreferences preferences = App.getInstance().getSharedPreferences("buyCarStatus", Context.MODE_PRIVATE);
        return  (preferences.getBoolean("buyCarStatus", false));
    }
}
