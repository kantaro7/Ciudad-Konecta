package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.support.v7.widget.RecyclerView;
import android.text.Html;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.SaleActivity;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.data.Compra;
import com.aragmedia.apps.norkut.data.InformacionVenta;
import com.squareup.picasso.Picasso;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;
import java.util.TimeZone;

/**
 * Created by Ervin.LaRosa on 19-02-2016. to ciudadKonecta-Norkut
 */
public class MyBuyAdapter extends RecyclerView.Adapter<MyBuyAdapter.mViewHolder>{
    private ArrayList<Compra> mList;
    private Calendar mCalendar;
    private Context mContext;
    private SimpleDateFormat mDateFormat;
    private SimpleDateFormat mHourFormat;

    public MyBuyAdapter(ArrayList<Compra> pList, Context pContext) {
        super();
        this.mList = pList;
        this.mContext = pContext;
        mCalendar = Calendar.getInstance();
        mDateFormat = new SimpleDateFormat("dd-MM-yyyy", Locale.US);
        mDateFormat.setTimeZone((TimeZone.getTimeZone("UTC")));
        mHourFormat = new SimpleDateFormat("hh:mm a", Locale.US);
        mHourFormat.setTimeZone((TimeZone.getTimeZone("UTC")));
    }

    @Override
    public mViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new mViewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_mybuy, parent, false));
    }

    @Override
    public void onBindViewHolder(mViewHolder holder, int position) {
        holder.getTitle().setText(mList.get(position).mBeneficio.getTitulo());
        holder.getCount().setText("X".concat(String.valueOf(getTotalCount(mList.get(position)))).concat(" - Item(s)"));
        holder.getDate().setText(mDateFormat.format((mList.get(position).mBeneficio.getmFechaEvento().getTime())));
        holder.getHour().setText(mHourFormat.format((mList.get(position).mBeneficio.getmFechaEvento().getTime())));
        Picasso.with(App.getInstance()).load(mList.get(position).mBeneficio.getMediosDifusion().getContenido().getUrl()).into(holder.getImgItem());
        try{
            holder.getTicket1().setText(Html.fromHtml("<font color='#FF4081'>Item 1 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(0) + "</font>")), TextView.BufferType.SPANNABLE);
            holder.getTicket1().setVisibility(View.VISIBLE);
            holder.getTicket2().setText(Html.fromHtml("<font color='#FF4081'>Item 2 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(1) + "</font>")), TextView.BufferType.SPANNABLE);
            holder.getTicket2().setVisibility(View.VISIBLE);
            holder.getTicket3().setText(Html.fromHtml("<font color='#FF4081'>Item 3 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(2) + "</font>")), TextView.BufferType.SPANNABLE);
            holder.getTicket3().setVisibility(View.VISIBLE);
        }catch (Exception ex){
            try {
                holder.getTicket1().setText(Html.fromHtml("<font color='#FF4081'>Item 1 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(0) + "</font>")), TextView.BufferType.SPANNABLE);
                holder.getTicket1().setVisibility(View.VISIBLE);
                holder.getTicket2().setText(Html.fromHtml("<font color='#FF4081'>Item 2 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(1) + "</font>")), TextView.BufferType.SPANNABLE);
                holder.getTicket2().setVisibility(View.VISIBLE);
                }catch (Exception ex2) {
                    holder.getTicket1().setText(Html.fromHtml("<font color='#FF4081'>Item 1 </font>".concat("<pre>:    </pre>").concat("<font color='black'>" + mList.get(position).mVenta.get(0).getmTickets().get(0) + "</font>")), TextView.BufferType.SPANNABLE);
                    holder.getTicket1().setVisibility(View.VISIBLE);
                }
            }
        if (mList.get(position).mBeneficio.getTipoBeneficio().getCodigo() == Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE){
            holder.getDateTimeContainer().setVisibility(View.GONE);
            holder.getType().setText("N/A");
        }else{
            holder.getDateTimeContainer().setVisibility(View.VISIBLE);
            holder.getType().setText(mList.get(position).mVenta.get(0).getDescripcionEntrada().substring(0, 3).toUpperCase());
        }

    }

    @Override
    public int getItemCount() {
        return (mList != null) ? mList.size() : 0;
    }

    protected class mViewHolder extends RecyclerView.ViewHolder implements View.OnClickListener{
        TextView TvTitleType, TvTitleItem, TvBuyDate, TvBuyHour, TvItemCount, TvTicket1, TvTicket2, TvTicket3;
        ImageView ImgItem;
        View listTicketContainer, dateTimeContainer;
        public mViewHolder(View itemView) {
            super(itemView);
            TvTitleType = (TextView) itemView.findViewById(R.id.mybuy_type);
            TvTitleItem = (TextView) itemView.findViewById(R.id.mybuy_title);
            TvBuyDate = (TextView) itemView.findViewById(R.id.mybuy_date);
            TvBuyHour = (TextView) itemView.findViewById(R.id.mybuy_hour);
            TvItemCount = (TextView) itemView.findViewById(R.id.mybuy_itemscount);
            TvTicket1 = (TextView) itemView.findViewById(R.id.mybuy_ticket1);
            TvTicket2 = (TextView) itemView.findViewById(R.id.mybuy_ticket2);
            TvTicket3 = (TextView) itemView.findViewById(R.id.mybuy_ticket3);
            ImgItem = (ImageView) itemView.findViewById(R.id.mybuy_img);
            listTicketContainer = itemView.findViewById(R.id.mybuy_ticketlist_container);
            dateTimeContainer = itemView.findViewById(R.id.datetime_mybuy_container);
            itemView.findViewById(R.id.item_mybuy_mainContainer).setOnClickListener(this);
        }

        public TextView getType() {
            return TvTitleType;
        }

        public TextView getTitle() {
            return TvTitleItem;
        }

        public TextView getDate() {
            return TvBuyDate;
        }

        public TextView getHour() {
            return TvBuyHour;
        }

        public TextView getCount() {
            return TvItemCount;
        }

        public TextView getTicket1() {
            return TvTicket1;
        }

        public TextView getTicket2() {
            return TvTicket2;
        }

        public TextView getTicket3() {
            return TvTicket3;
        }

        public ImageView getImgItem() {
            return ImgItem;
        }

        public View getDateTimeContainer() {
            return dateTimeContainer;
        }

        public View getListTicketsContainer(){ return listTicketContainer; }

        @Override
        public void onClick(View v) {
            switch (v.getId()){
                case R.id.item_mybuy_mainContainer:
                    Intent mIntent = new Intent(mContext, SaleActivity.class);
                    mIntent.putExtra("BuyInfo", true);
                    mIntent.putExtra("MyBuyData", mList.get(getAdapterPosition()));
                    mContext.startActivity(mIntent);
                break;
            }
        }
    }
    protected int getTotalCount(Compra pCompra) {
        int count = 0;
        for (InformacionVenta y : pCompra.mVenta)
            count += y.getTotalCount();
        return count;
    }
    public void swapData(ArrayList<Compra> pList){
        mList = pList;
        notifyDataSetChanged();
    }
}
