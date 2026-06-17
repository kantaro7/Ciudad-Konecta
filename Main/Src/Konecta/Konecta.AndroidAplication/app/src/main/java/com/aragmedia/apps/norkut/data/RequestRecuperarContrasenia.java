package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 29-06-2015.
 */
public class RequestRecuperarContrasenia {
    @SerializedName("Email")
    private String email;

    public RequestRecuperarContrasenia(String mail){
        this.email = mail;
    }
    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }
}
