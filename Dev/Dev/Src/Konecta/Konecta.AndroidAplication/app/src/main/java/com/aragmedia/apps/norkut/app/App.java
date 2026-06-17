package com.aragmedia.apps.norkut.app;

import android.app.Application;

import com.squareup.picasso.LruCache;
import com.squareup.picasso.OkHttpDownloader;
import com.squareup.picasso.Picasso;


/**
 * Created by 1 on 14-10-2014.
 */
public class App extends Application {

    private static App sInstance;

    private Picasso mPicasso;

    @Override
    public void onCreate() {
        super.onCreate();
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
