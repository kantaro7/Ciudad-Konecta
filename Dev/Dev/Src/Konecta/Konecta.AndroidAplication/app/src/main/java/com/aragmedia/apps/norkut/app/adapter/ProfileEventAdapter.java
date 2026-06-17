package com.aragmedia.apps.norkut.app.adapter;

import android.database.Cursor;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.data.Beneficio;

import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;
import java.util.TimeZone;

/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class ProfileEventAdapter extends RecyclerView.Adapter<ProfileEventAdapter.Holder>{

    private Cursor mData;
    private DateFormat mHourformat=new SimpleDateFormat("K:mm a", Locale.US);
    private DateFormat mDayFormat=new SimpleDateFormat("d", Locale.US);
    private DateFormat mMonthFormat=new SimpleDateFormat("m", Locale.US);



    public ProfileEventAdapter(Cursor data) {
        super();
        mData = data;
        mHourformat=new SimpleDateFormat("K:mm a", Locale.US);
        mDayFormat=new SimpleDateFormat("d", Locale.US);
        mMonthFormat=new SimpleDateFormat("MMM", Locale.US);
        mHourformat.setTimeZone(TimeZone.getTimeZone("UTC"));
        mDayFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        mMonthFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
    }

    @Override
    public Holder onCreateViewHolder(ViewGroup parent, int i) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.event_list_item_layout, parent, false);
        return new Holder(view);
    }

    @Override
    public void onBindViewHolder(final Holder holder, int i) {
        if(mData != null && mData.moveToPosition(i)) {
            final Date beginDate = new Date(mData.getLong(mData.getColumnIndex(Contract.COLUMN_END)));

            String month = mMonthFormat.format(beginDate);
            //month = month.substring(0, month.length() - 1);
            Calendar cal = Calendar.getInstance(TimeZone.getTimeZone("UTC"));
            cal.setTime(beginDate);

            holder.Day.setText(mDayFormat.format(beginDate));

            holder.Month.setText(month);
            holder.Title.setText(mData.getString(mData.getColumnIndex(Contract.COLUMN_TITLE)));
            holder.Description.setText(mData.getString(mData.getColumnIndex(Contract.COLUMN_DESCRIPTION)));

            holder.Hour.setText(mHourformat.format(beginDate));
        }
    }

    @Override
    public int getItemCount() {
        return (mData == null && !mData.isClosed()) ? 0 : mData.getCount();
    }

    public void swapData(Cursor data) {
        mData = data;
        notifyDataSetChanged();
    }


    public Cursor getCursorAt(int position){
        return (mData == null)?null : ((mData.moveToPosition(position))? mData : null);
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
