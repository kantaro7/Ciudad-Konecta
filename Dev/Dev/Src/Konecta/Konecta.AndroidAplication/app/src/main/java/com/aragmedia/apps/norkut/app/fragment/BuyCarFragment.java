package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.Fragment;
import android.app.LoaderManager;
import android.content.Loader;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.design.widget.Snackbar;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.BuyCarAdapter;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.app.content.ServerOperationsHelper;
import com.aragmedia.apps.norkut.app.loader.BuyCarBenefitsLoader;
import com.aragmedia.apps.norkut.app.loader.PendingBuyLoader;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.aragmedia.apps.norkut.data.Usuario;
import com.getbase.floatingactionbutton.FloatingActionButton;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 16-02-2016. to ciudadKonecta-Norkut
 */
public class BuyCarFragment extends Fragment implements View.OnClickListener, LoaderManager.LoaderCallbacks<ArrayList<Compra>>, BuyCarAdapter.BuyCardAdapterCallback{
    public static String BUY_INFO = "infobuy";
    public static final int DELETE = 0;
    public static final int UPDATE = 1;
    Usuario mUser;
    private RecyclerView mList;
    private BuyCardFragmentCallBack mCallback;
    ArrayList<Compra> mListCompra;
    private TextView TvTotal;
    private BuyCarAdapter mAdapter;
    private FloatingActionButton mFab;
    private View mProgress, mContainer, mFooter, BtNoData, NoDataContainer;
    private int PositionSelected = 0;
    public BuyCarFragment() {
        super();
    }

