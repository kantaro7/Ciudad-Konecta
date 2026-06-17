package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 24/11/2014.
 */
public class DeleteResponse {

    @SerializedName("NoMeGustaPublicacionResult")
    private boolean mResponse;

    public DeleteResponse(){}

    public boolean isDeleted() {
        return mResponse;
    }

    public void setSaved(boolean response) {
        this.mResponse = response;
    }
}
