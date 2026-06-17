package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 27-05-2016. to CiudadKonecta-Norkut
 */
public class ResponseCancelarCompra {
    @SerializedName("CancelarCompraBeneficioResult")
    public int mResult;

    public ResponseCancelarCompra(int mResult) {
        this.mResult = mResult;
    }

    public int getmResult() {
        return mResult;
    }

    public void setmResult(int mResult) {
        this.mResult = mResult;
    }
}
