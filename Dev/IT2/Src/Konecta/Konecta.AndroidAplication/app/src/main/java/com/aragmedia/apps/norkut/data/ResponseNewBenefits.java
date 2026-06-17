package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by Ervin.LaRosa on 13-07-2015.
 */
public class ResponseNewBenefits {
    @SerializedName("ObtenerCodigosBeneficiosActivosNuevosKonectaResult")
    List<Long> mCodeList;

    public ResponseNewBenefits(List<Long> mCodeList) {
        this.mCodeList = mCodeList;
    }

    public List<Long> getResult() {
        return mCodeList;
    }

    public Boolean isEmpty(){ return mCodeList.size()!=0; }
    public void setCodeList(List<Long> mCodeList) {
        this.mCodeList = mCodeList;
    }
}
