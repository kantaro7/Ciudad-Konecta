package com.aragmedia.apps.norkut.app.social;

import android.app.Activity;
import android.content.Intent;
/*
import com.aragmedia.apps.norkut.R;
import com.facebook.Request;
import com.facebook.Response;
import com.facebook.Session;
import com.facebook.SessionState;
*/
import java.util.Arrays;

/**
 * Created by RafaelAgustin on 15-10-2014.
 */
public class FacebookHelper implements SocialLoginActivity.SocialHelper {


    public static final String PERMISSION_PUBLIC_PROFILE = "public_profile";
    public static final String PERMISSION_EMAIL = "email";
    public static final String PERMISSION_USER_FRIENDS = "user_friends";

    @Override
    public void login(final Activity activity, final SocialHelperCallback callback) {
   /*     final Session activeSession = Session.openActiveSessionFromCache(activity);
        final Session.StatusCallback fbCallback = new Session.StatusCallback() {
            @Override
            public void call(Session session, SessionState state, Exception exception) {
                if (session.isOpened()) {
                    callback.onTokenObtained(session.getAccessToken(), null);
                    Session.setActiveSession(session);
                }
                if (state == SessionState.CLOSED_LOGIN_FAILED) {
                    callback.onCancelled(R.string.social_login_cancelled);
                }
            }
        };
        if (activeSession != null) {
            final Request request = new Request(activeSession, "me/permissions");
            request.setCallback(new Request.Callback() {
                @Override
                public void onCompleted(Response response) {
                    if (response.getError() != null) {
                        if (response.getError().getErrorCode() == 190) {
                            Session.openActiveSession(activity, true, Arrays.asList(PERMISSION_PUBLIC_PROFILE, PERMISSION_EMAIL, PERMISSION_USER_FRIENDS), fbCallback);
                        } else {
                            callback.onError(R.string.social_login_error);
                        }
                    }else{
                        callback.onTokenObtained(activeSession.getAccessToken(), null);
                    }
                }
            });
            request.executeAsync();
        } else {
            Session.openActiveSession(activity, true, Arrays.asList(PERMISSION_PUBLIC_PROFILE, PERMISSION_EMAIL, PERMISSION_USER_FRIENDS), fbCallback);
        }*/
    }

    @Override
    public void onActivityResult(Activity activity, int requestCode, int resultCode, Intent data) {
        //Session.getActiveSession().onActivityResult(activity, requestCode, resultCode, data);
    }

    @Override
    public void onNewIntent(Activity activity, Intent intent) {

    }

    @Override
    public void clear() {

    }
}
