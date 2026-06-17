package com.aragmedia.apps.norkut.app;

import android.app.Fragment;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.graphics.Bitmap;
import android.graphics.drawable.BitmapDrawable;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.support.design.widget.AppBarLayout;
import android.support.design.widget.CollapsingToolbarLayout;
import android.support.design.widget.FloatingActionButton;
import android.support.v4.widget.NestedScrollView;
import android.support.v7.app.AppCompatActivity;
import android.support.v7.widget.RecyclerView;
import android.support.v7.widget.Toolbar;
import android.view.Menu;
import android.view.View;
import android.widget.ImageView;
import android.widget.ProgressBar;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.RecyclerItemClickListener;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;
import com.aragmedia.apps.norkut.app.fragment.InfografyFragment;
import com.aragmedia.apps.norkut.app.social.ShareSocialHelper;
import com.facebook.CallbackManager;
import com.facebook.FacebookCallback;
import com.facebook.FacebookException;
import com.facebook.share.Sharer;
import com.facebook.share.widget.ShareDialog;
import com.squareup.picasso.Callback;
import com.squareup.picasso.Picasso;

import java.util.ArrayList;

//import android.support.v7.graphics.Palette;

/**
 * Created by Ervin.LaRosa on 23-11-2015. to CiudadKonectaReloaded-Norkut
 */
public class AlliedProfileActivity extends AppCompatActivity implements View.OnClickListener, InfografyFragment.mCallback, DetailsFragment.ShareFacebookCallback, FacebookCallback<Sharer.Result> {
    public static final String ISSERVICE = "isService";
    public static final String ALLIED_ID = "_id_aliado";
    public static final String ALLIED_TITLE = "nombre_aliado";
    public static final String ALLIED_DESCRIP = "descrip_aliado";
    public static final String ALLIED_IMG = "uri_imagen";
    public static final String ALLIED_LATITUDE = "latitud";
    public static final String ALLIED_LONGITUDE = "longitud";
    public static final String ALLIED_CONTACTS = "info_contacto";
    public static final String FROM_CHACE = "charge_cache";
    public static final String ALLIED_LIST_POS = "listpos";
    public static final String ALLIED_URI = "the_uri";

