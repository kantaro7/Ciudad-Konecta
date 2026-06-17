package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class RequestKonectadoToken {
    @SerializedName("pTokenCompra")
    public String mToken;
    @SerializedName("pCodKonectado")
    public long mUser;

    public RequestKonectadoToken(String mToken, long mUser) {
        this.mToken = mToken;
        this.mUser = mUser;
    }

    public String getmToken() {
        return mToken;
    }

    public void setmToken(String mToken) {
        this.mToken = mToken;
    }

    public long getmStatus() {
        return mUser;
    }

    public void setmStatus(int mStatus) {
        this.mUser = mStatus;
    }
}
