package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.SharedPreferences;
import android.net.Uri;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentActivity;
import android.support.v7.app.ActionBarActivity;
import android.util.Patterns;
import android.view.Menu;
import android.view.MenuItem;
import android.view.View;
import android.widget.EditText;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.app.fragment.LoginAsyncFragment;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.social.SocialLoginActivity;
import com.aragmedia.apps.norkut.data.Usuario;
import com.crashlytics.android.Crashlytics;

public class LoginActivity extends ActionBarActivity implements LoginAsyncFragment.LoginCallbacks {

    private static final String FORGOT_PASSWORD_URL = "http://ciudadkonecta.azurewebsites.net/OlvidoContrasena.html";
    public static final String PARAMETER_EMAIL = "email";
    public static final String PARAMETER_PASSWORD = "password";
    private static final String PARAMETER_RESET_PASSWORD = "reset";

    private static final int SOCIAL_REQUEST_CODE = 1;
    private static final int REGISTER_REQUEST_CODE = 2;
    public static final String USER_DATA_PREFERENCE = "USER_DATA";


    private View mBasicPanel;
    private View mLoginPanel;
    private View mLoadingPanel;
    private View mEmailLoginPanel;

    private EditText mEmail;
    private EditText mPassword;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    /*    final Usuario user = Usuario.getUserFromSharedPreferences(getSharedPreferences(USER_DATA_PREFERENCE, MODE_PRIVATE));
        if (user != null) {
            startMainActivity();
        }*/
        setContentView(R.layout.activity_login);
        mLoginPanel = findViewById(R.id.login_panel);
        mLoadingPanel = findViewById(R.id.loading_panel);
        mEmailLoginPanel = findViewById(R.id.email_login_panel);
        mEmail = (EditText) findViewById(R.id.email);
        mPassword = (EditText) findViewById(R.id.password);
    }

    @Override
    public void onPostCreate(Bundle savedInstance) {
        super.onPostCreate(savedInstance);
    }


    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        getMenuInflater().inflate(R.menu.login, menu);
        return true;
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        int id = item.getItemId();
        if (id == R.id.action_settings) {
            return true;
        }
        return super.onOptionsItemSelected(item);
    }


    @Override
    public void onBackPressed() {
        if (mEmailLoginPanel.getVisibility() == View.VISIBLE) {
            mEmailLoginPanel.setVisibility(View.GONE);
            mLoginPanel.setVisibility(View.VISIBLE);
        }  else if (mLoadingPanel.getVisibility() == View.GONE)
            super.onBackPressed();
    }

    public void onSignInBtnPressed(View view) {
        mBasicPanel.setVisibility(View.GONE);
        mLoginPanel.setVisibility(View.VISIBLE);
    }

    public void onSignUpBtnPressed(View view) {
        final Intent i = new Intent(this,RegisterActivity.class);
        startActivityForResult(i, REGISTER_REQUEST_CODE);
    }

    public void onLogiBtnPressed(View view) {
        switch (view.getId()) {
            case R.id.email_btn:
                mLoginPanel.setVisibility(View.INVISIBLE);
                mEmailLoginPanel.setVisibility(View.VISIBLE);
                break;
            case R.id.email_login_btn:
                final LoginAsyncFragment.LoginData data = new LoginAsyncFragment.LoginData(mEmail.getText().toString(), mPassword.getText().toString(),"",0,"");
                if (data.mEmail.equals("") || data.mPassword.equals(""))
                    Toast.makeText(this, R.string.login_message_empty_fields, Toast.LENGTH_LONG).show();
                else {
                    if(!Patterns.EMAIL_ADDRESS.matcher(mEmail.getText()).matches()){
                        mEmail.setError(getString(R.string.login_message_invalid_email));
                        return;
                    }
                    Fragment loginFragment = getSupportFragmentManager().findFragmentByTag("async");
                    if (loginFragment == null) {
                        final Bundle bundleData = new Bundle();
                        bundleData.putParcelable(LoginAsyncFragment.LOGIN_DATA, data);
                        loginFragment = new LoginAsyncFragment();
                        loginFragment.setArguments(bundleData);
                        getSupportFragmentManager()
                                .beginTransaction()
                                .add(loginFragment, "async")
                                .commit();
                    }
                    mEmailLoginPanel.setVisibility(View.INVISIBLE);
                    mLoadingPanel.setVisibility(View.VISIBLE);
                }
                break;
            case R.id.facebook_btn:
                launchSocialLogin(SocialLoginActivity.ACTION_FACEBOOK_LOGIN);
                break;
            case R.id.twitter_btn:
                launchSocialLogin(SocialLoginActivity.ACTION_TWITTER_LOGIN);
                break;
            case R.id.google_btn:
                launchSocialLogin(SocialLoginActivity.ACTION_GOOGLE_LOGIN);
                break;
            case R.id.forgot_password_btn:
                launchForgotPasswordActivity();
                break;
        }
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, final Intent data) {
        if(resultCode == RESULT_OK) {
            if (requestCode == SOCIAL_REQUEST_CODE) {

            } else if (requestCode == REGISTER_REQUEST_CODE) {
                    final AlertDialog.Builder ConfirmDialog =
                            new ExtendedDialogBuilder(this);
                ConfirmDialog.setMessage(getString(R.string.register_success));
                    ConfirmDialog.setPositiveButton(getString(R.string.ok), new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            mEmail.setText(data.getStringExtra(PARAMETER_EMAIL));
                            mLoginPanel.setVisibility(View.INVISIBLE);
                            mEmailLoginPanel.setVisibility(View.VISIBLE);
                            //mPassword.setText(data.getStringExtra(PARAMETER_PASSWORD));
                        }
                    }).show();

            }
        }
    }

    private void startMainActivity() {
        final Intent i = new Intent(this, MainActivity.class);
        startActivity(i);
        new AlarmInitializer().ActiveAlarm(App.getInstance());
        finish();
    }

    @Override
    public void onLoginComplete(Usuario user) {
        final SharedPreferences preferences = getSharedPreferences(USER_DATA_PREFERENCE, MODE_PRIVATE);
        user.toSharedPreferences(preferences);
        startMainActivity();
    }

    @Override
    public void onLoginFail(Exception e) {
        mLoadingPanel.setVisibility(View.INVISIBLE);
        mEmailLoginPanel.setVisibility(View.VISIBLE);
        Toast.makeText(this,R.string.login_message_invalid_email_or_password,Toast.LENGTH_LONG).show();
        final Fragment fragment = getSupportFragmentManager().findFragmentByTag("async");
        if (fragment != null)
            getSupportFragmentManager().beginTransaction().remove(fragment).commit();
    }


    private void launchSocialLogin(String action) {
        final Intent i = SocialLoginActivity.makeIntent(this, action);
        startActivityForResult(i, SOCIAL_REQUEST_CODE);
    }

    private void launchForgotPasswordUrl() {
        final String url = FORGOT_PASSWORD_URL + "?"
                + PARAMETER_EMAIL + "=" + mEmail.getText();


        Intent browserIntent = new Intent(Intent.ACTION_VIEW, Uri.parse(url));
        startActivity(browserIntent);
    }
    private void launchForgotPasswordActivity(){
        Intent recoverPass = new Intent(this, RecoverPasswordActivity.class);
        recoverPass.putExtra(PARAMETER_EMAIL, mEmail.getText().toString());
        startActivity(recoverPass);
    }
}
