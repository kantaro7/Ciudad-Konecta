package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.app.Fragment;
import android.app.LoaderManager;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Loader;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.view.WindowManager;
import android.widget.ArrayAdapter;
import android.widget.ImageButton;
import android.widget.NumberPicker;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.SaleActivity;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.app.loader.SellBenefitInfoLoader;
import com.aragmedia.apps.norkut.data.CodigoDescripcion;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.getbase.floatingactionbutton.FloatingActionButton;
import com.getbase.floatingactionbutton.FloatingActionsMenu;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class MakeBuyFragment extends Fragment implements View.OnClickListener, LoaderManager.LoaderCallbacks<ArrayList<InformacionVenta>>{
    int cantidad = 1, positionSelected = 0;
    float precio;
    private TextView Count, TvCalculate, tvEntrySelected, tvEntryType, tvNoData, tvNoCount, tvCountTitle;
    BuyCallbacks mCallback;
    private ArrayList<InformacionVenta> mList;
    private View mainContainer, progressBar, MainLayer, tvsCount, TypeEntryContainer;
    private FloatingActionsMenu mMenu;
    private FloatingActionButton mFab;
    private View DisableView;
    private ImageButton btMore, btMinus;
    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try{
            mCallback = (BuyCallbacks) activity;
        }catch (ClassCastException ex){
            throw new ClassCastException("Error, el activity que usa MakeBuyFragment no esta heredando su callback");
        }
    }
    public static MakeBuyFragment newInstance(long pCodigoBeneficio, long pTipoBeneficio){
        Bundle mbundle = new Bundle();
        mbundle.putLong("CodigoBeneficio", pCodigoBeneficio);
        mbundle.putLong("TipoBeneficio", pTipoBeneficio);
        MakeBuyFragment fragment = new MakeBuyFragment();
        fragment.setArguments(mbundle);
        return fragment;
    }
    public static MakeBuyFragment newInstance(long pCodigoBeneficio, int pCantidad, int TipoEntrada, long pTipoBeneficio){
        Bundle mbundle = new Bundle();
        mbundle.putLong("CodigoBeneficio", pCodigoBeneficio);
        mbundle.putBoolean("editar", true);
        mbundle.putInt("cantidad", pCantidad);
        mbundle.putLong("TipoBeneficio", pTipoBeneficio);
        mbundle.putInt("tipoEntrada", TipoEntrada);
        Log.i("LOCURA", "CodigoBeneficio: " + pCodigoBeneficio + " cantidad: " + pCantidad + " tipoEntrada: "+TipoEntrada);
        MakeBuyFragment fragment = new MakeBuyFragment();
        fragment.setArguments(mbundle);
        return fragment;
    }
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_makebuy, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        MainLayer = view.findViewById(R.id.makebuy_layer);
        btMore = (ImageButton) view.findViewById(R.id.more);
        btMinus = (ImageButton) view.findViewById(R.id.minus);
        tvEntryType = (TextView) view.findViewById(R.id.entry_type_indicator);
        tvCountTitle = (TextView) view.findViewById(R.id.count_title);
        DisableView = view.findViewById(R.id.disabled_salescreen);
        DisableView.setVisibility(View.GONE);
        DisableView.setOnClickListener(new View.OnClickListener() {@Override public void onClick(View v) {}});
        TypeEntryContainer = view.findViewById(R.id.type_entry_container);
        tvEntrySelected = (TextView) view.findViewById(R.id.type_entry_selected);
        tvNoCount = (TextView) view.findViewById(R.id.nocount_container_makebuy);
        tvsCount = view.findViewById(R.id.count_entry_container);
        progressBar = view.findViewById(R.id.makebuy_progress);
        mainContainer = view.findViewById(R.id.makebuy_topcontainer);
        tvNoData = (TextView) view.findViewById(R.id.makebuy_tvNoData);
        Count = (TextView) view.findViewById(R.id.product_count);
        TvCalculate = (TextView) view.findViewById(R.id.calculate);
        btMore.setOnClickListener(this);
        btMinus.setOnClickListener(this);
        TypeEntryContainer.setOnClickListener(this);
        mMenu = (FloatingActionsMenu) view.findViewById(R.id.floatingmenu);
        mFab = (FloatingActionButton) view.findViewById(R.id.fab_edited);
        if (getArguments().getBoolean("editar", false)){
            view.findViewById(R.id.fab_edited).setOnClickListener(this);
            view.findViewById(R.id.fab_edited).setVisibility(View.VISIBLE);
        }else{
            view.findViewById(R.id.btMakeBuy).setOnClickListener(this);// FIXME: 30-06-2016 Mostrar imagen despues que cargue informacion
            view.findViewById(R.id.btAddToCar).setOnClickListener(this);
        }
        progressBar.setVisibility(View.VISIBLE);
        mainContainer.setVisibility(View.GONE);
        tvNoData.setVisibility(View.GONE);
        if (getLoaderManager().getLoader(0) != null) {
            getLoaderManager().initLoader(0, null, this);
        }else {
            getLoaderManager().restartLoader(0, null, this);
        }
        mMenu.setOnFloatingActionsMenuUpdateListener(new FloatingActionsMenu.OnFloatingActionsMenuUpdateListener() {
            @Override
            public void onMenuExpanded() {
                setEnableMainScreen(false);

            }

            @Override
            public void onMenuCollapsed() {
                setEnableMainScreen(true);
            }
        });
    }

    @Override
    public void onClick(View v) {
        switch (v.getId()){
            case R.id.more:
                if (cantidad < mList.get(positionSelected).getCantidad()) {
                    cantidad++;
                    Count.setText(String.valueOf(cantidad));
                    TvCalculate.setText(getString(R.string.total_title_format, PaymentOperationsHelper.ToMoneyString(precio * cantidad)));
                }
                break;
            case R.id.minus:
                if (cantidad > 1){
                    cantidad--;
                    Count.setText(String.valueOf(cantidad));
                    TvCalculate.setText(getString(R.string.total_title_format, PaymentOperationsHelper.ToMoneyString(precio * cantidad)));
                }
                break;
            case R.id.btMakeBuy:
                InformacionVenta mInfo = new InformacionVenta(getArguments().getLong("CodigoBeneficio"),
                        mList.get(positionSelected).CodigoEntrada,
                        mList.get(positionSelected).getDescripcionEntrada(),
                        precio,
                        cantidad,
                        0);
                mCallback.onBuyBenefit(mInfo);
                break;
            case R.id.type_entry_container:
                ChooseTypeDialog(getActivity()).show();
                break;
            case R.id.btAddToCar:
                mCallback.onAddToCar(new InformacionVenta(getArguments().getLong("CodigoBeneficio", 0),
                        mList.get(positionSelected).getCodigoEntrada(),
                        mList.get(positionSelected).getDescripcionEntrada(),
                        precio,
                        cantidad,
                        0));
                break;
            case R.id.fab_edited:
                mCallback.onEditedProduct(new InformacionVenta(getArguments().getLong("CodigoBeneficio", 0),
                        mList.get(positionSelected).getCodigoEntrada(),
                        mList.get(positionSelected).getDescripcionEntrada(),
                        precio,
                        cantidad,
                        0));
                break;
            case R.id.makebuy_tvNoData:
                progressBar.setVisibility(View.VISIBLE);
                mainContainer.setVisibility(View.GONE);
                tvNoData.setVisibility(View.GONE);
                getLoaderManager().restartLoader(0, null, this);
                break;
           // case R.id.count_entry_container:
               // ChooseCountDialog (getActivity()).show();
            //    break;
        }
    }

    @Override
    public Loader<ArrayList<InformacionVenta>> onCreateLoader(int i, Bundle bundle) {
        return new SellBenefitInfoLoader(getActivity(), getArguments().getLong("CodigoBeneficio"));
    }

    @Override
    public void onLoadFinished(Loader<ArrayList<InformacionVenta>> loader, ArrayList<InformacionVenta> informacionVentas) {
        if (informacionVentas != null){
            mList = informacionVentas;
            if (getArguments().getBoolean("editar", false)){
                cantidad = getArguments().getInt("cantidad", 0);
                positionSelected = InformacionVenta.indexOfByEntryCode(mList, getArguments().getInt("tipoEntrada", 0));
                if (cantidad > informacionVentas.get(positionSelected).getCantidad()){
                    cantidad = informacionVentas.get(positionSelected).getCantidad();
                    new AlertDialog.Builder(getActivity()).setTitle("Informacion")
                            .setMessage("Se ha cambiado la cantidad de entradas al maximo disponible").setPositiveButton(getString(R.string.ok), new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialogInterface, int i) {
                            dialogInterface.dismiss();
                        }
                    }).create().show();
                }
            }
            if (!getArguments().getBoolean("editar", false)) {
                if (mList.size() > 1) {
                    TypeEntryContainer.callOnClick();
                }
            }else
                onTypeEntrySelected(false);

            if (mList.size() == 1) {
                if (getArguments().getLong("TipoBeneficio") == Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE){
                    tvEntryType.setText("Precio de Producto");
                    tvCountTitle.setText("Cantidad del Producto");
                    TypeEntryContainer.setClickable(false);
                    btMore.setVisibility(View.GONE);
                    btMinus.setVisibility(View.GONE);
                    cantidad = 1;
                    onTypeEntrySelected(true);
                }else{
                    tvEntryType.setText("Tipo Entrada");
                    tvCountTitle.setText("Cantidad de Entradas");
                    onTypeEntrySelected(false);
                }
            }

            progressBar.setVisibility(View.GONE);
            mainContainer.setVisibility(View.VISIBLE);
            tvNoData.setVisibility(View.GONE);

        }else{
            progressBar.setVisibility(View.GONE);
            mainContainer.setVisibility(View.GONE);
            tvNoData.setVisibility(View.VISIBLE);
            mMenu.setVisibility(View.INVISIBLE);
            tvNoData.setOnClickListener(this);
        }


    }

    @Override
    public void onLoaderReset(Loader<ArrayList<InformacionVenta>> loader) {

    }

    public interface BuyCallbacks{
        void onBuyBenefit(InformacionVenta mVenta);
        void onAddToCar(InformacionVenta mVenta);
        void onEditedProduct (InformacionVenta pVenta);
    }
    private Dialog ChooseTypeDialog (Context pContext){
        return new AlertDialog.Builder(pContext)
                .setTitle("Indique el tipo de entrada")

                //.setSingleChoiceItems(new mLAdapter(getActivity(), mList), 3, new DialogInterface.OnClickListener() {
                     .setSingleChoiceItems(ListToArray(mList), positionSelected, new DialogInterface.OnClickListener() {
                         @Override
                         public void onClick(DialogInterface dialog, int which) {
                             positionSelected = which;
                         }
                     }).setPositiveButton("Seleccionar", new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        onTypeEntrySelected(false);
                    }
                })
                .setCancelable(false)
                .create();
    }

    private Dialog ChooseCountDialog (Context pContext){
        View mDialogView = LayoutInflater.from(pContext).inflate(R.layout.dialog_numberpicker, null, false);
        final NumberPicker mNumber = (NumberPicker) mDialogView.findViewById(R.id.nPicker);
        mNumber.setMinValue(1);
        mNumber.setMaxValue(mList.get(positionSelected).getCantidad());
        mNumber.setValue(cantidad);
        return new AlertDialog.Builder(pContext)
                .setTitle("Seleccione Cantidad")
                .setView(mNumber)
                .setPositiveButton(R.string.ok, new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        cantidad = mNumber.getValue();
                    }
                }).setCancelable(false)
                .create();
    }
    private String[] ListToArray(ArrayList<InformacionVenta> pList){
        String[] ListToReturn = new String[pList.size()];
        for (int i=0; i<pList.size(); i++){
            ListToReturn[i] = pList.get(i).getDescripcionEntrada() + " - " + PaymentOperationsHelper.ToMoneyString(pList.get(i).getPrecio()) + "";
        }
        return ListToReturn;
    }
    public void onTypeEntrySelected(boolean isProduct){
        if (cantidad > mList.get(positionSelected).getCantidad())
            cantidad = mList.get(positionSelected).getCantidad();
        else if (cantidad == 0)
            cantidad = 1;

        if (mList.get(positionSelected).getCantidad() > 0){
            tvsCount.setVisibility(View.VISIBLE);
            tvNoCount.setVisibility(View.GONE);
            if (getArguments().getBoolean("editar", false)){
                mFab.setVisibility(View.VISIBLE);
                mMenu.setVisibility(View.INVISIBLE);
            }else{
                mFab.setVisibility(View.GONE);
                mMenu.setVisibility(View.VISIBLE);
            }
        }else{
            tvsCount.setVisibility(View.GONE);
            tvNoCount.setVisibility(View.VISIBLE);
            mMenu.setVisibility(View.INVISIBLE);

            if (getArguments().getBoolean("editar", false)) mFab.setVisibility(View.GONE);
        }
        precio = (int) mList.get(positionSelected).getPrecio();
        showTotal(isProduct);
    }
    public void showTotal(boolean isProduct){
        Count.setText(String.valueOf(cantidad));
        if (!isProduct)
            tvEntrySelected.setText(getString(R.string.double_object, mList.get(positionSelected).getDescripcionEntrada(), (PaymentOperationsHelper.ToMoneyString(mList.get(positionSelected).getPrecio()))));
        else
            tvEntrySelected.setText(String.valueOf(PaymentOperationsHelper.ToMoneyString(mList.get(positionSelected).getPrecio())));
        TvCalculate.setText(getString(R.string.total_title_format, PaymentOperationsHelper.ToMoneyString(precio * cantidad)));
    }
    public void setEnableMainScreen(boolean setEnabled){
        DisableView.setVisibility((setEnabled) ? View.GONE : View.VISIBLE);
        DisableView.bringToFront();
    }
    public boolean isEditMode(){
        return getArguments().getBoolean("editar", false);
    }
}

