package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 18-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseObtenerItemsCarrito {
    @SerializedName("ObtenerItemsCarritoCompraKonectadoResult")
    public ArrayList<Compra> mList;

    public ResponseObtenerItemsCarrito(ArrayList<Compra> mList) {
        this.mList = mList;
    }

    public ArrayList<Compra> getResult() {
        return mList;
    }

    public void setList(ArrayList<Compra> mList) {
        this.mList = mList;
    }
}
