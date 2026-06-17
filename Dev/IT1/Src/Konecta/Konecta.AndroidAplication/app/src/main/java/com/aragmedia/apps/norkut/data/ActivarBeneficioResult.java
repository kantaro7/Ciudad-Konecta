package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 04/12/2014.
 */
public class ActivarBeneficioResult {

    @SerializedName("ActivarBeneficioResult")
    private String mResult;

    public String getResult() {
        return mResult;
    }

    public void setResult(String mResult) {
        this.mResult = mResult;
    }

}
