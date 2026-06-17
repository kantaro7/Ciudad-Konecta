package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.Dialog;
import android.app.Fragment;
import android.content.Context;
import android.os.AsyncTask;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.text.TextUtils;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.SaleActivity;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.RequestMakePay;
import com.aragmedia.apps.norkut.data.ResponseMakePay;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonSyntaxException;
import com.squareup.okhttp.OkHttpClient;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.UnsupportedEncodingException;
import java.lang.reflect.Type;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.concurrent.TimeUnit;

import retrofit.RestAdapter;
import retrofit.client.OkClient;
import retrofit.converter.ConversionException;
import retrofit.converter.Converter;
import retrofit.converter.GsonConverter;
import retrofit.mime.TypedInput;
import retrofit.mime.TypedOutput;

/**
 * Created by Ervin.LaRosa on 08-06-2016. to CiudadKonecta-Norkut
 */
public class PaymentpageFragment extends Fragment {
    EditText etMonto, etNumeroTarjeta, etCodigo, etNombre, etCed;
    Spinner spMonth, spYear;
    TextView tvFechaInvalida;
    Button btPagar;
    Dialog mLoadingDialog;
    private Calendar mCalendar;
    private PaymentPageCallBack mCallback;

    public static PaymentpageFragment newInstance(String pToken, float pMonto, boolean isFromBuyCar){
        PaymentpageFragment fragment = new PaymentpageFragment();
        Bundle mbundle = new Bundle();
        mbundle.putString("inputtoken", pToken);
        mbundle.putFloat("inputmonto",pMonto);
        mbundle.putBoolean("FromBuyCar", isFromBuyCar);
        fragment.setArguments(mbundle);
        return fragment;
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_paymentpage, container, false);
    }

    @Override
    public void onAttach(Activity activty) {
        super.onAttach(activty);
        try{
            mCallback = (PaymentPageCallBack) activty;
        }catch (ClassCastException ex){
            throw new ClassCastException("El Activity no esta heredando el callback");
        }
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        etMonto = (EditText) view.findViewById(R.id.instapago_monto_et);
        etNumeroTarjeta = (EditText) view.findViewById(R.id.instapago_numerotarjeta_et);
        spMonth = (Spinner) view.findViewById(R.id.instapago_vencimiento_month_sp);
        spYear = (Spinner) view.findViewById(R.id.instapago_vencimiento_year_sp);
        etCodigo = (EditText) view.findViewById(R.id.instapago_codigoseguridad_et);
        etNombre = (EditText) view.findViewById(R.id.instapago_name_et);
        etCed = (EditText) view.findViewById(R.id.instapago_ced_et);
        tvFechaInvalida = (TextView) view.findViewById(R.id.instapago_fecha_invalida);
        mCalendar = Calendar.getInstance();
        mLoadingDialog = ExtendedDialogBuilder.IniciaticeLoadingDialog(getActivity());
        etMonto.setText(String.valueOf(getArguments().getFloat("inputmonto")));
        btPagar = (Button) view.findViewById(R.id.instapago_procesar_bt);
        ArrayAdapter MonthAdapter = new ArrayAdapter<String>(getActivity(), R.layout.payment_textview, prepareMonths());
        MonthAdapter.setDropDownViewResource(android.R.layout.simple_list_item_1);
        spMonth.setAdapter(MonthAdapter);
        ArrayAdapter YearAdapter = new ArrayAdapter<String>(getActivity(), R.layout.payment_textview, prepareYears(mCalendar.get(Calendar.YEAR)));
        YearAdapter.setDropDownViewResource(android.R.layout.simple_list_item_1);
        spYear.setAdapter(YearAdapter);
        btPagar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if (attempToBuy()){
                    new paymentTask(new RequestMakePay(getArguments().getString("inputtoken"),
                            spMonth.getSelectedItem().toString() + "/" + spYear.getSelectedItem().toString(),
                            etCed.getText().toString(),
                            etMonto.getText().toString(),
                            etNumeroTarjeta.getText().toString(),
                            etNombre.getText().toString(),
                            etCodigo.getText().toString())).execute();
                }
            }
        });
        AdapterView.OnItemSelectedListener changeListener = new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                //Toast.makeText(getActivity(), spMonth.getSelectedItem().toString() + "/" + spYear.getSelectedItem().toString(), Toast.LENGTH_SHORT).show();
                if (spYear.getSelectedItem().toString().equals(String.valueOf(mCalendar.get(Calendar.YEAR))) && Integer.valueOf(spMonth.getSelectedItem().toString()) < (mCalendar.get(Calendar.MONTH) +1))
                    tvFechaInvalida.setVisibility(View.VISIBLE);
                else{
                    tvFechaInvalida.setVisibility(View.GONE);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        };
        spYear.setOnItemSelectedListener(changeListener);
        spMonth.setOnItemSelectedListener(changeListener);
    }

    private boolean attempToBuy() {
        boolean valid = true;
        if (TextUtils.isEmpty(etNumeroTarjeta.getText()) || etNumeroTarjeta.getText().length() < 15){
            etNumeroTarjeta.setError(getString(R.string.invalid_cardnumber));
            valid = false;
        }
        if (TextUtils.isEmpty(etCodigo.getText()) || etCodigo.getText().length() < 3){
            etCodigo.setError(getString(R.string.invalid_CVV));
            valid = false;
        }
        if (TextUtils.isEmpty(etNombre.getText()) || etNombre.getText().length() < 3){
            etNombre.setError(getString(R.string.invalid_carduser));
            valid = false;
        }
        if (TextUtils.isEmpty(etCed.getText()) || etCed.getText().length() < 6) {
            etCed.setError(getString(R.string.invalid_cid));
            valid = false;
        }
        if (spYear.getSelectedItem().toString().equals(String.valueOf(mCalendar.get(Calendar.YEAR))) && Integer.valueOf(spMonth.getSelectedItem().toString()) < (mCalendar.get(Calendar.MONTH)+1)) {
            valid = false;
        }
        return valid;
    }

    protected String[] prepareMonths(){
        return new String[]{
                "01", "02", "03",
                "04", "05", "06",
                "07", "08", "09",
                "10", "11", "12"
        };
    }
    protected String[] prepareYears(int pActualYear){
        if (pActualYear < 2016)
            pActualYear = 2016;

        List<String> mList = new ArrayList<>();
        for (int i = pActualYear; i < pActualYear + 101; i++){
            mList.add(String.valueOf(i));
        }
        Object[] objetos = mList.toArray();
        if (objetos.length > 0){
            String[] Years = new String[objetos.length];
            for (int o = 0; o < objetos.length; o++){
                Years[o] = String.valueOf(objetos[o]);
            }
            return Years;
        }
        return null;
    }
    private class paymentTask extends AsyncTask<Void, Boolean, Boolean> {
        protected ServiceApi mPaymentService;
        private RestAdapter mRest;
        private RequestMakePay _makepay;

        public paymentTask(RequestMakePay makePay) {
            final Gson gson = new GsonBuilder().registerTypeAdapter(Date.class,
                    new DateJSonDeserializer()).create();
            OkHttpClient httpClient = new OkHttpClient();
            httpClient.setConnectTimeout(90, TimeUnit.SECONDS);
            httpClient.setReadTimeout(90, TimeUnit.SECONDS);
            mRest = new RestAdapter.Builder()
                    .setLogLevel(RestAdapter.LogLevel.FULL)
                    .setEndpoint("https://pg.norkut.com.ve/calidad/payment")
                    .setClient(new OkClient(httpClient))
                    .setConverter(new Converter() {
                        @Override
                        public Object fromBody(TypedInput body, Type type) throws ConversionException {
                            try {
                                return getStringFromInputStream(body.in());
                            }catch (IOException ex){
                                return null;
                            }
                        }
                        @Override
                        public TypedOutput toBody(Object object) {
                            return new GsonConverter(gson).toBody(object);
                        }
                    })
                    .build();
            mPaymentService = mRest.create(ServiceApi.class);
            _makepay = makePay;
        }

        @Override
        protected void onProgressUpdate(Boolean... booleans) {
            if (booleans[0])
                mLoadingDialog.show();
            else if (mLoadingDialog.isShowing())
                mLoadingDialog.hide();
            super.onProgressUpdate(booleans);
        }

        @Override
        protected Boolean doInBackground(Void... params) {
            try {
                publishProgress(true);
                String mResult = mPaymentService.makePay(_makepay);
                Log.v("PaymentFragment", mResult);
                publishProgress(false);
                return (mResult != null && mResult.contains("Exito:"));
            } catch (Exception ex) {
                publishProgress(false);
                Log.v("PaymentFragment", ex.getMessage());
                return null;
            }
        }

        @Override
        protected void onPostExecute(Boolean aBoolean) {
            super.onPostExecute(aBoolean);
            if (aBoolean == null)
                Toast.makeText(getActivity(), "Error de Conexión, por favor reintentar", Toast.LENGTH_SHORT).show();
            else {
                if (aBoolean)
                    PaymentOperationsHelper.finishLastToken();
                mCallback.finishBuy(getArguments().getString("inputtoken"), getArguments().getBoolean("FromBuyCar"));
            }
        }
        public String getStringFromInputStream(InputStream is) {

            BufferedReader br = null;
            StringBuilder sb = new StringBuilder();

            String line;
            try {

                br = new BufferedReader(new InputStreamReader(is));
                while ((line = br.readLine()) != null) {
                    sb.append(line);
                }

            } catch (IOException e) {
                e.printStackTrace();
            }

            return sb.toString();

        }
    }
    public interface PaymentPageCallBack{
        void finishBuy(String pToken, boolean isFromBuyCar);
    }
}
