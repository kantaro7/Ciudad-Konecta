package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by Ervin.LaRosa on 08-07-2015.
 */
public class ResponseFavoritesKonectado {
    @SerializedName("ObtenerBeneficioKonectadoFavoritosOptimizadosResult")
    List<Favorito> mData;

    public List<Favorito> getData() {
        return mData;
    }

    public void setData(List<Favorito> mData) {
        this.mData = mData;
    }
}
