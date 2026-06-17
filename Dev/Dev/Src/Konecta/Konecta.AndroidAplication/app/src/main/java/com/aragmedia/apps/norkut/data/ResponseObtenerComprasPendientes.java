package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 22-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseObtenerComprasPendientes {
    @SerializedName("ObtenerComprasPendientesKonectadoResult")
    public ArrayList<Compra> mResult;

    public ResponseObtenerComprasPendientes(ArrayList<Compra> mResult) {
        this.mResult = mResult;
    }

    public ArrayList<Compra> getResult() {
        return mResult;
    }

    public void setResult(ArrayList<Compra> mResult) {
        this.mResult = mResult;
    }
}