    public static BuyCarFragment newInstance(boolean fromBackup){
        BuyCarFragment fragment = new BuyCarFragment();
        Bundle mBundle = new Bundle();
        mBundle.putBoolean("BackUp", fromBackup);
        fragment.setArguments(mBundle);
        return fragment;
    }
    public static BuyCarFragment newInstance(InformacionVenta pVenta){
        BuyCarFragment fragment = new BuyCarFragment();
        Bundle mBundle = new Bundle();
        mBundle.putParcelable("InfoVenta", pVenta);
        fragment.setArguments(mBundle);
        return fragment;
    }
    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try{
            mCallback = (BuyCardFragmentCallBack) activity;
        }catch (ClassCastException ex){
            throw new ClassCastException("Tiene que implementar la interface de buycardfragment");
        }
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_buycar, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mFab = (FloatingActionButton) view.findViewById(R.id.fab_sale);
        TvTotal = (TextView) view.findViewById(R.id.buycar_totalPrice);
        mUser =  Usuario.getUserFromDefault();
        mList = (RecyclerView)view.findViewById(R.id.buycard_list);
        mList.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.VERTICAL, false));
        mProgress = view.findViewById(R.id.progress_buycar);
        mContainer = view.findViewById(R.id.buycar_listContainer);
        mFooter = view.findViewById(R.id.buycar_footerContainer);
        BtNoData = view.findViewById(R.id.buycar_nodata);
        NoDataContainer = view.findViewById(R.id.buycar_nodata_container);
        mFab.setOnClickListener(this);
        mAdapter = new BuyCarAdapter(getActivity(), null, this);
        mList.setAdapter(mAdapter);
        if (getArguments().getBoolean("BackUp", false)) {
            view.findViewById(R.id.subtitle_buycar).setVisibility(View.VISIBLE);
            if (getLoaderManager().getLoader(1) != null)
                getLoaderManager().restartLoader(1, null, this);
            else
                getLoaderManager().restartLoader(1, null, this);
        }else{
            view.findViewById(R.id.subtitle_buycar).setVisibility(View.GONE);
            if (getArguments().getParcelable("InfoVenta") != null){
                ServerOperationsHelper.UpdateFromBuyCar(this, ((InformacionVenta) getArguments().getParcelable("InfoVenta")));
            }else {
                if (getLoaderManager().getLoader(0) != null)
                    getLoaderManager().restartLoader(0, null, this);
                else
                    getLoaderManager().restartLoader(0, null, this);
            }
        }
    }

    protected long CalculateTotalPrice(){
        long total = 0;
        for (Compra x : mAdapter.getBenefitToBuy()){
            total += x.mVenta.get(0).getPrecioTotal();
        }
        return total;
    }

    @Override
    public void onEditBenefit(Compra pCompra, int positionList) {
        mCallback.onEditBenefit(pCompra, positionList);
    }

    @Override
    public void onEraseBenefit(int positionList) {
        PositionSelected = positionList;
        if (getArguments().getBoolean("BackUp", false)) onItemAccion(DELETE);
        else ServerOperationsHelper.DeleteToBuyCar(this, mListCompra.get(positionList).mVenta.get(0));
    }

    @Override
    public void onCheckItem() {
        showTotalItemsDescription();
    }

    public void refreshEdited(Compra pCompra, int positionList){
        mListCompra.set(positionList, pCompra);
        ((BuyCarAdapter)mList.getAdapter()).swapData(mListCompra);
        showTotalItemsDescription();
    }

    public void onItemAccion(int accion) {
        switch (accion) {
            case DELETE:
                mListCompra.remove(PositionSelected);
                showTotalItemsDescription();
                mAdapter.swapData(mListCompra);
                PaymentOperationsHelper.saveBuyCarState(getArguments().getBoolean("BackUp", false) ? -1 : mListCompra.size());
                break;
            case UPDATE:
                if (getLoaderManager().getLoader(0) != null)
                    getLoaderManager().restartLoader(0, null, this);
                else
                    getLoaderManager().restartLoader(0, null, this);
                break;
        }
    }
    private void showTotalItemsDescription(){
        TvTotal.setText("X".concat(String.valueOf(mAdapter.getTotalItemsToBuy())
                .concat(" - (").concat(PaymentOperationsHelper.ToMoneyString(CalculateTotalPrice())).concat(")")));
    }

    @Override
    public Loader<ArrayList<Compra>> onCreateLoader(int i, Bundle bundle) {
        switch (i){
            case 0:
                return new BuyCarBenefitsLoader(getActivity(), mUser.getCodigo());
            case 1:
                return new PendingBuyLoader(getActivity(), PaymentOperationsHelper.getLastToken());
            default:
                return null;
        }

    }

    @Override
    public void onLoadFinished(Loader<ArrayList<Compra>> loader, ArrayList<Compra> compras) {
        if (compras != null){
            mListCompra = compras;
            mAdapter.swapData(mListCompra);
            showTotalItemsDescription();
            mAdapter.getIh().attachToRecyclerView(mList);
            if (getArguments().getBoolean("BackUp", false)) {
                mCallback.onReBuyBenefits(mListCompra);
            }
           changeControlsVisibility(0);
            PaymentOperationsHelper.saveBuyCarState(getArguments().getBoolean("BackUp", false) ? -1 : mListCompra.size());
        }else{
            changeControlsVisibility(1);
            BtNoData.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    changeControlsVisibility(2);
                    getLoaderManager().restartLoader(0, null, BuyCarFragment.this);
                }
            });
        }
    }
    private void changeControlsVisibility(int whichcase){
        switch (whichcase){
            case 0:
                mProgress.setVisibility(View.GONE);
                NoDataContainer.setVisibility(View.GONE);
                mContainer.setVisibility(View.VISIBLE);
                mFooter.setVisibility(View.VISIBLE);
                mFab.setVisibility(View.VISIBLE);
                break;
            case 1:
                mProgress.setVisibility(View.GONE);
                NoDataContainer.setVisibility(View.VISIBLE);
                mContainer.setVisibility(View.GONE);
                mFooter.setVisibility(View.GONE);
                mFab.setVisibility(View.GONE);
                break;
            case 2:
                mProgress.setVisibility(View.VISIBLE);
                NoDataContainer.setVisibility(View.GONE);
                mContainer.setVisibility(View.GONE);
                mFooter.setVisibility(View.GONE);
                mFab.setVisibility(View.GONE);
                break;
            default:
                break;
        }
    }
    @Override
    public void onLoaderReset(Loader loader) {

}

    @Override
    public void onClick(View view) {
        switch (view.getId()) {
            case R.id.fab_sale:
                if (mAdapter.getBenefitToBuy().size() > 0){
                    if (getArguments().getBoolean("BackUp", false)){
                        mCallback.onReBuyBenefits(mAdapter.getBenefitToBuy());
                    }else{
                        mCallback.onBuyBenefits(mAdapter.getBenefitToBuy());
                    }
                }
                else Toast.makeText(getActivity(), "Debe Seleccionar al menos 1 item", Toast.LENGTH_SHORT).show();//Snackbar.make(mFab, "Debe Seleccionar al menos 1 item", Snackbar.LENGTH_SHORT).show();
                break;
        }
    }

    public interface BuyCardFragmentCallBack{
        void onBuyBenefits(ArrayList<Compra> pListCompra);
        void onReBuyBenefits(ArrayList<Compra> pListCompra);
        void onEditBenefit(Compra pCompra, int positionList);
    }
}
