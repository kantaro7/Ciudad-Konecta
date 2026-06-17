package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class CampoFiltro {

    @SerializedName(value = "Cod_CampoFiltroReglas")
    private int mCod;

    @SerializedName(value = "Campo")
    private String mCampo;

    @SerializedName(value = "Tabla")
    private String mTabla;

    public CampoFiltro() {
        this(0, null, null);
    }

    public CampoFiltro(int cod, String campo, String tabla) {
        mCod = cod;
        mCampo = campo;
        mTabla = tabla;
    }


    public int getCod() {
        return mCod;
    }

    public void setCod(int cod) {
        this.mCod = cod;
    }

    public String getCampo() {
        return mCampo;
    }

    public void setCampo(String campo) {
        mCampo = campo;
    }

    public String getTabla() {
        return mTabla;
    }

    public void setTabla(String tabla) {
        mTabla = tabla;
    }


}
