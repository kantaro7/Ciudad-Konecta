package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Filtro {

    @SerializedName(value = "Cod_FiltroRegla")
    private int mCod;

    @SerializedName(value = "Campo")
    private CampoFiltro mCampo;

    @SerializedName(value = "ValorInicial")
    private String mValorInicial;

    @SerializedName(value = "Condicion")
    private String mCondicion;

    @SerializedName(value = "ValorFinal")
    private String mValorFinal;

    @SerializedName(value = "Des_FiltroRegla")
    private String mDesFiltroRegla;

    public Filtro() {
        this(0, null, null, null, null, null);
    }

    public Filtro(int cod, CampoFiltro campo, String valorInicial, String condicion, String valorFinal, String desFiltroRegla) {
        mCod = cod;
        mCampo = campo;
        mValorInicial = valorInicial;
        mValorFinal = valorFinal;
        mCondicion = condicion;
        mDesFiltroRegla = desFiltroRegla;
    }

    public int getCod() {
        return mCod;
    }

    public void setCod(int cod) {
        this.mCod = mCod;
    }

    public CampoFiltro getCampo() {
        return mCampo;
    }

    public void setCampo(CampoFiltro campo) {
        mCampo = campo;
    }

    public String getValorInicial() {
        return mValorInicial;
    }

    public void setValorInicial(String valorInicial) {
        mValorInicial = valorInicial;
    }

    public String getCondicion() {
        return mCondicion;
    }

    public void setCondicion(String condicion) {
        mCondicion = condicion;
    }

    public String getValorFinal() {
        return mValorFinal;
    }

    public void setValorFinal(String valorFinal) {
        mValorFinal = valorFinal;
    }

    public String getDesFiltroRegla() {
        return mDesFiltroRegla;
    }

    public void setDesFiltroRegla(String desFiltroRegla) {
        mDesFiltroRegla = desFiltroRegla;
    }

}
