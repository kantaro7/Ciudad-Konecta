package com.aragmedia.apps.norkut.base;

import android.os.Build;
import android.os.Bundle;
import android.support.v4.view.ViewCompat;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.app.AppCompatActivity;
import android.support.v7.widget.Toolbar;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowManager;

import com.aragmedia.apps.norkut.R;

/**
 * Created by RafaelAgustin on 22-10-2014.
 */
public class ToolbarActivity extends AppCompatActivity {

    private ViewGroup mContent;
    private android.support.v7.widget.Toolbar mToolbar;

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        super.setContentView(R.layout.toolbar_activity_layout);
        mContent = (ViewGroup) findViewById(R.id.content);
        mToolbar = (android.support.v7.widget.Toolbar) findViewById(R.id.toolbar);
        ViewCompat.setElevation(mToolbar,2);
        setSupportActionBar(mToolbar);

        getSupportActionBar().setLogo(R.drawable.logo_toolbar);
        getSupportActionBar().setDisplayShowTitleEnabled(false);
        getSupportActionBar().setShowHideAnimationEnabled(true);

        if(Build.VERSION.SDK_INT>=Build.VERSION_CODES.LOLLIPOP){
            getWindow().addFlags(WindowManager.LayoutParams.FLAG_DRAWS_SYSTEM_BAR_BACKGROUNDS);
            getWindow().setStatusBarColor(getResources().getColor(R.color.konecta_gray_dark));
        }
    }

    @Override
    public void setContentView(int resId) {
        final View view = View.inflate(getSupportActionBar().getThemedContext(), resId, null);
        setContentView(view);
    }

    @Override
    public void setContentView(View view) {
        mContent.addView(view);
    }

    @Override
    public void setContentView(View view, ViewGroup.LayoutParams params) {
        mContent.addView(view, params);
    }

    public Toolbar getToolbar() {
        return mToolbar;
    }
}
