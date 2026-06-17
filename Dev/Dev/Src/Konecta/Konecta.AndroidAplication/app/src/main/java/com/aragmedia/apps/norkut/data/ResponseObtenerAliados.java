package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 03-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class ResponseObtenerAliados {
    @SerializedName("ObtenerAliadosResult")
    ArrayList<PerfilAliado> mListData;

    public ResponseObtenerAliados(ArrayList<PerfilAliado> mListData) {
        this.mListData = mListData;
    }

    public ArrayList<PerfilAliado> getmListData() {
        return mListData;
    }

    public void setmListData(ArrayList<PerfilAliado> mListData) {
        this.mListData = mListData;
    }
}
