package com.aragmedia.apps.norkut.app.fragment;

import android.app.DialogFragment;
import android.app.LoaderManager;
import android.content.Intent;
import android.content.Loader;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.ProfileActivity;
import com.aragmedia.apps.norkut.app.adapter.MyBuyAdapter;
import com.aragmedia.apps.norkut.app.loader.MyBuysLoader;
import com.aragmedia.apps.norkut.data.Compra;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 20-04-2016. to ciudadKonecta-Norkut
 */
public class RecentBuyDialogFragment extends DialogFragment implements View.OnClickListener, LoaderManager.LoaderCallbacks<ArrayList<Compra>>{
    private RecyclerView mRecyclerList;
    private MyBuyAdapter mAdapter;
    private View mProgress;
    private TextView mTvNoData;
    public static RecentBuyDialogFragment newInstance(String pToken){
        RecentBuyDialogFragment fragment = new RecentBuyDialogFragment();
        Bundle mBundle = new Bundle();
        mBundle.putString("TOKEN", pToken);
        fragment.setArguments(mBundle);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_recentbuy, container, false);

    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        getDialog().setTitle("Items Adquiridos");
        getDialog().setCancelable(false);
        mTvNoData = (TextView) view.findViewById(R.id.tv_recentbuy_description);
        view.findViewById(R.id.btn_accept_recentbuy).setOnClickListener(this);
        view.findViewById(R.id.btn_gobuys_recentbuy).setOnClickListener(this);
        mProgress = view.findViewById(R.id.recentbuy_progress);
        mAdapter = new MyBuyAdapter(null, getActivity());
        mRecyclerList = (RecyclerView) view.findViewById(R.id.recentbuy_listbuy);
        mRecyclerList.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.VERTICAL, false));
        mRecyclerList.setAdapter(mAdapter);
        getLoaderManager().initLoader(0, null, this);

    }



    @Override
    public void onClick(View view) {
        switch (view.getId()){
            case R.id.btn_accept_recentbuy:
                if (!getArguments().getBoolean("isStarting")){
                    getDialog().dismiss();
                    getActivity().finish();
                }else{
                    getDialog().dismiss();
                }
                break;
            case R.id.btn_gobuys_recentbuy:
                if (!getArguments().getBoolean("isStarting")) {
                    getDialog().dismiss();
                    getActivity().finish();
                    getActivity().startActivity(new Intent(getActivity(), ProfileActivity.class));
                }else{

                }
                break;
        }
    }

    @Override
    public Loader<ArrayList<Compra>> onCreateLoader(int i, Bundle bundle) {
        return new MyBuysLoader(getActivity(), getArguments().getString("TOKEN"));
    }

    @Override
    public void onLoadFinished(Loader<ArrayList<Compra>> loader, ArrayList<Compra> compras) {
        if (compras != null){
            mProgress.setVisibility(View.GONE);
            mRecyclerList.setVisibility(View.VISIBLE);
            mAdapter.swapData(compras);
            mTvNoData.setOnClickListener(null);
        }else{
            mProgress.setVisibility(View.GONE);
            mRecyclerList.setVisibility(View.GONE);
            mTvNoData.setVisibility(View.VISIBLE);
            mTvNoData.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    mProgress.setVisibility(View.VISIBLE);
                    mTvNoData.setVisibility(View.GONE);
                    mRecyclerList.setVisibility(View.GONE);
                    getLoaderManager().restartLoader(0, null, RecentBuyDialogFragment.this);
                }
            });
        }
    }

    @Override
    public void onLoaderReset(Loader<ArrayList<Compra>> loader) {

    }
}
