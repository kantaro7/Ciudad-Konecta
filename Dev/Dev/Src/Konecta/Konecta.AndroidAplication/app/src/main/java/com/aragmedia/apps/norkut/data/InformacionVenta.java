package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.ArrayList;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 07-04-2016. to ciudadKonecta-Norkut
 */
public class InformacionVenta implements Parcelable {

    public static final TypeToken<List<InformacionVenta>> TYPE_TOKEN = new TypeToken<List<InformacionVenta>>(){};

    @SerializedName("CodBeneficio")
    public long CodigoBeneficio;
    @SerializedName("CodigoEntrada")
    public int CodigoEntrada;
    @SerializedName("DescripcionEntrada")
    public String DescripcionEntrada;
    @SerializedName("Precio")
    public float Precio;
    @SerializedName("Cantidad")
    public int Cantidad;
    @SerializedName("Comision")
    public long Comision;
    @SerializedName("ListaTickets")
    public ArrayList<String> mTickets;
    public InformacionVenta(long codigoBeneficio, int codigoEntrada, String descripcionEntrada, float precio, int cantidad, long comision) {
        CodigoBeneficio = codigoBeneficio;
        CodigoEntrada = codigoEntrada;
        DescripcionEntrada = descripcionEntrada;
        Precio = precio;
        Cantidad = cantidad;
        Comision = comision;
        mTickets = null;
    }
    public InformacionVenta(Parcel in){
        CodigoBeneficio = in.readLong();
        CodigoEntrada = in.readInt();
        DescripcionEntrada = in.readString();
        Precio = in.readFloat();
        Cantidad = in.readInt();
        Comision = in.readLong();
        mTickets = in.createStringArrayList();
    }

    public int getCodigoEntrada() {
        return CodigoEntrada;
    }

    public void setCodigoEntrada(int codigoEntrada) {
        CodigoEntrada = codigoEntrada;
    }

    public String getDescripcionEntrada() {
        return DescripcionEntrada;
    }

    public void setDescripcionEntrada(String descripcionEntrada) {
        DescripcionEntrada = descripcionEntrada;
    }

    public float getPrecio() {
        return Precio;
    }

    public void setPrecio(float precio) {
        Precio = precio;
    }

    public int getCantidad() {
        return Cantidad;
    }

    public void setCantidad(int cantidad) {
        Cantidad = cantidad;
    }

    public long getComision() {
        return Comision;
    }

    public void setComision(long comision) {
        Comision = comision;
    }

    public long getCodigoBeneficio() {
        return CodigoBeneficio;
    }

    public void setCodigoBeneficio(long codigoBeneficio) {
        CodigoBeneficio = codigoBeneficio;
    }

    public ArrayList<String> getmTickets() {
        return mTickets;
    }
    public long getTotalCount() {
        return mTickets.size();
    }
    public float getPrecioTotal(){
        return Cantidad * Precio;
    }
    public static final Parcelable.Creator<InformacionVenta> CREATOR
            = new Parcelable.Creator<InformacionVenta>(){

        @Override
        public InformacionVenta createFromParcel(Parcel parcel) {
            return new InformacionVenta(parcel);
        }

        @Override
        public InformacionVenta[] newArray(int i) {
            return new InformacionVenta[i];
        }
    };

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeLong(CodigoBeneficio);
        parcel.writeInt(CodigoEntrada);
        parcel.writeString(DescripcionEntrada);
        parcel.writeFloat(Precio);
        parcel.writeInt(Cantidad);
        parcel.writeLong(Comision);
        parcel.writeStringList(mTickets);
    }
    /**Search for the specific position in the list comparing by the id**/
    public static int indexOfByEntryCode(ArrayList<InformacionVenta> pList, long Id){
        int i = 0;
        for (InformacionVenta o : pList){
            if (o.getCodigoEntrada() == Id) return i;
            i++;
        }
        return -1;
    }
}
