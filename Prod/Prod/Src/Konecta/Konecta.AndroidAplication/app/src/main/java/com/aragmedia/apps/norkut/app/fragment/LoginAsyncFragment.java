package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.v4.app.Fragment;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.data.LoginResponse;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.annotations.SerializedName;

import retrofit.RestAdapter;
import retrofit.RetrofitError;

public class LoginAsyncFragment extends Fragment {


    public static final String LOGIN_DATA="DATA";

    private RestAdapter mAdapter;
    private ServiceApi mService;
    private LoginCallbacks mCallbacks;
    private Task mTask;
    private boolean mError=false;

    @Override
    public void onCreate(Bundle savedInstanceState){
        super.onCreate(savedInstanceState);
        setRetainInstance(true);
    }

    @Override
    public void onAttach(Activity activity){
        super.onAttach(activity);
        mCallbacks=(LoginCallbacks) activity;
        mAdapter = new RestAdapter.Builder().setLogLevel(RestAdapter.LogLevel.FULL).setEndpoint(ServerApiUrl.URL).build();
        mService = mAdapter.create(ServiceApi.class);
        LoginData data=getArguments().getParcelable(LOGIN_DATA);
        data.mSocialKey="";
        data.mOauthToken="";
        data.mSocialId = 0;
        if(mTask==null || mError) {
            mTask = new Task();
            mTask.execute(data);
        }else{
            if(mTask.getStatus()== AsyncTask.Status.FINISHED){
                mCallbacks.onLoginComplete(mTask.mResult);
            }
        }
    }

    @Override
    public void onDetach(){
        super.onDetach();
        mCallbacks=null;
    }

    private class Task extends AsyncTask<LoginData,Void,Usuario>{

        private Usuario mResult = null;
        private RetrofitError mLastError = null;

        @Override
        protected Usuario doInBackground(LoginData... data) {
            final LoginData userData = data[0];
            Usuario user = null;
            try {
                String s = new Gson().toJson(userData);
                LoginResponse response = mService.login(userData);
                user = response.user;
            } catch (RetrofitError error) {
                mLastError=error;
            }
            return user;
        }


        @Override
        protected void onPostExecute(Usuario user) {
           try {
               if (mCallbacks != null) {
                   if (user != null && user.getUserName() != null) {
                       mResult = user;
                       mCallbacks.onLoginComplete(user);
                   } else {
                       mCallbacks.onLoginFail(mLastError);
                   }
               }
           }catch(Exception e){}
        }

    }

    public static interface LoginCallbacks{
        void onLoginComplete(Usuario user);
        void onLoginFail(Exception e);
    }



public static class LoginData  implements Parcelable {
    @SerializedName(value = "Email")
    public String mEmail;

    @SerializedName(value = "Contrasenia")
    public String mPassword;

    @SerializedName(value = "pTokenOauth")
    public String mOauthToken;

    @SerializedName("pIdSocial")
    public int mSocialId;

    @SerializedName("pKey")
    public String mSocialKey;

    public LoginData(String email, String password,String oauthToken,int socialId,String socialKey) {
        mEmail = email;
        mPassword = password;
        mOauthToken = oauthToken;
        mSocialId = socialId;
        mSocialKey = socialKey;
    }


    public LoginData(Parcel in){
        this(in.readString(),in.readString(),in.readString(),in.readInt(),in.readString());
    }

    @Override
    public int describeContents() {
        return 0;
    }

    @Override
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeString(mEmail);
        parcel.writeString(mPassword);
        parcel.writeString(mOauthToken);
        parcel.writeInt(mSocialId);
        parcel.writeString(mSocialKey);
    }

    public static final Creator<LoginData> CREATOR=new Creator<LoginData>() {
        @Override
        public LoginData createFromParcel(Parcel parcel) {
            return new LoginData(parcel);
        }

        @Override
        public LoginData[] newArray(int i) {
            return new LoginData[i];
        }
    };


    public String getEmail() {
        return mEmail;
    }

    public void setEmail(String email) {
        this.mEmail = email;
    }

    public String getPassword() {
        return mPassword;
    }

    public void setPassword(String password) {
        this.mPassword = password;
    }

    public String getOauthToken() {
        return mOauthToken;
    }

    public void setOauthToken(String oauthToken) {
        this.mOauthToken = oauthToken;
    }

    public int getSocialId() {
        return mSocialId;
    }

    public void setSocialId(int socialId) {
        this.mSocialId = socialId;
    }

    public String getSocialKey() {
        return mSocialKey;
    }

    public void setSocialKey(String socialKey) {
        this.mSocialKey = socialKey;
    }
}
}