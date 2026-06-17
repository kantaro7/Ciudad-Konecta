package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 04/12/2014.
 */
public class EliminarBeneficioFavoritoResult {

    @SerializedName("EliminarBeneficioFavoritoResult")
    private boolean mResult;

    public boolean isRemoved() {
        return mResult;
    }

    public void setResult(boolean result) {
        this.mResult = result;
    }
}

