package com.aragmedia.apps.norkut.app;

import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.net.Uri;
import android.os.AsyncTask;
import android.os.Bundle;
import android.app.Fragment;
import android.preference.PreferenceManager;
import android.support.v4.widget.DrawerLayout;
import android.support.v7.app.ActionBarDrawerToggle;
import android.view.MenuItem;
import android.view.View;
import android.widget.Toast;

import com.aragmedia.apps.norkut.BuildConfig;
import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.BaseGetData;
import com.aragmedia.apps.norkut.app.api.ControlVersioner;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;
import com.aragmedia.apps.norkut.app.fragment.MainFragment;
import com.aragmedia.apps.norkut.app.fragment.MapFragment;
import com.aragmedia.apps.norkut.app.fragment.NavigationDrawerFragment;
import com.aragmedia.apps.norkut.app.fragment.PreferencesFragment;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.app.social.ShareSocialHelper;
import com.aragmedia.apps.norkut.base.ToolbarActivity;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.RequestUpdate;
import com.aragmedia.apps.norkut.data.ResponseUpdate;
import com.aragmedia.apps.norkut.data.Usuario;
import com.facebook.CallbackManager;
import com.facebook.FacebookCallback;
import com.facebook.FacebookException;
import com.facebook.FacebookSdk;
import com.facebook.appevents.AppEventsLogger;
import com.facebook.share.Sharer;
import com.facebook.share.widget.ShareDialog;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.internal.bind.DateTypeAdapter;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


public class MainActivity extends ToolbarActivity implements NavigationDrawerFragment.NavigationDrawerCallbacks, DetailsFragment.ShareFacebookCallback, FacebookCallback<Sharer.Result> {

    private static final String PREFERENCE_TUTORIAL_SHOWN = "tutorialShown";

