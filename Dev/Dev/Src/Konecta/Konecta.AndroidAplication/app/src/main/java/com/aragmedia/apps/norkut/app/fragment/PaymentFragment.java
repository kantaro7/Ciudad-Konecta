package com.aragmedia.apps.norkut.app.fragment;

import android.app.Dialog;
import android.app.DialogFragment;
import android.app.Fragment;
import android.graphics.Bitmap;
import android.net.Uri;
import android.os.AsyncTask;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.RequestKonectadoToken;
import com.aragmedia.apps.norkut.data.ResponseFinalizarCompra;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.Date;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 11-04-2016. to ciudadKonecta-Norkut
 */
public class PaymentFragment extends Fragment implements View.OnClickListener {
    private String URLReturn = "http://www.getBeneficioKonectado.com";
    public static final int EN_PROCESO = 0;
    public static final int TERMINADA = 1;
    public static final int CANCELADA = 2;
    //private String URLReturn = "http://www.google.com";
    public int STATUS_TRANSATION = 0;
    WebView mWebView;
    Dialog mLoadingDialog;
    View mButtonContainer;
    TextView mTvRestart;
    public static PaymentFragment newInstance(String pToken, long pCodUsuario, boolean isFromBuyCar){
        PaymentFragment fragment = new PaymentFragment();
        Bundle mBundle = new Bundle();
        mBundle.putString("Token", pToken);
        mBundle.putLong("CodigoUsuario", pCodUsuario);
        mBundle.putBoolean("FromBuyCar", isFromBuyCar);
        fragment.setArguments(mBundle);

        return fragment;
    }
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_payment, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        mWebView = (WebView) view.findViewById(R.id.payment_webview);
        mButtonContainer = view.findViewById(R.id.button_container);
        mTvRestart = (TextView) view.findViewById(R.id.payment_tv_restart);
        mLoadingDialog = ExtendedDialogBuilder.IniciaticeLoadingDialog(getActivity());
        view.findViewById(R.id.btn_payment_finish).setOnClickListener(this);
        mTvRestart.setOnClickListener(this);
        //mWebView.loadUrl(getArguments().getString("Html"));
        new task(getArguments().getString("Token")).execute();
        /*String UrlParams = getArguments().getString("Token") + ("&Monto=".concat(String.valueOf(getArguments().getLong("Monto", 0)))
                +("&Url="+URLReturn.concat(String.valueOf(getArguments().getLong("CodigoUsuario")))));*/
        //String UrlParams = getArguments().getString("Token") + ("&monto=".concat(String.valueOf(getArguments().getFloat("Monto", 0)))
        //        +("&RedirectUrl="+URLReturn));
        //setStatusTransaccion(EN_PROCESO);
       /* String UrlPayment = String.format(getString(R.string.urlPayment),UrlParams);
        mWebView.getSettings().setJavaScriptEnabled(true);
        mWebView.getSettings().setUseWideViewPort(true);
        mWebView.loadUrl(UrlPayment);
        //URLCHIMBA = URLCHIMBA.replace("\\n", "").replace("\\r", "");
        //mWebView.loadData(URLCHIMBA, "text/html", "UTF-8");
        mWebView.setWebViewClient(new MyWebViewClient());

        AlertDialog mdialog = new AlertDialog.Builder(getActivity()).setTitle("Mensaje de Desarrollo").setMessage("Por favor conectate a un wifi con internet")
                .setPositiveButton("Aceptar", new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialogInterface, int i) {
                        Terminardialogo();
                        dialogInterface.dismiss();
                    }
                })
                .create();
        mdialog.show();*/
    }

    @Override
    public void onClick(View view) {
        switch (view.getId()){
            case R.id.btn_payment_finish:
                DialogFragment mFragment = RecentBuyDialogFragment.newInstance(getArguments().getString("Token"));
                mFragment.show(getFragmentManager(), "recentBuy");
                break;
            case R.id.payment_tv_restart:
                Toast.makeText(getActivity(), "Reintentando", Toast.LENGTH_SHORT).show();
                mTvRestart.setVisibility(View.GONE);
                new task(getArguments().getString("Token")).execute();
                break;
        }
    }

    private class MyWebViewClient extends WebViewClient{
        @Override
        public boolean shouldOverrideUrlLoading(WebView view, String url) {
            if (Uri.parse(url).getHost().toLowerCase().contains(URLReturn.toLowerCase())||url.toLowerCase().contains(URLReturn.toLowerCase())){
                mLoadingDialog.show();
                new task(getArguments().getString("Token")).execute();
                //Toast.makeText(getActivity(), "Transaccion Completada", Toast.LENGTH_SHORT).show();
                return true;
            }
            return super.shouldOverrideUrlLoading(view, url);
        }

        @Override
        public void onPageStarted(WebView view, String url, Bitmap favicon) {
            view.getSettings().setJavaScriptEnabled(true);
            super.onPageStarted(view, url, favicon);
        }

        public MyWebViewClient() {
            super();
        }
    }

    private class task extends AsyncTask<Void, Boolean, String>{
        protected ServiceApi mService;
        protected String mToken;
        protected Dialog mLoadingDialog;
        public task(String pTokenCompra) {
            this.mToken = pTokenCompra;
        }

        @Override
        protected void onProgressUpdate(Boolean... values) {
            super.onProgressUpdate(values);
            if (values[0])
                mLoadingDialog.show();
            else
                if (mLoadingDialog.isShowing())
                    mLoadingDialog.hide();
        }

        @Override
        protected void onPreExecute() {
            super.onPreExecute();
            mLoadingDialog = ExtendedDialogBuilder.IniciaticeLoadingDialog(getActivity());
            Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
            mService  = new RestAdapter.Builder()
                    .setLogLevel(RestAdapter.LogLevel.FULL)
                    .setEndpoint(ServerApiUrl.URL)
                    .setConverter(new GsonConverter(gson))
                    .build()
                    .create(ServiceApi.class);
        }

        @Override
        protected String doInBackground(Void... voids) {
            publishProgress(true);
            try{
                ResponseFinalizarCompra response = mService.FinishBuy(new RequestKonectadoToken(mToken, Usuario.getUserFromDefault().getCodigo()));
                if (response != null) {
                    publishProgress(false);
                    return response.getmResult();
                }
            }catch (Exception ex){
                publishProgress(false);
                return null;
            }
            publishProgress(false);
            return null;
        }

        @Override
        protected void onPostExecute(String s) {
            super.onPostExecute(s);
            mLoadingDialog.hide();
            if (s == null) {
                Toast.makeText(getActivity(), "Error al conectar con el servicio", Toast.LENGTH_LONG).show();
                mTvRestart.setVisibility(View.VISIBLE);
                mWebView.setVisibility(View.GONE);
            }else if (s.contains("Error:")) {
                mTvRestart.setVisibility(View.VISIBLE);
                mWebView.setVisibility(View.GONE);
                Toast.makeText(getActivity(), s, Toast.LENGTH_LONG).show();
                setStatusTransaccion(CANCELADA);
            }else if (s.contains("Fallido:")){
                DialogFragment fragment = ErrorFragment.newInstance("Ups, Error al realizar el pago, mensaje de error:", s);
                fragment.show(getFragmentManager(), "errordialog");
                setStatusTransaccion(CANCELADA);
                getActivity().onBackPressed();
            }else{
                NavigateWebView("Transaccion Exitosa", s);
                mWebView.setVisibility(View.VISIBLE);
                if (getArguments().getBoolean("FromBuyCar", false)) PaymentOperationsHelper.saveBuyCarState(0);
                mButtonContainer.setVisibility(View.VISIBLE);
                setStatusTransaccion(TERMINADA);
            }
        }
        private void NavigateWebView(String pStatus, String s){
            String voucher = "<p><strong>"+pStatus+"</strong></br><p>";
            voucher += s.replace("\n", "").replace("\r", "").replace("&lt;", "<").replace("&gt;", ">").replace("&quot;",""+'"');

            mWebView.loadData(voucher, "text/html", "UTF-8");
            Log.d("LOCURA", voucher);
        }

    }
    public void setStatusTransaccion(int Status){
        STATUS_TRANSATION = Status;
    }
    public int getStatusTransaccion(){
        return STATUS_TRANSATION;
    }
}
