package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 03-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class RequestPerfilAliado {
    @SerializedName("pCodEmpresa")
    public long codEmpresa;

    public RequestPerfilAliado(long codEmpresa) {
        this.codEmpresa = codEmpresa;
    }

    public long getCodEmpresa() {
        return codEmpresa;
    }

    public void setCodEmpresa(long codEmpresa) {
        this.codEmpresa = codEmpresa;
    }
}
