package com.aragmedia.apps.norkut.app.adapter;

import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.squareup.picasso.Picasso;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 14-05-2016. to CiudadKonecta-Norkut
 */
public class AttempToBuyAdapter extends RecyclerView.Adapter<AttempToBuyAdapter.mViewHolder>{
    ArrayList<Compra> mList;

    public AttempToBuyAdapter(ArrayList<Compra> pList) {
        super();
        this.mList = pList;
    }

    @Override
    public mViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new mViewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_attemptobuy, parent, false));
    }

    @Override
    public void onBindViewHolder(mViewHolder holder, int position) {
        holder.getTvTitle().setText(mList.get(position).mBeneficio.getTitulo());
        holder.getTvCount().setText("X"
                .concat(String.valueOf(mList.get(position).mVenta.get(0).getCantidad()))
                .concat(" - ")
                .concat(PaymentOperationsHelper.ToMoneyString(mList.get(position).mVenta.get(0).getPrecio()))
                .concat((mList.get(position).mVenta.get(0).getCodigoEntrada() != 0) ? String.valueOf(" (" + mList.get(position).mVenta.get(0).getDescripcionEntrada() + ")") : ""));
        holder.getTvTotal().setText("Total: ".concat(PaymentOperationsHelper.ToMoneyString((mList.get(position).mVenta.get(0).getPrecioTotal()))));
        App.getInstance().getPicasso().load(mList.get(position).mBeneficio.getMediosDifusion().getContenido().getUrl()).into(holder.getIvImage());
    }

    @Override
    public int getItemCount() {
        return (mList != null) ? mList.size() : 0;
    }

    protected class mViewHolder extends RecyclerView.ViewHolder{
        private TextView TvTitle, TvCount, TvTotal;
        private ImageView IvImage;
        public mViewHolder(View itemView) {
            super(itemView);
            TvTitle = (TextView) itemView.findViewById(R.id.itemtobuy_title);
            TvCount = (TextView) itemView.findViewById(R.id.itemtobuy_count);
            TvTotal = (TextView) itemView.findViewById(R.id.itemtobuy_total);
            IvImage = (ImageView) itemView.findViewById(R.id.itemtobuy_icon);
        }

        public TextView getTvTitle() {
            return TvTitle;
        }

        public TextView getTvCount() {
            return TvCount;
        }

        public TextView getTvTotal() {
            return TvTotal;
        }

        public ImageView getIvImage() {
            return IvImage;
        }
    }
}
