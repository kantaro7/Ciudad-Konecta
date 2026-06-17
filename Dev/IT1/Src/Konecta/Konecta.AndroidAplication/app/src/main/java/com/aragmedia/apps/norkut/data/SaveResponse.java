package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 24/11/2014.
 */
public class SaveResponse {

    @SerializedName("GuardarPublicacionResult")
    private boolean mResponse;

    public SaveResponse(){}

    public boolean isSaved() {
        return mResponse;
    }

    public void setSaved(boolean response) {
        this.mResponse = response;
    }
}
