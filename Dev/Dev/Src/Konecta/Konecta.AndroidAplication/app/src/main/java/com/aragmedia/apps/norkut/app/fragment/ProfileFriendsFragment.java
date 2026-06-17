package com.aragmedia.apps.norkut.app.fragment;

import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v4.app.Fragment;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.Loader;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ProgressBar;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.FriendFeedAdapter;
import com.aragmedia.apps.norkut.app.loader.ActividadKonectadosLoader;
import com.aragmedia.apps.norkut.data.ResponseActividadKonectados;

/**
 * Created by Rafael on 03/12/2014.
 */
public class ProfileFriendsFragment extends Fragment implements LoaderManager.LoaderCallbacks<ResponseActividadKonectados> {

    private RecyclerView mList;
    private ProgressBar mProgress;

    @Override
    public View onCreateView(LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        final View view = inflater.inflate(R.layout.fragment_friends_feed,container,false);
        mList = (RecyclerView) view.findViewById(R.id.list);
        mProgress = (ProgressBar) view.findViewById(R.id.progress);
        mList.setLayoutManager(new LinearLayoutManager(getActivity(),LinearLayoutManager.VERTICAL,false));
        return view;
    }

    @Override
    public void onViewCreated(View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        getLoaderManager().initLoader(0,null,this);
    }


    @Override
    public Loader<ResponseActividadKonectados> onCreateLoader(int id, Bundle args) {
        return new ActividadKonectadosLoader(getActivity());
    }

    @Override
    public void onLoadFinished(Loader<ResponseActividadKonectados> loader, ResponseActividadKonectados data) {
        mList.setAdapter(new FriendFeedAdapter(data));
        mProgress.setVisibility(View.GONE);
        mList.setVisibility(View.VISIBLE);
    }

    @Override
    public void onLoaderReset(Loader<ResponseActividadKonectados> loader) {

    }
}
