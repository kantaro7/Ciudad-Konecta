package com.aragmedia.apps.norkut.data;

import retrofit.RestAdapter;

/**
 * Created by 1 on 14-10-2014.
 */
public class ServerInterface {

    private static final String sPath="http:\\";

    private static ServerInterface sInstance;

    public static ServerInterface getInstance(){
        if(sInstance==null){
            final RestAdapter adapter=new RestAdapter.Builder().setEndpoint(sPath).build();
            sInstance=adapter.create(ServerInterface.class);
        }
        return sInstance;
    }



}
