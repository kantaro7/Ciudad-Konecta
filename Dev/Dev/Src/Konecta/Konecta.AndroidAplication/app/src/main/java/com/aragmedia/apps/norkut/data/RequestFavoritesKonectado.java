package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 08-07-2015.
 */
public class RequestFavoritesKonectado {
    @SerializedName("pCodigoKonectado")
    private long mUserCode;

    @SerializedName("pCodigoTipoBeneficio")
    private long mProduct;

    public RequestFavoritesKonectado(long mUserCode, long mProduct) {
        this.mUserCode = mUserCode;
        this.mProduct = mProduct;
    }

    public long getUserCode() {
        return mUserCode;
    }

    public void setUserCode(long mUserCode) {
        this.mUserCode = mUserCode;
    }

    public long getProduct() {
        return mProduct;
    }

    public void setProduct(long mProduct) {
        this.mProduct = mProduct;
    }
}
