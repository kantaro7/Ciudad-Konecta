package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class BeneficioKonectado {


    public static final long EMITIDO = 6;
    public static final long NOTIFICADO = 7;
    public static final long UTILIZADO = 18;


    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "CodigoBarra")
    private String mCodigoBarra;

    @SerializedName(value = "Beneficio")
    private Beneficio mBeneficio;

    @SerializedName(value = "Estatus")
    private Estatus mEstatus;

    @SerializedName(value = "Evento")
    private Evento mEvento;

    @SerializedName(value = "Aplicado")
    private boolean mAplicado;

    @SerializedName(value = "FechaAplicado")
    private String mFechaAplicado;

    public BeneficioKonectado() {
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        this.mCodigo = codigo;
    }

    public String getCodigoBarra() {
        return mCodigoBarra;
    }

    public void setCodigoBarra(String codigoBarra) {
        this.mCodigoBarra = codigoBarra;
    }

    public Beneficio getBeneficio() {
        return mBeneficio;
    }

    public void setBeneficio(Beneficio beneficio) {
        this.mBeneficio = beneficio;
    }

    public Estatus getEstatus() {
        return mEstatus;
    }

    public void setEstatus(Estatus estatus) {
        this.mEstatus = estatus;
    }

    public Evento getEvento() {
        return mEvento;
    }

    public void setEvento(Evento evento) {
        this.mEvento = evento;
    }

    public boolean isAplicado() {
        return mAplicado;
    }

    public void setAplicado(boolean aplicado) {
        this.mAplicado = aplicado;
    }

    public String getFechaAplicado() {
        return mFechaAplicado;
    }

    public void setFechaAplicado(String fechaAplicado) {
        this.mFechaAplicado = fechaAplicado;
    }
}
