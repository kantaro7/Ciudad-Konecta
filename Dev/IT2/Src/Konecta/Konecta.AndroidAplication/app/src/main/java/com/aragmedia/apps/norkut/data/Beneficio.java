package com.aragmedia.apps.norkut.data;

import com.aragmedia.apps.norkut.app.content.NetworkProvider;
import com.google.gson.annotations.SerializedName;
import com.google.gson.reflect.TypeToken;

import java.util.Date;
import java.util.Iterator;
import java.util.List;

/**
 * Created by 1 on 14-10-2014.
 */
public class Beneficio implements Iterable{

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

    @SerializedName(value = "CantidadBeneficiados")
    private int mCAntidadBeneficiados;

    @SerializedName(value = "CantidadDisponible")
    private int mCantidadDisponible;

    @SerializedName(value = "Estatus")
    private Estatus mStatus;

    @SerializedName(value = "Empresa")
    private Empresa mEmpresa;

    @SerializedName(value = "Regla")
    private Regla mRegla;

    @SerializedName(value = "UsuarioCreador")
    private Usuario mUsuarioCreador;

    @SerializedName(value = "FechaCreacioUniversal")
    private Date mFechaCreacion;

    @SerializedName(value = "FechaVencimientoUniversal")
    private Date mFechaVencimiento;

    @SerializedName(value = "FechaInicioUniversal")
    private Date mFechaInicio;

    @SerializedName(value = "KonectsAdicionales")
    private long mKonectsAdicionales;

    @SerializedName(value = "TipoBeneficio")
    private TipoBeneficio mTipoBeneficio;

    @SerializedName(value = "Beneficiados")
    private List<Konectado> mBeneficiados;

    @SerializedName(value = "MediosDifusion")
    private List<MedioDifusion> mMediosDifusion;

    public Beneficio() {
    }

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

    public int getCantidadBeneficiados() {
        return mCAntidadBeneficiados;
    }

    public void setCantidadBeneficiados(int cantidadBeneficiados) {
        this.mCAntidadBeneficiados = cantidadBeneficiados;
    }

    public int getCantidadDisponible() {
        return mCantidadDisponible;
    }

    public void setCantidadDisponible(int cantidadDisponible) {
        this.mCantidadDisponible = cantidadDisponible;
    }

    public Estatus getStatus() {
        return mStatus;
    }

    public void setStatus(Estatus status) {
        this.mStatus = status;
    }

    public Empresa getEmpresa() {
        return mEmpresa;
    }

    public void setEmpresa(Empresa empresa) {
        this.mEmpresa = empresa;
    }

    public Regla getRegla() {
        return mRegla;
    }

    public void setRegla(Regla regla) {
        this.mRegla = regla;
    }

    public Usuario getUsuarioCreador() {
        return mUsuarioCreador;
    }

    public void setUsuarioCreador(Usuario usuarioCreador) {
        this.mUsuarioCreador = usuarioCreador;
    }

    public Date getFechaCreacion() {
        return mFechaCreacion;
    }

    public void setFechaCreacion(Date fechaCreacion) {
        this.mFechaCreacion = fechaCreacion;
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

    public long getKonectsAdicionales() {
        return mKonectsAdicionales;
    }

    public void setKonectsAdicionales(long konectsAdicionales) {
        this.mKonectsAdicionales = konectsAdicionales;
    }

    public TipoBeneficio getTipoBeneficio() {
        return mTipoBeneficio;
    }

    public void setTipoBeneficio(TipoBeneficio tipoBeneficio) {
        this.mTipoBeneficio = tipoBeneficio;
    }

    public List<Konectado> getBeneficiados() {
        return mBeneficiados;
    }

    public void setBeneficiados(List<Konectado> beneficiados) {
        this.mBeneficiados = beneficiados;
    }

    public List<MedioDifusion> getMediosDifusion() {
        return mMediosDifusion;
    }

    public void setMediosDifusion(List<MedioDifusion> mediosDifusion) {
        this.mMediosDifusion = mediosDifusion;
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

    public class Iterator implements java.util.Iterator<Object> {

        private int mCurrent;

        public Iterator(){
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
                        return mTipoBeneficio.getCodigo();
                    case 2:
                        return mTitulo;
                    case 3:
                        return mDescripcion;
                    case 4:
                        return mUsuarioCreador.getName();
                    case 5:
                        return mCantidadDisponible;
                    case 6:
                        return mMediosDifusion.get(0).getContenido().getUrl();
                    case 7:
                        return mFechaInicio.getTime();
                    case 8:
                        return mFechaVencimiento.getTime();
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
