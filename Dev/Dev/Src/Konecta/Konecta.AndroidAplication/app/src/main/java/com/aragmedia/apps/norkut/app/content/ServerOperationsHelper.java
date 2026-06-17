package com.aragmedia.apps.norkut.app.content;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.support.v4.app.FragmentManager;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.Window;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.MessageActivity;
import com.aragmedia.apps.norkut.app.SaleActivity;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.fragment.BuyCarFragment;
import com.aragmedia.apps.norkut.data.ActivarBeneficioRequest;
import com.aragmedia.apps.norkut.data.AddRemoveRequest;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.aragmedia.apps.norkut.data.RequestInsertarItemCarrito;
import com.aragmedia.apps.norkut.data.Usuario;

import java.util.LinkedList;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Rafael on 03/02/2015.
 */
public class ServerOperationsHelper {


    private static ExecutorService sPool = Executors.newCachedThreadPool();
    private static Handler sMainThreadHandler = new Handler(Looper.getMainLooper());
    private static LinkedList<Long> sBlockList = new LinkedList<>();
    private static ServiceApi sApi = new RestAdapter.Builder()
            .setLogLevel(RestAdapter.LogLevel.FULL)
            .setEndpoint(ServerApiUrl.URL)
            .build()
            .create(ServiceApi.class);



