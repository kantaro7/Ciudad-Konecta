package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by Rafael on 12/11/2014.
 */
public class ResponseBeneficiosFavoritosKonectado {

    @SerializedName("ObtenerBeneficiosFavoritosKonectadoOptimizadosResult")
    private List<Beneficio> mData;


    public List<Beneficio> getData() {
        return mData;
    }

    public void setData(List<Beneficio> data) {
        this.mData = data;
    }
}
