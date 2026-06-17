package com.aragmedia.apps.norkut.data;

import android.text.TextUtils;

import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.List;

/**
 * Created by Ervin.LaRosa on 02-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class PerfilAliado implements Iterable{

    public static final TypeToken<List<PerfilAliado>> TYPE_TOKEN = new TypeToken<List<PerfilAliado>>(){};

    @SerializedName("Codigo")
    public long mCodigo;
    @SerializedName("CodigoEmpresa")
    public long mCodigoEmpresa;
    @SerializedName("Nombre")
    public String mNombre;
    @SerializedName("Descripcion")
    public String mDescripcion;
    @SerializedName("Direccion")
    public String mDireccion;
    @SerializedName("InformacionContacto")
    public ContactoAliado mInformacionContacto;
    @SerializedName("URL")
    public String mURL;
    @SerializedName("Principal")
    public Sucursal mPrincipal;
    @SerializedName("Categoria")
    public long mCategoria;

    public PerfilAliado(long mCodigo, long mCodigoEmpresa, String mNombre, String mDescripcion, String mDireccion, ContactoAliado mInformacionContacto, String mURL, Sucursal mPrincipal, long mCategoria) {
        this.mCodigo = mCodigo;
        this.mCodigoEmpresa = mCodigoEmpresa;
        this.mNombre = mNombre;
        this.mDescripcion = mDescripcion;
        this.mDireccion = mDireccion;
        this.mInformacionContacto = mInformacionContacto;
        this.mURL = mURL;
        this.mPrincipal = mPrincipal;
        this.mCategoria = mCategoria;
    }

    public long getmCodigo() {
        return mCodigo;
    }

    public void setmCodigo(long mCodigo) {
        this.mCodigo = mCodigo;
    }

    public long getmCodigoEmpresa() {
        return mCodigoEmpresa;
    }

    public void setmCodigoEmpresa(long mCodigoEmpresa) {
        this.mCodigoEmpresa = mCodigoEmpresa;
    }

    public String getmNombre() {
        return mNombre;
    }

    public void setmNombre(String mNombre) {
        this.mNombre = mNombre;
    }

    public String getmDescripcion() {
        return mDescripcion;
    }

    public void setmDescripcion(String mDescripcion) {
        this.mDescripcion = mDescripcion;
    }

    public String getmDireccion() {
        return mDireccion;
    }

    public void setmDireccion(String mDireccion) {
        this.mDireccion = mDireccion;
    }

    public ContactoAliado getmInformacionContacto() {
        return mInformacionContacto;
    }

    public void setmInformacionContacto(ContactoAliado mInformacionContacto) {
        this.mInformacionContacto = mInformacionContacto;
    }

    public String getmURL() {
        return mURL;
    }

    public void setmURL(String mURL) {
        this.mURL = mURL;
    }

    public Sucursal getmPrincipal() {
        return mPrincipal;
    }

    public void setmPrincipal(Sucursal mPrincipal) {
        this.mPrincipal = mPrincipal;
    }

    public long getmCategoria() {
        return mCategoria;
    }

    public void setmCategoria(long mCategoria) {
        this.mCategoria = mCategoria;
    }
    @Override
    public Iterator iterator() {
        return new Iterator();
    }

    public class Iterator implements java.util.Iterator<Object> {

        private int mCurrent;

        public Iterator() {
            mCurrent = 0;
        }

        @Override
        public boolean hasNext() {
            return mCurrent < 9;
        }

        @Override
        public Object next() {
            try {
                switch (mCurrent++) {
                    case 0:
                        return mCodigo;
                    case 1:
                        return mCodigoEmpresa;
                    case 2:
                        return mNombre;
                    case 3:
                        return mDescripcion;
                    case 4:
                        return mDireccion;
                    case 5:
                        return mInformacionContacto.mTelefonos.get(0);
                    case 6:
                        return mURL;
                    case 7:
                        return mPrincipal;
                    case 8:
                        return mCategoria;
                    default:
                        return null;
                }
            } catch (Exception e) {
                return null;
            }
        }

        @Override
        public void remove() {

        }
    }
}
