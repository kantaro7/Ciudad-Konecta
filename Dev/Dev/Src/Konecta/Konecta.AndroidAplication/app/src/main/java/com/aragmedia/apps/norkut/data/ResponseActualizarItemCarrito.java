package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 19-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseActualizarItemCarrito {
    @SerializedName("ActualizarItemCarritoCompraKonectadoResult")
    public int mResult;

    public ResponseActualizarItemCarrito(int mResult) {
        this.mResult = mResult;
    }

    public int getResult() {
        return mResult;
    }

    public void setResult(int mResult) {
        this.mResult = mResult;
    }
}
