package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class CodigoDescripcion {

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Descripcion")
    private String mDescripcion;

    public CodigoDescripcion() {
        this(0, null);
    }

    public CodigoDescripcion(long codigo, String descripcion) {
        mCodigo = codigo;
        mDescripcion = descripcion;
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        mCodigo = codigo;
    }


    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String descripcion) {
        mDescripcion = descripcion;
    }

}
