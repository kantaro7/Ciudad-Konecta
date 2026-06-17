package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Evento {

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Tipo")
    private TipoEvento mTipo;

    @SerializedName(value = "Contenido")
    private Contenido mContenido;

    @SerializedName(value = "Fecha")
    private String mFecha;

    @SerializedName(value = "MedioDifusion")
    private MedioDifusion mMedioDifusion;

    public Evento() {
        this(0, null, null, null, null);
    }

    public Evento(long codigo, TipoEvento tipo, Contenido contenido, String fecha, MedioDifusion medioDifusion) {
        mCodigo = codigo;
        mTipo = tipo;
        mContenido = contenido;
        mFecha = fecha;
        mMedioDifusion = medioDifusion;
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        this.mCodigo = codigo;
    }

    public TipoEvento getTipo() {
        return mTipo;
    }

    public void setTipo(TipoEvento tipo) {
        this.mTipo = tipo;
    }

    public Contenido getContenido() {
        return mContenido;
    }

    public void setContenido(Contenido contenido) {
        this.mContenido = contenido;
    }

    public String getFecha() {
        return mFecha;
    }

    public void setFecha(String fecha) {
        this.mFecha = fecha;
    }

    public MedioDifusion getMedioDifusion() {
        return mMedioDifusion;
    }

    public void setMedioDifusion(MedioDifusion medioDifusion) {
        this.mMedioDifusion = medioDifusion;
    }
}
