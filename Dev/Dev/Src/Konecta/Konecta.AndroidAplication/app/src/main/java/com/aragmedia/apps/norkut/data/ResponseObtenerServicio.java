package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 23-05-2016. to CiudadKonecta-Norkut
 */
public class ResponseObtenerServicio {
    @SerializedName("ObtenerServiciosResult")
    public ArrayList<PerfilAliado> mResult;

    public ResponseObtenerServicio(ArrayList<PerfilAliado> mResult) {
        this.mResult = mResult;
    }

    public PerfilAliado getResult() {
        if (mResult != null && mResult.size() > 0) return  mResult.get(0);
        else return null;
    }

    public void setResult(ArrayList<PerfilAliado> mResult) {
        this.mResult = mResult;
    }
}
