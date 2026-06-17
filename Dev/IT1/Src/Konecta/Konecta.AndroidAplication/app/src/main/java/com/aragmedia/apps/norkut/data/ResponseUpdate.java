package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 04-09-2015. to ciudadKonecta-Norkut
 */
public class ResponseUpdate {
    @SerializedName("VerificarVersionResult")
    private int mCodigoRespuesta;

    public ResponseUpdate(int mCodigoRespuesta) {
        this.mCodigoRespuesta = mCodigoRespuesta;
    }

    public int getCodigoRespuesta() {
        return mCodigoRespuesta;
    }

    public void setCodigoRespuesta(int mCodigoRespuesta) {
        this.mCodigoRespuesta = mCodigoRespuesta;
    }
}
