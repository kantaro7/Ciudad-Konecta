package com.aragmedia.apps.norkut.app;

import android.animation.Animator;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentTransaction;
import android.support.v4.view.ViewPager;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.support.v7.widget.Toolbar;
import android.view.MenuItem;
import android.view.View;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.adapter.BaseGetData;
import com.aragmedia.apps.norkut.app.adapter.ProfilePagerAdapter;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.app.social.ShareSocialHelper;
import com.aragmedia.apps.norkut.base.SlidingTabLayout;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.Usuario;
import com.facebook.FacebookCallback;
import com.facebook.FacebookException;
import com.facebook.share.Sharer;

import java.util.ArrayList;
import java.util.List;

/**
 * Created by Rafael on 13/11/2014.
 */
public class ProfileActivity extends ActionBarActivity implements DetailsFragment.ShareFacebookCallback,FacebookCallback<Sharer.Result> {

    @Override
    public void onCreate(Bundle savedInstanceState){
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_profile);
        Toolbar mToolbar = (Toolbar) findViewById(R.id.toolbar);
        View mContent = findViewById(R.id.second_content);
        ImageView mImage = (ImageView) findViewById(R.id.user_avatar);

        setSupportActionBar(mToolbar);
        getSupportActionBar().setDisplayShowHomeEnabled(true);
        getSupportActionBar().setDisplayShowTitleEnabled(false);
        getSupportActionBar().setDisplayHomeAsUpEnabled(true);

        SlidingTabLayout mTabs = (SlidingTabLayout) findViewById(R.id.tabs);
        ViewPager mPager = (ViewPager) findViewById(R.id.pager);
        TextView mName = (TextView) findViewById(R.id.user_name);


        final Usuario user=Usuario.getUserFromDefault();
        mName.setText(user.getName() + " " + user.getLastName());

        if(user.getPhoto()!=null && user.getPhoto().getUrl()!=null
                && !user.getPhoto().getUrl().isEmpty()) {
            App.getInstance().getPicasso()
                    .with(this).load(user.getPhoto().getUrl()).into(mImage);
        }


        mPager.setAdapter(new ProfilePagerAdapter(this, getSupportFragmentManager()));
        mTabs.setDistributeEvenly(true);
        mTabs.setSelectedIndicatorColors(getResources().getColor(R.color.primary_accent_color));
        mTabs.setViewPager(mPager);

        Bundle mBundle = getIntent().getExtras();
        if (mBundle!=null) {
            if (mBundle.getString(NotificationHelper.MSG_CONTENT, null) == null) {
                NotificationHelper.AutoOpenEvent(mBundle.getInt(NotificationHelper.NOTIFICATION_POS, -1),
                        (Uri) mBundle.getParcelable(NotificationHelper.NOTIFICATION_URI),
                        getSupportFragmentManager(),
                        this,
                        R.id.primary_content);
            }
        }

    }

    @Override
    public void onBackPressed(){
        if(!DetailsFragment.hide(this))
            finish();
    }

    @Override
    public void onStop(){
        super.onStop();
        if(isFinishing()){

        }
    }

    @Override
    public void onSuccess(Sharer.Result result) {

    }

    @Override
    public void onCancel() {

    }

    @Override
    public void onError(FacebookException error) {

    }

    @Override
    public void onShareFacebook(String title, String Description, Uri imgURL) {
        new ShareSocialHelper(this).ShareWithFaceBook(title, Description, imgURL);
    }

}
