package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class AutenticacionRS {

    @SerializedName(value = "ID_OAUTH")
    private String mIdOauth;

    @SerializedName(value = "RedSocial")
    private String mRedSocial;

    public AutenticacionRS() {
        this(null, null);
    }

    public AutenticacionRS(String idOauth, String redSocial) {
        mIdOauth = idOauth;
        mRedSocial = redSocial;
    }

    public String getIdOauth() {
        return mIdOauth;
    }

    public void setIdOauth(String idOauth) {
        mIdOauth = idOauth;
    }

    public String getRedSocial() {
        return mRedSocial;
    }

    public void setRedSocial(String redSocial) {
        mRedSocial = redSocial;
    }
}
