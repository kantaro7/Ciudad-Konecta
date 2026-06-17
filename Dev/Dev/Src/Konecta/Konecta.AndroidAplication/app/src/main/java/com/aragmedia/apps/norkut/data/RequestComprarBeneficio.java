package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class RequestComprarBeneficio {
    @SerializedName("pListCompra")
    public ArrayList<InformacionVenta> mList;
    @SerializedName("pCodKonectado")
    public long CodigoKonectado;
    @SerializedName("fromCarrito")
    public boolean FromCarrito;
    public RequestComprarBeneficio(ArrayList<InformacionVenta> mList, long codigoKonectado, boolean fromCarrito) {
        this.mList = mList;
        this.CodigoKonectado = codigoKonectado;
        this.FromCarrito = fromCarrito;
    }

    public ArrayList<InformacionVenta> getmList() {
        return mList;
    }

    public void setmList(ArrayList<InformacionVenta> mList) {
        this.mList = mList;
    }

    public long getCodigoKonectado() {
        return CodigoKonectado;
    }

    public void setCodigoKonectado(long codigoKonectado) {
        CodigoKonectado = codigoKonectado;
    }

    public boolean isFromCarrito() {
        return FromCarrito;
    }

    public void setFromCarrito(boolean fromCarrito) {
        FromCarrito = fromCarrito;
    }
}
