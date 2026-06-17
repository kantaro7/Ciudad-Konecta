package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 29-06-2015.
 */
public class ResponseRecuperarContrasenia {
    @SerializedName("ReestablecerContraseniaResult")
    private String mResult;

    public ResponseRecuperarContrasenia(String mResult){
        this.mResult = mResult;
    }

    public String getResult() {
        return mResult;
    }

    public void setResult(String mResult) {
        this.mResult = mResult;
    }
}
