package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 08-04-2016. to ciudadKonecta-Norkut
 */
public class ResponseObtenerDatosVentaBeneficio {
    @SerializedName("ObtenerInformacionVentaBeneficioResult")
    public ArrayList<InformacionVenta> mData;

    public ResponseObtenerDatosVentaBeneficio(ArrayList<InformacionVenta> mData) {
        this.mData = mData;
    }

    public ArrayList<InformacionVenta> getData() {
        return mData;
    }

    public void setData(ArrayList<InformacionVenta> mData) {
        this.mData = mData;
    }
}
