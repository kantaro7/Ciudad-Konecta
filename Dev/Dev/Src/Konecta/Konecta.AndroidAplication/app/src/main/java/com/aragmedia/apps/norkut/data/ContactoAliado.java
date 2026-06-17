package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 02-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class ContactoAliado {
    @SerializedName("Correo")
    public String mCorreo;
    @SerializedName("Facebook")
    public String mFacebook;
    @SerializedName("Instagram")
    public String mInstagram;
    @SerializedName("SitioWeb")
    public String mSitioWeb;
    @SerializedName("Telefonos")
    public ArrayList<String> mTelefonos;
    @SerializedName("Twitter")
    public String mTwitter;

    public ContactoAliado(String correo, String facebook, String instagram, String sitioWeb, ArrayList<String> telefonos, String twitter) {
        mCorreo = correo;
        mFacebook = facebook;
        mInstagram = instagram;
        mSitioWeb = sitioWeb;
        mTelefonos = telefonos;
        mTwitter = twitter;
    }
}
