package com.aragmedia.apps.norkut.app;

import android.content.Context;
import android.content.res.AssetManager;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.support.v4.app.FragmentActivity;
import android.support.v4.app.FragmentPagerAdapter;
import android.support.v4.view.PagerAdapter;
import android.support.v4.view.ViewPager;
import android.util.Log;
import android.view.View;
import android.widget.Button;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.GuidePageAdapter;

import java.io.BufferedInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.util.ArrayList;

/**
 * Created by jdal on 12/5/14.
 */
public class GuideActivity extends FragmentActivity implements ViewPager.OnPageChangeListener{

    GuidePageAdapter mAdapter;
    ViewPager mPager;
    Button gotItButton;

    private int currentPage;
    private int lastPage;
    private int totalPages;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        setContentView(R.layout.guide_activity);

        mPager = (ViewPager) findViewById(R.id.pager);

        mAdapter = new GuidePageAdapter(getSupportFragmentManager(),
                getGuidePages());

        totalPages = mAdapter.getCount();
        lastPage = totalPages + 1;
        currentPage = 0;

        mPager.setAdapter(mAdapter);
        mPager.setOffscreenPageLimit(lastPage);

        mPager.setOnPageChangeListener(this);

        gotItButton = (Button) findViewById(R.id.gotit_button);

        gotItButton.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });


    }

    private ArrayList<Drawable> getGuidePages() {
        ArrayList<Drawable> drawables = new ArrayList<Drawable>();

        try {

            drawables.add(getAssetImage(this, "bg_guide_1"));
            drawables.add(getAssetImage(this, "bg_guide_2"));
            drawables.add(getAssetImage(this, "bg_guide_3"));
            drawables.add(getAssetImage(this, "bg_guide_4"));
            drawables.add(getAssetImage(this, "bg_guide_5"));
            drawables.add(getAssetImage(this, "bg_guide_6"));

        } catch (IOException e) {

            Log.e(GuideActivity.class.getSimpleName(), e.getMessage(), e);
        }


        return drawables;
    }

    @Override
    public void onPageScrolled(int i, float v, int i2) {

    }

    @Override
    public void onPageSelected(int i) {
        currentPage = i;
        if (currentPage == (totalPages - 1)) {
            Log.e("GUIDE_ACTIVITY", "Reached last page");
            gotItButton.setVisibility(View.VISIBLE);
        } else {
            gotItButton.setVisibility(View.GONE);
        }
    }

    @Override
    public void onPageScrollStateChanged(int i) {

    }

    public static Drawable getAssetImage(Context context, String filename) throws IOException {
        AssetManager assets = context.getResources().getAssets();
        InputStream buffer = new BufferedInputStream((
                assets.open("drawable/" + filename + ".jpg")));
        Bitmap bitmap = BitmapFactory.decodeStream(buffer);
        return new BitmapDrawable(context.getResources(), bitmap);
    }
}
