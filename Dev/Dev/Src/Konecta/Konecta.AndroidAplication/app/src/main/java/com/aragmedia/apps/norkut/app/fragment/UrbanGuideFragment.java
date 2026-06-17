package com.aragmedia.apps.norkut.app.fragment;


import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v4.app.Fragment;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.support.v4.view.ViewPager;
import android.support.v7.widget.CardView;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.text.Editable;
import android.text.TextWatcher;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.AlliedProfileActivity;
import com.aragmedia.apps.norkut.app.adapter.RecyclerItemClickListener;
import com.aragmedia.apps.norkut.app.adapter.ServiceAdapter;
import com.aragmedia.apps.norkut.app.adapter.ViewPagerPublicityAdapter;
import com.aragmedia.apps.norkut.app.content.CacheHelper;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.loader.PublicityLoader;
import com.aragmedia.apps.norkut.base.RevealAnimatorHelper;
import com.aragmedia.apps.norkut.data.PublicidadAliado;

import java.io.IOException;
import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 11-03-2016. to ciudadKonecta-Norkut
 */
public class UrbanGuideFragment extends Fragment implements LoaderManager.LoaderCallbacks<Cursor>, TextWatcher, View.OnClickListener{
    private ServiceAdapter mAdapter;
    private ProgressBar mProgress;
    private View FooterLoaderView;
    private RecyclerView mList;
    private View PublicityBanner, PublicityBannerContainer;
    private RevealAnimatorHelper mAnimator;
    private long lastId = 0;
    private TextView TvNoData;
    //private TextView mTvFilter;
    //PublicityViews
    private Button next, back, viewMore;
    private ViewPager mPager;
    private TextView mPublicityText;
    private ViewPagerPublicityAdapter mPublicityAdapter;
    private LinearLayout mServicesContainer;
    public UrbanGuideFragment() {
        super();
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_urbanguide, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mProgress = (ProgressBar) view.findViewById(R.id.progress_services);
        FooterLoaderView = view.findViewById(R.id.urbanguide_loadingContainer);
        mList = (RecyclerView) view.findViewById(R.id.list_services);
        PublicityBanner = view.findViewById(R.id.urbanguide_publicityContainer);
        PublicityBannerContainer = view.findViewById(R.id.urbanguide_RevealContainer);
        TvNoData = (TextView) view.findViewById(R.id.urbanguide_nodata);
        next = (Button) view.findViewById(R.id.next_publicity);
        back = (Button) view.findViewById(R.id.previous_publicity);
        viewMore = (Button) view.findViewById(R.id.publicity_viewmore);
        mPager = (ViewPager) view.findViewById(R.id.urbanguide_publicityPager);
        mPublicityText = (TextView) view.findViewById(R.id.publicity_text);
        mServicesContainer = (LinearLayout) view.findViewById(R.id.list_services_container);
        mPublicityAdapter = new ViewPagerPublicityAdapter(getActivity(), null);
        mPager.setAdapter(mPublicityAdapter);
        mPager.setOffscreenPageLimit(4);
        next.setOnClickListener(this);
        back.setOnClickListener(this);
        viewMore.setOnClickListener(this);

        mList.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.VERTICAL, false));
        mAdapter = new ServiceAdapter(null, getActivity());
        mList.setAdapter(mAdapter);
        mAnimator = new RevealAnimatorHelper(PublicityBanner);
        if (getLoaderManager().getLoader(0) != null)
            getLoaderManager().restartLoader(0, null, this);
        else
            getLoaderManager().initLoader(0, null, this);

        if (getLoaderManager().getLoader(1) != null)
            getLoaderManager().restartLoader(1, null, mLoaderPubliciyCallBack);
        else
            getLoaderManager().initLoader(1, null, mLoaderPubliciyCallBack);

        mPager.addOnPageChangeListener(new ViewPager.OnPageChangeListener() {
            @Override
            public void onPageScrolled(int position, float positionOffset, int positionOffsetPixels) {
                next.setVisibility((mPager.getCurrentItem() == (mPublicityAdapter.getCount() - 1)) ? View.GONE : View.VISIBLE);
                back.setVisibility((mPager.getCurrentItem() == 0) ? View.GONE : View.VISIBLE);
            }
            @Override
            public void onPageSelected(int position) {

            }

            @Override
            public void onPageScrollStateChanged(int state) {

            }
        });
    }

    //Publicity Loader
    LoaderManager.LoaderCallbacks<ArrayList<PublicidadAliado>> mLoaderPubliciyCallBack = new LoaderManager.LoaderCallbacks<ArrayList<PublicidadAliado>>() {
        @Override
        public Loader<ArrayList<PublicidadAliado>> onCreateLoader(int id, Bundle args) {
            return new PublicityLoader(getActivity(), 0);
        }

        @Override
        public void onLoadFinished(Loader<ArrayList<PublicidadAliado>> loader, ArrayList<PublicidadAliado> data) {
            if (data != null){
                if (data.size() <= 0){
                    next.setVisibility(View.GONE);
                    back.setVisibility(View.GONE);
                    viewMore.setVisibility(View.GONE);
                    mPager.setVisibility(View.GONE);
                    mPublicityText.setVisibility(View.VISIBLE);
                    mPublicityText.setText(getString(R.string.contact_us_publicity));
                }else {
                    viewMore.setVisibility(View.VISIBLE);
                    mPager.setVisibility(View.VISIBLE);
                    mPublicityText.setVisibility(View.GONE);
                    mPublicityText.setOnClickListener(null);
                    mPublicityAdapter.swapData(data);
                    next.bringToFront();
                    back.bringToFront();
                }
            }else{
                next.setVisibility(View.GONE);
                back.setVisibility(View.GONE);
                viewMore.setVisibility(View.GONE);
                mPager.setVisibility(View.GONE);
                mPublicityText.setVisibility(View.VISIBLE);
                mPublicityText.setText(getString(R.string.have_no_internet));
                mPublicityText.setOnClickListener(new View.OnClickListener() {
                    @Override
                    public void onClick(View v) {
                        getLoaderManager().restartLoader(1, null, mLoaderPubliciyCallBack);
                    }
                });
            }
        }

        @Override
        public void onLoaderReset(Loader<ArrayList<PublicidadAliado>> loader) {

        }
    };

    //Services Loader
    @Override
    public Loader<Cursor> onCreateLoader(int i, Bundle bundle) {
        return new CursorLoader(getActivity(), Contract.GET_SERVICES_URI, null, null, null, (bundle != null) ? String.valueOf(bundle.getLong("last")) : String.valueOf(0));
    }

    @Override
    public void onLoadFinished(Loader<Cursor> loader, Cursor data) {
        if (data != null){
            if (data.moveToFirst()){
                if (data.getLong(data.getColumnIndex(Contract.COLUMN_ID)) > 0){
                    mAdapter.SwapData(data);
                    mProgress.setVisibility(View.GONE);
                    mList.setVisibility(View.VISIBLE);
                    if (data.getCount() <= 50){
                        FooterLoaderView.setVisibility(View.VISIBLE);
                        Bundle mbun = new Bundle();
                        data.moveToLast();
                        lastId = data.getLong(data.getColumnIndex(Contract.COLUMN_ID));
                        if (lastId != 0) {
                            mbun.putLong("last", lastId);
                            getLoaderManager().restartLoader(0, mbun, UrbanGuideFragment.this);
                        }
                    }else{
                        FooterLoaderView.setVisibility(View.GONE);
                        Toast.makeText(getActivity(), "Cargados todos desde cache", Toast.LENGTH_SHORT).show();
                    }
                }else{
                    FooterLoaderView.setVisibility(View.GONE);
                    SharedPreferences.Editor edit = getContext().getSharedPreferences("cache_metadata", Context.MODE_PRIVATE).edit();
                    edit.putLong("services", System.currentTimeMillis()).apply();
                    try {
                        CacheHelper.saveToCache(mAdapter.getList(), "services");
                    }catch (IOException ex){
                        Log.e("ServiceCache", ex.getMessage());
                    }
                }
            }
        }else{
            if (mAdapter.getItemCount() > 0){
                Bundle mbun = new Bundle();
                mbun.putLong("last", lastId);
                getLoaderManager().restartLoader(0, mbun, UrbanGuideFragment.this);
            }else{
                mProgress.setVisibility(View.GONE);
                TvNoData.setVisibility(View.VISIBLE);
                TvNoData.setOnClickListener(new View.OnClickListener() {
                    @Override
                    public void onClick(View v) {
                        getLoaderManager().restartLoader(0, null, UrbanGuideFragment.this);
                        mProgress.setVisibility(View.VISIBLE);
                        TvNoData.setVisibility(View.GONE);
                    }
                });
            }
        }
    }


    @Override
    public void onLoaderReset(Loader<Cursor> loader) {

    }

    @Override
    public void beforeTextChanged(CharSequence charSequence, int i, int i1, int i2) {
    }

    @Override
    public void onTextChanged(CharSequence charSequence, int i, int i1, int i2) {
        mAdapter.FilterData(charSequence.toString());
    }

    @Override
    public void afterTextChanged(Editable editable) {
    }
    public TextWatcher ObtainWatcherListener(){
        return this;
    }
    public void showPublicity(boolean isShow){
        //PublicityBanner.setVisibility((isShow) ? View.VISIBLE : View.GONE);
        View viewToEdit = (PublicityBannerContainer == null) ? PublicityBanner : PublicityBannerContainer;
        if (!isShow) {
            if (mServicesContainer != null) {
                mServicesContainer.setLayoutParams(new LinearLayout.LayoutParams(LinearLayout.LayoutParams.MATCH_PARENT, 0, 10f));
                viewToEdit.setLayoutParams(new LinearLayout.LayoutParams(LinearLayout.LayoutParams.WRAP_CONTENT, 0, 0));
            }
        }else {
            if (mServicesContainer != null) {
                mServicesContainer.setLayoutParams(new LinearLayout.LayoutParams(LinearLayout.LayoutParams.MATCH_PARENT, 0, 6f));
                viewToEdit.setLayoutParams(new LinearLayout.LayoutParams(LinearLayout.LayoutParams.WRAP_CONTENT, 0, 4f));
            }
        }
        if (PublicityBanner != null)
            mAnimator.RunAnimation(isShow);
    }

    @Override
    public void onClick(View v) {
        switch (v.getId()){
            case R.id.next_publicity:
                if (mPager.getCurrentItem() < mPublicityAdapter.getCount())
                    mPager.setCurrentItem(mPager.getCurrentItem() + 1, true);
                break;
            case R.id.previous_publicity:
                if (mPager.getCurrentItem() > 0)
                    mPager.setCurrentItem(mPager.getCurrentItem() - 1, true);
                break;
            case R.id.publicity_viewmore:
                Intent AlliedProfileIntent = new Intent(getActivity(), AlliedProfileActivity.class);
                AlliedProfileIntent.putExtra(AlliedProfileActivity.ALLIED_TITLE, mPublicityAdapter.getPublicidad(mPager.getCurrentItem()).getDesEmpresa());
                AlliedProfileIntent.putExtra(AlliedProfileActivity.ALLIED_ID, mPublicityAdapter.getPublicidad(mPager.getCurrentItem()).getCodEmpresa());
                AlliedProfileIntent.putExtra(AlliedProfileActivity.ISSERVICE, false);
                getActivity().startActivity(AlliedProfileIntent);
                break;
        }
    }
}
