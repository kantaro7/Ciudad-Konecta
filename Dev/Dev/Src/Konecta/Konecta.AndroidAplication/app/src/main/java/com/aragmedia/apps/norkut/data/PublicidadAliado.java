package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 14-06-2016. to CiudadKonecta-Norkut
 */
public class PublicidadAliado {
    @SerializedName("CodEmpresa")
    public long CodEmpresa;
    @SerializedName("CodPerfil")
    public long CodPerfil;
    @SerializedName("DesEmpresa")
    public String DesEmpresa;
    @SerializedName("URLImagen")
    public String URL;

    public PublicidadAliado(long codEmpresa, long codPerfil, String desEmpresa, String URL) {
        CodEmpresa = codEmpresa;
        CodPerfil = codPerfil;
        this.DesEmpresa = desEmpresa;
        this.URL = URL;
    }

    public long getCodEmpresa() {
        return CodEmpresa;
    }

    public void setCodEmpresa(long codEmpresa) {
        CodEmpresa = codEmpresa;
    }

    public long getCodPerfil() {
        return CodPerfil;
    }

    public void setCodPerfil(long codPerfil) {
        CodPerfil = codPerfil;
    }

    public String getURL() {
        return URL;
    }

    public void setURL(String URL) {
        this.URL = URL;
    }

    public String getDesEmpresa() {
        return DesEmpresa;
    }

    public void setDesEmpresa(String desEmpresa) {
        DesEmpresa = desEmpresa;
    }
}
