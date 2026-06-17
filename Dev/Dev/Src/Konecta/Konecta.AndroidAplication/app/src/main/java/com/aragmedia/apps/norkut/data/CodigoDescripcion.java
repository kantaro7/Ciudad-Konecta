package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class CodigoDescripcion implements Parcelable{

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

    public CodigoDescripcion(Parcel in) {
        mCodigo = in.readLong();
        mDescripcion = in.readString();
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

    public static final Parcelable.Creator<CodigoDescripcion> CREATOR
            = new Parcelable.Creator<CodigoDescripcion>(){

        @Override
        public CodigoDescripcion createFromParcel(Parcel parcel) {
            return new CodigoDescripcion(parcel);
        }

        @Override
        public CodigoDescripcion[] newArray(int i) {
            return new CodigoDescripcion[i];
        }
    };

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeLong(mCodigo);
        parcel.writeString(mDescripcion);
    }
}
