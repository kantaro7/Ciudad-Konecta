package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class Contenido implements Parcelable {

    @SerializedName(value = "Codigo")
    public long mCodigo;

    @SerializedName(value = "Descripcion")
    public String mDescripcion;

    @SerializedName(value = "URL")
    public String mUrl;

    public Contenido() {
        this(0, null, null);
    }

    public Contenido(long codigo, String descripcion, String url) {
        mCodigo = codigo;
        mDescripcion = descripcion;
        mUrl = url;
    }
    public Contenido(Parcel in){
        mCodigo = in.readLong();
        mDescripcion = in.readString();
        mUrl = in.readString();
    }

    public static final Creator<Contenido> CREATOR = new Creator<Contenido>() {
        @Override
        public Contenido createFromParcel(Parcel in) {
            return new Contenido(in);
        }

        @Override
        public Contenido[] newArray(int size) {
            return new Contenido[size];
        }
    };

    public String getUrl() {
        return mUrl;
    }

    public void setUrl(String url) {
        mUrl = url;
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

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel dest, int flags) {
        dest.writeLong(mCodigo);
        dest.writeString(mDescripcion);
        dest.writeString(mUrl);
    }
}
