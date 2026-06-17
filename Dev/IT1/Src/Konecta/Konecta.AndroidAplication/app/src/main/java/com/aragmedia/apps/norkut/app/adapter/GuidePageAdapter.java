package com.aragmedia.apps.norkut.app.adapter;

import android.graphics.drawable.Drawable;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentManager;
import android.support.v4.app.FragmentPagerAdapter;

import com.aragmedia.apps.norkut.app.fragment.GuideFragment;

import java.util.ArrayList;

/**
 * Created by jdal on 12/5/14.
 */
public class GuidePageAdapter extends FragmentPagerAdapter {

    private static final String LOG_TAG = GuidePageAdapter.class.getCanonicalName();
    private ArrayList<Drawable> drawables;

    public GuidePageAdapter(FragmentManager fm, ArrayList<Drawable> drawables) {
        super(fm);
        this.drawables = drawables;
    }

    @Override
    public int getCount() {
        if (drawables == null) {
            return 0;
        }

        return drawables.size();
    }

    @Override
    public Fragment getItem(int position) {
        Drawable drawable = drawables.get(position);
        return GuideFragment.newInstance(position, drawable);
    }

}
