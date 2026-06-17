package com.aragmedia.apps.norkut.app.adapter;

import android.net.Uri;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.squareup.picasso.Callback;

import java.util.List;

/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class FavoriteAdapter extends RecyclerView.Adapter<FavoriteAdapter.Holder> implements BaseGetData{

    private static final String LOG_TAG = FavoriteAdapter.class.getCanonicalName();

    private List<Beneficio> mData;


    public FavoriteAdapter(List<Beneficio> data) {
        super();
        mData = data;
    }

    @Override
    public Holder onCreateViewHolder(ViewGroup parent, int i) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_profile_list, parent, false);
        return new Holder(view);
    }

    @Override
    public void onBindViewHolder(final Holder holder, int i) {
        final Beneficio beneficio = mData.get(i);
        if(beneficio.getMediosDifusion()!= null && beneficio.getMediosDifusion().size()>0 &&
                beneficio.getMediosDifusion().get(0).getContenido()!=null &&
                beneficio.getMediosDifusion().get(0).getContenido().getUrl()!=null) {
            holder.mImage.post(new Runnable() {
                @Override
                public void run() {
                    try {
                        App.getInstance().getPicasso()
                                .with(holder.mImage.getContext())
                                .load(Uri.parse(beneficio.getMediosDifusion().get(0).getContenido().getUrl()))
                                .resize(holder.mImage.getWidth(), holder.mImage.getHeight())
                                .centerCrop()
                                .into(holder.mImage, new Callback() {
                                    @Override
                                    public void onSuccess() {
                                        holder.mImage.setBackgroundColor(holder.mImage.getContext().getResources().getColor(android.R.color.transparent));
                                    }

                                    @Override
                                    public void onError() {

                                    }
                                });
                    } catch (Exception e) {
                        Log.e(LOG_TAG, e.getMessage());
                    }
                }
            });
        }else{
            holder.mImage.setImageBitmap(null);
        }
    }

    @Override
    public int getItemCount() {
        return (mData == null) ? 0 : mData.size();
    }

    public void swapData(List<Beneficio> data) {
        mData = data;
        notifyDataSetChanged();
    }

    public void add(List<Beneficio> data){
        mData.addAll(data);
        notifyDataSetChanged();
    }

    @Override
    public List<Beneficio> getData() {
        return mData;
    }

    @Override
    public void genericNotifyChange() {
        notifyDataSetChanged();
    }


    public static class Holder extends RecyclerView.ViewHolder implements View.OnLayoutChangeListener {
        public ImageView mImage;

        public int height;
        public int width;

        public Holder(View itemView) {
            super(itemView);
            mImage = (ImageView) itemView.findViewById(R.id.image);
            mImage.addOnLayoutChangeListener(this);
        }


        @Override
        public void onLayoutChange(View view, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8) {
            width = view.getMeasuredWidth();
            height = view.getMeasuredHeight();
        }
    }
}
