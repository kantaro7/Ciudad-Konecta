package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 18-04-2016. to ciudadKonecta-Norkut
 */
public class RequestInsertarItemCarrito {
    @SerializedName("pCodKonectado")
    public long mUserCode;
    @SerializedName("pVenta")
    public InformacionVenta mVenta;

    public RequestInsertarItemCarrito(long mUserCode, InformacionVenta mVenta) {
        this.mUserCode = mUserCode;
        this.mVenta = mVenta;
    }

    public long getmUserCode() {
        return mUserCode;
    }

    public void setmUserCode(long mUserCode) {
        this.mUserCode = mUserCode;
    }

    public InformacionVenta getmVenta() {
        return mVenta;
    }

    public void setmVenta(InformacionVenta mVenta) {
        this.mVenta = mVenta;
    }
}
