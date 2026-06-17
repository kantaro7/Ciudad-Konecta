package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by RafaelAgustin on 29-10-2014.
 */
public class LoginResponse {

    @SerializedName(value = "LoginKonectadoResult")
    public Usuario user;
}
