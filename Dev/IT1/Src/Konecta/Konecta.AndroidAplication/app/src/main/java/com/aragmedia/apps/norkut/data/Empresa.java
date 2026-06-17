package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Empresa {

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Ramo")
    private CodigoDescripcion mRamo;

    @SerializedName(value = "OperadorContacto")
    private Usuario mOperadorContacto;

    @SerializedName(value = "Descripcion")
    private String mDescripcion;

    @SerializedName(value = "Rif")
    private String mRif;

    @SerializedName(value = "Direccion")
    private String mDireccion;

    @SerializedName(value = "Telefono")
    private String mTelefono;

    public Empresa() {
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        mCodigo = codigo;
    }

    public CodigoDescripcion getRamo() {
        return mRamo;
    }

    public void setRamo(CodigoDescripcion ramo) {
        mRamo = ramo;
    }

    public Usuario getOperadorContacto() {
        return mOperadorContacto;
    }

    public void setOperadorContacto(Usuario operadorContacto) {
        mOperadorContacto = operadorContacto;
    }

    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String descripcion) {
        mDescripcion = descripcion;
    }

    public String getRif() {
        return mRif;
    }

    public void setRif(String rif) {
        mRif = rif;
    }

    public String getDireccion() {
        return mDireccion;
    }

    public void setDireccion(String direccion) {
        mDireccion = direccion;
    }

    public String getTelefono() {
        return mTelefono;
    }

    public void setTelefono(String telefono) {
        mTelefono = telefono;
    }


}