    public CollapsingToolbarLayout collapsingToolbar;
    public AppBarLayout mAppBar;
    NestedScrollView mScroll;
    ImageView header;
    ProgressBar progressBar;
    FloatingActionButton mfab;
    CallbackManager callbackManager;
    ShareDialog shareDialog;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_allied_profile);
        Toolbar toolbar = (Toolbar) findViewById(R.id.anim_toolbar);
        mAppBar = (AppBarLayout) findViewById(R.id.appbar);
        setSupportActionBar(toolbar);
        getSupportActionBar().setDisplayHomeAsUpEnabled(true);
        getSupportActionBar().setHomeButtonEnabled(true);
        getSupportActionBar().setDisplayShowHomeEnabled(true);
        getSupportActionBar().setDisplayShowTitleEnabled(false);
        mScroll = (NestedScrollView) findViewById(R.id.infografy_scroll_container);
        mScroll.smoothScrollTo(0, 0);
        callbackManager = CallbackManager.Factory.create();
        shareDialog = new ShareDialog(this);
        shareDialog.registerCallback(callbackManager, this);
        progressBar = (ProgressBar) findViewById(R.id.toolbar_progressbar);
        mfab = (FloatingActionButton)findViewById(R.id.infografy_call_fab);
        mfab.setOnClickListener(this);
        mfab.setVisibility(View.INVISIBLE);
        header = (ImageView)findViewById(R.id.header);
        supportStartPostponedEnterTransition();
        //ViewCompat.setTransitionName(findViewById(R.id.appbar), "EXTRA_IMAGE");
        //collapsingToolbar.setExpandedTitleColor(getResources().getColor(android.R.color.transparent));

        collapsingToolbar = (CollapsingToolbarLayout) findViewById(R.id.collapsing_toolbar);

        collapsingToolbar.setTitle((getIntent().getStringExtra(ALLIED_TITLE) != null) ? getIntent().getStringExtra(ALLIED_TITLE) : "Nombre de Aliado");
        InitFragment(getIntent().getLongExtra(ALLIED_ID, 0));

        //collapsingToolbar.setExpandedTitleColor(getResources().getColor(R.color.konecta_gray_light));
    }

    /**
     * Take care of popping the fragment back stack or finishing the activity
     * as appropriate.
     */
    @Override
    public void onBackPressed() {
        if (!DetailsFragment.hide(this)) {
            finish();
        }else{
            mAppBar.setVisibility(View.VISIBLE);
            collapsingToolbar.setVisibility(View.VISIBLE);
        }
    }

    public void InitFragment (long IdAliado){
        Fragment mFragment = getFragmentManager().findFragmentByTag("infografy");
        if (mFragment == null) {
            Fragment infografyFragment = new InfografyFragment();
            Bundle mbundle = new Bundle();
            mbundle.putBoolean(ISSERVICE, getIntent().getBooleanExtra(ISSERVICE, false));
            mbundle.putLong(ALLIED_ID, IdAliado);
            infografyFragment.setArguments(mbundle);
            getFragmentManager().beginTransaction().add(R.id.infografy_space, infografyFragment, "infografy").commit();

        }
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        //getMenuInflater().inflate(R.menu.sample_actions, menu);
        return true;
    }
    @Override
    public void onClick(View v){
        switch (v.getId()){
            case R.id.infografy_call_fab:
                break;
        }
    }

    @Override
    public void onURLLoaded(String URL) {
        if (URL.equals("")){
            progressBar.setVisibility(View.GONE);
            return;
        }
        progressBar.setVisibility(View.VISIBLE);
        Picasso.with(this).load(URL).into(header, new Callback() {
            @Override
            public void onSuccess() {
                progressBar.setVisibility(View.GONE);
                Bitmap bitmap = ((BitmapDrawable) header.getDrawable()).getBitmap();
               /* Palette.from(bitmap).generate(new Palette.PaletteAsyncListener() {
                    @Override
                    public void onGenerated(Palette palette) {
                        int primaryDark = getResources().getColor(R.color.primary_dark);
                        int primary = getResources().getColor(R.color.primary_color);
                        collapsingToolbar.setContentScrimColor(palette.getMutedColor(primary));
                        collapsingToolbar.setStatusBarScrimColor(palette.getDarkMutedColor(primaryDark));
                        getSupportActionBar().show();
                        supportStartPostponedEnterTransition();
                    }
                });*/
            }

            @Override
            public void onError() {
                Toast.makeText(AlliedProfileActivity.this, "No se pudo Cargar la imagen", Toast.LENGTH_LONG).show();
                progressBar.setVisibility(View.GONE);
            }
        });
        mScroll.smoothScrollTo(0, 0);
    }



    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        callbackManager.onActivityResult(requestCode, resultCode, data);
    }

    @Override
    public void onFacebookShared(String title, String Description, Uri imgURL) {
        new ShareSocialHelper(this).ShareWithFaceBook(title, Description, imgURL);
    }

    @Override
    public void onSuccess(Sharer.Result result) {

    }

    @Override
    public void onCancel() {

    }

    @Override
    public void onError(FacebookException error) {
        Toast.makeText(this, getString(R.string.facebook_error), Toast.LENGTH_LONG).show();
    }

    @Override
    public void onShareFacebook(String title, String Description, Uri imgURL) {
        new ShareSocialHelper(this).ShareWithFaceBook(title, Description, imgURL);
    }

    public static class RecyclerClickListenerI extends RecyclerItemClickListener{

        private Cursor mCursor;
        private Context mContext;
        public RecyclerClickListenerI(Context context, Cursor pCursor) {
            super(context);
            this.mContext = context;
            this.mCursor = pCursor;
        }

        @Override
        public void onItemClick(RecyclerView recyclerView, int position, Context context) {
            if (mCursor.moveToPosition(position)){
                Bundle mBundle = new Bundle();
                mBundle.putLong(ALLIED_ID, mCursor.getLong(mCursor.getColumnIndex(Contract.COLUMN_ID_COMPANY)));
                mBundle.putString(ALLIED_TITLE, mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_NAME)));
                Intent mIntent = new Intent(mContext, AlliedProfileActivity.class);
                mIntent.putExtras(mBundle);
                mContext.startActivity(mIntent);
            }


        }

        @Override
        public void onRequestDisallowInterceptTouchEvent(boolean b) {

        }
        public void swapData(Cursor pCursor){
            mCursor = pCursor;
        }
    }
}
