package com.aragmedia.apps.norkut.app.fragment;

import android.content.Context;
import android.database.Cursor;
import android.os.Build;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentTransaction;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.widget.GridLayoutManager;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ProgressBar;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.BeneficioAdapter;
import com.aragmedia.apps.norkut.app.adapter.FavoriteAdapter;
import com.aragmedia.apps.norkut.app.adapter.FavoriteBenefitAdapter;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.loader.ProfileFavoritesLoader;
import com.aragmedia.apps.norkut.base.LollipopListSeparator;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.ResponseBeneficiosFavoritosKonectado;

import java.util.ArrayList;
import java.util.List;

/**
 * Created by 1 on 11-11-2014.
 */
public class ProfileFavoriteFragment extends Fragment implements LoaderManager.LoaderCallbacks<Cursor> {

    private RecyclerView mListOne;
    private ProgressBar mProgress;
    private FavoriteBenefitAdapter mAdapter;
    private TextView mDataZero;

    @Override
    public View onCreateView(LayoutInflater layoutInflater,ViewGroup parent,Bundle savedInstanceState){
        final View view = layoutInflater.inflate(R.layout.fragment_profile_favorite,parent,false);

        mListOne = (RecyclerView) view.findViewById(R.id.list_one);
        mProgress = (ProgressBar) view.findViewById(R.id.list_one_progress);
        mDataZero = (TextView) view.findViewById(R.id.text_favorite_data_zero);

        GridLayoutManager gridManager=new GridLayoutManager(getActivity(),3,LinearLayoutManager.VERTICAL,false);
        mListOne.setLayoutManager(gridManager);

        mAdapter = new FavoriteBenefitAdapter(null);

        mListOne.setAdapter(mAdapter);
        mListOne.addOnItemTouchListener(
                new DetailsFragment.RecyclerItemClickListenerImpl(getActivity(),
                                                                  Contract.NET_FAVORITES_URI,
                                                                  R.id.primary_content));

        if(Build.VERSION.SDK_INT>=Build.VERSION_CODES.LOLLIPOP)
            mListOne.addItemDecoration(new LollipopListSeparator());

        return view;
    }

    @Override
    public void onViewCreated(View view,Bundle savedInstanceState){
        super.onViewCreated(view, savedInstanceState);
        getLoaderManager().initLoader(0, null, this);
    }


    @Override
    public Loader<Cursor> onCreateLoader(int i, Bundle bundle) {
        return new CursorLoader(getActivity(), Contract.NET_FAVORITES_URI,null,null,null,null);
    }

    @Override
    public void onLoadFinished(Loader<Cursor> loader, Cursor data) {
        if(data == null) {
            mAdapter.swapCursor(null);
            mDataZero.setClickable(true);
            mDataZero.setVisibility(View.VISIBLE);
            mProgress.setVisibility(View.GONE);
            mListOne.setVisibility(View.GONE);
            if (!MainFragment.isNetworkAvailable(getActivity())){
                mDataZero.setText(getString(R.string.have_no_internet));
            }else{
                mDataZero.setText(getString(R.string.can_not_connect_to_service));
            }
            mDataZero.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    getLoaderManager().restartLoader(0,null, ProfileFavoriteFragment.this);
                    mProgress.setVisibility(View.VISIBLE);
                    mListOne.setVisibility(View.GONE);
                    mDataZero.setVisibility(View.GONE);
                }
            });
        }else{
            mAdapter.swapCursor(data);
            mProgress.setVisibility(View.GONE);
            mListOne.setVisibility(View.VISIBLE);
        }
    }

    @Override
    public void onLoaderReset(Loader<Cursor> loader) {

    }

}
