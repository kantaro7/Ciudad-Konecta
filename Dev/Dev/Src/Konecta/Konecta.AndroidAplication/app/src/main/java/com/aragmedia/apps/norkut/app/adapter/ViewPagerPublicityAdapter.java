package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.support.v4.view.PagerAdapter;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.ProgressBar;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.data.PublicidadAliado;
import com.squareup.picasso.Callback;
import com.squareup.picasso.Picasso;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 14-06-2016. to CiudadKonecta-Norkut
 */
public class ViewPagerPublicityAdapter extends PagerAdapter {

    private Context mContext;
    private ArrayList<PublicidadAliado> mList;

    public ViewPagerPublicityAdapter(Context pContext, ArrayList<PublicidadAliado> pList) {
        this.mContext = pContext;
        this.mList = pList;
    }

    @Override
    public Object instantiateItem(ViewGroup container, int position) {
        View mView = LayoutInflater.from(container.getContext()).inflate(R.layout.details_item_layout, container, false);
        ImageView imageView = (ImageView) mView.findViewById(R.id.image);
        ProgressBar mProgress = (ProgressBar) mView.findViewById(R.id.progress);
        container.addView(mView);
        mProgress.setVisibility(View.GONE);
        loadImage(mList.get(position).getURL(), imageView, mProgress);
        return mView;
    }

    private void loadImage(final String URL, final ImageView mImage, final ProgressBar mProgress){
        Picasso.with(mContext).load(URL).fit().into(mImage);
    }

    @Override
    public int getCount() {
        return (mList != null) ? mList.size() : 0;
    }

    @Override
    public boolean isViewFromObject(View view, Object object) {
        return (view==object);
    }

    public void swapData(ArrayList<PublicidadAliado> pList){
        this.mList = pList;
        notifyDataSetChanged();
    }
    public PublicidadAliado getPublicidad(int position){
        return mList.get(position);
    }

    @Override
    public void destroyItem(ViewGroup container, int position, Object object) {
        container.removeView((View) object);
    }

}
