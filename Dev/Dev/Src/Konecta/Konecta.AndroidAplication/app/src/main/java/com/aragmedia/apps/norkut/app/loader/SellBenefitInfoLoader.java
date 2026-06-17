package com.aragmedia.apps.norkut.app.loader;

import android.content.AsyncTaskLoader;
import android.content.Context;
import android.os.Handler;

import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.aragmedia.apps.norkut.data.RequestObtenerDatosVentaBeneficio;
import com.aragmedia.apps.norkut.data.ResponseObtenerDatosVentaBeneficio;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 08-04-2016. to ciudadKonecta-Norkut
 */
public class SellBenefitInfoLoader extends BaseLoaderWithCode<ArrayList<InformacionVenta>> {

    public SellBenefitInfoLoader(Context context, long pCode) {
        super(context, pCode);
    }

    @Override
    public ArrayList<InformacionVenta> loadData() throws Exception {
        try{
            mData = mService.getBuyInfo(new RequestObtenerDatosVentaBeneficio(mCode)).getData();
            return (mData != null) ? mData : null;
        }catch (Exception ex){
            return null;
        }
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {

    }
}
