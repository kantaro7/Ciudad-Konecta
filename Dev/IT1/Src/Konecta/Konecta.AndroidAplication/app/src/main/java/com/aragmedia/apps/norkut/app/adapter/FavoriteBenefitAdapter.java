package com.aragmedia.apps.norkut.app.adapter;

import android.database.Cursor;
import android.database.DataSetObserver;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.squareup.picasso.Callback;

/**
 * Created by Rafael on 28/01/2015.
 */
public class FavoriteBenefitAdapter extends RecyclerView.Adapter<FavoriteBenefitAdapter.ViewHolder> {

    private Cursor mCursor;
    private DataObserverImpl mObserver;

    public FavoriteBenefitAdapter(Cursor c) {
        mCursor = c;
        mObserver = new DataObserverImpl();
        if(mCursor != null && !mCursor.isClosed()) {
            mCursor.moveToFirst();
            mCursor.registerDataSetObserver(mObserver);
        }
    }



    @Override
    public FavoriteBenefitAdapter.ViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_profile_list, parent, false);
        return new ViewHolder(view);
    }

    @Override
    public void onBindViewHolder(final FavoriteBenefitAdapter.ViewHolder holder, int position) {

        if(mCursor.moveToPosition(position)) {
            App.getInstance().getPicasso().load(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_IMAGE_URL)))
                    .into(holder.mImage,new Callback() {
                        @Override
                        public void onSuccess() {
                            holder.mImage.setBackgroundColor(holder.mImage.getContext().getResources().getColor(android.R.color.transparent));
                        }

                        @Override
                        public void onError() {

                        }
                    });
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
        public ImageView mImage;

        public ViewHolder(View itemView) {
            super(itemView);
            mImage = (ImageView) itemView.findViewById(R.id.image);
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
