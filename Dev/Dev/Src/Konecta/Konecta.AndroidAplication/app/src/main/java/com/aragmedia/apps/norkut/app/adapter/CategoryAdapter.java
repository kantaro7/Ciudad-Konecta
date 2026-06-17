package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.graphics.drawable.Drawable;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;

import com.aragmedia.apps.norkut.R;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 09-03-2016. to ciudadKonecta-Norkut
 */
public class CategoryAdapter extends RecyclerView.Adapter<CategoryAdapter.mViewHolder>{
    ArrayList<itemCategory> mList;
    Context mContext;
    public CategoryAdapter(Context pContext) {
        mContext = pContext;
        mList = fillListCategory();
    }

    @Override
    public mViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new mViewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_category, parent, false));
    }

    @Override
    public void onBindViewHolder(mViewHolder holder, int position) {
        holder.mImagen.setImageDrawable(mList.get(position).mImg);

        if (mList.get(position).isCheked()){
            holder.mImagen.setBackgroundDrawable(mContext.getResources().getDrawable(R.drawable.category_background_active));
        }else{
            holder.mImagen.setBackgroundDrawable(mContext.getResources().getDrawable(R.drawable.category_background_disable));
        }
    }

    @Override
    public int getItemCount() {
        return mList.size();
    }

    protected class mViewHolder extends RecyclerView.ViewHolder{
        ImageView mImagen;
        public mViewHolder(View itemView) {
            super(itemView);
            mImagen = (ImageView) itemView.findViewById(R.id.category_icon);
        }
    }
    public boolean onItemCategoryChecked(int position){
        if (mList.get(position).isCheked()){
            mList.get(position).setCheked(false);
            notifyDataSetChanged();
            return false;
        }else {
            for (itemCategory x : mList) {
                x.setCheked(false);
            }
            mList.get(position).setCheked(true);
            notifyDataSetChanged();
            return true;
        }
    }
    public void resetCheckets(){
        for (itemCategory x : mList){
            x.setCheked(false);
        }
        notifyDataSetChanged();
    }
    private ArrayList<itemCategory> fillListCategory(){
        ArrayList<itemCategory> pList = new ArrayList<>();
   /*     pList.add(new itemCategory(false, 1, mContext.getResources().getString(R.string.hotels), mContext.getResources().getDrawable(R.drawable.ic_hoteles)));
        pList.add(new itemCategory(false, 2, mContext.getResources().getString(R.string.restaurant), mContext.getResources().getDrawable(R.drawable.ic_restaurant)));
        pList.add(new itemCategory(false, 3, mContext.getResources().getString(R.string.funny), mContext.getResources().getDrawable(R.drawable.ic_diversion)));
        pList.add(new itemCategory(false, 4, mContext.getResources().getString(R.string.shop), mContext.getResources().getDrawable(R.drawable.ic_tiendas)));
        pList.add(new itemCategory(false, 5, mContext.getResources().getString(R.string.others), mContext.getResources().getDrawable(R.drawable.ic_otros)));*/
        pList.add(new itemCategory(false, 1, "hoteles", mContext.getResources().getDrawable(R.drawable.ic_hoteles)));
        pList.add(new itemCategory(false, 2, "restaurantes", mContext.getResources().getDrawable(R.drawable.ic_restaurant)));
        pList.add(new itemCategory(false, 3, "diversion", mContext.getResources().getDrawable(R.drawable.ic_diversion)));
        pList.add(new itemCategory(false, 4, "tiendas", mContext.getResources().getDrawable(R.drawable.ic_tiendas)));
        pList.add(new itemCategory(false, 5, "otros", mContext.getResources().getDrawable(R.drawable.ic_otros)));
        return pList;
    }
    protected class itemCategory {
        private boolean Checked;
        private int Id;
        private String name;
        private Drawable mImg;
        public itemCategory(boolean checked, int id, String name, Drawable pImg) {
            Checked = checked;
            Id = id;
            this.name = name;
            mImg = pImg;
        }

        public boolean isCheked() {
            return Checked;
        }

        public void setCheked(boolean state) {
            this.Checked = state;
        }

        public int getId() {
            return Id;
        }

        public void setId(int id) {
            Id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }
    }
    public int getSelectedCategoryId(int position){
        return mList.get(position).getId();
    }
    public String getSelectedCategoryName(int position){
        return mList.get(position).getName();
    }
}
