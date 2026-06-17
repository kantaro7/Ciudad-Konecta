package com.aragmedia.apps.norkut.app.loader;

import android.content.Context;
import android.os.Handler;

import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.RequestObtenerItemsCarrito;
import com.aragmedia.apps.norkut.data.ResponseObtenerItemsCarrito;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 18-04-2016. to ciudadKonecta-Norkut
 */
public class BuyCarBenefitsLoader extends BaseLoaderWithCode<ArrayList<Compra>> {

    public BuyCarBenefitsLoader(Context context, long pCode) {
        super(context, pCode);
    }

    @Override
    public ArrayList<Compra> loadData() throws Exception {
        try{
            ResponseObtenerItemsCarrito mResult = mService.getBuyCarItems(new RequestObtenerItemsCarrito(mCode, 0));
            return (mResult != null) ? mResult.getResult() : null;
        }catch (Exception ex){
            return null;
        }
    }

    @Override
    public void onError(Exception e, Handler mainThreadHandler) {

    }
}
