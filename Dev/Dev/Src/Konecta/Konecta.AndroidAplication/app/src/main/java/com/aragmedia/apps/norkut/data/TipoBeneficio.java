package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

/**
 * Created by 1 on 14-10-2014.
 */
public class TipoBeneficio extends CodigoDescripcion implements Parcelable{
    protected TipoBeneficio(Parcel in) {
        super(in);
    }
    public TipoBeneficio (long codigo, String descripcion){
        super(codigo, descripcion);
    }
    @Override
    public void writeToParcel(Parcel dest, int flags) {
        super.writeToParcel(dest, flags);
    }

    @Override
    public int describeContents() {
        return 0;
    }

    public static final Creator<TipoBeneficio> CREATOR = new Creator<TipoBeneficio>() {
        @Override
        public TipoBeneficio createFromParcel(Parcel in) {
            return new TipoBeneficio(in);
        }

        @Override
        public TipoBeneficio[] newArray(int size) {
            return new TipoBeneficio[size];
        }
    };
}
