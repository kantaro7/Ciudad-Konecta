package com.aragmedia.apps.norkut.app.adapter;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.data.Tarjeta;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class CardInfoAdapter extends RecyclerView.Adapter<CardInfoAdapter.viewHolder> {
    ArrayList<Tarjeta> mList;
    Context mContext;
    cardinfoCallback callback;
    public CardInfoAdapter(Context pContext, ArrayList<Tarjeta> pCards, cardinfoCallback pcall) {
        super();
        mList=pCards;
        mContext = pContext;
        callback = pcall;
    }

    @Override
    public viewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new viewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_creditcard, parent, false));
    }

    @Override
    public void onBindViewHolder(viewHolder holder, int position) {
        holder.getTvCardTitule().setText(mList.get(position).getTitular());
        holder.getTvCardNumber().setText(mList.get(position).getNumero());
        holder.getTvCardExpires().setText(mList.get(position).getExpiracion());
        if (mList.get(position).getTipo().equals("MASTER CARD"))
            holder.getImagen().setImageDrawable(mContext.getResources().getDrawable(R.drawable.master));
        if (mList.get(position).getTipo().equals("VISA"))
        holder.getImagen().setImageDrawable(mContext.getResources().getDrawable(R.drawable.visa));
    }

    @Override
    public int getItemCount() {
        return mList.size();
    }

    protected class viewHolder extends RecyclerView.ViewHolder implements View.OnClickListener{
        TextView TvCardNumber, TvCardTitule, TvCardExpires;
        ImageView Imagen;
        public viewHolder(View itemView) {
            super(itemView);
            TvCardNumber = (TextView) itemView.findViewById(R.id.card_number);
            TvCardTitule = (TextView) itemView.findViewById(R.id.card_titule);
            TvCardExpires = (TextView) itemView.findViewById(R.id.card_date);
            Imagen = (ImageView) itemView.findViewById(R.id.card_img);
            itemView.setOnClickListener(this);
        }

        public TextView getTvCardNumber() {
            return TvCardNumber;
        }

        public TextView getTvCardTitule() {
            return TvCardTitule;
        }

        public TextView getTvCardExpires() {
            return TvCardExpires;
        }

        @Override
        public void onClick(View v) {
            callback.onSelected();
        }

        public ImageView getImagen() {
            return Imagen;
        }
    }
    public interface cardinfoCallback{
        void onSelected();
    }
}
