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
public class BeneficioAdapter extends RecyclerView.Adapter<BeneficioAdapter.Holder> implements BaseGetData{

    private static final String LOG_TAG = BeneficioAdapter.class.getCanonicalName();

    private List<Beneficio> mData;


    public BeneficioAdapter(List<Beneficio> data) {
        super();
        mData = data;
    }

    @Override
    public Holder onCreateViewHolder(ViewGroup parent, int i) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_layout, parent, false);
        return new Holder(view);
    }

    @Override
    public void onBindViewHolder(final Holder holder, int i) {
        final Beneficio beneficio = mData.get(i);
        holder.mText.setText(beneficio.getTitulo());

        if (Beneficio.MOSTRAR_CANTIDAD_DISPONIBLES != beneficio.getTipoBeneficio().getCodigo()) {
            holder.mAvailableBkg.setVisibility(View.GONE);
            holder.mAvailableText.setVisibility(View.GONE);
        }else{
            holder.mAvailableBkg.setVisibility(View.VISIBLE);
            holder.mAvailableText.setVisibility(View.VISIBLE);
            holder.mAvailableText.setText(String.valueOf(beneficio.getCantidadDisponible()));
        }

        holder.mImage.setBackgroundColor(holder.mImage.getContext().getResources().getColor(android.R.color.darker_gray));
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
                    if(e!=null)
                        Log.e(LOG_TAG, e.getMessage(), e);
                }
            }
        });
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


    public static class Holder extends RecyclerView.ViewHolder implements View.OnLayoutChangeListener {

        public TextView mText;
        public ImageView mImage;

        public ImageView mAvailableBkg;
        public TextView mAvailableText;

        public int height;
        public int width;

        public Holder(View itemView) {
            super(itemView);
            mText = (TextView) itemView.findViewById(R.id.text);
            mAvailableText = (TextView) itemView.findViewById(R.id.available_text);
            mImage = (ImageView) itemView.findViewById(R.id.image);
            mImage.addOnLayoutChangeListener(this);
            mAvailableBkg = (ImageView) itemView.findViewById(R.id.available_bkg);
        }


        @Override
        public void onLayoutChange(View view, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8) {
            width = view.getMeasuredWidth();
            height = view.getMeasuredHeight();
        }
    }

    public List<Beneficio> getData(){
        return mData;
    }

    @Override
    public void genericNotifyChange() {
        notifyDataSetChanged();
    }
}
