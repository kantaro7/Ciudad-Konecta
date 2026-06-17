package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 18-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseInsertarItemCarrito {
    @SerializedName("InsertarItemCarritoCompraKonectadoResult")
    public int mResult;

    public ResponseInsertarItemCarrito(int mResult) {
        this.mResult = mResult;
    }

    public int getResult() {
        return mResult;
    }

    public void setResult(int mResult) {
        this.mResult = mResult;
    }
}
