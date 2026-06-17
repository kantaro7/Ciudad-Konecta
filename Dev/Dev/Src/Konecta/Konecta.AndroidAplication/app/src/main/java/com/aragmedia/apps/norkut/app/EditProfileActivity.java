package com.aragmedia.apps.norkut.app;

import android.app.Fragment;
import android.app.FragmentTransaction;
import android.os.Bundle;
import android.support.v7.app.ActionBarActivity;
import android.view.KeyEvent;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.fragment.EditPasswordFragment;
import com.aragmedia.apps.norkut.app.fragment.EditProfileFragment;

/**
 * Created by Ervin.LaRosa on 07-08-2015.
 */
public class EditProfileActivity extends ActionBarActivity implements EditProfileFragment.EditFragmentCallback{
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_editprofile);
        Fragment fragment = getFragmentManager().findFragmentByTag("edit_profile");
        if (fragment==null) {
            fragment = new EditProfileFragment();
            getFragmentManager().beginTransaction().add(R.id.edit_profile_container, fragment, "edit_profile").commit();
        }
    }

    @Override
    public boolean onKeyDown(int keyCode, KeyEvent event) {
        if (keyCode == KeyEvent.KEYCODE_BACK){
            if (getFragmentManager().findFragmentByTag("edit_pass")!=null) {
                OnPasswordChangeIntent();
                return false;
            }
            return super.onKeyDown(keyCode, event);

        }
        return super.onKeyDown(keyCode, event);
    }

    @Override
    public void OnPasswordChangeIntent() {
        Fragment fragment = getFragmentManager().findFragmentByTag("edit_pass");
        if (fragment==null) {
            fragment = new EditPasswordFragment();
            getFragmentManager().beginTransaction().replace(R.id.edit_profile_container, fragment, "edit_pass")
                    .setCustomAnimations(R.anim.abc_slide_in_bottom, R.anim.abc_fade_out)
                    .commit();
        }else{
            fragment = new EditProfileFragment();
            getFragmentManager().beginTransaction().replace(R.id.edit_profile_container, fragment, "edit_prof")
                    .setCustomAnimations(R.anim.abc_slide_in_bottom, R.anim.abc_fade_out)
                    .commit();
        }
    }
}
