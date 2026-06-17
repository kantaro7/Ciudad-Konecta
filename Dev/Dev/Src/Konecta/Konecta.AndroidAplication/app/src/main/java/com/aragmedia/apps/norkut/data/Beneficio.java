package com.aragmedia.apps.norkut.data;

import android.os.Parcel;
import android.os.Parcelable;

import com.aragmedia.apps.norkut.app.content.NetworkProvider;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.Date;
import java.util.Iterator;
import java.util.List;

/**
 * Created by 1 on 14-10-2014.
 */
public class Beneficio implements Iterable, Parcelable{

    public static final int PROMOCIONES = 0x0;
    public static final int ARTICULOS = 0x1;
    public static final int CUPONES = 0x2;
    public static final int EVENTOS = 0x3;

    public static final TypeToken<List<Beneficio>> TYPE_TOKEN = new TypeToken<List<Beneficio>>(){};

    public static final int MOSTRAR_CANTIDAD_DISPONIBLES = 7;

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Descripcion")
    private String mDescripcion;

    @SerializedName(value = "Titulo")
    private String mTitulo;

    @SerializedName(value = "Categoria")
    private int mCategoria;

    @SerializedName(value = "CantidadDisponible")
    private int mCantidadDisponible;

    @SerializedName(value = "Empresa")
    private Empresa mEmpresa;

    @SerializedName(value = "FechaVencimientoUniversal")
    private Date mFechaVencimiento;

    @SerializedName(value = "FechaInicioUniversal")
    private Date mFechaInicio;

    @SerializedName(value = "FechaEventoUniversal")
    private Date mFechaEvento;

    @SerializedName(value = "TipoBeneficio")
    private TipoBeneficio mTipoBeneficio;

    @SerializedName(value = "MediosDifusion")
    private MedioDifusion mMediosDifusion;

    @SerializedName(value = "CompraDisponible")
    private boolean mVentaDisponible;

    public Beneficio() {
    }

    public Beneficio(long mCodigo, String mDescripcion, String mTitulo, int mCategoria, MedioDifusion mMediosDifusion, Boolean mInfoVenta) {
        this.mCodigo = mCodigo;
        this.mDescripcion = mDescripcion;
        this.mTitulo = mTitulo;
        this.mCantidadDisponible = 0;
        this.mEmpresa = null;
        this.mFechaVencimiento = null;
        this.mFechaInicio = null;
        this.mTipoBeneficio = null;
        this.mMediosDifusion = mMediosDifusion;
        this.mCategoria = mCategoria;
        this.mVentaDisponible = mInfoVenta;
    }

    public Beneficio (Parcel in){
        mCodigo = in.readLong();
        mDescripcion = in.readString();
        mTitulo = in.readString();
        mCategoria = in.readInt();
        mCantidadDisponible = in.readInt();
        mEmpresa = in.readParcelable(Empresa.class.getClassLoader());
        mFechaVencimiento = new Date(in.readLong());
        mFechaInicio = new Date(in.readLong());
        mFechaEvento = new Date(in.readLong());
        mTipoBeneficio = in.readParcelable(TipoBeneficio.class.getClassLoader());
        mMediosDifusion = in.readParcelable(MedioDifusion.class.getClassLoader());
        mVentaDisponible = Boolean.parseBoolean(in.readString());
    }

    public static final Creator<Beneficio> CREATOR = new Creator<Beneficio>() {
        @Override
        public Beneficio createFromParcel(Parcel in) {
            return new Beneficio(in);
        }

        @Override
        public Beneficio[] newArray(int size) {
            return new Beneficio[size];
        }
    };

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long codigo) {
        this.mCodigo = codigo;
    }

    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String descripcion) {
        this.mDescripcion = descripcion;
    }

    public String getTitulo() {
        return mTitulo;
    }

    public void setTitulo(String titulo) {
        this.mTitulo = titulo;
    }

    public int getCantidadDisponible() {
        return mCantidadDisponible;
    }

    public void setCantidadDisponible(int cantidadDisponible) {
        this.mCantidadDisponible = cantidadDisponible;
    }

    public Empresa getEmpresa() {
        return mEmpresa;
    }

    public void setEmpresa(Empresa empresa) {
        this.mEmpresa = empresa;
    }

    public Date getFechaVencimiento() {
        return mFechaVencimiento;
    }

    public void setFechaVencimiento(Date fechaVencimiento) {
        this.mFechaVencimiento = fechaVencimiento;
    }

    public Date getFechaInicio() {
        return mFechaInicio;
    }

    public void setFechaInicio(Date fechaInicio) {
        this.mFechaInicio = fechaInicio;
    }

    public Date getmFechaEvento() {
        return mFechaEvento;
    }

    public void setmFechaEvento(Date mFechaEvento) {
        this.mFechaEvento = mFechaEvento;
    }

    public TipoBeneficio getTipoBeneficio() {
        return mTipoBeneficio;
    }

    public void setTipoBeneficio(TipoBeneficio tipoBeneficio) {
        this.mTipoBeneficio = tipoBeneficio;
    }

    public MedioDifusion getMediosDifusion() {
        return mMediosDifusion;
    }

    public void setMediosDifusion(MedioDifusion mediosDifusion) {
        this.mMediosDifusion = mediosDifusion;
    }

    public int getmCategoria() {
        return mCategoria;
    }

    public void setmCategoria(int mCategoria) {
        this.mCategoria = mCategoria;
    }

    public void setmVentaDisponible(boolean mVentaDisponible) {
        this.mVentaDisponible = mVentaDisponible;
    }

    public boolean ismVentaDisponible() {
        return mVentaDisponible;
    }

    @Override
    public boolean equals(Object object){
        if(object instanceof Beneficio)
            return ((Beneficio)object).getCodigo() == mCodigo;
        return super.equals(object);
    }

    @Override
    public Iterator iterator() {
        return new Iterator();
    }

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeLong(mCodigo);
        parcel.writeString(mDescripcion);
        parcel.writeString(mTitulo);
        parcel.writeInt(mCategoria);
        parcel.writeInt(mCantidadDisponible);
        parcel.writeParcelable(mEmpresa, 0);
        parcel.writeLong(mFechaVencimiento.getTime());
        parcel.writeLong(mFechaInicio.getTime());
        parcel.writeLong(mFechaEvento.getTime());
        parcel.writeParcelable(mTipoBeneficio, 0);
        parcel.writeParcelable(mMediosDifusion, 0);
        parcel.writeString(String.valueOf(mVentaDisponible));
    }

    public class Iterator implements java.util.Iterator<Object> {

        private int mCurrent;

        public Iterator(){
            mCurrent = 0;
        }

        @Override
        public boolean hasNext() {
            return mCurrent < 13;
        }

        @Override
        public Object next() {
            try {
                switch (mCurrent++) {
                    case 0:
                        return mCodigo;
                    case 1:
                        return mTipoBeneficio.getCodigo();
                    case 2:
                        return mTitulo;
                    case 3:
                        return mDescripcion;
                    case 4:
                        return mEmpresa.getCodigo();
                    case 5:
                        return mCantidadDisponible;
                    case 6:
                        return mMediosDifusion.getContenido().getUrl();
                    case 7:
                        return mFechaInicio.getTime();
                    case 8:
                        return mFechaVencimiento.getTime();
                    case 9:
                        return mFechaEvento.getTime();
                    case 10:
                        return mEmpresa.getCategoria();
                    case 11:
                        return mEmpresa.getNombre();
                    case 12:
                        return mVentaDisponible;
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
