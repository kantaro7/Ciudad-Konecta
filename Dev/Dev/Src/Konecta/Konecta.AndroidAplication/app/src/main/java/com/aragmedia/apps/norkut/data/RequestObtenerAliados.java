package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 03-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class RequestObtenerAliados {
    @SerializedName("pCodKonectado")
    public long codigoKonectado;

    public RequestObtenerAliados(long codigoKonectado) {
        this.codigoKonectado = codigoKonectado;
    }

    public long getCodigoKonectado() {
        return codigoKonectado;
    }

    public void setCodigoKonectado(long codigoKonectado) {
        this.codigoKonectado = codigoKonectado;
    }
}
