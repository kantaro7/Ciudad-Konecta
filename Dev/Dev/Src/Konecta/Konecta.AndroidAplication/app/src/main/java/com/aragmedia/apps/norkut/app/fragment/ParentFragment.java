package com.aragmedia.apps.norkut.app.fragment;


import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentTabHost;
import android.support.v4.view.ViewPager;
import android.text.TextWatcher;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.ProfileActivity;
import com.aragmedia.apps.norkut.app.adapter.ParentPagerAdapter;
import com.aragmedia.apps.norkut.base.SlidingTabLayout;

import java.io.InvalidClassException;

/**
 * Created by Ervin.LaRosa on 08-03-2016. to ciudadKonecta-Norkut
 */
public class ParentFragment extends Fragment {
    public ParentFragment() {
        super();
    }
    public ParentCallback mCallback;
    private ParentPagerAdapter mAdapter;
    @Override
    public void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        //setRetainInstance(true);
    }

    @Override
    public void onAttach(Context context) {
        super.onAttach(context);
        try{
            mCallback = (ParentCallback) context;
        }catch (ClassCastException ex){
            throw new ClassCastException("El Activity no esta heredando el Callback de ParentFragment");
        }
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_parent, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        SlidingTabLayout mTabs = (SlidingTabLayout) view.findViewById(R.id.parent_tabs);
        ViewPager mViewPager = (ViewPager) view.findViewById(R.id.parent_pager);
        mAdapter = new ParentPagerAdapter(getChildFragmentManager(), getActivity());
        mTabs.setBackgroundColor(getResources().getColor(R.color.konecta_gray_dark));
        mTabs.setDistributeEvenly(true);
        mTabs.setSelectedIndicatorColors(getResources().getColor(R.color.primary_accent_color));
        mViewPager.setAdapter(mAdapter);
        mTabs.setViewPager(mViewPager);
        view.findViewById(R.id.fab_tofavorites).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                startActivity(new Intent(getActivity(), ProfileActivity.class));
            }
        });
        mViewPager.addOnPageChangeListener(new ViewPager.OnPageChangeListener() {
            @Override
            public void onPageScrolled(int position, float positionOffset, int positionOffsetPixels) {

            }

            @Override
            public void onPageSelected(int position) {
                mCallback.onPageChanged(position);
                mAdapter.showPublicity(true);
            }

            @Override
            public void onPageScrollStateChanged(int state) {

            }
        });
    }
    public interface ParentCallback{
        void onPageChanged(int which);
    }
    public TextWatcher getWatcherFromFragmentInAdapter(){
        return mAdapter.returnWatcher();
    }
    public void showPublicity(boolean isShow){
        mAdapter.showPublicity(isShow);
    }
}
