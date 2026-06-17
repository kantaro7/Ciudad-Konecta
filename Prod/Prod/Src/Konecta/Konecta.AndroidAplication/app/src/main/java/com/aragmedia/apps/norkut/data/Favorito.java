package com.aragmedia.apps.norkut.data;

import android.text.Html;

import com.aragmedia.apps.norkut.app.content.NetworkProvider;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;
import java.util.TimeZone;

/**
 * Created by Ervin.LaRosa on 07-07-2015.
 */
public class Favorito implements Iterable {

    public static final TypeToken<List<Favorito>> TYPE_TOKEN = new TypeToken<List<Favorito>>(){};

    @SerializedName(value = "Aplicado")
    private String mAplicado;

    @SerializedName(value = "Beneficio")
    private Beneficio mBeneficio;

    @SerializedName(value = "Codigo")
    private long mCodigo;

    @SerializedName(value = "CodigoBarra")
    private String mCodigoBarra;

    @SerializedName(value ="Estatus")
    private Estatus mStatus;

    @SerializedName(value = "Evento")
    private Evento mEvent;

    @SerializedName(value = "FechaAplicado")
    private String mFechaAplicado;

    @SerializedName(value = "IntentosRestantes")
    private int mIntentos;

    @Override
    public boolean equals(Object object){
        if(object instanceof Beneficio)
            return ((Beneficio)object).getCodigo() == mBeneficio.getCodigo();
        return super.equals(object);
    }
    @Override
    public Iterator iterator() {
        return new Iterator();
    }
    public class Iterator implements java.util.Iterator<Object> {
        SimpleDateFormat simpleDateFormat = new SimpleDateFormat("dd-MM-yyyy", Locale.US);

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
                        return mBeneficio.getCodigo();
                    case 1:
                        return mBeneficio.getTipoBeneficio().getCodigo();
                    case 2:
                        return mBeneficio.getTitulo();
                    case 3:
                        if (mCodigoBarra != null) {
                            simpleDateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
                            return "Vence: " + simpleDateFormat.format(mBeneficio.getFechaVencimiento())
                                    + Html.fromHtml("<br />") +
                                    "Codigo: " + mCodigoBarra;
                        }else
                        return mBeneficio.getDescripcion();
                    case 4:
                        return mBeneficio.getUsuarioCreador().getName();
                    case 5:
                        return mBeneficio.getCantidadDisponible();
                    case 6:
                        return mBeneficio.getMediosDifusion().get(0).getContenido().getUrl();
                    case 7:
                        return mBeneficio.getFechaInicio().getTime();
                    case 8:
                        return mBeneficio.getFechaVencimiento().getTime();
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
