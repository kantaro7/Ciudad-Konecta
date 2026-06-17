package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.database.Cursor;
import android.database.DataSetObserver;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.CursorAdapter;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.Contract;

/**
 * Created by Rafael on 28/01/2015.
 */
public class BenefitAdapter extends RecyclerView.Adapter<BenefitAdapter.ViewHolder> {

    private Cursor mCursor;
    private DataObserverImpl mObserver;

    public BenefitAdapter(Cursor c) {
        mCursor = c;
        mObserver = new DataObserverImpl();
        if(mCursor != null && !mCursor.isClosed()) {
            mCursor.moveToFirst();
            mCursor.registerDataSetObserver(mObserver);
        }
    }



    @Override
    public BenefitAdapter.ViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_layout, parent, false);
        return new ViewHolder(view);
    }

    @Override
    public void onBindViewHolder(BenefitAdapter.ViewHolder holder, int position) {

        if(mCursor.moveToPosition(position)) {
            try {
                holder.mText.setText(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_TITLE)));
                if (Boolean.parseBoolean(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_BUY_DISPONIBILITY)))) {
                    holder.mAvailableBkg.setVisibility(View.VISIBLE);
                    holder.mAvailableText.setVisibility(View.GONE);
                    holder.mAvailableBuy.setVisibility(View.VISIBLE);
                } else if (Contract.CONST_SHOW_AVAILABLE_INDICATOR != mCursor.getLong(mCursor.getColumnIndex(Contract.COLUMN_TYPE))) {
                    holder.mAvailableBkg.setVisibility(View.GONE);
                    holder.mAvailableText.setVisibility(View.GONE);
                    holder.mAvailableBuy.setVisibility(View.GONE);
                } else {
                    holder.mAvailableBkg.setVisibility(View.VISIBLE);
                    holder.mAvailableText.setVisibility(View.VISIBLE);
                    holder.mAvailableBuy.setVisibility(View.GONE);
                    holder.mAvailableText.setText(
                            String.valueOf(mCursor.getLong(mCursor.getColumnIndex(Contract.COLUMN_AVAILABLE))));
                }

                App.getInstance().getPicasso().load(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_IMAGE_URL)))
                        .into(holder.mImage);
            }catch (Exception ex){
                Log.i("LOCURA", ex.getMessage() + "" + mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_TITLE)));
            }
        }
    }

    public void swapCursor(Cursor cursor){
        if(mCursor != null)
            mCursor.unregisterDataSetObserver(mObserver);
        mCursor = cursor;
        if(mCursor != null)
            mCursor.registerDataSetObserver(mObserver);
        notifyDataSetChanged();
    }

    @Override
    public int getItemCount() {
        return (mCursor==null || mCursor.isClosed())? 0 : mCursor.getCount();
    }

    public class ViewHolder extends RecyclerView.ViewHolder{
        public TextView mText;
        public ImageView mImage;

        public ImageView mAvailableBkg;
        public ImageView mAvailableBuy;
        public TextView mAvailableText;

        public int height;
        public int width;

        public ViewHolder(View itemView) {
            super(itemView);
            mText = (TextView) itemView.findViewById(R.id.text);
            mAvailableText = (TextView) itemView.findViewById(R.id.available_text);
            mImage = (ImageView) itemView.findViewById(R.id.image);
            mAvailableBkg = (ImageView) itemView.findViewById(R.id.available_bkg);
            mAvailableBuy = (ImageView) itemView.findViewById(R.id.available_buy);
        }
    }

    private class DataObserverImpl extends DataSetObserver{
        @Override
        public void onChanged() {
            notifyDataSetChanged();
        }

        @Override
        public void onInvalidated() {
            notifyDataSetChanged();
        }
    }
}
