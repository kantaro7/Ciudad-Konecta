package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 04-09-2015. to ciudadKonecta-Norkut
 */
public class RequestUpdate {
    @SerializedName("NumeroVersion")
    private int NVersion;

    public RequestUpdate(int NVersion) {
        this.NVersion = NVersion;
    }

    public int getNVersion() {
        return NVersion;
    }

    public void setNVersion(int NVersion) {
        this.NVersion = NVersion;
    }
}
