package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 03-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class ResponsePerfilAliado {
    @SerializedName("ObtenerPerfilAliadoResult")
    public PerfilAliado mResult;

    public ResponsePerfilAliado(PerfilAliado mResult) {
        this.mResult = mResult;
    }

    public PerfilAliado getmResult() {
        return mResult;
    }

    public void setmResult(PerfilAliado mResult) {
        this.mResult = mResult;
    }
}
