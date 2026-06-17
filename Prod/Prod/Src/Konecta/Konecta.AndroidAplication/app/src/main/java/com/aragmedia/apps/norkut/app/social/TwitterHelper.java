package com.aragmedia.apps.norkut.app.social;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ResolveInfo;
import android.net.Uri;
import android.os.AsyncTask;

import com.aragmedia.apps.norkut.R;

import java.util.List;

import twitter4j.Twitter;
import twitter4j.TwitterFactory;
import twitter4j.auth.AccessToken;
import twitter4j.auth.RequestToken;
import twitter4j.conf.Configuration;
import twitter4j.conf.ConfigurationBuilder;

/**
 * Created by RafaelAgustin on 15-10-2014.
 */
public class TwitterHelper implements SocialLoginActivity.SocialHelper {


    private static final String OAUTH_VERIFIER = "oauth_verifier";

    static Twitter sTwitter;
    static TwitterTask sTask;
    static TwitterAccessTokenTask sTokenTask;
    static RequestToken sRequestToken;
    static SocialHelperCallback sCallback;
    static String sCallbackUrl;

    @Override
    public void login(Activity activity, SocialHelperCallback callback) {
        final String consumerKey = activity.getResources().getString(R.string.twitter_consumer_key);
        final String consumerSecret = activity.getResources().getString(R.string.twitter_consumer_secret);
        sCallback = callback;
        if (sTwitter == null) {
            sTwitter = newTwitterInstance(consumerKey, consumerSecret);
        }
        if (sTask == null)
            sTask = new TwitterTask(activity.getApplicationContext());
        if (sTask.getStatus() == AsyncTask.Status.PENDING) {
            sTask.execute();
        }
    }

    private static String getsCallbackUrl(Context context) {
        if (sCallbackUrl == null)
            sCallbackUrl = context.getResources().getString(R.string.twitter_oauth_scheme) +
                    "://" + context.getResources().getString(R.string.twitter_oauth_host) + "/";
        return sCallbackUrl;
    }

    @Override
    public void onActivityResult(Activity activity, int requestCode, int resultCode, Intent data) {
    }

    @Override
    public void onNewIntent(Activity activity, Intent intent) {
        final String callbackUrl = getsCallbackUrl(activity);
        final Uri uri = intent.getData();
        if (uri != null && uri.toString().startsWith(callbackUrl)) {
            final String verifier = uri.getQueryParameter(OAUTH_VERIFIER);
            if (sTokenTask == null)
                sTokenTask = new TwitterAccessTokenTask();
            if (sTokenTask.getStatus() == AsyncTask.Status.PENDING)
                sTokenTask.execute(verifier);
        }
    }

    @Override
    public void clear() {
        sTwitter = null;
        sCallback = null;
        sTokenTask = null;
        sTask = null;
        sRequestToken = null;
        sCallbackUrl = null;
    }

    private static Twitter newTwitterInstance(String consumerKey, String consumerSecret) {
        final ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.setOAuthConsumerKey(consumerKey);
        configurationBuilder.setOAuthConsumerSecret(consumerSecret);
        final Configuration configuration = configurationBuilder.build();
        final TwitterFactory twitterFactory = new TwitterFactory(configuration);
        return twitterFactory.getInstance();

    }

    class TwitterTask extends AsyncTask<Void, Boolean, String> {
        private Context mContext;

        public TwitterTask(Context context) {
            super();
            mContext = context;
        }

        @Override
        protected String doInBackground(Void... params) {
            try {
                sRequestToken = sTwitter.getOAuthRequestToken(getsCallbackUrl(mContext));
            } catch (Exception e) {
            }
            if (sRequestToken == null)
                return null;
            return sRequestToken.getAuthenticationURL();
        }

        @Override
        protected void onProgressUpdate(Boolean... value) {
            sCallback.setCancelable(value[0]);
        }

        @Override
        protected void onPostExecute(String string) {
            if (string == null)
                return;
            final Intent intent = new Intent(Intent.ACTION_VIEW, Uri.parse(string));
            final List<ResolveInfo> apps = mContext.getPackageManager().queryIntentActivities(intent, 0);
            if (apps.size() > 0) {
                intent.setPackage(apps.get(0).activityInfo.packageName);
                intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                mContext.startActivity(intent);
                sCallback.setCancelable(true);
            } else {
                sCallback.onError(R.string.social_login_not_browser_error);
            }
        }

    }

    class TwitterAccessTokenTask extends AsyncTask<String, Void, AccessToken> {

        @Override
        protected AccessToken doInBackground(String... aut) {
            AccessToken token = null;
            try {
                token = sTwitter.getOAuthAccessToken(sRequestToken, aut[0]);
            } catch (Exception e) {
            }
            return token;
        }

        @Override
        protected void onPostExecute(AccessToken result) {
            if (result != null)
                sCallback.onTokenObtained(result.getToken(), result.getTokenSecret());
            else
                sCallback.onError(R.string.social_login_error);
        }
    }
}
