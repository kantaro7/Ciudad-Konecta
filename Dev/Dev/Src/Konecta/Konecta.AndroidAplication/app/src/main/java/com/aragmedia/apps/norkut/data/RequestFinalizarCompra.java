package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class RequestFinalizarCompra {
    @SerializedName("pTokenCompra")
    public String mToken;
    @SerializedName("pStatusTransaccion")
    public int mStatus;

    public RequestFinalizarCompra(String mToken, int mStatus) {
        this.mToken = mToken;
        this.mStatus = mStatus;
    }

    public String getmToken() {
        return mToken;
    }

    public void setmToken(String mToken) {
        this.mToken = mToken;
    }

    public int getmStatus() {
        return mStatus;
    }

    public void setmStatus(int mStatus) {
        this.mStatus = mStatus;
    }
}
