package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.os.Bundle;
import android.support.v7.app.ActionBarActivity;
import android.text.TextUtils;
import android.util.Log;
import android.util.Patterns;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.DialogFragmentWithBuilder;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.data.RequestRecuperarContrasenia;
import com.aragmedia.apps.norkut.data.ResponseRecuperarContrasenia;


import io.fabric.sdk.android.services.concurrency.AsyncTask;
import retrofit.RestAdapter;

/**
 * Created by Ervin.LaRosa on 29-06-2015.
 */
public class RecoverPasswordActivity extends ActionBarActivity {
    EditText mEmail;
    RestAdapter mAdapter;
    ServiceApi mService;



    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_recoverpass);
        Intent intent = getIntent();
        String getMail = intent.getStringExtra(LoginActivity.PARAMETER_EMAIL);
        mEmail = (EditText)findViewById(R.id.email_recovery_email);
        mAdapter = new RestAdapter.Builder().setLogLevel(RestAdapter.LogLevel.FULL).setEndpoint(ServerApiUrl.URL).build();
        mService = mAdapter.create(ServiceApi.class);

        if (Patterns.EMAIL_ADDRESS.matcher(getMail).matches())
            mEmail.setText(getMail);
    }
    public void onRecoveryEmailPressed(View view){
        switch (view.getId()){
            case R.id.btn_recovery_email:
                if (Patterns.EMAIL_ADDRESS.matcher(mEmail.getText()).matches())
                    new RecoveryPass().execute(mEmail.getText().toString());
                else
                    mEmail.setError(getString(R.string.login_message_invalid_email));
                break;
        }

    }
    private void showMessage(String msg){
        final AlertDialog.Builder dialogBuilder =
                new ExtendedDialogBuilder(this);
        dialogBuilder.setMessage(msg)
                .setTitle(getString(R.string.app_name))
                .setPositiveButton(getString(R.string.ok), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {

                    }
                });
        if(getSupportFragmentManager().findFragmentByTag("question") == null)
            new DialogFragmentWithBuilder(dialogBuilder).show(getSupportFragmentManager(),"question");
    }
    private class RecoveryPass extends AsyncTask<String, Boolean, String>{
        public RecoveryPass() {
            super();
        }

        @Override
        protected void onProgressUpdate(Boolean... values) {
            super.onProgressUpdate(values);
        }

        @Override
        protected String doInBackground(String... strings) {
            String Email = strings[0];
            ResponseRecuperarContrasenia resp;
            try{
                resp = mService.recoverPassword(new RequestRecuperarContrasenia(Email));
                return resp.getResult();
            }catch (Exception ex){
                Log.i("Error", ex.getMessage());
                return null;
            }
        }
        @Override
        protected void onPostExecute(String result) {
            super.onPostExecute(result);
            if (result!=null)
                showMessage(result);
            else
                showMessage("Oups, Ha ocurrido un Error al intentar conectar");
        }
    }
}
