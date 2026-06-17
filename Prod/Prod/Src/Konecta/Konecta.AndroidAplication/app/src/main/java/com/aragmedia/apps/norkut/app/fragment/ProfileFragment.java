package com.aragmedia.apps.norkut.app.fragment;

import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.view.ViewPager;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.ProfilePagerAdapter;
import com.aragmedia.apps.norkut.base.SlidingTabLayout;

/**
 * Created by Rafael on 11/11/2014.
 */
public class ProfileFragment extends Fragment {

    private ViewPager mViewPager;
    private SlidingTabLayout mTabs;

    @Override
    public View onCreateView(LayoutInflater layoutInflater,ViewGroup parent,Bundle savedInstanceState){
        return layoutInflater.inflate(R.layout.fragment_profile,parent,false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mTabs = (SlidingTabLayout) view.findViewById(R.id.tabs);
        mViewPager = (ViewPager) view.findViewById(R.id.pager);
        mViewPager.setAdapter(new ProfilePagerAdapter(view.getContext(),getChildFragmentManager()));
        mTabs.setDistributeEvenly(true);
        mTabs.setViewPager(mViewPager);
    }


}
