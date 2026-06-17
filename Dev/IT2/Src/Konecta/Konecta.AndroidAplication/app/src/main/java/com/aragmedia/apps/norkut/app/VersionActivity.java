package com.aragmedia.apps.norkut.app;

import android.app.LoaderManager;
import android.content.Intent;
import android.content.Loader;
import android.net.Uri;
import android.os.Bundle;
import android.support.v7.app.ActionBarActivity;
import android.view.View;
import android.widget.Button;
import android.widget.ProgressBar;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.api.ControlVersioner;
import com.aragmedia.apps.norkut.app.loader.VersionLoader;

/**
 * Created by Ervin.LaRosa on 10-10-2015. to ciudadKonecta-Norkut
 */
public class VersionActivity extends ActionBarActivity implements LoaderManager.LoaderCallbacks<Integer>{
    View MainContent;
    ProgressBar mProgressBar;
    TextView TextContent;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_forceupdate);
        mProgressBar = (ProgressBar)findViewById(R.id.first_progress);
        MainContent = findViewById(R.id.first_page_container);
        TextContent = (TextView) findViewById(R.id.first_page_text);

        if (ControlVersioner.NeedToUpdate()){
            mProgressBar.setVisibility(View.GONE);
            TextContent.setVisibility(View.GONE);
            MainContent.setVisibility(View.VISIBLE);
        }else{
            if (getLoaderManager().getLoader(0) != null)
                getLoaderManager().restartLoader(0, null, this);
            else
                getLoaderManager().initLoader(0, null, this);
        }
    }
    public void onUpdate (View view){
        ControlVersioner.SaveForceUpdate(false);
        startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse("market://details?id=" + ControlVersioner.appName)));
    }


    @Override
    protected void onResume() {
        super.onResume();
        if (ControlVersioner.NeedToUpdate()){
            mProgressBar.setVisibility(View.GONE);
            TextContent.setVisibility(View.GONE);
            MainContent.setVisibility(View.VISIBLE);
        }else{
            if (getLoaderManager().getLoader(0) != null)
                getLoaderManager().restartLoader(0, null, this);
            else
                getLoaderManager().initLoader(0, null, this);
        }
    }

    @Override
    public Loader<Integer> onCreateLoader(int id, Bundle args) {
        return new VersionLoader(this);
    }

    @Override
    public void onLoadFinished(Loader<Integer> loader, Integer data) {
        if (data != -1)
            onVersionChecked(data);
        else {
            mProgressBar.setVisibility(View.GONE);
            MainContent.setVisibility(View.GONE);
            TextContent.setVisibility(View.VISIBLE);
            TextContent.setText(getResources().getString(R.string.have_no_internet));
            TextContent.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    mProgressBar.setVisibility(View.VISIBLE);
                    MainContent.setVisibility(View.GONE);
                    TextContent.setVisibility(View.GONE);
                    getLoaderManager().restartLoader(0, null, VersionActivity.this);
                }
            });
        }
    }

    @Override
    public void onLoaderReset(Loader<Integer> loader) {

    }
    public void onVersionChecked(int responseCode){
        switch (responseCode){
            case ControlVersioner.CURRENT_VERSION:
                ControlVersioner.SaveTimeToVerify(System.currentTimeMillis());
                ControlVersioner.SaveForceUpdate(false);
                startActivity(new Intent(this, MainActivity.class));
                finish();
                break;
            case ControlVersioner.RECOMENT_UPDATE_VERSION:
                ControlVersioner.RecomentUpgrade(this).show();
                break;
            case ControlVersioner.FORCE_UPDATE_VERSION:
                mProgressBar.setVisibility(View.GONE);
                TextContent.setVisibility(View.GONE);
                MainContent.setVisibility(View.VISIBLE);
                ControlVersioner.SaveForceUpdate(true);
                break;
            case ControlVersioner.CANNOT_DETERMINATE_VERSION:
                mProgressBar.setVisibility(View.GONE);
                MainContent.setVisibility(View.GONE);
                TextContent.setVisibility(View.VISIBLE);
                TextContent.setText(getResources().getString(R.string.can_not_determinate_version));
                TextContent.setOnClickListener(new View.OnClickListener() {
                    @Override
                    public void onClick(View v) {
                        startActivity(new Intent(VersionActivity.this, MainActivity.class));
                        finish();
                    }
                });
                break;
        }
    }
}
