package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.graphics.drawable.Drawable;
import android.location.Location;
import android.net.Uri;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.app.LoaderManager;
import android.content.CursorLoader;
import android.content.Loader;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.ImageView;
import android.widget.ListView;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.AlliedProfileActivity;
import com.aragmedia.apps.norkut.app.adapter.BenefitAdapter;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.loader.AlliedProfileLoader;
import com.aragmedia.apps.norkut.app.loader.ServiceProfileLoader;
import com.aragmedia.apps.norkut.base.WrapContentLinearLayoutManager;
import com.aragmedia.apps.norkut.data.ContactoAliado;
import com.aragmedia.apps.norkut.data.PerfilAliado;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.location.LocationServices;
import com.google.android.gms.common.api.GoogleApiClient.*;
import com.google.android.gms.maps.GoogleMap;
import com.google.android.gms.maps.GoogleMapOptions;
import com.google.android.gms.maps.MapFragment;
import com.google.android.gms.maps.OnMapReadyCallback;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.Marker;
import com.google.android.gms.maps.model.MarkerOptions;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 13-11-2015. to CiudadKonectaReloaded-Norkut
 */
public class InfografyFragment extends Fragment implements  LoaderManager.LoaderCallbacks<Cursor>, View.OnClickListener, ConnectionCallbacks, OnConnectionFailedListener, OnMapReadyCallback {
    private TextView mDescription, mAlliedNoProfile, mNoPhoneText, mNoContactInfoText;
    private ListView mContactList, mPhoneList;
    private View map, mContactContainer, mDescriptionContainer, mPhoneContainer;
    private long AlliedID;
    private Location mLastLocation;
    private double longitud, latitud;
    GoogleApiClient mGoogleApiClient;
    private String nombreEmpresa, imgEmpresa;
    private ProgressBar mProgress;
    private View Container;
    private View mBenefitLayout;
    private mCallback mcallback;

