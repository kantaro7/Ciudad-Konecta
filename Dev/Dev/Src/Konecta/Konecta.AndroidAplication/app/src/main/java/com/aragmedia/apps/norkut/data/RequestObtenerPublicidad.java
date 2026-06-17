package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 14-06-2016. to CiudadKonecta-Norkut
 */
public class RequestObtenerPublicidad {
    @SerializedName("pEmpresa")
    public long mCodEmpresa;

    public RequestObtenerPublicidad(long mCodEmpresa) {
        this.mCodEmpresa = mCodEmpresa;
    }

    public long getmCodEmpresa() {
        return mCodEmpresa;
    }

    public void setmCodEmpresa(long mCodEmpresa) {
        this.mCodEmpresa = mCodEmpresa;
    }

}
