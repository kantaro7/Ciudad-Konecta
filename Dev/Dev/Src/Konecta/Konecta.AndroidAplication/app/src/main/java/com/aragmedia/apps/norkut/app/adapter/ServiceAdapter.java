package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.AlliedProfileActivity;
import com.aragmedia.apps.norkut.app.content.CacheHelper;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.data.CategoriasCiudadKonecta;
import com.aragmedia.apps.norkut.data.TipoServicio;

import java.io.IOException;
import java.util.ArrayList;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 11-03-2016. to ciudadKonecta-Norkut
 */
public class ServiceAdapter extends RecyclerView.Adapter<RecyclerView.ViewHolder>{
    ArrayList<TipoServicio> mList;
    ArrayList<TipoServicio> bakupList;
    ArrayList<TipoServicio> primitiveList;
    private Context mContext;
    private static final int TYPE_HEADER = 0;
    public static final int TYPE_ITEM = 1;

    public ServiceAdapter(Cursor pCursor, Context pContext) {
        super();
        mList =  AddLetterHeader(SwapCursorToServiceList(pCursor));
        bakupList = cloneList(mList);
        primitiveList = new ArrayList<>();
        mContext = pContext;
    }

    @Override
    public RecyclerView.ViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        if (viewType == TYPE_HEADER){
            return new mVHHeader(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_alphabetic, parent, false));
        }else if (viewType == TYPE_ITEM){
            return new mVHitem(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_service, parent, false));
        }
        throw new RuntimeException("Aqui falta un viewType");
    }

    @Override
    public void onBindViewHolder(RecyclerView.ViewHolder holder, int position) {
        if (holder instanceof mVHitem){
            ((mVHitem)holder).getName().setText(mList.get(position).getDescripcion());
        }else if (holder instanceof mVHHeader){
            ((mVHHeader)holder).getLetter().setText(mList.get(position).getDescripcion());
        }

    }

    @Override
    public int getItemViewType(int position) {
        //return super.getItemViewType(position);
        if (mList.get(position).getDescripcion().length()>1)
            return TYPE_ITEM;
        else
            return TYPE_HEADER;
    }

    @Override
    public int getItemCount() {
        return (mList != null) ? mList.size() : 0;
    }

    protected class mVHitem extends RecyclerView.ViewHolder implements View.OnClickListener{
        private TextView mName;
        public mVHitem(View itemView) {
            super(itemView);
            mName = (TextView) itemView.findViewById(R.id.itemService_name);
            itemView.setOnClickListener(this);
        }

        public TextView getName() {
            return mName;
        }

        @Override
        public void onClick(View v) {
            Intent AlliedProfileIntent = new Intent(mContext, AlliedProfileActivity.class);
            AlliedProfileIntent.putExtra(AlliedProfileActivity.ALLIED_TITLE, mList.get(getAdapterPosition()).getDescripcion());
            AlliedProfileIntent.putExtra(AlliedProfileActivity.ALLIED_ID, mList.get(getAdapterPosition()).getCodigo());
            AlliedProfileIntent.putExtra(AlliedProfileActivity.ISSERVICE, true);
            mContext.startActivity(AlliedProfileIntent);
        }
    }
    protected class mVHHeader extends RecyclerView.ViewHolder{
        private TextView mLetter;
        public mVHHeader(View itemView) {
            super(itemView);
            mLetter = (TextView) itemView.findViewById(R.id.Tv_alphabeticLetter);
        }
        public TextView getLetter() {
            return mLetter;
        }
    }

    private ArrayList<String> OrderListAlphabetical(ArrayList<String> pList){
        List<String> subList = pList.subList(0, pList.size());
        java.util.Collections.sort(subList);
        ArrayList<String> subsubList = new ArrayList<>();
        for (String x : subList) {
            subsubList.add(x);
        }
        return subsubList;
    }
    private ArrayList<TipoServicio> AddLetterHeader(ArrayList<TipoServicio> pList){
        if (pList != null) {
            ArrayList<TipoServicio> subList = new ArrayList<>();
            char Letter = '0';
            for (TipoServicio x : pList) {
                if (x.getDescripcion().charAt(0) == '|'){
                    continue;
                }else if (x.getDescripcion().charAt(0) != Letter) {
                    Letter = x.getDescripcion().charAt(0);
                    subList.add(new TipoServicio(-1, String.valueOf(Letter), 0));
                    subList.add(new TipoServicio(x.getCodigo(), x.getDescripcion(), x.getCategoria()));
                } else {
                    subList.add(x);
                }
            }
            return subList;
        }else{
            return null;
        }
    }
    public void SwapData(Cursor pCursor){
        FilterData("");
        primitiveList.addAll(SwapCursorToServiceList(pCursor));
        if (mList != null){
            mList.addAll(AddLetterHeader(SwapCursorToServiceList(pCursor)));
        }else{
            mList = AddLetterHeader(SwapCursorToServiceList(pCursor));
        }
        bakupList = cloneList(mList);
        notifyDataSetChanged();
    }
    public ArrayList<TipoServicio> getList(){
        return primitiveList;
    }
    private ArrayList<TipoServicio> SwapCursorToServiceList(Cursor pCursor){
        if (pCursor != null) {
            pCursor.moveToFirst();
            ArrayList<TipoServicio> mSub = new ArrayList<>();
            mSub.add(new TipoServicio(pCursor.getLong(pCursor.getColumnIndex(Contract.COLUMN_ID)), pCursor.getString(pCursor.getColumnIndex(Contract.COLUMN_NAME)), pCursor.getLong(pCursor.getColumnIndex(Contract.COLUMN_CATEGORY))));
            while (pCursor.moveToNext()) {
                mSub.add(new TipoServicio(pCursor.getLong(pCursor.getColumnIndex(Contract.COLUMN_ID)), pCursor.getString(pCursor.getColumnIndex(Contract.COLUMN_NAME)), pCursor.getLong(pCursor.getColumnIndex(Contract.COLUMN_CATEGORY))));
            }
            return mSub;
        }else{
            return null;
        }
    }

    /**
     * Filtra las información de la lista a partir del query ingresado
     * @param query Query para filtrar por nombre
     * */
    public void FilterData(String query){
        if (mList != null) {
                mList.clear();
               switch (query.toLowerCase()){
                   case "hoteles":
                       FiltrarPorCategoria(1);
                       break;
                   case "restaurantes":
                       FiltrarPorCategoria(2);
                       break;
                   case "diversion":
                       FiltrarPorCategoria(3);
                       break;
                   case "tiendas":
                       FiltrarPorCategoria(4);
                       break;
                   case "otros":
                       FiltrarPorCategoria(5);
                       break;
                   case "":
                       for (TipoServicio x : bakupList) {
                           mList.add(new TipoServicio(x.getCodigo(), x.getDescripcion(), x.getCategoria()));
                       }
                       break;
                   default:
                       for (TipoServicio x : bakupList) {
                           if (x.getDescripcion().toLowerCase().contains(query.toLowerCase())) {
                               mList.add(new TipoServicio(x.getCodigo(), x.getDescripcion(), x.getCategoria()));
                           }
                       }
                       break;
               }
            }
            notifyDataSetChanged();

    }
    public void FiltrarPorCategoria(int Categoria){
        for (TipoServicio x : bakupList) {
            if (x.getCategoria()==Categoria) {
                mList.add(new TipoServicio(x.getCodigo(), x.getDescripcion(), x.getCategoria()));
            }
        }
    }
    private ArrayList<TipoServicio> cloneList(ArrayList<TipoServicio> pList){
        if (pList != null) {
            ArrayList<TipoServicio> sub = new ArrayList<>();
            for (TipoServicio x : pList) {
                sub.add(new TipoServicio(x.getCodigo(), x.getDescripcion(), x.getCategoria()));
            }
            return sub;
        }else{
            return null;
        }
    }
}
