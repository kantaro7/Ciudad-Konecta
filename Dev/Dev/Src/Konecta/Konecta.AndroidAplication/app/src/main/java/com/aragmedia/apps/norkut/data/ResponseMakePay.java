package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 09-06-2016. to CiudadKonecta-Norkut
 */
public class ResponseMakePay {
    @SerializedName("CKResult")
    private String mResult;

    public ResponseMakePay(String mResult) {
        this.mResult = mResult;
    }

    public String getmResult() {
        return mResult;
    }
}
