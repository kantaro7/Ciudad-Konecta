package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 23-05-2016. to CiudadKonecta-Norkut
 */
public class RequestObtenerServicio {
    @SerializedName("pCodServicio")
    public long mCodServicio;

    public RequestObtenerServicio(long mCodServicio) {
        this.mCodServicio = mCodServicio;
    }

    public long getmCodServicio() {
        return mCodServicio;
    }

    public void setmCodServicio(long mCodServicio) {
        this.mCodServicio = mCodServicio;
    }
}
