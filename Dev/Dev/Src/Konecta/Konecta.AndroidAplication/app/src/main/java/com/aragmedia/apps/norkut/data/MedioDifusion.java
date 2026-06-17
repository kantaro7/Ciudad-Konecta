package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class MedioDifusion extends CodigoDescripcion implements Parcelable{

    @SerializedName(value = "Contenido")
    private Contenido mContenido;

    public MedioDifusion(long codigo, String descripcion, Contenido mContenido) {
        super(codigo, descripcion);
        this.mContenido = mContenido;
    }

    protected MedioDifusion(Parcel in) {
        super(in);
        mContenido = in.readParcelable(Contenido.class.getClassLoader());
    }

    @Override
    public void writeToParcel(Parcel dest, int flags) {
        super.writeToParcel(dest, flags);
        dest.writeParcelable(mContenido, 0);
    }

    @Override
    public int describeContents() {
        return 0;
    }

    public static final Creator<MedioDifusion> CREATOR = new Creator<MedioDifusion>() {
        @Override
        public MedioDifusion createFromParcel(Parcel in) {
            return new MedioDifusion(in);
        }

        @Override
        public MedioDifusion[] newArray(int size) {
            return new MedioDifusion[size];
        }
    };

    public Contenido getContenido() {
        return mContenido;
    }

    public void setContenido(Contenido contenido) {
        mContenido = contenido;
    }
}
