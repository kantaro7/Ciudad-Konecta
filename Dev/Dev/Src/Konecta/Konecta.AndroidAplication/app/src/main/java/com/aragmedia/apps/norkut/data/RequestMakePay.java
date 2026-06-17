package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 08-06-2016. to CiudadKonecta-Norkut
 */
public class RequestMakePay {
    @SerializedName("Id")
    private String mId;
    @SerializedName("fechaExp")
    private String mExpira;
    @SerializedName("Cedula")
    private String mCed;
    @SerializedName("Monto")
    private String mMonto;
    @SerializedName("Tarjeta")
    private String mTarjeta;
    @SerializedName("Nombre")
    private String mNombre;
    @SerializedName("CodigoVV")
    private String mCodSeg;

    public RequestMakePay(String mId, String mExpira, String mCed, String mMonto, String mTarjeta, String mNombre, String mCodSeg) {
        this.mId = mId;
        this.mExpira = mExpira;
        this.mCed = mCed;
        this.mMonto = mMonto;
        this.mTarjeta = mTarjeta;
        this.mNombre = mNombre;
        this.mCodSeg = mCodSeg;
    }

    public String getmId() {
        return mId;
    }

    public String getmExpira() {
        return mExpira;
    }

    public String getmCed() {
        return mCed;
    }

    public String getmMonto() {
        return mMonto;
    }

    public String getmTarjeta() {
        return mTarjeta;
    }

    public String getmNombre() {
        return mNombre;
    }

    public String getmCodSeg() {
        return mCodSeg;
    }
}
