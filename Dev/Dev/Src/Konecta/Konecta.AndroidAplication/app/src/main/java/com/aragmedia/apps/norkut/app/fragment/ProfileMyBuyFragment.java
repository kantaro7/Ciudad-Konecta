package com.aragmedia.apps.norkut.app.fragment;


import android.support.v4.app.LoaderManager;
import android.support.v4.content.Loader;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v4.app.Fragment;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ProgressBar;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.MyBuyAdapter;
import com.aragmedia.apps.norkut.app.loader.MyBuysLoader;
import com.aragmedia.apps.norkut.app.loader.SupportMyBuysLoader;
import com.aragmedia.apps.norkut.data.Compra;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 19-02-2016. to ciudadKonecta-Norkut
 */
public class ProfileMyBuyFragment extends Fragment implements LoaderManager.LoaderCallbacks<ArrayList<Compra>>{
    RecyclerView mList;
    MyBuyAdapter mAdapter;
    TextView mDataZero;
    ProgressBar mProgress;
    public ProfileMyBuyFragment() {
        super();
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_profile_mybuys, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mDataZero = (TextView) view.findViewById(R.id.text_mybuys_data_zero);
        mProgress = (ProgressBar) view.findViewById(R.id.list_mybuys_progress);
        mAdapter = new MyBuyAdapter(null, getActivity());
        mList = (RecyclerView) view.findViewById(R.id.mybuy_list);
        mList.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.VERTICAL, false));
        mList.setAdapter(mAdapter);
        if (getLoaderManager().getLoader(0) == null)
            getLoaderManager().initLoader(0, null, this);
        else
            getLoaderManager().restartLoader(0, null, this);
    }

    @Override
    public Loader<ArrayList<Compra>> onCreateLoader(int i, Bundle bundle) {
        return new SupportMyBuysLoader(getActivity(), "");
    }

    @Override
    public void onLoadFinished(Loader<ArrayList<Compra>> loader, ArrayList<Compra> compras) {
        if(compras == null) {
            mDataZero.setClickable(true);
            mDataZero.setVisibility(View.VISIBLE);
            mProgress.setVisibility(View.GONE);
            mList.setVisibility(View.GONE);
            if (!MainFragment.isNetworkAvailable(getActivity())){
                mDataZero.setText(getString(R.string.have_no_internet));
            }else{
                mDataZero.setText(getString(R.string.can_not_connect_to_service));
            }
            mDataZero.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    getLoaderManager().restartLoader(0,null, ProfileMyBuyFragment.this);
                    mProgress.setVisibility(View.VISIBLE);
                    mList.setVisibility(View.GONE);
                    mDataZero.setVisibility(View.GONE);
                }
            });
        }else{
            mAdapter.swapData(compras);
            mProgress.setVisibility(View.GONE);
            mList.setVisibility(View.VISIBLE);
        }
    }

    @Override
    public void onLoaderReset(Loader<ArrayList<Compra>> loader) {

    }
}
