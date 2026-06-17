package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by 1 on 04-11-2014.
 */
public class ResponseBeneficioKonectado {

    @SerializedName("ObtenerBeneficiosActivosKonectaOptimizadosResult")
    private List<Beneficio> mData;

    public ResponseBeneficioKonectado(List<Beneficio> data) {
        this.mData = data;
    }

    public List<Beneficio> getData() {
        return mData;
    }

    public void setData(List<Beneficio> data) {
        this.mData = data;
    }
}
