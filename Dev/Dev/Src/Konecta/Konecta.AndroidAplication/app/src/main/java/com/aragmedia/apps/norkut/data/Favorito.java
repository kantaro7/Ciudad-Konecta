package com.aragmedia.apps.norkut.data;

import android.text.Html;

import com.aragmedia.apps.norkut.app.content.NetworkProvider;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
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

    public Favorito(String mAplicado, Beneficio mBeneficio, long mCodigo, String mCodigoBarra, Estatus mStatus, Evento mEvent, String mFechaAplicado, int mIntentos) {
        this.mAplicado = mAplicado;
        this.mBeneficio = mBeneficio;
        this.mCodigo = mCodigo;
        this.mCodigoBarra = mCodigoBarra;
        this.mStatus = mStatus;
        this.mEvent = mEvent;
        this.mFechaAplicado = mFechaAplicado;
        this.mIntentos = mIntentos;
    }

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
            return mCurrent < 11;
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
                        return "";
                    case 5:
                        return mBeneficio.getCantidadDisponible();
                    case 6:
                        return mBeneficio.getMediosDifusion().getContenido().getUrl();
                    case 7:
                        return mBeneficio.getFechaInicio().getTime();
                    case 8:
                        return mBeneficio.getFechaVencimiento().getTime();
                    case 9:
                        return mBeneficio.getmFechaEvento().getTime();
                    case 10:
                        return mBeneficio.ismVentaDisponible();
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
    public static ArrayList<Favorito> RellenarFavoritos (int Cantidad){
        ArrayList<Favorito> mList = new ArrayList<>(6);
        Favorito FavoritoNuevo = new Favorito("", new Beneficio(0,
                "Tienes un Espacio para agregar los beneficios que mas te gusten",
                "Espacio Disponible",
                0,
                new MedioDifusion(1,
                        "Ciudad Konecta Mobile",
                        new Contenido(0,
                                "",
                                "http://ciudadkonecta.azurewebsites.net/Content/img/disponible2.fw.png")), false),
                0,
                "",
                new Estatus(),
                null,
                "",
                0);
        for (int x = 0; x < Cantidad; x++){
            mList.add(FavoritoNuevo);
        }
        return mList;
    }
}
