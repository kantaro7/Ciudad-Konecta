package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 04-11-2014.
 */
public class RequestBeneficiosKonectado {


    public static final int PROMOCIONES = 1;
    public static final int CUPONES = 2;
    public static final int EVENTOS = 3;
    public static final int ARTICULOS = 4;

    @SerializedName("pCodigoKonectado")
    private long mUserCode;


    @SerializedName("pCodigoTipoBeneficio")
    private int mProduct;

    public RequestBeneficiosKonectado(long userCode, int product) {
        this.mUserCode = userCode;
        this.mProduct = product;
    }

    public long getUserCode() {
        return mUserCode;
    }

    public void setUserCode(long userCode) {
        this.mUserCode = userCode;
    }

    public int getProduct() {
        return mProduct;
    }

    public void setProduct(int product) {
        this.mProduct = product;
    }
}
