package com.aragmedia.apps.norkut.data;

import android.database.Cursor;

import com.google.gson.annotations.SerializedName;

import java.util.Iterator;

/**
 * Created by Ervin.LaRosa on 07-04-2016. to ciudadKonecta-Norkut
 */
public class DatosVentaBeneficio implements Iterable{
    @SerializedName("Codigo")
    public long mCodigoBeneficio;
    @SerializedName("InfoVenta")
    public InformacionVenta mVenta;

    public DatosVentaBeneficio(long mCodigoBeneficio, InformacionVenta mVenta) {
        this.mCodigoBeneficio = mCodigoBeneficio;
        this.mVenta = mVenta;
    }

    public long getmCodigoBeneficio() {
        return mCodigoBeneficio;
    }

    public void setmCodigoBeneficio(long mCodigoBeneficio) {
        this.mCodigoBeneficio = mCodigoBeneficio;
    }

    public InformacionVenta getmVenta() {
        return mVenta;
    }

    public void setmVenta(InformacionVenta mVenta) {
        this.mVenta = mVenta;
    }

    @Override
    public Iterator iterator() {
        return null;
    }

    public class iterator implements Iterator<Object>{
        private int mCurrent;
        public iterator(){
            mCurrent = 0;
        }
        @Override
        public boolean hasNext() {
            return mCurrent < 6;
        }

        @Override
        public Object next() {
            try {
                switch (mCurrent++) {
                    case 0:
                        return mCodigoBeneficio;
                    case 1:
                        return mVenta.getCodigoEntrada();
                    case 2:
                        return mVenta.getCantidad();
                    case 3:
                        return mVenta.getPrecio();
                    case 4:
                        return mVenta.getDescripcionEntrada();
                    case 5:
                        return mVenta.getComision();
                    default:
                        return null;
                }
            }catch(Exception e){
                return null;
            }
        }

        @Override
        public void remove() {

        }
    }
}
