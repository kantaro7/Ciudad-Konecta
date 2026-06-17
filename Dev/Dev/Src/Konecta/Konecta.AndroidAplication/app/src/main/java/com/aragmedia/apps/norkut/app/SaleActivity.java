package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.app.Dialog;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.content.DialogInterface;
import android.graphics.Color;
import android.graphics.drawable.ColorDrawable;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.support.v7.widget.Toolbar;
import android.view.LayoutInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.Window;
import android.widget.ImageView;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.AttempToBuyAdapter;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.app.content.ServerOperationsHelper;
import com.aragmedia.apps.norkut.app.fragment.BuyCarFragment;
import com.aragmedia.apps.norkut.app.fragment.BuyInfoFragment;
import com.aragmedia.apps.norkut.app.fragment.MakeBuyFragment;
import com.aragmedia.apps.norkut.app.fragment.PaymentFragment;
import com.aragmedia.apps.norkut.app.fragment.PaymentpageFragment;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.Contenido;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.aragmedia.apps.norkut.data.MedioDifusion;
import com.aragmedia.apps.norkut.data.RequestComprarBeneficio;
import com.aragmedia.apps.norkut.data.RequestKonectadoToken;
import com.aragmedia.apps.norkut.data.RequestReComprarBeneficios;
import com.aragmedia.apps.norkut.data.ResponseCancelarCompra;
import com.aragmedia.apps.norkut.data.ResponseComprarBeneficio;
import com.aragmedia.apps.norkut.data.ResponseReComprarBeneficio;
import com.aragmedia.apps.norkut.data.TipoBeneficio;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.squareup.okhttp.OkHttpClient;
import com.squareup.picasso.Picasso;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;
import java.util.TimeZone;
import java.util.Timer;
import java.util.TimerTask;
import java.util.concurrent.TimeUnit;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class SaleActivity extends ActionBarActivity implements MakeBuyFragment.BuyCallbacks, BuyCarFragment.BuyCardFragmentCallBack, PaymentpageFragment.PaymentPageCallBack{
    private ImageView mImagen;
    private Compra mCompra;
    private Calendar mCalendar;
    private Usuario mUser;
    private View mHeader;
    private SimpleDateFormat DayFormat, HourFormat;
    private TimerTask mBuyTimerTask;
    private Timer mBuyTimer;
    private long mBuyRemainTime, mBuyStartTime, mBuyTime;

    final Handler handler = new Handler();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_sale);

        mImagen = (ImageView) findViewById(R.id.iconx);
        Toolbar mToolbar = (Toolbar)findViewById(R.id.toolbar);
        mCalendar = Calendar.getInstance();
        mHeader = findViewById(R.id.cardinfo_header);
        mUser = Usuario.getUserFromDefault();
        DayFormat = new SimpleDateFormat("dd-MM-yyyy", Locale.US);
        HourFormat = new SimpleDateFormat("hh:mm a", Locale.US);

        DayFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        HourFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        setSupportActionBar(mToolbar);
        getSupportActionBar().setDisplayHomeAsUpEnabled(true);
        getSupportActionBar().setDisplayShowHomeEnabled(true);
        getSupportActionBar().setDisplayShowTitleEnabled(true);
        getSupportActionBar().setTitle("Preferencias de Compra");
        if (getIntent().getBooleanExtra("BuyInfo", false)) {
            mCompra = getIntent().getParcelableExtra("MyBuyData");
            ChangeHeaderInfo(mCompra);
            Fragment makeBuyFragment = BuyInfoFragment.newInstance(mCompra);
            getFragmentManager().beginTransaction().add(R.id.sale_container, makeBuyFragment, "buyInfo").commit();
        } else if (getIntent().getLongExtra("CODIGO", 0) == 0){
            OpenBuyCarFragment(BuyCarFragment.newInstance(getIntent().getBooleanExtra("isToBackUp", false)), true);
        } else {
            mCompra = new Compra(new Beneficio(getIntent().getLongExtra("CODIGO", 0),
                    "",
                    getIntent().getStringExtra("NOMBRE"),
                    0,
                    new MedioDifusion(getIntent().getLongExtra("CODIGO", 0),
                            "",
                            new Contenido(getIntent().getLongExtra("CODIGO", 0),
                                    "",
                                    getIntent().getStringExtra("IMAGEN"))),
                    true));
            mCompra.mBeneficio.setFechaInicio(new Date(getIntent().getLongExtra("FECHAINICIO", 0)));
            mCompra.mBeneficio.setmFechaEvento(new Date(getIntent().getLongExtra("FECHAEVENTO", 0)));
            mCompra.mBeneficio.setTipoBeneficio(new TipoBeneficio(getIntent().getLongExtra("TIPO", 0), ""));
            OpenMakeBuyFragment(mCompra, MakeBuyFragment.newInstance(mCompra.mBeneficio.getCodigo(), mCompra.mBeneficio.getTipoBeneficio().getCodigo()), true);
        }

    }

    @Override
    protected void onDestroy() {
        super.onDestroy();
        stopBuyTimer();
    }

    @Override
    public void onBackPressed() {
        final Fragment fragment = getFragmentManager().findFragmentByTag("payment");
        if (fragment != null) {
                showAlert(getString(R.string.attetion), getString(R.string.cancel_buy), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        stopBuyTimer();
                        new CancelBuyTask(PaymentOperationsHelper.getLastToken()).execute();
                        getFragmentManager().beginTransaction().remove(fragment).commit();
                        if (getFragmentManager().findFragmentByTag("cardBuy") == null){
                            getSupportActionBar().setTitle("Preferencias de Compra");
                            getSupportActionBar().setSubtitle("");
                            mHeader.setVisibility(View.VISIBLE);
                        }else{
                            getSupportActionBar().setTitle(mUser.getDecoredName());
                            getSupportActionBar().setSubtitle(getString(R.string.carbuy_title));
                        }

                    }
                });

        }else if (getFragmentManager().findFragmentByTag("voucherPage") != null) {
            if (((PaymentFragment) getFragmentManager().findFragmentByTag("voucherPage")).getStatusTransaccion() != PaymentFragment.CANCELADA)
                showAlert(getString(R.string.attetion), getString(R.string.recoment_finish_buy), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        finish();
                    }
                });
            else{
                getFragmentManager().beginTransaction().remove(getFragmentManager().findFragmentByTag("voucherPage")).commit();
                if (getFragmentManager().findFragmentByTag("cardBuy") == null)
                    mHeader.setVisibility(View.VISIBLE);
            }
        }else if (getFragmentManager().findFragmentByTag("cardBuy")==null){
            if (getFragmentManager().findFragmentByTag("buyInfo")!=null){
                finish();
                return;
            }
            if (getFragmentManager().findFragmentByTag("makebuy") != null){
                if (!((MakeBuyFragment)getFragmentManager().findFragmentByTag("makebuy")).isEditMode()) {
                    finish();
                    return;
                }
            }
            OpenBuyCarFragment(BuyCarFragment.newInstance(false), false);
        }else{
            super.onBackPressed();
        }
    }

    private void showAlert(String Title, String subTitle, DialogInterface.OnClickListener onclick) {
        new AlertDialog.Builder(this).setTitle(Title).setMessage(subTitle)
                .setPositiveButton(getString(R.string.ok), onclick)
                .setNegativeButton(getString(R.string.cancel), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        dialog.dismiss();
                    }
                }).create().show();
    }
    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        switch (item.getItemId()){
            case android.R.id.home:
                onBackPressed();
                break;
        }
        return true;
    }
    @Override
    public void onBuyBenefit(InformacionVenta mVenta){
        mCompra.SubCompra(mVenta);
        ArrayList<Compra> lCompra = new ArrayList<>();
        lCompra.add(mCompra);
        PaymentOperationsHelper.backUpBuy(lCompra);
        ConfirmBuy(lCompra, false, false).show();
    }
    @Override
    public void onBuyBenefits(ArrayList<Compra> pListCompra){
        PaymentOperationsHelper.backUpBuy(pListCompra);
        ConfirmBuy(pListCompra, false, true).show();
    }
    @Override
    public void onReBuyBenefits(ArrayList<Compra> pListCompra){
        PaymentOperationsHelper.backUpBuy(pListCompra);
        ConfirmBuy(pListCompra, true, false).show();
    }
    @Override
    public void onAddToCar(InformacionVenta mVenta) {
        mCompra.SubCompra(mVenta);
        ServerOperationsHelper.addToBuyCar(this, mVenta);
    }
    public void AddedToCar(){
        Fragment cardBuyFragment = getFragmentManager().findFragmentByTag("cardBuy");
        if (cardBuyFragment == null){
            OpenBuyCarFragment(BuyCarFragment.newInstance(false), false);
        }
    }
    @Override
    public void onEditedProduct (InformacionVenta pVenta){
        Fragment fragment = getFragmentManager().findFragmentByTag("makebuy");
        if (fragment != null){
            OpenBuyCarFragment(BuyCarFragment.newInstance(pVenta),false);
        }
    }
    private void OpenPaymentFragment(String pToken, ArrayList<InformacionVenta> pList, boolean fromBuyCar){
        Fragment paymentFragment = getFragmentManager().findFragmentByTag("payment");
        if (paymentFragment == null){
            mHeader.setVisibility(View.GONE);
            getSupportActionBar().setTitle("Realizando Pago");
            //paymentFragment = PaymentFragment.newInstance(pToken, CalculateTotalCarPrice(pList), mUser.getCodigo(), fromBuyCar);
            paymentFragment = PaymentpageFragment.newInstance(pToken, CalculateTotalCarPrice(pList), fromBuyCar);
            getFragmentManager().beginTransaction().add(R.id.sale_container, paymentFragment, "payment").commit();
            startBuyTimer();
        }
    }
    private void OpenBuyCarFragment(BuyCarFragment fragment, boolean firstFragment){
        getSupportActionBar().setTitle(mUser.getDecoredName());
        getSupportActionBar().setSubtitle(getString(R.string.carbuy_title));
        mHeader.setVisibility(View.GONE);
        if (firstFragment)
            getFragmentManager().beginTransaction().add(R.id.sale_container, fragment, "cardBuy").setTransition(FragmentTransaction.TRANSIT_FRAGMENT_OPEN).commit();
        else
            getFragmentManager().beginTransaction().replace(R.id.sale_container, fragment, "cardBuy").setTransition(FragmentTransaction.TRANSIT_FRAGMENT_FADE).commit();
    }
    private void OpenMakeBuyFragment(Compra pCompra, MakeBuyFragment makeBuyFragment, boolean firstFragment){
        mHeader.setVisibility(View.VISIBLE);
        ChangeHeaderInfo(pCompra);
        getSupportActionBar().setTitle("Preferencias de Compra");
        getSupportActionBar().setSubtitle("");
        if (firstFragment)
            getFragmentManager().beginTransaction().add(R.id.sale_container, makeBuyFragment, "makebuy").commit();
        else
            getFragmentManager().beginTransaction().replace(R.id.sale_container, makeBuyFragment, "makebuy").commit();
    }
    private void ChangeHeaderInfo(Compra pCompra) {
        mCalendar.setTimeInMillis(pCompra.mBeneficio.getmFechaEvento().getTime());
        ((TextView) findViewById(R.id.saleHeader_Title)).setText(pCompra.mBeneficio.getTitulo());
        ((TextView) findViewById(R.id.saleHeader_Title)).setTextColor(getResources().getColor(R.color.black));
        ((TextView) findViewById(R.id.saleHeader_Date)).setText(DayFormat.format(mCalendar.getTime()));
        ((TextView) findViewById(R.id.saleHeader_Time)).setText(HourFormat.format(mCalendar.getTime()));
        findViewById(R.id.dateinfo_container).setVisibility(View.VISIBLE);
        findViewById(R.id.saleHeader_cardInfoTitle).setVisibility(View.GONE);
        Picasso.with(this).load(pCompra.mBeneficio.getMediosDifusion().getContenido().mUrl).into(mImagen);
        if (pCompra.mBeneficio.getTipoBeneficio() != null && pCompra.mBeneficio.getTipoBeneficio().getCodigo() == Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE) {
            (findViewById(R.id.dateinfo_container)).setVisibility(View.GONE);
        }else{
            (findViewById(R.id.dateinfo_container)).setVisibility(View.VISIBLE);
        }
    }
    @Override
    public void onEditBenefit(Compra pCompra, int positionList) {
        OpenMakeBuyFragment(pCompra, MakeBuyFragment.newInstance(pCompra.mVenta.get(0).getCodigoBeneficio(), pCompra.mVenta.get(0).getCantidad(), pCompra.mVenta.get(0).getCodigoEntrada(), pCompra.mBeneficio.getTipoBeneficio().getCodigo()), false);
    }
    private Dialog ConfirmBuy(final ArrayList<Compra> pCompra, final boolean isRetrying, final boolean isFromBuyCar){
        final ArrayList<InformacionVenta> pVenta = TransformList(pCompra);
        int Count = CalculateTotalCarItems(pVenta);
        float subTotal = CalculateTotalCarPrice(pVenta);
        float send = CalculateTotalCarSend(pVenta);
        final Dialog dialog = new Dialog(this);
        RecyclerView mList;
        View mView = LayoutInflater.from(this).inflate(R.layout.dialog_validate_buy, null, false);
        ((TextView) mView.findViewById(R.id.tv_validate_items_count)).setText(String.format(getResources().getString(R.string.item_count_format), Count));
        ((TextView) mView.findViewById(R.id.tv_validate_subtotal)).setText(String.format(getResources().getString(R.string.sub_total_format), PaymentOperationsHelper.ToMoneyString(subTotal)));
        ((TextView) mView.findViewById(R.id.tv_validate_sendPrice)).setText(String.format(getResources().getString(R.string.sub_total_format), PaymentOperationsHelper.ToMoneyString(send)));
        ((TextView) mView.findViewById(R.id.tv_validate_total)).setText(String.format(getResources().getString(R.string.sub_total_format), PaymentOperationsHelper.ToMoneyString((subTotal + send))));
        mList = (RecyclerView) mView.findViewById(R.id.validate_dialog_listtobuy);
        mList.setLayoutManager(new LinearLayoutManager(SaleActivity.this, LinearLayoutManager.VERTICAL, false));
        mList.setAdapter(new AttempToBuyAdapter(pCompra));
        (mView.findViewById(R.id.bt_validate_confirm)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                new task(pVenta, mUser.getCodigo(), isRetrying, isFromBuyCar).execute();
                dialog.dismiss();
            }
        });
        dialog.requestWindowFeature(Window.FEATURE_NO_TITLE);
        dialog.setContentView(mView);
        dialog.getWindow().setBackgroundDrawable(new ColorDrawable(Color.TRANSPARENT));
        return dialog;
    }

    @Override
    public void finishBuy(String pToken, boolean isFromBuyCar) {
        stopBuyTimer();
        Fragment paymentFragment = getFragmentManager().findFragmentByTag("payment");
        if (paymentFragment != null){
            getSupportActionBar().setTitle("Pago Realizado");
            getSupportActionBar().setSubtitle("");
            Fragment paymentresultFragment = PaymentFragment.newInstance(pToken, mUser.getCodigo(), isFromBuyCar);
            getFragmentManager().beginTransaction()
                    .remove(paymentFragment)
                    .add(R.id.sale_container, paymentresultFragment, "voucherPage")
                    .commit();
        }
    }

    public class task extends AsyncTask<Void, Boolean, String>{
        protected ArrayList<InformacionVenta> mListCompra;
        protected long mCodigoKonectado;
        protected ServiceApi mService;
        protected Dialog mDialog;
        private boolean isRetrying;
        private boolean fromBuyCar;
        public task(ArrayList<InformacionVenta> pListCompra, long pCodigoKonectado, boolean isRetrying, boolean fromBuyCar) {
            super();
            mListCompra = pListCompra;
            mCodigoKonectado = pCodigoKonectado;
            this.isRetrying = isRetrying;
            this.fromBuyCar = fromBuyCar;
        }

        @Override
        protected void onPreExecute() {
            super.onPreExecute();
            Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
            final OkHttpClient okHttpCliente = new OkHttpClient();
            okHttpCliente.setReadTimeout(60, TimeUnit.SECONDS);
            okHttpCliente.setConnectTimeout(60, TimeUnit.SECONDS);
            mService  = new RestAdapter.Builder()
                    .setLogLevel(RestAdapter.LogLevel.FULL)
                    .setEndpoint(ServerApiUrl.URL)
                    .setConverter(new GsonConverter(gson))
                    .build()
                    .create(ServiceApi.class);
            mDialog = ExtendedDialogBuilder.IniciaticeLoadingDialog(SaleActivity.this);
        }

        @Override
        protected void onProgressUpdate(Boolean... values) {
            if (values[0]) mDialog.show(); else mDialog.hide();

            super.onProgressUpdate(values);
        }

        @Override
        protected String doInBackground(Void... voids) {
            try{
                publishProgress(true);
                if (isRetrying) {
                    ResponseReComprarBeneficio response = mService.ReBuyBenefits(new RequestReComprarBeneficios(mListCompra, mUser.getCodigo(), PaymentOperationsHelper.getLastToken()));
                    if (response != null) {
                        publishProgress(false);
                        return response.getpCodToken();
                    }
                }else{
                    ResponseComprarBeneficio response = mService.BuyBenefits(new RequestComprarBeneficio(mListCompra, mUser.getCodigo(), fromBuyCar));
                    if (response != null) {
                        publishProgress(false);
                        return response.getpCodToken();
                    }
                }
                publishProgress(false);
                return null;
            }catch (Exception ex){
                publishProgress(false);
                return null;
            }
        }

        @Override
        protected void onPostExecute(String s) {
            super.onPostExecute(s);
            if (s == null)
                Toast.makeText(SaleActivity.this, "Error al Conectar con el servicio", Toast.LENGTH_LONG).show();
            else if (s.contains("Error:"))
                Toast.makeText(SaleActivity.this, s, Toast.LENGTH_LONG).show();
            else {
                PaymentOperationsHelper.initToken(s);
                OpenPaymentFragment(s, mListCompra, fromBuyCar);
            }
        }
    }
    public class CancelBuyTask extends AsyncTask<Void, Boolean, Boolean>{
        private String mToken;
        protected ServiceApi mService;
        protected Dialog mDialog;
        public CancelBuyTask(String pToken) {
            mToken = pToken;
        }

        @Override
        protected void onPreExecute() {
            super.onPreExecute();
            Gson gson = new GsonBuilder().registerTypeAdapter(Date.class, new DateJSonDeserializer()).create();
            final OkHttpClient okHttpCliente = new OkHttpClient();
            okHttpCliente.setReadTimeout(60, TimeUnit.SECONDS);
            okHttpCliente.setConnectTimeout(60, TimeUnit.SECONDS);
            mService  = new RestAdapter.Builder()
                    .setLogLevel(RestAdapter.LogLevel.FULL)
                    .setEndpoint(ServerApiUrl.URL)
                    .setConverter(new GsonConverter(gson))
                    .build()
                    .create(ServiceApi.class);
            mDialog = ExtendedDialogBuilder.IniciaticeLoadingDialogWithText(SaleActivity.this, "Cancelando Compra");
        }
        @Override
        protected void onProgressUpdate(Boolean... values) {
            if (values[0]) mDialog.show(); else mDialog.hide();

            super.onProgressUpdate(values);
        }
        @Override
        protected Boolean doInBackground(Void... params) {
            try {
                publishProgress(true);
                ResponseCancelarCompra mResult = mService.CancelBuy(new RequestKonectadoToken(mToken, mUser.getCodigo()));
                if (mResult != null) {
                    publishProgress(false);
                    return true;
                }else{ publishProgress(false); return false;}
            }catch (Exception ex){
                publishProgress(false);
                return false;
            }
        }

    }
    public ArrayList<InformacionVenta> TransformList(ArrayList<Compra> pList){
        ArrayList<InformacionVenta> subList = new ArrayList<>();
        for(Compra x : pList){
            //subList.add(new InformacionVenta(x.mVenta.CodigoBeneficio, x.mVenta.getCodigoEntrada(), x.mVenta.getDescripcionEntrada(), x.mVenta.getPrecioTotal(), x.mVenta.getCantidad(), 0));
            subList.add(x.mVenta.get(0));
        }
        return subList;
    }
    public int CalculateTotalCarItems(ArrayList<InformacionVenta> pInfoVenta){
        int count = 0;
        for (InformacionVenta x : pInfoVenta){
            count += x.getCantidad();
        }
        return count;
    }
    public float CalculateTotalCarPrice(ArrayList<InformacionVenta> pInfoVenta){
        int count = 0;
        for (InformacionVenta x : pInfoVenta){
            count += x.getPrecioTotal();
        }
        return count;
    }
    public float CalculateTotalCarSend(ArrayList<InformacionVenta> pInfoVenta){
        int count = 0;
        for (InformacionVenta x : pInfoVenta){
            count += x.getComision();
        }
        return count;
    }
    public void startBuyTimer(){
        mBuyTimer = new Timer();
        initializeTimerTask();
        mBuyTime = 600000L; //10 min
        //mBuyTime = 60000L; //1 min
        mBuyStartTime = System.currentTimeMillis();
        mBuyRemainTime = (mBuyStartTime + mBuyTime) - System.currentTimeMillis();
        mBuyTimer.schedule(mBuyTimerTask, 1000, 1000);
    }
    public void initializeTimerTask(){
        mBuyTimerTask = new TimerTask() {
            @Override
            public void run() {
                handler.post(new Runnable() {
                    @Override
                    public void run() {
                        if (mBuyRemainTime > 0) {
                            SimpleDateFormat TimerFormat = new SimpleDateFormat("mm:ss");
                            String time = TimerFormat.format(new Date(mBuyRemainTime));
                            getSupportActionBar().setSubtitle("Tiempo restante: ".concat(time));
                            mBuyRemainTime = (mBuyStartTime + mBuyTime) - System.currentTimeMillis();
                        }else{
                            stopBuyTimer();
                            cancelBuyBecauseTimer();
                        }
                    }
                });
            }
        };
    }
    public void stopBuyTimer(){
        if (mBuyTimer != null){
            mBuyTimer.cancel();
            mBuyTimerTask.cancel();
            mBuyTimer = null;
            mBuyRemainTime = 0;
        }
    }
    public void cancelBuyBecauseTimer(){
        final Fragment fragment = getFragmentManager().findFragmentByTag("payment");
        if (fragment != null) {
            new CancelBuyTask(PaymentOperationsHelper.getLastToken()).execute();
            new AlertDialog.Builder(this).setTitle(getString(R.string.attetion)).setMessage(getString(R.string.time_over))
                    .setPositiveButton(getString(R.string.ok), new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            getSupportActionBar().setTitle("Comprar Beneficio");
                            getSupportActionBar().setSubtitle("");
                            getFragmentManager().beginTransaction().remove(fragment).commit();
                            if (getFragmentManager().findFragmentByTag("cardBuy") == null)
                                mHeader.setVisibility(View.VISIBLE);
                        }
                    }).create().show();
        }
    }
}
