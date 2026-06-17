package com.aragmedia.apps.norkut.data;

import android.content.Context;
import android.content.SharedPreferences;
import android.os.Parcel;
import android.os.Parcelable;

import com.aragmedia.apps.norkut.app.App;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.ArrayList;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 17-02-2016. to ciudadKonecta-Norkut
 */
public class Compra implements Parcelable{

    public static final TypeToken<List<Compra>> TYPE_TOKEN = new TypeToken<List<Compra>>(){};

    @SerializedName("beneficio")
    public Beneficio mBeneficio;
    @SerializedName("InfoVenta")
    public ArrayList<InformacionVenta> mVenta;
    public Compra(Beneficio mBeneficio, InformacionVenta pVenta) {
        this.mBeneficio = mBeneficio;
        this.mVenta = new ArrayList<>();
        this.mVenta.add(pVenta);
    }
    public Compra(Beneficio mBeneficio, ArrayList<InformacionVenta> pVenta) {
        this.mBeneficio = mBeneficio;
        this.mVenta = pVenta;
    }
    public Compra(Beneficio pbeneficio) {
        mBeneficio = pbeneficio;
        this.mVenta = new ArrayList<>();
    }

    public Compra (Parcel in){
        mBeneficio = in.readParcelable(Beneficio.class.getClassLoader());
        mVenta = in.createTypedArrayList(InformacionVenta.CREATOR);
    }
    public void SubCompra(InformacionVenta pInfo){
        this.mVenta.clear();
        this.mVenta.add(pInfo);
    }
    public void SubCompra(ArrayList<InformacionVenta> pInfo){
        this.mVenta = pInfo;
    }
    public long getId() {
        return mBeneficio.getCodigo();
    }

    public void setId(int id) {
        mBeneficio.setCodigo(id);
    }



    public static final Parcelable.Creator<Compra> CREATOR
            = new Parcelable.Creator<Compra>(){

        @Override
        public Compra createFromParcel(Parcel source) {
            return new Compra(source);
        }

        @Override
        public Compra[] newArray(int size) {
            return new Compra[size];
        }
    };

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel dest, int flags) {
        dest.writeParcelable(mBeneficio, 0);
        dest.writeTypedList(mVenta);
    }
}
