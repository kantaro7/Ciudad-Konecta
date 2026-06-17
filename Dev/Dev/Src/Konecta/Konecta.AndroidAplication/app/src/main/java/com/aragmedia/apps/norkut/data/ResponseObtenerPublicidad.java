package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 14-06-2016. to CiudadKonecta-Norkut
 */
public class ResponseObtenerPublicidad {
    @SerializedName("ObtenerPublicidadAliadosResult")
    public ArrayList<PublicidadAliado> mResult;

    public ResponseObtenerPublicidad(ArrayList<PublicidadAliado> mResult) {
        this.mResult = mResult;
    }

    public ArrayList<PublicidadAliado> getResult() {
        return mResult;
    }

    public void setResult(ArrayList<PublicidadAliado> mResult) {
        this.mResult = mResult;
    }
}
