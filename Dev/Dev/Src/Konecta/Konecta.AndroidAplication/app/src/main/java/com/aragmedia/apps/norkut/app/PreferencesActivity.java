package com.aragmedia.apps.norkut.app;

import android.os.Bundle;
import android.preference.PreferenceActivity;

import com.aragmedia.apps.norkut.R;


/**
 * Created by Ervin.LaRosa on 26-06-2015.
 */
public class PreferencesActivity extends PreferenceActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        addPreferencesFromResource(R.xml.preferences);

    }
}
