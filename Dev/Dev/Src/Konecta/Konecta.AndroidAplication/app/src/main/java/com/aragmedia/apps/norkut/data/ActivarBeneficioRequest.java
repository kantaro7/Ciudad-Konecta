package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 04/12/2014.
 */
public class ActivarBeneficioRequest {

    @SerializedName("codigoBeneficio")
    private long mBenefitCode;

    @SerializedName("codigoKonectado")
    private long mUserCode;


    public long getBenefitCode() {
        return mBenefitCode;
    }

    public void setBenefitCode(long benefitCode) {
        this.mBenefitCode = benefitCode;
    }

    public long getUserCode() {
        return mUserCode;
    }

    public void setUserCode(long userCode) {
        this.mUserCode = userCode;
    }
}
