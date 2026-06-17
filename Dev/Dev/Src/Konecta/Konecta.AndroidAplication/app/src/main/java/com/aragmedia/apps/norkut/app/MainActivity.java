package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.SharedPreferences;
import android.content.res.Configuration;
import android.net.Uri;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.support.v4.app.Fragment;
import android.support.v4.content.LocalBroadcastManager;
import android.support.v4.view.MenuItemCompat;
import android.support.v4.widget.DrawerLayout;
import android.support.v7.app.ActionBarDrawerToggle;
import android.text.Editable;
import android.text.TextWatcher;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.Menu;
import android.view.MenuItem;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;
import com.aragmedia.apps.norkut.app.fragment.NavigationDrawerFragment;
import com.aragmedia.apps.norkut.app.fragment.ParentFragment;
import com.aragmedia.apps.norkut.app.fragment.PreferencesFragment;
import com.aragmedia.apps.norkut.app.fragment.WebMapFragment;
import com.aragmedia.apps.norkut.app.gcmhelper.GCMRegistrationIDService;
import com.aragmedia.apps.norkut.app.notification.NotificationHelper;
import com.aragmedia.apps.norkut.app.social.ShareSocialHelper;
import com.aragmedia.apps.norkut.base.ToolbarActivity;
import com.aragmedia.apps.norkut.data.CategoriasCiudadKonecta;
import com.aragmedia.apps.norkut.data.Usuario;
import com.facebook.CallbackManager;
import com.facebook.FacebookCallback;
import com.facebook.FacebookException;
import com.facebook.FacebookSdk;
import com.facebook.appevents.AppEventsLogger;
import com.facebook.share.Sharer;
import com.facebook.share.widget.ShareDialog;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.GooglePlayServicesUtil;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.location.LocationServices;


public class MainActivity extends ToolbarActivity implements NavigationDrawerFragment.NavigationDrawerCallbacks, ParentFragment.ParentCallback, GoogleApiClient.ConnectionCallbacks, GoogleApiClient.OnConnectionFailedListener, DetailsFragment.ShareFacebookCallback, FacebookCallback<Sharer.Result> {

