package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 16-03-2016. to ciudadKonecta-Norkut
 */
public class RequestObtenerListaServicios {
    @SerializedName("codIteracion")
    private long mCodigo;

    public RequestObtenerListaServicios(long mCodigo) {
        this.mCodigo = mCodigo;
    }

    public long getmCodigo() {
        return mCodigo;
    }

    public void setmCodigo(long mCodigo) {
        this.mCodigo = mCodigo;
    }
}
