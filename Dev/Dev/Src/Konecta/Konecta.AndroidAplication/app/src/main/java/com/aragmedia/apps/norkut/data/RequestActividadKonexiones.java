package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 03/12/2014.
 */
public class RequestActividadKonexiones {

    @SerializedName("CodigoKonectado")
    private long mId;

    @SerializedName("CodigoTipoBeneficio")
    private long Tipo;

    public RequestActividadKonexiones(long mId, long tipe) {
        this.mId = mId;
        this.Tipo = tipe;
    }

    public long getId() {
        return mId;
    }

    public void setId(long id) {
        this.mId = id;
    }

    public long getTipo() {
        return Tipo;
    }

    public void setTipo(long tipo) {
        Tipo = tipo;
    }
}
