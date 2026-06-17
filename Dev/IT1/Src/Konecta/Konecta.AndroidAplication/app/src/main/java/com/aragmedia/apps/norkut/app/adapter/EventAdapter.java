package com.aragmedia.apps.norkut.app.adapter;

import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.data.Beneficio;

import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.List;

/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class EventAdapter extends RecyclerView.Adapter<EventAdapter.Holder> implements BaseGetData {

    private List<Beneficio> mData;
    private DateFormat mHourformat=new SimpleDateFormat("K:mm a");
    private DateFormat mDayFormat=new SimpleDateFormat("d");
    private DateFormat mMonthFormat=new SimpleDateFormat("m");



    public EventAdapter(List<Beneficio> data) {
        super();
        mData = data;
        mHourformat=new SimpleDateFormat("K:mm a");
        mDayFormat=new SimpleDateFormat("d");
        mMonthFormat=new SimpleDateFormat("MMM");
    }

    @Override
    public Holder onCreateViewHolder(ViewGroup parent, int i) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.event_list_item_layout, parent, false);
        return new Holder(view);
    }

    @Override
    public void onBindViewHolder(final Holder holder, int i) {
        final Beneficio beneficio = mData.get(i);
        String month=mMonthFormat.format(beneficio.getFechaInicio());
        //month=month.substring(0,month.length()-1);
        Calendar cal=Calendar.getInstance();
        cal.setTime(beneficio.getFechaInicio());

        holder.Day.setText(mDayFormat.format(beneficio.getFechaInicio()));

        holder.Month.setText(month);
        holder.Title.setText(beneficio.getTitulo());
        holder.Description.setText(beneficio.getDescripcion());

        holder.Hour.setText(mHourformat.format(beneficio.getFechaInicio()));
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


    public static class Holder extends RecyclerView.ViewHolder {

        public TextView Day;
        public TextView Month;
        public TextView Title;
        public TextView Hour;
        public TextView Description;


        public Holder(View itemView) {
            super(itemView);
            Day = (TextView) itemView.findViewById(R.id.day);
            Month = (TextView) itemView.findViewById(R.id.month);
            Title = (TextView) itemView.findViewById(R.id.title);
            Hour = (TextView) itemView.findViewById(R.id.hour);
            Description = (TextView) itemView.findViewById(R.id.description);
        }


    }
}