    private static final String PREFERENCE_TUTORIAL_SHOWN = "tutorialShown";
    private DrawerLayout mDrawerLayout;
    private View mDrawerContainer;
    private NavigationDrawerFragment mDrawerFragment;
    private ActionBarDrawerToggle mDrawerToggle;
    private boolean showSearch = false;
    CallbackManager callbackManager;
    ShareDialog shareDialog;
    GoogleApiClient mGoogleApiClient;
    private BroadcastReceiver mRegistrationBroadcastReceiver;
    private TextWatcher dropDownOptionsMenuWatcher = null;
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
            mDrawerFragment = (NavigationDrawerFragment)getFragmentManager().findFragmentById(R.id.navigation_drawer);
            mDrawerToggle = new ActionBarDrawerToggle(this, mDrawerLayout, R.string.navigation_drawer_open, R.string.navigation_drawer_close);
            mDrawerToggle.setDrawerIndicatorEnabled(true);
            getSupportActionBar().setDisplayShowHomeEnabled(true);
            getSupportActionBar().setDisplayHomeAsUpEnabled(true);
            getSupportActionBar().setHomeButtonEnabled(true);
            mDrawerLayout.setDrawerListener(mDrawerToggle);
            buildGoogleApiClient();
            mRegistrationBroadcastReceiver = new BroadcastReceiver() {
                @Override
                public void onReceive(Context context, Intent intent) {
                    //mRegistrationProgressBar.setVisibility(ProgressBar.GONE);
                    SharedPreferences sharedPreferences =
                            PreferenceManager.getDefaultSharedPreferences(context);
                    boolean sentToken = sharedPreferences
                            .getBoolean("sentTokenToServer", false);
                    if (sentToken) {
                        //mInformationTextView.setText(getString(R.string.gcm_send_message));
                       // Toast.makeText(MainActivity.this, "Token Enviado", Toast.LENGTH_SHORT).show();
                    } else {
                     //   Toast.makeText(MainActivity.this, "no se pudo enviar en token", Toast.LENGTH_SHORT).show();
                        //mInformationTextView.setText(getString(R.string.token_error_message));
                    }
                }
            };
            if (checkPlayServices()){
                Intent intent = new Intent(this, GCMRegistrationIDService.class);
                startService(intent);
            }
        }
        Bundle mBundle = getIntent().getExtras();
        if (mBundle != null) {
            if (mBundle.getString(NotificationHelper.MSG_CONTENT, null) != null){
                View mGCMDialog = LayoutInflater.from(this).inflate(R.layout.dialog_gcmmsg, null, false);
                ((TextView) mGCMDialog.findViewById(R.id.tv_gcmdialog_msg)).setText(mBundle.getString(NotificationHelper.MSG_CONTENT, null));
                new AlertDialog.Builder(this).setView(mGCMDialog).setPositiveButton("Aceptar", new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        dialog.dismiss();
                    }
                }).create().show();
            }else {
                NotificationHelper.AutoOpenEvent(mBundle.getInt(NotificationHelper.NOTIFICATION_POS, -1),
                        (Uri) mBundle.getParcelable(NotificationHelper.NOTIFICATION_URI),
                        getSupportFragmentManager(),
                        this,
                        R.id.primary_content);
            }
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
        LocalBroadcastManager.getInstance(this).registerReceiver(mRegistrationBroadcastReceiver,
                new IntentFilter("registrationComplete"));
        final SharedPreferences preferences = getSharedPreferences(
                LoginActivity.USER_DATA_PREFERENCE, MODE_PRIVATE);

        if (!preferences.getBoolean(PREFERENCE_TUTORIAL_SHOWN, false) && mDrawerFragment != null) {
            mDrawerFragment.openGuide();
            SharedPreferences.Editor e = preferences.edit();
            e.putBoolean(PREFERENCE_TUTORIAL_SHOWN, true);
            e.commit();
        }

        if (!(PaymentOperationsHelper.getStatusToken()) && getIntent().getExtras() == null){
            new AlertDialog.Builder(this).setTitle("Hola!").setMessage("Hemos detectado que no procesaste tu ultima compra, deseas que intentemos recuperar los datos de esa compra?")
                    .setPositiveButton(R.string.ok, new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialogInterface, int i) {
                            PaymentOperationsHelper.saveStatusToken(true);
                            Intent mIn = new Intent(MainActivity.this, SaleActivity.class);
                            mIn.putExtra("isToBackUp", true);
                            startActivity(mIn);
                        }
                    }).setNegativeButton("No", new DialogInterface.OnClickListener() {
                @Override
                public void onClick(DialogInterface dialogInterface, int i) {
                    PaymentOperationsHelper.saveStatusToken(true);
                    dialogInterface.dismiss();
                }
            }).create().show();
        }
        invalidateOptionsMenu();
    }
    protected synchronized void buildGoogleApiClient() {
        mGoogleApiClient = new GoogleApiClient.Builder(this)
                .addConnectionCallbacks(this)
                .addOnConnectionFailedListener(this)
                .addApi(LocationServices.API)
                .build();
    }
    private boolean checkPlayServices() {
        int resultCode = GooglePlayServicesUtil.isGooglePlayServicesAvailable(this);
        if (resultCode != ConnectionResult.SUCCESS) {
            if (GooglePlayServicesUtil.isUserRecoverableError(resultCode)) {
                GooglePlayServicesUtil.getErrorDialog(resultCode, this,
                        0).show();
            } else {
                Log.i("GCM", "This device is not supported.");
                finish();
            }
            return false;
        }
        return true;
    }
    @Override
    public void onBackPressed() {
        if (!DetailsFragment.hide(this)) {
            Fragment fragment = getSupportFragmentManager().findFragmentByTag("main");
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
    public boolean onCreateOptionsMenu(Menu menu) {
        getMenuInflater().inflate(R.menu.main, menu);
        menu.findItem(R.id.action_carBuy).setIcon((PaymentOperationsHelper.getBuyCarState()) ?
                getResources().getDrawable(R.drawable.ic_action_ccact) :
                getResources().getDrawable(R.drawable.ic_action_cart));
        menu.findItem(R.id.search).setVisible(showSearch);

        if (showSearch) {
            menu.findItem(R.id.search).setActionView(R.layout.search_edittext);
            View v = MenuItemCompat.getActionView(menu.findItem(R.id.search));//menu.findItem(R.id.search).getActionView();
            final AutoCompleteTextView edt = (AutoCompleteTextView) v.findViewById(R.id.search_txt);
            edt.setAdapter(new ArrayAdapter<>(this, R.layout.search_textview, CategoriasCiudadKonecta.Categorias));
            final Fragment mFragment = getSupportFragmentManager().findFragmentByTag("main");
            if (dropDownOptionsMenuWatcher == null)
                dropDownOptionsMenuWatcher = new TextWatcher() {
                    @Override
                    public void beforeTextChanged(CharSequence s, int start, int count, int after) {

                    }

                    @Override
                    public void onTextChanged(CharSequence s, int start, int before, int count) {
                        if (s.equals("")) edt.showDropDown();
                    }

                    @Override
                    public void afterTextChanged(Editable s) {

                    }
                };

            MenuItemCompat.setOnActionExpandListener(menu.findItem(R.id.search), new MenuItemCompat.OnActionExpandListener() {
                @Override
                public boolean onMenuItemActionExpand(MenuItem item) {
                    edt.requestFocus();
                    if (mFragment != null && mFragment instanceof ParentFragment) {
                        edt.addTextChangedListener(((ParentFragment) mFragment).getWatcherFromFragmentInAdapter());
                        //edt.addTextChangedListener(dropDownOptionsMenuWatcher);
                        ((ParentFragment) mFragment).showPublicity(false);
                    }
                    return true;
                }

                @Override
                public boolean onMenuItemActionCollapse(MenuItem item) {
                    edt.clearFocus();
                    if (mFragment != null && mFragment instanceof ParentFragment) {
                        edt.setText("");
                        edt.removeTextChangedListener(((ParentFragment) mFragment).getWatcherFromFragmentInAdapter());
                        //edt.removeTextChangedListener(((ParentFragment) mFragment).getWatcherFromFragmentInAdapter());
                        ((ParentFragment) mFragment).showPublicity(true);
                    }
                    return true;
                }
            });
            edt.setOnFocusChangeListener(new View.OnFocusChangeListener() {
                @Override
                public void onFocusChange(View v, boolean hasFocus) {
                    if (hasFocus) edt.showDropDown();
                }
            });

        }
        return super.onCreateOptionsMenu(menu);
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        if (mDrawerToggle.onOptionsItemSelected(item))
            return true;
        int id = item.getItemId();
        if (id == R.id.action_carBuy) {
            Intent mIn = new Intent(this, SaleActivity.class);
            startActivity(mIn);
            return false;
        }
        return super.onOptionsItemSelected(item);
    }

    @Override
    protected void onPause() {
        super.onPause();
        AppEventsLogger.deactivateApp(this);
        LocalBroadcastManager.getInstance(this).unregisterReceiver(mRegistrationBroadcastReceiver);
    }

    @Override
    public boolean onNavigationDrawerItemSelected(int position) {
        Fragment fragment = getSupportFragmentManager().findFragmentByTag("details");
        if (fragment != null) {
            getSupportActionBar().hide();
            return true;
        }
        if (position != 0 && position != 1){
            showSearch = false;
            invalidateOptionsMenu();
        }
        switch (position) {
            case 0:
                fragment = getSupportFragmentManager().findFragmentByTag("main");
                if (fragment == null) {
                    fragment = new ParentFragment();
                    getSupportFragmentManager().beginTransaction()
                            .replace(R.id.container, fragment, "main").commit();
                }
                break;
            case 1:
                startActivity(new Intent(this, ProfileActivity.class));
                fragment = null;
                break;
            case 2:
                fragment = getSupportFragmentManager().findFragmentByTag("map");
                if (fragment == null) {
                    fragment = new WebMapFragment();
                    getSupportFragmentManager().beginTransaction()
                            .replace(R.id.container, fragment, "map").commit();

                }
                break;
            case 3:
                fragment = getSupportFragmentManager().findFragmentByTag("preferences");
                if (fragment == null) {
                    fragment = new PreferencesFragment();
                    getSupportFragmentManager().beginTransaction()
                            .replace(R.id.container, fragment, "preferences").commit();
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

    @Override
    public void onConnected(Bundle bundle) {

    }

    @Override
    public void onConnectionSuspended(int i) {

    }

    @Override
    public void onConnectionFailed(ConnectionResult connectionResult) {

    }


    @Override
    public void onPageChanged(int which) {
        if (which == 1 && !showSearch){
            showSearch = true;
            invalidateOptionsMenu();
        }else if (which == 0 && showSearch){
            showSearch = false;
            invalidateOptionsMenu();
        }
    }
}
