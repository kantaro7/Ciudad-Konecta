package com.aragmedia.apps.norkut.app.gcmhelper;

import android.content.Intent;

import com.google.android.gms.iid.InstanceIDListenerService;

/**
 * Created by Ervin.LaRosa on 28-04-2016. to CiudadKonecta-Norkut
 */
public class InstanciateIDListenerService extends InstanceIDListenerService{
    @Override
    public void onTokenRefresh() {
        Intent intent = new Intent(this, GCMRegistrationIDService.class);
        startService(intent);
    }
}
