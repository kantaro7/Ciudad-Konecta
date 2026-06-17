package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 08-04-2016. to ciudadKonecta-Norkut
 */
public class RequestObtenerDatosVentaBeneficio {
    @SerializedName("pCodBeneficio")
    public long CodigoBeneficio;

    public RequestObtenerDatosVentaBeneficio(long codigoBeneficio) {
        CodigoBeneficio = codigoBeneficio;
    }

    public long getCodigoBeneficio() {
        return CodigoBeneficio;
    }

    public void setCodigoBeneficio(long codigoBeneficio) {
        CodigoBeneficio = codigoBeneficio;
    }
}
