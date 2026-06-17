package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Empresa implements Parcelable{

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Categoria")
    private long mCategoria;

    @SerializedName(value = "Nombre")
    private String mNombre;

    public Empresa() {
    }
    public Empresa(Parcel in){
        mCodigo = in.readLong();
        mCategoria = in.readLong();
        mNombre = in.readString();
    }
    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        mCodigo = codigo;
    }

    public long getCategoria() {
        return mCategoria;
    }

    public void setCategoria(long categoria) {
        mCategoria = categoria;
    }

    public String getNombre() {
        return mNombre;
    }

    public void setNombre(String mNombre) {
        this.mNombre = mNombre;
    }

    public static final Parcelable.Creator<Empresa> CREATOR
            = new Parcelable.Creator<Empresa>(){

        @Override
        public Empresa createFromParcel(Parcel parcel) {
            return new Empresa(parcel);
        }

        @Override
        public Empresa[] newArray(int i) {
            return new Empresa[i];
        }
    };

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeLong(mCodigo);
        parcel.writeLong(mCategoria);
        parcel.writeString(mNombre);
    }
}
