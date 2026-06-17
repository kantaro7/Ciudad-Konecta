package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by 1 on 14-10-2014.
 */
public class Regla {

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Operador")
    private Usuario mOperador;

    @SerializedName(value = "Fecha")
    private String mFecha;

    @SerializedName(value = "Descripcion")
    private String mDescripcion;

    @SerializedName(value = "Filtros")
    private List<Filtro> mFiltros;

    public Regla() {
        this(0, null, null, null, null);
    }

    public Regla(long codigo, Usuario operador, String fecha, String descripcion, List<Filtro> filtros) {
        mCodigo = codigo;
        mOperador = operador;
        mFecha = fecha;
        mDescripcion = descripcion;
        mFiltros = filtros;
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        mCodigo = codigo;
    }

    public Usuario getOperador() {
        return mOperador;
    }

    public void setOperador(Usuario operador) {
        mOperador = operador;
    }

    public String getFecha() {
        return mFecha;
    }

    public void setFecha(String fecha) {
        mFecha = fecha;
    }

    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String descripcion) {
        mDescripcion = descripcion;
    }

    public List<Filtro> getFiltros() {
        return mFiltros;
    }

    public void setFiltros(List<Filtro> filtros) {
        mFiltros = filtros;
    }

}
