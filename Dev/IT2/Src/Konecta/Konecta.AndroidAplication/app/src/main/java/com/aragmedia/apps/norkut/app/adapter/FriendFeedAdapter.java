package com.aragmedia.apps.norkut.app.adapter;

import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.BaseAdapter;
import android.widget.HorizontalScrollView;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.data.ResponseActividadKonectados;

import java.util.List;

/**
 * Created by Rafael on 03/12/2014.
 */
public class FriendFeedAdapter extends RecyclerView.Adapter<FriendFeedAdapter.ViewHolder> {

    private ResponseActividadKonectados mData;


    public FriendFeedAdapter(ResponseActividadKonectados data){
        super();
        mData = data;
    }

    @Override
    public ViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        final View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_feed,parent,false);
        return new ViewHolder(view);
    }

    @Override
    public void onBindViewHolder(ViewHolder holder, int position) {
        LayoutInflater inflater = LayoutInflater.from(holder.CONTENT.getContext());
        holder.CONTENT.removeAllViews();
        holder.TITLE.setText(mData.getResult().get(position).getName() + " " +
                mData.getResult().get(position).getLastName());
        for(ResponseActividadKonectados.ResponseWrapper info : mData.getResult().get(position).getData()){
            View view = inflater.inflate(R.layout.item_friend_data,holder.CONTENT,true);
            final ImageView imageView = (ImageView) view.findViewById(R.id.image);
            if(info.getBenefit().getMediosDifusion()!= null && info.getBenefit().getMediosDifusion().get(0).getContenido()!=null)
                App.getInstance().getPicasso()
                        .with(imageView.getContext()).load(info.getBenefit().getMediosDifusion().get(0).getContenido().getUrl())
                        .into(imageView);
        }
    }

    @Override
    public long getItemId(int i) {
        return i;
    }

    @Override
    public int getItemCount() {
        return (mData==null)? 0 : mData.getResult().size();
    }


    public static class ViewHolder extends RecyclerView.ViewHolder{

        public LinearLayout CONTENT;
        public TextView TITLE;


        public ViewHolder(View itemView) {
            super(itemView);
            TITLE = (TextView) itemView.findViewById(R.id.name);
            CONTENT = (LinearLayout) itemView.findViewById(R.id.container);
        }
    }

}
