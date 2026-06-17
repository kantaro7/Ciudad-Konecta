package com.aragmedia.apps.norkut.app.adapter;

import android.support.v4.view.PagerAdapter;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.data.Beneficio;

import java.util.List;

/**
 * Created by Rafael on 15/11/2014.
 */
public class ViewPagerImageAdapter extends PagerAdapter {


    private List<Beneficio> mData;


    public ViewPagerImageAdapter(List<Beneficio> data){
        mData=data;
    }

    @Override
    public int getCount() {
        return (mData==null? 0 : mData.size());
    }

    @Override
    public boolean isViewFromObject(View view, Object o) {
        return (view==o);
    }

    @Override
    public Object instantiateItem(ViewGroup parent,int position){
        final Beneficio beneficio=mData.get(position);
        View view= LayoutInflater.from(parent.getContext())
                .inflate(R.layout.details_item_layout, parent, false);
        final ImageView image=(ImageView) view.findViewById(R.id.image);
        parent.addView(view);

        App.getInstance().getPicasso()
                .with(parent.getContext())
                .load(beneficio.getMediosDifusion().get(0).getContenido().getUrl())
                .fit().into(image);

        return view;
    }

    @Override
    public void destroyItem(ViewGroup container,int position,Object object){
        container.removeView((View) object);
    }

    public List<Beneficio> getData(){
        return mData;
    }

}
