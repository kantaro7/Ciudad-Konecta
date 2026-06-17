package com.aragmedia.apps.norkut.app.adapter;

import android.database.Cursor;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.Contract;

/**
 * Created by Ervin.LaRosa on 04-05-2016. to CiudadKonecta-Norkut
 */
public class AlliedsAdapter extends RecyclerView.Adapter<AlliedsAdapter.mViewHolder>{
private Cursor mCursor;
public AlliedsAdapter(Cursor pCursor) {
        this.mCursor = pCursor;
        }

@Override
public mViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new mViewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_layout, parent, false));
        }

@Override
public void onBindViewHolder(mViewHolder holder, int position) {
        if(mCursor.moveToPosition(position)) {

        holder.mText.setText(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_NAME)));
        holder.mAvailableBkg.setVisibility(View.GONE);
        holder.mAvailableText.setVisibility(View.GONE);
        App.getInstance().getPicasso().load(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_IMAGE_URL)))
        .into(holder.mImage);
        }
        }

@Override
public int getItemCount() {
        return (mCursor==null || mCursor.isClosed()) ? 0 : mCursor.getCount();
        }

protected class mViewHolder extends RecyclerView.ViewHolder{
    public TextView mText;
    public ImageView mImage;

    public ImageView mAvailableBkg;
    public TextView mAvailableText;

    public mViewHolder(View itemView) {
        super(itemView);
        mText = (TextView) itemView.findViewById(R.id.text);
        mAvailableText = (TextView) itemView.findViewById(R.id.available_text);
        mImage = (ImageView) itemView.findViewById(R.id.image);
        mAvailableBkg = (ImageView) itemView.findViewById(R.id.available_bkg);
    }
}
    public void swapData(Cursor pcursor){
        mCursor = pcursor;
        this.notifyDataSetChanged();
    }
}
