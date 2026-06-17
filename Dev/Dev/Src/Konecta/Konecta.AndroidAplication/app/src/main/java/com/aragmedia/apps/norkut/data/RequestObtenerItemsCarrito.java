package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 18-04-2016. to ciudadKonecta-Norkut
 */
public class RequestObtenerItemsCarrito {
    @SerializedName("pCodigoKonectado")
    public long mCode;
    @SerializedName("pTipoBeneficio")
    public long mTipe;

    public RequestObtenerItemsCarrito(long mCode, long mTipe) {
        this.mCode = mCode;
        this.mTipe = mTipe;
    }

    public long getmCode() {
        return mCode;
    }

    public void setmCode(long mCode) {
        this.mCode = mCode;
    }

    public long getmTipe() {
        return mTipe;
    }

    public void setmTipe(long mTipe) {
        this.mTipe = mTipe;
    }
}
