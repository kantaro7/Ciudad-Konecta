package com.aragmedia.apps.norkut.data;

import android.database.Cursor;
import android.database.MatrixCursor;

import com.aragmedia.apps.norkut.app.content.Contract;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.Iterator;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 16-03-2016. to ciudadKonecta-Norkut
 */
public class TipoServicio implements Iterable{

    public static final TypeToken<List<TipoServicio>> TYPE_TOKEN = new TypeToken<List<TipoServicio>>(){};

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "Nombre")
    private String mDescripcion;

    @SerializedName(value = "Categoria")
    private long mCategoria;

    public TipoServicio(long codigo, String descripcion, long categoria) {
        this.mCodigo = codigo;
        this.mDescripcion = descripcion;
        this.mCategoria = categoria;
    }

    public long getCodigo() {
        return mCodigo;
    }

    public void setCodigo(long mCodigo) {
        this.mCodigo = mCodigo;
    }

    public String getDescripcion() {
        return mDescripcion;
    }

    public void setDescripcion(String mDescripcion) {
        this.mDescripcion = mDescripcion;
    }

    public long getCategoria() {
        return mCategoria;
    }

    public void setCategoria(long mCategoria) {
        this.mCategoria = mCategoria;
    }

    @Override
    public Iterator iterator() {
        return new myIterator();
    }

    public class myIterator implements Iterator<Object> {

        private int mCurrent;

        public myIterator() {
            this.mCurrent = 0;
        }

        @Override
        public boolean hasNext() {
            return mCurrent < 3 ;
        }

        @Override
        public Object next() {
            try{
                switch (mCurrent++){
                    case 0:
                        return mCodigo;
                    case 1:
                        return mDescripcion;
                    case 2:
                        return mCategoria;
                    default:
                        return null;
                }
            }catch (Exception ex){
                return null;
            }
        }

        @Override
        public void remove() {

        }
    }
    public static Cursor ServicesToCursor(List<TipoServicio> services){
        final MatrixCursor mcursor = new MatrixCursor(
                new String[]{
                        Contract.COLUMN_ID,
                        Contract.COLUMN_NAME,
                        Contract.COLUMN_CATEGORY
                }
        );
        for (TipoServicio servicio : services)
            mcursor.addRow(servicio);
        return mcursor;
    }
}
