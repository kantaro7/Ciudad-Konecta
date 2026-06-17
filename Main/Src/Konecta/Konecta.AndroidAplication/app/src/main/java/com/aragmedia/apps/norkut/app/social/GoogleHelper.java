package com.aragmedia.apps.norkut.app.social;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.os.AsyncTask;
import android.os.Bundle;
import android.util.Log;

import com.aragmedia.apps.norkut.R;
import com.google.android.gms.auth.GoogleAuthUtil;
import com.google.android.gms.auth.UserRecoverableAuthException;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.GooglePlayServicesClient;
import com.google.android.gms.common.Scopes;
import com.google.android.gms.plus.PlusClient;

/**
 * Created by RafaelAgustin on 18-10-2014.
 */
public class GoogleHelper implements SocialLoginActivity.SocialHelper {


    private static final int PLUS_REQUEST_CODE = 0x100;

    private static PlusClient sPlusClient;
    private static PlusCallbacks sPlusCallBacks;
    private static SocialHelperCallback sCallBacks;
    private static Context sContext;
    private static TokenTask sTask;


    @Override
    public void login(Activity activity, SocialHelperCallback callback) {
//        sContext = activity;
//        sCallBacks = callback;
//        if (sTask == null)
//            sTask = new TokenTask();
//        if (sPlusCallBacks == null)
//            sPlusCallBacks = new PlusCallbacks();
//        if (sPlusClient == null)
//            sPlusClient = new PlusClient.Builder(activity, sPlusCallBacks, sPlusCallBacks)
//                    .setActions("http://schemas.google.com/AddActivity", "http://schemas.google.com/BuyActivity")
//                    .build();
//        if (!sPlusClient.isConnected() && !sPlusClient.isConnecting())
//            sPlusClient.connect();
    }

    @Override
    public void onActivityResult(Activity activity, int requestCode, int resultCode, Intent data) {
        if (requestCode == PLUS_REQUEST_CODE) {
            if (resultCode == Activity.RESULT_OK && !sPlusClient.isConnected() && !sPlusClient.isConnecting())
                sPlusClient.connect();
            else if (sPlusClient.isConnected())
                sPlusCallBacks.onConnected(null);
            else
                sCallBacks.onCancelled(R.string.social_login_cancelled);
        }
    }

    @Override
    public void onNewIntent(Activity activity, Intent intent) {

    }

    @Override
    public void clear() {
        if (sPlusClient != null)
            sPlusClient.disconnect();
        sPlusClient = null;
        sCallBacks = null;
        sPlusCallBacks = null;
        sTask = null;
    }


    private class PlusCallbacks implements GooglePlayServicesClient.ConnectionCallbacks, GooglePlayServicesClient.OnConnectionFailedListener {


        private boolean mFlag = true;

        @Override
        public void onConnected(Bundle bundle) {
            sTask.execute();
        }

        @Override
        public void onDisconnected() {
            mFlag = true;
        }

        @Override
        public void onConnectionFailed(ConnectionResult connectionResult) {
            if (connectionResult.hasResolution() && mFlag) {
                mFlag = false;
                try {
                    connectionResult.startResolutionForResult((Activity) sContext, PLUS_REQUEST_CODE);
                } catch (Exception e) {
                    sCallBacks.onError(R.string.social_login_error);
                }
            }
        }
    }

    private class TokenTask extends AsyncTask<Void, UserRecoverableAuthException, String> {


        @Override
        protected String doInBackground(Void... voids) {
            String token = null;
            try {
                token = GoogleAuthUtil.getToken(sContext, sPlusClient.getAccountName(),
                        "oauth2:" + Scopes.PLUS_LOGIN + " "
                                + Scopes.PLUS_ME + " https://www.googleapis.com/auth/plus.profile.emails.read");
            } catch (UserRecoverableAuthException e) {
                this.publishProgress(e);
                token = "";
            } catch (Exception e) {
                Log.i("error", "error");
            }
            return token;
        }

        @Override
        protected void onProgressUpdate(UserRecoverableAuthException... e) {
            final Intent i = e[0].getIntent();
            ((Activity) sContext).startActivityForResult(i, PLUS_REQUEST_CODE);
        }

        @Override
        protected void onPostExecute(String result) {
            if (result == null)
                sCallBacks.onError(R.string.social_login_error);
            else if (result.length() > 0)
                sCallBacks.onTokenObtained(result, null);
        }
    }
}
