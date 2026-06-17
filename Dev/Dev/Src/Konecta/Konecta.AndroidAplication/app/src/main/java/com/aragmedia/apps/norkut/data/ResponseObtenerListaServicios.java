package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 16-03-2016. to ciudadKonecta-Norkut
 */
public class ResponseObtenerListaServicios {
    @SerializedName("ObtenerListaServiciosResult")
    private ArrayList<TipoServicio> mData;

    public ResponseObtenerListaServicios(ArrayList<TipoServicio> mList) {
        this.mData = mList;
    }

    public ArrayList<TipoServicio> getData() {
        return mData;
    }

    public void setData(ArrayList<TipoServicio> mList) {
        this.mData = mList;
    }
}