    private DrawerLayout mDrawerLayout;
    private View mDrawerContainer;
    private NavigationDrawerFragment mDrawerFragment;
    private ActionBarDrawerToggle mDrawerToggle;
    private static List<Beneficio> mContainer;
    private static ArrayList<BaseGetData> mAdapters;
    private static ArrayList<Integer> mLoaders;
    CallbackManager callbackManager;
    ShareDialog shareDialog;

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        if (Usuario.getUserFromDefault() == null) {
            final Intent i = new Intent(this, TutorialActivity.class);
            startActivity(i);
            finish();
        } else {
            PreferenceManager.setDefaultValues(this, R.xml.preferences, false);
            FacebookSdk.sdkInitialize(getApplicationContext());
            callbackManager = CallbackManager.Factory.create();
            shareDialog = new ShareDialog(this);
            shareDialog.registerCallback(callbackManager, this);

            mDrawerLayout = (DrawerLayout) View.inflate(getSupportActionBar().getThemedContext(), R.layout.activity_main, null);
            setContentView(mDrawerLayout);
            mDrawerContainer = findViewById(R.id.navigation_drawer);
            mDrawerFragment = (NavigationDrawerFragment) getFragmentManager().findFragmentById(R.id.navigation_drawer);
            mDrawerToggle = new ActionBarDrawerToggle(this, mDrawerLayout, R.string.navigation_drawer_open, R.string.navigation_drawer_close);
            mDrawerToggle.setDrawerIndicatorEnabled(true);
            getSupportActionBar().setDisplayShowHomeEnabled(true);
            getSupportActionBar().setDisplayHomeAsUpEnabled(true);
            getSupportActionBar().setHomeButtonEnabled(true);
            mDrawerLayout.setDrawerListener(mDrawerToggle);
        }
        Bundle mBundle = getIntent().getExtras();
        if (mBundle != null) {
            NotificationHelper.AutoOpenEvent(mBundle.getInt(NotificationHelper.NOTIFICATION_POS, -1),
                    (Uri) mBundle.getParcelable(NotificationHelper.NOTIFICATION_URI),
                    getSupportFragmentManager(),
                    this,
                    R.id.primary_content);
        }
    }

    @Override
    public void onPostCreate(Bundle savedInstanceState) {
        super.onPostCreate(savedInstanceState);
        mDrawerToggle.syncState();
    }

    @Override
    protected void onResume() {
        super.onResume();
        AppEventsLogger.activateApp(this);
        final SharedPreferences preferences = getSharedPreferences(
                LoginActivity.USER_DATA_PREFERENCE, MODE_PRIVATE);

        if (!preferences.getBoolean(PREFERENCE_TUTORIAL_SHOWN, false) && mDrawerFragment != null) {
            mDrawerFragment.openGuide();
            SharedPreferences.Editor e = preferences.edit();
            e.putBoolean(PREFERENCE_TUTORIAL_SHOWN, true);
            e.commit();
        }

    }

    @Override
    public void onBackPressed() {
        if (!DetailsFragment.hide(this)) {
            Fragment fragment = getFragmentManager().findFragmentByTag("main");
            if (fragment == null) {
                mDrawerFragment.selectItem(0);
            } else if (mDrawerLayout.isDrawerOpen(mDrawerContainer)) {
                mDrawerLayout.closeDrawer(mDrawerContainer);
            } else {
                super.onBackPressed();
            }
        }
    }


    @Override
    public void onConfigurationChanged(Configuration newConfig) {
        mDrawerToggle.onConfigurationChanged(newConfig);
    }


    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        if (mDrawerToggle.onOptionsItemSelected(item))
            return true;
        int id = item.getItemId();
        if (id == R.id.action_settings) {
            return true;
        }
        return super.onOptionsItemSelected(item);
    }

    @Override
    protected void onPause() {
        super.onPause();
        AppEventsLogger.deactivateApp(this);
    }

    @Override
    public boolean onNavigationDrawerItemSelected(int position) {
        Fragment fragment = getFragmentManager().findFragmentByTag("details");
        if (fragment != null) {
            getSupportActionBar().hide();
            return true;
        }
        switch (position) {
            case 0:
                fragment = getFragmentManager().findFragmentByTag("main");
                if (fragment == null) {
                    fragment = new MainFragment();
                    getFragmentManager().beginTransaction()
                            .replace(R.id.container, fragment, "main").commit();
                }
                break;
            case 1:
                startActivity(new Intent(this, ProfileActivity.class));
                fragment = null;
                break;
            case 2:
                fragment = getFragmentManager().findFragmentByTag("map");
                if (fragment == null) {
                    fragment = new MapFragment();
                    getFragmentManager().beginTransaction()
                            .replace(R.id.container, fragment, "map").commit();
                }
                break;
            case 3:
                fragment = getFragmentManager().findFragmentByTag("preferences");
                if (fragment == null) {
                    fragment = new PreferencesFragment();
                    getFragmentManager().beginTransaction()
                            .replace(R.id.container, new PreferencesFragment(), "preferences").commit();
                }

                break;
        }
        if (mDrawerLayout != null && mDrawerContainer != null)
            mDrawerLayout.closeDrawer(mDrawerContainer);
        return (fragment != null);
    }

    @Override
    protected void onActivityResult(final int requestCode, final int resultCode, final Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        callbackManager.onActivityResult(requestCode, resultCode, data);
    }

    @Override
    public void onShareFacebook(String title, String Description, Uri imgURL) {
        new ShareSocialHelper(this).ShareWithFaceBook(title, Description, imgURL);
    }

    @Override
    public void onSuccess(Sharer.Result result) {
        //Toast.makeText(this, "Compiartiendo por: Facebook", Toast.LENGTH_LONG).show();
    }

    @Override
    public void onCancel() {

    }

    @Override
    public void onError(FacebookException error) {
        Toast.makeText(this, getString(R.string.facebook_error), Toast.LENGTH_LONG).show();
    }

}
