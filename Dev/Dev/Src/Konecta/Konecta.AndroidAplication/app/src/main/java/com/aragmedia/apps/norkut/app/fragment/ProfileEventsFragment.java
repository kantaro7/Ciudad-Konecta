package com.aragmedia.apps.norkut.app.fragment;

import android.database.Cursor;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ProgressBar;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.EventAdapter;
import com.aragmedia.apps.norkut.app.adapter.ProfileEventAdapter;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.loader.ProfileFavoritesLoader;
import com.aragmedia.apps.norkut.data.ResponseBeneficiosFavoritosKonectado;

/**
 * Created by 1 on 11-11-2014.
 */
public class ProfileEventsFragment extends Fragment implements LoaderManager.LoaderCallbacks<Cursor> {

    private RecyclerView mList;
    private ProgressBar mProgress;
    private ProfileEventAdapter mAdapter;
    private TextView mDataZero;
    @Override
    public View onCreateView(LayoutInflater layoutInflater, ViewGroup parent, Bundle savedInstanceState) {
        View view = layoutInflater.inflate(R.layout.fragment_profile_favorite, parent, false);

        mList = (RecyclerView) view.findViewById(R.id.list_one);
        mProgress= (ProgressBar) view.findViewById(R.id.list_one_progress);
        mDataZero = (TextView) view.findViewById(R.id.text_favorite_data_zero);

        mList.setLayoutManager(new LinearLayoutManager(getActivity()));
        mList.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                                                       Contract.NET_PROFILE_EVENTS_URI,
                                                       R.id.primary_content, null));
        return view;
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState){
        mAdapter = new ProfileEventAdapter(null);
        mList.setAdapter(mAdapter);
        getLoaderManager().initLoader(0,null,this);
    }


    @Override
    public Loader<Cursor> onCreateLoader(int i, Bundle bundle) {
        return new CursorLoader(getActivity(),Contract.NET_PROFILE_EVENTS_URI,null,null,null,null);
    }

    @Override
    public void onLoadFinished(Loader<Cursor> Loader, Cursor data) {
        if(data == null) {
            mAdapter.swapData(null);
            mDataZero.setClickable(true);
            mDataZero.setVisibility(View.VISIBLE);
            mProgress.setVisibility(View.GONE);
            mList.setVisibility(View.GONE);
            if (!MainFragment.isNetworkAvailable(getActivity())){
                mDataZero.setText(getString(R.string.have_no_internet));
            }else{
                mDataZero.setText(getString(R.string.can_not_connect_to_service));
            }
            mDataZero.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    getLoaderManager().restartLoader(0, null, ProfileEventsFragment.this);
                    mProgress.setVisibility(View.VISIBLE);
                    mList.setVisibility(View.GONE);
                    mDataZero.setVisibility(View.GONE);
                }
            });
        }
        else {
            mAdapter.swapData(data);
            mProgress.setVisibility(View.GONE);
            mList.setVisibility(View.VISIBLE);
        }
    }

    @Override
    public void onLoaderReset(Loader<Cursor> loader) {

    }

}
