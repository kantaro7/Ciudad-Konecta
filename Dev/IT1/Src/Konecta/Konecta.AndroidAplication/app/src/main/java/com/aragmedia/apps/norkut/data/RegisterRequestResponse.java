package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 01/12/2014.
 */
public class RegisterRequestResponse {

    public static final String OK = "true";

    @SerializedName("RegistrarKonectadoResult")
    private String mResult;

    public String getResult() {
        return mResult;
    }

    public void setResult(String result) {
        this.mResult = result;
    }
}