    public static void addToProfile(final Uri uri,
                                    final long benefitCode,
                                    final long benefitTypeCode,
                                    Context context,
                                    FragmentManager fragmentManager){

        if(!sBlockList.contains(benefitCode)) {


            final AlertDialog.Builder dialogBuilder =
                    //new AlertDialog.Builder(context, R.style.Base_Theme_AppCompat_Light_Dialog);
                    new ExtendedDialogBuilder(context);

            dialogBuilder.setMessage(R.string.title_dialog_add_benefit)
                    .setPositiveButton(R.string.yes,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            sBlockList.add(benefitCode);

                            final AddRemoveRequest request =
                                    new AddRemoveRequest(Usuario.getUserFromDefault().getCodigo(),
                                                         Contract.CODIGO_MEDIO_DIFUSION,
                                                         benefitCode,
                                                         benefitTypeCode);
                            sPool.execute(new Runnable() {
                                @Override
                                public void run() {
                                    try {
                                        if (sApi.saveBenefit(request).isSaved()) {
                                            showToast(R.string.added_to_favorites);
                                            notifyRemove(uri, benefitCode);
                                            notifyRemove(Contract.NET_FAVORITES_URI,benefitCode);
                                        } else {
                                            showToast(R.string.not_added_to_favorites);
                                        }
                                    }catch(Exception e){
                                        showToast(R.string.not_added_to_favorites + "Exception: "+e.getMessage());
                                    }finally {
                                        removeFromBlock(benefitCode);
                                    }
                                }
                            });
                        }
                    })
                    .setNegativeButton(R.string.no,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            dialog.dismiss();
                        }
                    });

            if(fragmentManager.findFragmentByTag("question") == null)
                new DialogFragmentWithBuilder(dialogBuilder).show(fragmentManager,"question");

        }

    }

    public static void hideBenefit(final Uri uri,
                                   final long benefitCode,
                                   final long benefitTypeCode,
                                   Context context,
                                   FragmentManager fragmentManager){

        if(!sBlockList.contains(benefitCode)) {
            final AlertDialog.Builder dialogBuilder =
                   // new AlertDialog.Builder(context,R.style.Base_Theme_AppCompat_Light_Dialog);
                      new ExtendedDialogBuilder(context);

            dialogBuilder.setMessage(R.string.title_dialog_remove_benefit)
                    .setPositiveButton(R.string.yes,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
            sBlockList.add(benefitCode);

            final AddRemoveRequest request =
                    new AddRemoveRequest(Usuario.getUserFromDefault().getCodigo(),
                            Contract.CODIGO_MEDIO_DIFUSION,
                            benefitCode,
                            benefitTypeCode);
            sPool.execute(new Runnable() {
                @Override
                public void run() {
                    try {
                        if (sApi.deleteBenefit(request).isDeleted()) {
                            showToast(R.string.not_showing_again);
                            notifyRemove(uri,benefitCode);
                        } else {
                            showToast(R.string.error_not_showing_again);
                        }
                    }catch(Exception e){
                        showToast(R.string.error_not_showing_again);
                    }
                    finally {
                        removeFromBlock(benefitCode);
                    }
                }
            });

                        }
                    })
                    .setNegativeButton(R.string.no,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            dialog.dismiss();
                        }
                    });

            if(fragmentManager.findFragmentByTag("question") == null)
                new DialogFragmentWithBuilder(dialogBuilder).show(fragmentManager,"question");
        }

    }

    public static void removeFromProfile(final long benefitCode,
                                         final long benefitTypeCode,
                                         Context context,
                                         FragmentManager fragmentManager){

        if(!sBlockList.contains(benefitCode)) {


            final AlertDialog.Builder dialogBuilder =
                    new ExtendedDialogBuilder(context);

            dialogBuilder.setMessage(R.string.title_dialog_delete_from_profile)
                    .setPositiveButton(R.string.yes,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            sBlockList.add(benefitCode);

                            final ActivarBeneficioRequest request = new ActivarBeneficioRequest();
                            request.setUserCode(Usuario.getUserFromDefault().getCodigo());
                            request.setBenefitCode(benefitCode);


                            sPool.execute(new Runnable() {
                                @Override
                                public void run() {
                                    try {
                                        if (sApi.deleteFromFavorites(request).isRemoved()) {
                                            showToast(R.string.removed_from_profile);
                                            notifyRemove(Contract.NET_FAVORITES_URI,benefitCode);
                                        } else {
                                            showToast(R.string.error_not_removed_from_profile);
                                        }
                                    }catch(Exception e){
                                        showToast(R.string.error_not_removed_from_profile);
                                    }finally {
                                        removeFromBlock(benefitCode);
                                    }
                                }
                            });
                        }
                    })
                    .setNegativeButton(R.string.no,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            dialog.dismiss();
                        }
                    });

            if(fragmentManager.findFragmentByTag("question") == null)
                new DialogFragmentWithBuilder(dialogBuilder).show(fragmentManager,"question");

        }
    }



    public static void applyBenefit(final long benefitCode,
                                    final long benefitTypeCode,
                                    Context context,
                                    FragmentManager fragmentManager){

        if(!sBlockList.contains(benefitCode)) {


            final AlertDialog.Builder dialogBuilder =
                    //new ExtendedDialogBuilder(context,R.style.Base_Theme_AppCompat_Light_Dialog);
                    new ExtendedDialogBuilder(context);

            dialogBuilder.setMessage(R.string.title_dialog_apply_benefit)
                    .setPositiveButton(R.string.yes,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            sBlockList.add(benefitCode);

                            final ActivarBeneficioRequest request = new ActivarBeneficioRequest();
                            request.setUserCode(Usuario.getUserFromDefault().getCodigo());
                            request.setBenefitCode(benefitCode);


                            sPool.execute(new Runnable() {
                                @Override
                                public void run() {
                                    try {
                                        String code = sApi.useBenefit(request).getResult();
                                        if(code != null)
                                            showCode(code);
                                        notifyRemove(Contract.NET_FAVORITES_URI,benefitCode);
                                    }catch(Exception e){
                                        showToast(R.string.error_apply_benefit);
                                    }finally {
                                        removeFromBlock(benefitCode);
                                    }
                                }
                            });
                        }
                    })
                    .setNegativeButton(R.string.no,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            dialog.dismiss();
                        }
                    });

            if(fragmentManager.findFragmentByTag("question") == null)
                new DialogFragmentWithBuilder(dialogBuilder).show(fragmentManager,"question");

        }


    }

    public static void addToBuyCar(final SaleActivity pContext, final InformacionVenta pInfoVenta){
        final Dialog myDialog = IniciaticeLoadingDialog(pContext);
        myDialog.show();
        try {
            sPool.execute(new Runnable() {
                @Override
                public void run() {
                    int responses = sApi.InsertBuyCarItem(new RequestInsertarItemCarrito(Usuario.getUserFromDefault().getCodigo(), pInfoVenta)).getResult();
                    dimissDialog(myDialog);
                    switch (responses) {
                        case 0:
                            showToast("Item Agregado Correctamente al Carrito");
                            addedtoCar(pContext);
                            break;
                        case 1:
                            showToast("Error al intentar agregar el beneficio al Carrito de compra");
                            break;
                        case 2:
                            showToast("Ya lo Tienes en tu carrito de Compras");
                            break;
                        default:
                            break;
                    }
                }
            });
        }catch (Exception ex){
            dimissDialog(myDialog);
            showToast("Error en la conexion, por favor reintentar");
    }
    }
    public static void UpdateFromBuyCar(final BuyCarFragment pContext, final InformacionVenta pInfoVenta){
        final Dialog myDialog = IniciaticeLoadingDialog(pContext.getActivity());
        myDialog.show();
        sPool.execute(new Runnable() {
            @Override
            public void run() {
                try {
                    int responses = sApi.UpdateBuyCarItem(new RequestInsertarItemCarrito(Usuario.getUserFromDefault().getCodigo(), pInfoVenta)).getResult();
                    dimissDialog(myDialog);
                    switch (responses) {
                        case 0:
                            showToast("Item Actualizado Correctamente en el Carrito");
                            ActionInCarBuy(pContext, BuyCarFragment.UPDATE);
                            break;
                        case 1:
                            showToast("Error al intentar agregar el beneficio al Carrito de compra");
                            break;
                        case 2:
                            showToast("No tienes el beneficio en tu carrito de Compras");
                            break;
                        default:
                            break;
                    }
                }catch (Exception ex) {
                    showToast("Error en la conexion, por favor reintentar");
                    dimissDialog(myDialog);
                }
            }
        });
    }
    public static void DeleteToBuyCar(final BuyCarFragment pContext, final InformacionVenta pInfoVenta){
        final Dialog myDialog = IniciaticeLoadingDialog(pContext.getActivity());
        myDialog.show();
        sPool.execute(new Runnable() {
            @Override
            public void run() {
                try {
                    pInfoVenta.setCantidad(0);
                    Log.d("LOCURA", String.valueOf(pInfoVenta.getCantidad()));
                    int responses = sApi.UpdateBuyCarItem(new RequestInsertarItemCarrito(Usuario.getUserFromDefault().getCodigo(), pInfoVenta)).getResult();
                    dimissDialog(myDialog);
                    switch (responses) {
                        case 0:
                            showToast("Item Eliminado Correctamente del Carrito");
                            ActionInCarBuy(pContext, BuyCarFragment.DELETE);
                            break;
                        case 1:
                            showToast("Error al intentar agregar el beneficio al Carrito de compra");
                            break;
                        case 2:
                            showToast("No tienes el beneficio en tu carrito de Compras");
                            break;
                        default:
                            break;
                    }
                }catch (Exception ex){
                    showToast("Error en la conexion, por favor reintentar");
                    dimissDialog(myDialog);
                }
            }
        });
    }
    private static void showToast(int resID){
        if(App.getInstance() != null)
            showToast(App.getInstance().getString(resID));
    }

    private static void showToast(final String message){
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive())
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    Toast.makeText(App.getInstance(), message, Toast.LENGTH_LONG).show();
                }
            });
    }

    private static void showCode(final String code){
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive()){
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    if(App.getInstance() != null){
                        Intent i = new Intent(App.getInstance(), MessageActivity.class);
                        i.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK|Intent.FLAG_ACTIVITY_EXCLUDE_FROM_RECENTS);
                        i.putExtra(MessageActivity.EXTRA_TITLE,
                                   App.getInstance().getString(R.string.title_dialog_apply_benefit_success));
                        i.putExtra(MessageActivity.EXTRA_MESSAGE,App.getInstance().getString(R.string.message_dialog_apply_benefit_success,code));
                        App.getInstance().startActivity(i);
                    }
                }
            });
        }
    }

    private static void removeFromBlock(final long benefitCode){
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive())
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    sBlockList.remove(benefitCode);
                }
            });
    }

    private static void notifyRemove(Uri uri,long benefitCode){
        if(App.getInstance() != null){
            App.getInstance().getContentResolver().delete(uri,null,new String[]{String.valueOf(benefitCode)});
        }
    }

    private static void dimissDialog(final Dialog mDialog) {
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive())
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    if (mDialog.isShowing())
                        mDialog.dismiss();
                }
            });

    }
    private static Dialog IniciaticeLoadingDialog(Context pContext){
        Dialog mloadingDialog;
        View progressView = LayoutInflater.from(pContext).inflate(R.layout.fragment_loading, null, false);
        progressView.findViewById(R.id.tv_loadingText).setVisibility(View.VISIBLE);
        mloadingDialog = new Dialog(pContext);
        mloadingDialog.requestWindowFeature(Window.FEATURE_NO_TITLE);
        mloadingDialog.setContentView(progressView);
        mloadingDialog.setCancelable(false);
        return mloadingDialog;
    }
    private static void addedtoCar(final SaleActivity mActivity){
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive())
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    mActivity.AddedToCar();
                }
            });
    }
    private static void ActionInCarBuy(final BuyCarFragment mFragment, final int action){
        if(sMainThreadHandler!= null &&
                sMainThreadHandler.getLooper() != null &&
                sMainThreadHandler.getLooper().getThread().isAlive())
            sMainThreadHandler.post(new Runnable() {
                @Override
                public void run() {
                    mFragment.onItemAccion(action);
                }
            });
    }
}
