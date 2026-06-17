package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Contenido {

    @SerializedName(value = "Codigo")
    public long mCodigo;

    @SerializedName(value = "Descripcion")
    public String mDescripcion;

    @SerializedName(value = "CantidadKonects")
    public long mCantidadKonects;

    @SerializedName(value = "URL")
    public String mUrl;

    public Contenido() {
        this(0, null, 0, null);
    }

    public Contenido(long codigo, String descripcion, long cantidadkonects, String url) {
        mCodigo = codigo;
        mDescripcion = descripcion;
        mCantidadKonects = cantidadkonects;
        mUrl = url;
    }

    public String getUrl() {
        return mUrl;
    }

    public void setUrl(String url) {
        mUrl = url;
    }

    public long getCantidadKonects() {
        return mCantidadKonects;
    }

    public void setCantidadKonects(long cantidadKonects) {
        mCantidadKonects = cantidadKonects;
    }

    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String descripcion) {
        mDescripcion = descripcion;
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        mCodigo = codigo;
    }


}
