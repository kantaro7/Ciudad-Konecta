package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 24/11/2014.
 */
public class AddRemoveRequest {

    @SerializedName("CodigoKonectado")
    private long mUserCode;

    @SerializedName("CodigoMedioDifusion")
    private long mMediaCode;

    @SerializedName("CodigoContenido")
    private long mContentCode;

    @SerializedName("CodigoTipoBeneficio")
    private long mBenefitTypeCode;


    public AddRemoveRequest(long userCode,long mediaCode,long contentCode,long benefitTypeCode){
        mUserCode = userCode;
        mMediaCode = mediaCode;
        mContentCode = contentCode;
        mBenefitTypeCode = benefitTypeCode;
    }


    public long getUserCode() {
        return mUserCode;
    }

    public void setUserCode(long userCode) {
        this.mUserCode = userCode;
    }

    public long getMediaCode() {
        return mMediaCode;
    }

    public void setMediaCode(int mediaCode) {
        this.mMediaCode = mediaCode;
    }

    public long getContentCode() {
        return mContentCode;
    }

    public void setContentCode(long contentCode) {
        this.mContentCode = contentCode;
    }

    public long getBenefitTypeCode() {
        return mBenefitTypeCode;
    }

    public void setBenefitTypeCode(long benefitTypeCode) {
        this.mBenefitTypeCode = benefitTypeCode;
    }
}
