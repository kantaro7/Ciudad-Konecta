package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 26-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseReComprarBeneficio {
    @SerializedName("ReiniciarCompraBeneficiosResult")
    public String pCodToken;

    public ResponseReComprarBeneficio(String pCodToken) {
        this.pCodToken = pCodToken;
    }

    public String getpCodToken() {
        return pCodToken;
    }

    public void setpCodToken(String pCodToken) {
        this.pCodToken = pCodToken;
    }
}
