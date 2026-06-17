package com.aragmedia.apps.norkut.app;

import android.content.Intent;
import android.os.Build;
import android.support.v4.view.ViewPager;
import android.support.v7.app.ActionBarActivity;
import android.os.Bundle;
import android.util.TypedValue;
import android.view.Menu;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowManager;
import android.widget.Button;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.LoginActivity;
import com.aragmedia.apps.norkut.app.MainActivity;
import com.aragmedia.apps.norkut.app.adapter.TutorialAdapter;
import com.aragmedia.apps.norkut.data.Usuario;
import com.viewpagerindicator.CirclePageIndicator;


public class TutorialActivity extends ActionBarActivity
        implements ViewPager.OnPageChangeListener, View.OnClickListener {


    private ViewPager mPager;
    private TutorialAdapter mPagerAdapter;
    private CirclePageIndicator mIndicator;
    private Button mLeftBtn;
    private Button mRightBtn;

    private int mPrimaryColor;
    private int mTextDefaultColor;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        setContentView(R.layout.activity_tutorial);

        mTextDefaultColor = getResources().getColor(R.color.primary_text_default_material_dark);
        mPrimaryColor = getResources().getColor(R.color.primary_color);

        mLeftBtn = (Button) findViewById(R.id.leftBtn);
        mRightBtn = (Button) findViewById(R.id.rightBtn);

        mLeftBtn.setOnClickListener(this);
        mRightBtn.setOnClickListener(this);

        mPager = (ViewPager) findViewById(R.id.pager);
        mPager.setOffscreenPageLimit(1);

        mPagerAdapter = new TutorialAdapter();
        mPager.setAdapter(mPagerAdapter);

        mIndicator = (CirclePageIndicator) findViewById(R.id.indicator);
        mIndicator.setViewPager(mPager);
        mIndicator.setOnPageChangeListener(this);
    }

    @Override
    public void onPageScrolled(int position, float positionOffset, int positionOffsetPixels) {

    }

    @Override
    public void onPageSelected(int position) {
        mLeftBtn.setEnabled(position>0);
        if(position == (mPagerAdapter.getCount()-1)){
            mRightBtn.setTextColor(mPrimaryColor);
            mRightBtn.setText(R.string.understood);
        }else{
            mRightBtn.setTextColor(mTextDefaultColor);
            mRightBtn.setText(R.string.next);
        }
    }

    @Override
    public void onPageScrollStateChanged(int state) {

    }

    @Override
    public void onClick(View v) {
        switch(v.getId()){
            case R.id.leftBtn:
                mPager.setCurrentItem(mPager.getCurrentItem()-1,true);
                break;
            case R.id.rightBtn:
                if(mPager.getCurrentItem() < mPagerAdapter.getCount()-1)
                    mPager.setCurrentItem(mPager.getCurrentItem()+1,true);
                else{
                    Usuario user = Usuario.getUserFromDefault();

                    if (user == null) {
                        final Intent i = new Intent(this, LoginActivity.class);
                        startActivity(i);
                    }
                    finish();
                }
                break;
        }
    }
}