    private RecyclerView mBenefitList;
    private ProgressBar mBenefitProgress;
    private TextView mBenefitDataZero;
    private BenefitAdapter mListAdapter;
    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try{
            mcallback = (mCallback) activity;
        }catch (ClassCastException ex){
            throw new ClassCastException("not implemented interface");
        }
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_infografy, container, false);
    }


    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        map = view.findViewById(R.id.mainmap);
        map.setEnabled(false);
        map.setVerticalScrollBarEnabled(false);
        AlliedID = getArguments().getLong(AlliedProfileActivity.ALLIED_ID);
        mContactList = (ListView) view.findViewById(R.id.infografy_contact_list);
        mPhoneList = (ListView) view.findViewById(R.id.infografy_phone_list);
        mDescription = (TextView) view.findViewById(R.id.infografy_description_text);
        mDescriptionContainer = view.findViewById(R.id.infografy_description_container);
        mPhoneContainer = view.findViewById(R.id.phone_number_container);
        mContactContainer = view.findViewById(R.id.infografy_contact_container);
        mAlliedNoProfile = (TextView) view.findViewById(R.id.no_info_perfil);
        mNoPhoneText = (TextView) view.findViewById(R.id.infografy_not_phone);
        mNoContactInfoText = (TextView) view.findViewById(R.id.infografy_not_contact);
        mProgress = (ProgressBar) view.findViewById(R.id.infografy_progressbar);
        Container = view.findViewById(R.id.infografy_main_container);
        mBenefitList = (RecyclerView) view.findViewById(R.id.list_unique);
        mBenefitLayout = view.findViewById(R.id.infografy_benefits_container);
        mBenefitProgress = (ProgressBar) view.findViewById(R.id.list_unique_progress);
        mBenefitDataZero = (TextView) view.findViewById(R.id.text_unque_data_zero);
        mBenefitList.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        mListAdapter = new BenefitAdapter(null);
        mBenefitList.setAdapter(mListAdapter);
        mBenefitList.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                        Contract.NET_BENEFIT_COUPONS_URI,
                        R.id.main_content, null, AlliedID));
        buildGoogleApiClient();

        if (getLoaderManager().getLoader(0) == null)
            getLoaderManager().initLoader(0, null, mProfileLoader);
        else
            getLoaderManager().restartLoader(0, null, mProfileLoader);

    }

    LoaderManager.LoaderCallbacks<PerfilAliado> mProfileLoader = new LoaderManager.LoaderCallbacks<PerfilAliado>(){

        @Override
        public Loader<PerfilAliado> onCreateLoader(int id, Bundle args) {
            if (getArguments().getBoolean(AlliedProfileActivity.ISSERVICE, false))
                return new ServiceProfileLoader(getActivity(), AlliedID);
            else
                return new AlliedProfileLoader(getActivity(), AlliedID);
        }

        @Override
        public void onLoadFinished(Loader<PerfilAliado> loader, final PerfilAliado data) {
            if (data != null){
                if (data.getmCodigo() == 0){
                    mProgress.setVisibility(View.GONE);
                    mAlliedNoProfile.setVisibility(View.VISIBLE);
                    mDescriptionContainer.setVisibility(View.GONE);
                    mContactContainer.setVisibility(View.GONE);
                    mBenefitLayout.setVisibility(View.GONE);
                    mcallback.onURLLoaded("");
                    mAlliedNoProfile.setText(getString(R.string.no_perfil_info));
                    mAlliedNoProfile.setOnClickListener(null);
                }else {
                    mAlliedNoProfile.setVisibility(View.GONE);
                    if (data.getmInformacionContacto() != null) {
                        if (data.getmInformacionContacto().mTelefonos.size() > 0 && data.getmInformacionContacto().mTelefonos != null){
                            mPhoneList.setVisibility(View.VISIBLE);
                            mNoPhoneText.setVisibility(View.GONE);
                            mPhoneList.setAdapter(new mPhoneAdapter(getActivity(), InicializePhoneList(data.getmInformacionContacto().mTelefonos)));
                            mPhoneList.setOnItemClickListener(new AdapterView.OnItemClickListener() {
                                @Override
                                public void onItemClick(AdapterView<?> parent, View view, int position, long id) {
                                    Intent mIntent = new Intent(Intent.ACTION_CALL);
                                    String numToCall = data.getmInformacionContacto().mTelefonos.get(position);
                                    numToCall = String.valueOf(numToCall.replaceAll("\\D", ""));
                                    Log.v("NumeroTelefono: ", numToCall);
                                    mIntent.setData(Uri.parse("tel:" + numToCall));
                                    startActivity(mIntent);
                                }
                            });
                        } else{
                            mPhoneList.setVisibility(View.GONE);
                            mNoPhoneText.setText(getString(R.string.no_telf_numbers));
                            mNoPhoneText.setVisibility(View.VISIBLE);
                            mPhoneContainer.setVisibility(View.GONE);
                        }
                        if (data.getmInformacionContacto() !=null){
                            mContactList.setVisibility(View.VISIBLE);
                            mNoContactInfoText.setVisibility(View.GONE);
                            mContactList.setAdapter(new mContactAdapter(getActivity(), InicializeContactList(data.getmInformacionContacto())));
                        }else{
                            mContactList.setVisibility(View.GONE);
                            mNoContactInfoText.setVisibility(View.GONE);
                        }
                    }

                    mDescription.setText((data.getmDescripcion() != null) ? data.getmDescripcion() : null);
                    if (data.getmPrincipal() != null) {
                        longitud = data.getmPrincipal().getLongitud();
                        latitud = data.getmPrincipal().getLatitud();
                    }
                    nombreEmpresa = data.getmNombre();
                    imgEmpresa = data.getmURL();
                    mGoogleApiClient.connect();
                    mProgress.setVisibility(View.GONE);
                    Container.setVisibility(View.VISIBLE);
                    mcallback.onURLLoaded(data.getmURL());
                    if (getArguments().getBoolean(AlliedProfileActivity.ISSERVICE, false)){
                        mBenefitLayout.setVisibility(View.GONE);
                    } else {
                        if (getLoaderManager().getLoader(1) == null)
                            getLoaderManager().initLoader(1, null, InfografyFragment.this);
                        else
                            getLoaderManager().restartLoader(1, null, InfografyFragment.this);
                    }
                }
            }else{
                mProgress.setVisibility(View.GONE);
                mAlliedNoProfile.setVisibility(View.VISIBLE);
                mAlliedNoProfile.setText(getString(R.string.have_no_internet));
                mAlliedNoProfile.setOnClickListener(new View.OnClickListener() {
                    @Override
                    public void onClick(View v) {
                        getLoaderManager().restartLoader(0, null, mProfileLoader);
                    }
                });
                mcallback.onURLLoaded("");
                Toast.makeText(getActivity(), "Error al Cargar los Datos", Toast.LENGTH_LONG).show();
            }

        }

        @Override
        public void onLoaderReset(Loader<PerfilAliado> loader) {

        }
    };

    @Override
    public Loader<Cursor> onCreateLoader(int id, Bundle args) {
        return new CursorLoader(getActivity(), Contract.NET_BENEFIT_COUPONS_URI,null,String.valueOf(AlliedID),null,null);
    }

    @Override
    public void onLoadFinished(Loader<Cursor> loader, Cursor data) {
        mBenefitProgress.setVisibility(View.GONE);
        mListAdapter.swapCursor(data);

        if (data != null && data.getCount() > 0) {
            mBenefitDataZero.setVisibility(View.GONE);
            mBenefitList.setVisibility(View.VISIBLE);
        } else if (data == null){
            mBenefitDataZero.setVisibility(View.VISIBLE);
            mBenefitList.setVisibility(View.GONE);
        } else if (data.getCount()<=0){
            mBenefitDataZero.setVisibility(View.VISIBLE);
            mBenefitList.setVisibility(View.GONE);
        }
        /*Uri mUri = getArguments().getParcelable("uri");
        data.moveToPosition(getArguments().getInt("current", 0));
         mList.setAdapter(new mContactAdapter(getActivity(), InicializeContactList(null)));
        mTitle.setText(data.getString(data.getColumnIndex(Contract.COLUMN_TITLE)));
        mDescrip.setText(data.getString(data.getColumnIndex(Contract.COLUMN_DESCRIPTION)));
        Picasso.with(getActivity())
                .load(data.getString(data.getColumnIndex(Contract.COLUMN_IMAGE_URL)))
                .into(mImage);

        if(!mUri.equals(Contract.NET_FAVORITES_URI) &&
                data.getLong(data.getColumnIndex(Contract.COLUMN_TYPE)) == Contract.CONST_SHOW_AVAILABLE_INDICATOR) {
            variableTextOption.setText("Reservar");
        }else if (mUri.equals(Contract.NET_FAVORITES_URI)){
            variableTextOption.setText("Activar");
        }else{
            variableTextOption.setText("Me interesa");
        }*/
    }

    @Override
    public void onLoaderReset(Loader<Cursor> loader) {

    }

    protected synchronized void buildGoogleApiClient() {
        mGoogleApiClient = new GoogleApiClient.Builder(getActivity())
                .addConnectionCallbacks(this)
                .addOnConnectionFailedListener(this)
                .addApi(LocationServices.API)
                .build();
    }

    @Override
    public void onClick(View v) {
        switch (v.getId()){
       /*     case R.id.share_allied:
                SocialChooserDialog(nombreEmpresa, imgEmpresa).show();
                break;
            case R.id.infografy_description_container:
                if (ContactCollapsed){
                    changeInfoLayoutState(ContactCollapsed);
                }
                changeDescriptionLayoutState(DescriptionCollapsed);
                break;
            case R.id.infografy_contact_container:
                if (DescriptionCollapsed){
                    changeDescriptionLayoutState(DescriptionCollapsed);
                }
                changeInfoLayoutState(ContactCollapsed);
            break;*/
        }
    }

    @Override
    public void onConnected(Bundle bundle) {
        mLastLocation = LocationServices.FusedLocationApi.getLastLocation(
                mGoogleApiClient);

            GoogleMapOptions mapOptions = new GoogleMapOptions();
            mapOptions.mapToolbarEnabled(true)
                    .zoomControlsEnabled(true)
                    .camera(CameraPosition.fromLatLngZoom(new LatLng(latitud, longitud), 15));
            MapFragment mapFragment = MapFragment.newInstance(mapOptions);
            /*SupportMapFragment mapFragment = (SupportMapFragment) getActivity().getSupportFragmentManager()
                    .findFragmentById(R.id.mainmap);*/
            FragmentTransaction fragmentTransaction =
                    getFragmentManager().beginTransaction();
            fragmentTransaction.add(R.id.mainmap, mapFragment);
            fragmentTransaction.commit();
            mapFragment.getMapAsync(this);

    }

    @Override
    public void onConnectionSuspended(int i) {

    }

    @Override
    public void onConnectionFailed(ConnectionResult connectionResult) {
        Toast.makeText(getActivity(), "El Mapa no pudo ser cargado", Toast.LENGTH_SHORT).show();
    }

    @Override
    public void onMapReady(GoogleMap googleMap) {
     //   LatLng MiUbicacion = new LatLng(mLastLocation.getLatitude(), mLastLocation.getLongitude());
        LatLng Empresa = new LatLng(latitud, longitud);
     //   googleMap.addMarker(new MarkerOptions().position(MiUbicacion).title("Aqui Estoy"));
        googleMap.addMarker(new MarkerOptions().position(Empresa).title(nombreEmpresa));
    }

    private class mContactAdapter extends ArrayAdapter<option>{

        public mContactAdapter(Context context, ArrayList<option> objects) {
            super(context, 0, objects);
        }

        @Override
        public View getView(int position, View convertView, ViewGroup parent) {
            if (convertView == null){
                convertView = LayoutInflater.from(parent.getContext()).inflate(R.layout.toinflate_item_infografy, null, false);
                ((ImageView)convertView.findViewById(R.id.infografy_icon)).setImageDrawable(getItem(position).Icon);
                ((TextView)convertView.findViewById(R.id.infografy_text)).setText(getItem(position).Title);
            }
            return convertView;
        }

        @Override
        public int getCount() {
            return super.getCount();
        }

        public void swapData(ArrayList<option> obj){
            clear();
            addAll(obj);
            notifyDataSetChanged();
        }

    }

    private class mPhoneAdapter extends ArrayAdapter<option>{

        public mPhoneAdapter(Context context, ArrayList<option> objects) {
            super(context, 0, objects);
        }

        @Override
        public View getView(int position, View convertView, ViewGroup parent) {
            if (convertView == null){
                convertView = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_infografy_phone, null, false);
                ((TextView)convertView.findViewById(R.id.item_phone_number)).setText(getItem(position).Title);
                ((TextView)convertView.findViewById(R.id.item_phone_type)).setText(getItem(position).Type);
            }
            return convertView;
        }

        @Override
        public int getCount() {
            return super.getCount();
        }

        public void swapData(ArrayList<option> obj){
            clear();
            addAll(obj);
            notifyDataSetChanged();
        }

    }
    protected class option {
        private String Title;
        private Drawable Icon;
        private String Type;
        public option(String title, Drawable icon) {
            Title = title;
            Icon = icon;
            Type = "";
        }
        public option(String title, Drawable icon,String pType) {
            Title = title;
            Icon = icon;
            Type = pType;
        }
        public option(String title, int resId, Context context){
            this.Title = title;
            this.Icon = context.getResources().getDrawable(resId);
        }
        public option(String title, int resId, String pType, Context context){
            this.Title = title;
            this.Icon = context.getResources().getDrawable(resId);
            this.Type = pType;
        }
    }
    private ArrayList<option> InicializeContactList(ContactoAliado pContacto){
        ArrayList<option> mItems = new ArrayList<>();
        if (pContacto == null) {
            mItems.add(new option("Facebook", getActivity().getResources().getDrawable(R.drawable.ic_action_facebook_blue)));
            mItems.add(new option("Instagram", getActivity().getResources().getDrawable(R.drawable.ic_action_instagram)));
            mItems.add(new option("Twitter", getActivity().getResources().getDrawable(R.drawable.ic_action_twitter_blue)));
            mItems.add(new option("Telefonos", getActivity().getResources().getDrawable(R.drawable.ic_action_phone_start_blue)));
            mItems.add(new option("Sitio Web", getActivity().getResources().getDrawable(R.drawable.ic_action_globe_blue)));
        }else{
            if (!pContacto.mFacebook.equals("")) mItems.add(new option(pContacto.mFacebook, getActivity().getResources().getDrawable(R.drawable.ic_action_facebook_blue)));
            if (!pContacto.mInstagram.equals("")) mItems.add(new option(pContacto.mInstagram, getActivity().getResources().getDrawable(R.drawable.ic_action_instagram)));
            if (!pContacto.mTwitter.equals("")) mItems.add(new option(pContacto.mTwitter, getActivity().getResources().getDrawable(R.drawable.ic_action_twitter_blue)));
            if (!pContacto.mSitioWeb.equals("")) mItems.add(new option(pContacto.mSitioWeb, getActivity().getResources().getDrawable(R.drawable.ic_action_globe_blue)));
            if (mItems.size() <= 0){
                mContactList.setVisibility(View.GONE);
            }
        }
        return mItems;
    }
    private ArrayList<option> InicializePhoneList(ArrayList<String> pPhones){
        ArrayList<option> mItems = new ArrayList<>();
        if (pPhones == null) {
            mItems.add(new option("Telefono", getActivity().getResources().getDrawable(R.drawable.ic_action_phone_start_blue), "Movil"));
        }else{
            for(String x : pPhones){
                mItems.add(new option(x, getActivity().getResources().getDrawable(R.drawable.ic_action_phone_start_blue), "Movil"));
            }
        }
        return mItems;
    }

    public interface mCallback{
        public void onURLLoaded(String URL);
        public void onFacebookShared(String title, String Description, Uri imgURL);
    }
    /*
    private void changeDescriptionLayoutState(final boolean Expand){
        final int duration = 300;
        final int ContentHeightInPx = getResources().getDimensionPixelSize(R.dimen.moretext_height);
        final int MaxHeight = mapLayout.getHeight();
        //final int totalHeight = getView().getBottom();
        //final int destHeight = totalHeight - ContentHeightInPx;
        //final int difference = destHeight - ContentHeightInPx;

        Animation ExpandAnimation= new Animation() {
            @Override
            protected void applyTransformation(float interpolatedTime, Transformation t) {
                int step;
                if (!Expand) {
                    step = Math.round(MaxHeight * interpolatedTime);
                }else {
                    step = Math.round(60 * (1 - interpolatedTime));
                }
                ViewGroup.LayoutParams params = mDescriptionContainer.getLayoutParams();
                //params.height = ContentHeightInPx + step;
                //(!Expand) ? 470: 60
                params.height = ContentHeightInPx + step;
                mDescriptionContainer.setLayoutParams(params);
                mDescriptionContainer.invalidate();
            }
        };

        ExpandAnimation.setDuration(duration);

        ExpandAnimation.setInterpolator(new DecelerateInterpolator());

        mDescriptionContainer.startAnimation(ExpandAnimation);

        new Handler().postDelayed(new Runnable() {
                                      @Override
                                      public void run() {
                                          DescriptionCollapsed = !DescriptionCollapsed;
                                          infoHeader.setText((Expand) ? "Más Información" : "Menos Información");
                                      }
                                  },
                duration);
    }
    private void changeInfoLayoutState(final boolean Expand){
        final int duration = 300;
        final int ContentHeightInPx = getResources().getDimensionPixelSize(R.dimen.moreinfo_height);
        final int MaxHeight = mapLayout.getHeight() - (ContentHeightInPx / 2);
        //final int totalHeight = getView().getBottom();
        //final int destHeight = totalHeight - ContentHeightInPx;
        //final int difference = destHeight - ContentHeightInPx;

        Animation ExpandAnimation= new Animation() {
            @Override
            protected void applyTransformation(float interpolatedTime, Transformation t) {
                int step;
                if (!Expand) {
                    step = Math.round(MaxHeight * interpolatedTime);
                }else {
                    step = Math.round(60 * (1 - interpolatedTime));
                }
                ViewGroup.LayoutParams params = mContactContainer.getLayoutParams();
                //params.height = ContentHeightInPx + step;
                //(!Expand) ? 470: 60
                params.height = ContentHeightInPx + step;
                mContactContainer.setLayoutParams(params);
                mContactContainer.invalidate();
            }
        };

        ExpandAnimation.setDuration(duration);

        ExpandAnimation.setInterpolator(new DecelerateInterpolator());

        mContactContainer.startAnimation(ExpandAnimation);

        new Handler().postDelayed(new Runnable() {
                                      @Override
                                      public void run() {
                                          ContactCollapsed = !ContactCollapsed;
                                          infoHeader.setText((Expand) ? "Más Información" : "Menos Información");
                                      }
                                  },
                duration);
    }*/


}
