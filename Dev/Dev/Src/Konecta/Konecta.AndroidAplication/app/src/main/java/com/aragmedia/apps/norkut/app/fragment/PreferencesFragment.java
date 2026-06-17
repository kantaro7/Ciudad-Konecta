package com.aragmedia.apps.norkut.app.fragment;


import android.content.Context;
import android.os.Bundle;
import android.preference.PreferenceFragment;
import android.support.v7.preference.PreferenceFragmentCompat;

import com.aragmedia.apps.norkut.R;


/**
 * Created by Ervin.LaRosa on 22-06-2015.
 */
public class PreferencesFragment extends PreferenceFragmentCompat {

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    }

    @Override
    public void onCreatePreferences(Bundle bundle, String s) {
        addPreferencesFromResource(R.xml.preferences);
    }
}
