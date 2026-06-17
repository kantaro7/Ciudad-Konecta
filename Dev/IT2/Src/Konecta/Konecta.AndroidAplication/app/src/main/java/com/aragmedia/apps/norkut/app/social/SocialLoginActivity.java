package com.aragmedia.apps.norkut.app.social;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.support.v4.app.FragmentActivity;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;

public class SocialLoginActivity extends FragmentActivity {


    public static final String ACTION_FACEBOOK_LOGIN = "facebook";
    public static final String ACTION_TWITTER_LOGIN = "twitter";
    public static final String ACTION_GOOGLE_LOGIN = "google";

    public static final String EXTRA_TOKEN = "token";
    public static final String EXTRA_TOKEN_KEY = "key";


    private SocialHelper mLoginHelper;
    private SocialHelper.SocialHelperCallback mCallback;
    private boolean mIsCancellable;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_social_login);
        if (savedInstanceState != null) {
            mIsCancellable = savedInstanceState.getBoolean("cancelable", false);
            setFinishOnTouchOutside(mIsCancellable);
        }
        mCallback = new SocialHelper.SocialHelperCallback() {
            @Override
            public void onTokenObtained(String token, String key) {
                if (token != null) {
                    final Intent i = new Intent();
                    i.putExtra(EXTRA_TOKEN, token);
                    i.putExtra(EXTRA_TOKEN_KEY, key);
                    setResult(RESULT_OK, i);
                } else
                    setResult(RESULT_CANCELED);
                finish();
            }

            @Override
            public void onError() {
                setResult(RESULT_CANCELED);
                finish();
            }

            @Override
            public void onCancelled() {
                setResult(RESULT_CANCELED);
                finish();
            }

            @Override
            public void onError(int stringId) {
                Toast.makeText(SocialLoginActivity.this, stringId, Toast.LENGTH_LONG).show();
                onError();
            }

            @Override
            public void onCancelled(int stringId) {
                Toast.makeText(SocialLoginActivity.this, stringId, Toast.LENGTH_LONG).show();
                onCancelled();
            }

            @Override
            public void setCancelable(boolean value) {
                mIsCancellable = value;
                SocialLoginActivity.this.setFinishOnTouchOutside(value);
            }
        };
        final String action = getIntent().getAction();
        if (action.equals(ACTION_FACEBOOK_LOGIN)) {
            mLoginHelper = new FacebookHelper();
        } else if (action.equals(ACTION_TWITTER_LOGIN))
            mLoginHelper = new TwitterHelper();
        //else if (action.equals(ACTION_GOOGLE_LOGIN))
        //    mLoginHelper = new GoogleHelper();
        else {
            Toast.makeText(this, R.string.app_not_oppened_error, Toast.LENGTH_LONG).show();
            finish();
        }
        if (mLoginHelper != null)
            mLoginHelper.login(this, mCallback);
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        mLoginHelper.onActivityResult(this, requestCode, resultCode, data);
    }

    @Override
    public void onSaveInstanceState(Bundle outState) {
        super.onSaveInstanceState(outState);
        outState.putBoolean("cancelable", mIsCancellable);
    }

    @Override
    public void onNewIntent(Intent intent) {
        mLoginHelper.onNewIntent(this, intent);
    }

    @Override
    public void onBackPressed() {
        if (mIsCancellable)
            super.onBackPressed();
    }

    @Override
    public void onDestroy() {
        super.onDestroy();
        if (isFinishing() && mLoginHelper != null)
            mLoginHelper.clear();
    }


    public static Intent makeIntent(Context context, String action) {
        Intent i = new Intent(context, SocialLoginActivity.class);
        i.setAction(action);
        //i.addFlags(Intent.FLAG_ACTIVITY_SINGLE_TOP);
        if (!(context instanceof Activity)) {
            i.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
        }
        return i;
    }

    public static interface SocialHelper {
        public void login(Activity activity, SocialHelperCallback callback);

        public void onActivityResult(Activity activity, int requestCode, int resultCode, Intent data);

        public void onNewIntent(Activity activity, Intent intent);

        public void clear();

        static interface SocialHelperCallback {
            public void onTokenObtained(String token, String key);

            public void onError();

            public void onCancelled();

            public void onError(int stringId);

            public void onCancelled(int stringId);

            public void setCancelable(boolean value);
        }
    }
}
