package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentManager;
import android.support.v4.app.FragmentPagerAdapter;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.fragment.ProfileEventsFragment;
import com.aragmedia.apps.norkut.app.fragment.ProfileFavoriteFragment;
import com.aragmedia.apps.norkut.app.fragment.ProfileFriends;
import com.aragmedia.apps.norkut.app.fragment.ProfileFriendsFragment;
import com.aragmedia.apps.norkut.app.fragment.ProfileMyBuyFragment;

import java.util.Arrays;
import java.util.List;

/**
 * Created by 1 on 11-11-2014.
 */
public class ProfilePagerAdapter extends FragmentPagerAdapter {


    private List<String> mTitles;

    public ProfilePagerAdapter(Context context,FragmentManager fragmentManager) {
        super(fragmentManager);
        mTitles = Arrays.asList(context.getString(R.string.favorites),
                                context.getString(R.string.events),
                                "Compras");
    }

    @Override
    public Fragment getItem(int i) {
        Fragment fragment = null;
        switch (i) {
            case 0:
                fragment = new ProfileFavoriteFragment();
                break;
            case 1:
                fragment = new ProfileEventsFragment();
                break;
            case 2:
                //fragment = new ProfileFriendsFragment();
                fragment = new ProfileMyBuyFragment();
                break;
        }
        return fragment;
    }

    @Override
    public int getCount() {
        return 3;
    }

    @Override
    public String getPageTitle(int position) {
        return mTitles.get(position);
    }

}
