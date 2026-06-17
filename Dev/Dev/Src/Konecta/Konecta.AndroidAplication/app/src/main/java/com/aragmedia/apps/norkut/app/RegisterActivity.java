package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.os.AsyncTask;
import android.os.Handler;
import android.os.Looper;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.v4.app.DialogFragment;
import android.support.v7.app.ActionBarActivity;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Patterns;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.HorizontalScrollView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.data.RegisterRequest;
import com.aragmedia.apps.norkut.data.RegisterRequestResponse;

import retrofit.RestAdapter;


public class RegisterActivity extends ActionBarActivity {

    private static final int PASSWORD_MIN_LENGHT = 8;

    private EditText mEmail;
    private EditText mPassword;
    private EditText mPasswordAgain;
    private EditText mName;
    private EditText mLastName;
    private EditText mPhone;
    private EditText mIdNumber;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_register);
        mEmail = (EditText) findViewById(R.id.email);
        mPassword = (EditText) findViewById(R.id.password);
        mPasswordAgain = (EditText) findViewById(R.id.password_again);
        mName = (EditText) findViewById(R.id.name);
        mLastName = (EditText) findViewById(R.id.last_name);
        mPhone = (EditText) findViewById(R.id.phone);
        mIdNumber = (EditText) findViewById(R.id.id);
    }


    @Override
    public void onBackPressed() {
        setResult(RESULT_CANCELED);
        finish();
        //super.onBackPressed();
    }

    public void onOkBtnClick(View view){

        if(TextUtils.isEmpty(mEmail.getText())) {
            mEmail.setError(getString(R.string.register_error_empty_email));
            return;
        }
        if(!Patterns.EMAIL_ADDRESS.matcher(mEmail.getText()).matches()){
            mEmail.setError(getString(R.string.register_error_invalid_email));
            return;
        }
        if(TextUtils.isEmpty(mPassword.getText())){
            mPassword.setError(getString(R.string.register_error_empty_password));
            return;
        }
        if(mPassword.getText().toString().length() < PASSWORD_MIN_LENGHT){
            mPassword.setError(getString(R.string.register_error_invalid_password));
            return;
        }
        if(!TextUtils.equals(mPassword.getText(),mPasswordAgain.getText())){
            mPasswordAgain.setError(getString(R.string.register_error_password_not_match));
            return;
        }
        if(TextUtils.isEmpty(mName.getText())){
            mName.setError(getString(R.string.register_error_empty));
            return;
        }
        if(TextUtils.isEmpty(mLastName.getText())){
            mLastName.setError(getString(R.string.register_error_empty));
            return;
        }
        if(TextUtils.isEmpty(mPhone.getText())){
            mPhone.setError(getString(R.string.register_error_empty));
            return;
        }

        final RegisterRequest request = new RegisterRequest();
        final LoadingDialog dialog = new LoadingDialog();


        request.setEmail(mEmail.getText().toString());
        request.setPassword(mPassword.getText().toString());
        request.setName(mName.getText().toString());
        request.setLastName(mLastName.getText().toString());
        request.setPhone(mPhone.getText().toString());
        request.setId(mIdNumber.getText().toString());
        request.setBirthDate("");


        dialog.setRequest(request);

        dialog.show(getSupportFragmentManager(),"progress");
    }




    public static class LoadingDialog extends DialogFragment{

        private ServiceApi mApi;
        private RegisterRequest mRequest;


        @Override
        public void onCreate(Bundle savedInstanceState) {
            super.onCreate(savedInstanceState);
            setRetainInstance(true);
            setStyle(STYLE_NO_TITLE, R.style.Base_Theme_AppCompat_Dialog);
            mApi = new RestAdapter.Builder().setEndpoint(ServerApiUrl.URL).build().create(ServiceApi.class);
        }

        @Override
        public View onCreateView(LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
            return inflater.inflate(R.layout.fragment_loading,container,false);
        }

        @NonNull
        @Override
        public Dialog onCreateDialog(Bundle savedInstanceState) {
            Dialog dialog =  super.onCreateDialog(savedInstanceState);
            dialog.setCancelable(false);
            dialog.setCanceledOnTouchOutside(false);
            dialog.setOnKeyListener(new DialogInterface.OnKeyListener() {
                @Override
                public boolean onKey(DialogInterface dialogInterface, int i, KeyEvent keyEvent) {
                    return i==KeyEvent.KEYCODE_BACK;
                }
            });
            return dialog;
        }


        public void setRequest(RegisterRequest request){
            mRequest = request;
        }

        @Override
        public void onActivityCreated(Bundle savedInstanceState) {
            super.onActivityCreated(savedInstanceState);
            if(mTask.getStatus() == AsyncTask.Status.PENDING){
                mTask.execute(mRequest);
            }
        }

        @Override
        public void onDestroyView() {
            if (getDialog() != null && getRetainInstance())
                getDialog().setDismissMessage(null);
            super.onDestroyView();
        }


        private AsyncTask<RegisterRequest,Void,RegisterRequestResponse> mTask = new AsyncTask<RegisterRequest, Void, RegisterRequestResponse>() {

            private Handler mHandler = new Handler(Looper.getMainLooper());

            @Override
            protected RegisterRequestResponse doInBackground(RegisterRequest... registerRequests) {
                RegisterRequestResponse response = null;
                try{
                    response = mApi.registerNewUser(registerRequests[0]);
                }catch(Exception e){

                    response = null;
                }
                return response;
            }

            @Override
            protected void onPostExecute(RegisterRequestResponse registerRequestResponse) {
                if(registerRequestResponse!=null &&
                        registerRequestResponse.getResult()
                                .equalsIgnoreCase(RegisterRequestResponse.OK)){
                    final Intent data = new Intent();
                    data.putExtra(LoginActivity.PARAMETER_EMAIL,mRequest.getEmail());
                    data.putExtra(LoginActivity.PARAMETER_PASSWORD,mRequest.getPassword());
                    getActivity().setResult(RESULT_OK,data);
                    getActivity().finish();
                }else{
                    if(registerRequestResponse!=null)
                        Toast.makeText(getActivity(),registerRequestResponse.getResult(),Toast.LENGTH_LONG).show();
                    else
                        Toast.makeText(getActivity(),"Error al conectar con el servidor",Toast.LENGTH_LONG).show();
                }
                if(mHandler != null && mHandler.getLooper() != null && mHandler.getLooper().getThread().isAlive())
                    mHandler.postDelayed(new Runnable() {
                        @Override
                        public void run() {
                            try {
                                dismiss();
                            }catch(Exception e ){}
                        }
                    },500);
                //dismiss();
            }
        };

    }

}
