package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseComprarBeneficio {
    @SerializedName("ComprarBeneficiosResult")
    public String pCodToken;

    public ResponseComprarBeneficio(String pCodToken) {
        this.pCodToken = pCodToken;
    }

    public String getpCodToken() {
        return pCodToken;
    }

    public void setpCodToken(String pCodToken) {
        this.pCodToken = pCodToken;
    }
}
