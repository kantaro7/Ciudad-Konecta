package com.aragmedia.apps.norkut.app;

import android.accounts.AccountManager;
import android.app.Application;
import com.crashlytics.android.Crashlytics;
import com.squareup.okhttp.Cache;
import com.squareup.okhttp.OkHttpClient;
import com.squareup.picasso.LruCache;
import com.squareup.picasso.OkHttpDownloader;
import com.squareup.picasso.Picasso;

import io.fabric.sdk.android.Fabric;

/**
 * Created by 1 on 14-10-2014.
 */
public class App extends Application {

    private static App sInstance;

    private Picasso mPicasso;

    @Override
    public void onCreate() {
        super.onCreate();
        Fabric.with(this, new Crashlytics());
        sInstance = this;

        long maxMem = Runtime.getRuntime().maxMemory();
        int picassoMem = (int) Math.round((double) maxMem * 0.3);

        mPicasso = new Picasso.Builder(this)
                .downloader(new OkHttpDownloader(getBaseContext()))
                .memoryCache(new LruCache(picassoMem))
                .build();

        mPicasso.setIndicatorsEnabled(true);
        mPicasso.setLoggingEnabled(true);
    }

    public static App getInstance() {
        return sInstance;
    }

    public Picasso getPicasso(){ return mPicasso; }
}
