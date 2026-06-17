package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by Rafael on 03/12/2014.
 */
public class ResponseActividadKonectados {

    @SerializedName("ObtenerActividadMisKonexionesResult")
    private List<KonectadoInfo> mResult;


    public List<KonectadoInfo> getResult() {
        return mResult;
    }

    public void setResult(List<KonectadoInfo> mResult) {
        this.mResult = mResult;
    }

    public static class KonectadoInfo{

        @SerializedName("Alias")
        private String mName;

        @SerializedName("Apellidos")
        private String mLastName;

        @SerializedName("Beneficios")
        private List<ResponseWrapper> mData;


        public String getName() {
            return mName;
        }

        public void setName(String mName) {
            this.mName = mName;
        }

        public String getLastName() {
            return mLastName;
        }

        public void setLastName(String lastName) {
            this.mLastName = lastName;
        }

        public List<ResponseWrapper> getData() {
            return mData;
        }

        public void setData(List<ResponseWrapper> data) {
            this.mData = data;
        }
    }

    public static class ResponseWrapper{

        @SerializedName("Aplicado")
        boolean mUsed;

        @SerializedName("Beneficio")
        Beneficio mBenefit;

        public boolean isUsed() {
            return mUsed;
        }

        public void setUsed(boolean used) {
            this.mUsed = used;
        }

        public Beneficio getBenefit() {
            return mBenefit;
        }

        public void setBenefit(Beneficio benefit) {
            this.mBenefit = benefit;
        }
    }

}
