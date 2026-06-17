package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 26-04-2016. to ciudadKonecta-Norkut
 */
public class RequestReComprarBeneficios {
    @SerializedName("pListCompra")
    public ArrayList<InformacionVenta> mList;
    @SerializedName("pCodKonectado")
    public long CodigoKonectado;
    @SerializedName("pPreviousToken")
    public String mCodToken;
    public RequestReComprarBeneficios(ArrayList<InformacionVenta> mList, long codigoKonectado, String mCodToken) {
        this.mList = mList;
        this.CodigoKonectado = codigoKonectado;
        this.mCodToken = mCodToken;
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
}
