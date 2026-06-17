package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentManager;
import android.support.v4.app.FragmentPagerAdapter;
import android.text.TextWatcher;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.fragment.ProfileMyBuyFragment;
import com.aragmedia.apps.norkut.app.fragment.UrbanGuideFragment;

import java.util.Arrays;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 08-03-2016. to ciudadKonecta-Norkut
 */
public class ParentPagerAdapter extends FragmentPagerAdapter{
    private List<String> mTitles;
    private MainFragment mainFragment;
    private UrbanGuideFragment urbanGuideFragment;
    public ParentPagerAdapter(FragmentManager fm, Context pContext) {
        super(fm);
        mTitles = Arrays.asList("Inicio",
                "Guia Urbana");
        mainFragment = new MainFragment();
        urbanGuideFragment = new UrbanGuideFragment();
    }

    @Override
    public Fragment getItem(int position) {
        Fragment mfragment = null;
        switch(position){
            case 0:
                mfragment = mainFragment;
                break;
            case 1:
                mfragment = urbanGuideFragment;
                break;
        }
        return mfragment;
    }

    @Override
    public int getCount() {
        return 2;
    }

    @Override
    public CharSequence getPageTitle(int position) {
        return mTitles.get(position);
    }

    public TextWatcher returnWatcher(){
        return urbanGuideFragment.ObtainWatcherListener();
    }
    public void showPublicity(boolean isShow){
        urbanGuideFragment.showPublicity(isShow);
    }
}
