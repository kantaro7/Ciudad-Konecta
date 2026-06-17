package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.location.Criteria;
import android.location.Location;
import android.location.LocationListener;
import android.location.LocationManager;
import android.location.LocationProvider;
import android.os.Bundle;
import android.provider.Settings;
import android.support.annotation.Nullable;
import android.support.v4.app.Fragment;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.webkit.WebChromeClient;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.ProgressBar;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.data.Usuario;

import java.util.List;

/**
 * Created by Rafael on 01/12/2014.
 */
public class WebMapFragment extends Fragment implements LocationListener {


    static final long MAX_TIME_LOCATION = 1000 * 60 * 10;

    static final String URL = "http://ciudadkonecta.azurewebsites.net/mapa.html?cod_usuario=";

    private Location mCurrentLocation;
    private WebView mWebView;
    private ProgressBar mProgress;
    private Usuario mUser;

    @Override
    public View onCreateView(LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        final View view = inflater.inflate(R.layout.fragment_map,container,false);
        mWebView = (WebView) view.findViewById(R.id.webview);
        mProgress = (ProgressBar) view.findViewById(R.id.progress);
        mUser = Usuario.getUserFromDefault();
        return view;
    }

    @Override
    public void onViewCreated(View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mWebView.getSettings().setJavaScriptEnabled(true);
        mWebView.getSettings().setLoadWithOverviewMode(true);
        mWebView.getSettings().setUseWideViewPort(true);
        mWebView.setWebChromeClient(new WebChromeClient() {

            @Override
            public void onProgressChanged(WebView view, int newProgress) {
                super.onProgressChanged(view, newProgress);
                if (newProgress == 100) {
                    mProgress.setVisibility(View.GONE);
                    mWebView.setVisibility(View.VISIBLE);
                }
            }

        });
        mWebView.setWebViewClient(new WebViewClient(){
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, String url) {
                view.loadUrl(url);
                return true;
            }
        });

    }

    @Override
    public void onActivityCreated(@Nullable Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        final Activity activity = getActivity();

       LocationManager locationManager = (LocationManager) activity.getSystemService(Context.LOCATION_SERVICE);
        String locationProvider = locationManager.getBestProvider(new Criteria(),true);
        mCurrentLocation = locationManager.getLastKnownLocation(locationProvider);
        if (locationProvider.equals(LocationManager.PASSIVE_PROVIDER)) {
            final Intent intent = new Intent(Settings.ACTION_LOCATION_SOURCE_SETTINGS);
            startActivityForResult(intent, 400);
        } else if(mCurrentLocation != null) {
            mWebView.loadUrl(URL + mUser.getCodigo() + "&lat=" + mCurrentLocation.getLatitude()
                    + "&lon=" + mCurrentLocation.getLongitude());
        } else {
            mWebView.loadUrl(URL + mUser.getCodigo());
        }

        if (mCurrentLocation == null || ((System.currentTimeMillis() - mCurrentLocation.getTime()) > MAX_TIME_LOCATION)) {
            locationManager.requestSingleUpdate(locationProvider,this,null);
        }
    }

    @Override
    public void onLocationChanged(Location location) {
        mCurrentLocation = location;
        mWebView.loadUrl(URL + mUser.getCodigo() + "&lat=" + mCurrentLocation.getLatitude()
                + "&lon=" + mCurrentLocation.getLongitude());
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        LocationManager locationManager = (LocationManager) getActivity().getSystemService(Context.LOCATION_SERVICE);
        String provider = locationManager.getBestProvider(new Criteria(),true);
        if(provider.equals(LocationManager.PASSIVE_PROVIDER))
            mWebView.loadUrl(URL + mUser.getCodigo());
        else
            locationManager.requestSingleUpdate(provider,this,null);
    }

    @Override
    public void onStatusChanged(String s, int i, Bundle bundle) {

    }

    @Override
    public void onProviderEnabled(String s) {

    }

    @Override
    public void onProviderDisabled(String s) {

    }
}
