package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseFinalizarCompra {
    @SerializedName("FinalizarTransaccionCompraBeneficioResult")
    public String mResult;


    public ResponseFinalizarCompra(String mResult) {
        this.mResult = mResult;
    }

    public String getmResult() {
        return mResult;
    }

    public void setmResult(String mResult) {
        this.mResult = mResult;
    }
}
