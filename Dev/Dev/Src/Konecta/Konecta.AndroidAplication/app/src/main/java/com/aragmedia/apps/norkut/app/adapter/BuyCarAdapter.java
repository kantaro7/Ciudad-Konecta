package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.graphics.Canvas;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.ImageView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;

import android.support.v7.widget.helper.ItemTouchHelper;
import android.widget.Toast;

import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.content.PaymentOperationsHelper;
import com.aragmedia.apps.norkut.data.Compra;
import com.squareup.picasso.Picasso;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 16-02-2016. to ciudadKonecta-Norkut
 */
public class BuyCarAdapter extends RecyclerView.Adapter<BuyCarAdapter.mViewHolder>{
    ArrayList<Compra> mList;
    Context mContext;
    ItemTouchHelper ith;
    BuyCardAdapterCallback mCallback;
    public BuyCarAdapter(Context pContext, ArrayList<Compra> pList, BuyCardAdapterCallback pCallback) {
        super();
        mList = pList;
        mContext = pContext;
        ith = new ItemTouchHelper(simpleItemTouchCallback);
        this.mCallback = pCallback;
    }

    @Override
    public mViewHolder onCreateViewHolder(ViewGroup parent, int viewType) {
        return new mViewHolder(LayoutInflater.from(parent.getContext()).inflate(R.layout.item_buycar, parent, false));
    }

    @Override
    public void onBindViewHolder(mViewHolder holder, int position) {
        holder.getTitle().setText(mList.get(position).mBeneficio.getTitulo());
        if (mList.get(position).mVenta.get(0).getCantidad() > 0) {
            holder.getDescription().setText("Total X"
                    .concat(String.valueOf(mList.get(position).mVenta.get(0).getCantidad()))
                    .concat(" - ")
                    .concat((mList.get(position).mVenta.get(0).getCodigoEntrada() != 0) ? String.valueOf(mList.get(position).mVenta.get(0).getDescripcionEntrada()): "")
                    .concat(" (")
                    .concat(PaymentOperationsHelper.ToMoneyString(mList.get(position).mVenta.get(0).getPrecioTotal()))
                    .concat(")"));
            holder.getToBuy().setEnabled(true);
            holder.RegisterClickListener();
        }else{
            holder.getDescription().setText("Entradas Agotadas");
            mList.get(position).mBeneficio.setmVentaDisponible(false);
            holder.getToBuy().setEnabled(false);
            holder.unRegisterClickListener();
        }
        App.getInstance().getPicasso().load(mList.get(position).mBeneficio.getMediosDifusion().getContenido().getUrl()).into(holder.getImage());
        holder.getToBuy().setChecked(mList.get(position).mBeneficio.ismVentaDisponible());
    }

    ItemTouchHelper.SimpleCallback simpleItemTouchCallback = new ItemTouchHelper.SimpleCallback(0, ItemTouchHelper.LEFT | ItemTouchHelper.RIGHT) {
        @Override
        public boolean onMove(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, RecyclerView.ViewHolder viewHolder1) {
            return false;
        }

        @Override
        public void onSwiped(RecyclerView.ViewHolder viewHolder, int i) {
            ((mViewHolder)viewHolder).setIndicatorVisibility(2);
            if (i == ItemTouchHelper.LEFT) {
                mCallback.onEraseBenefit(viewHolder.getAdapterPosition());
            }
            if (i == ItemTouchHelper.RIGHT &&
                    mList.get(viewHolder.getAdapterPosition()).mBeneficio.getTipoBeneficio().getCodigo() != Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE)
                mCallback.onEditBenefit(mList.get(viewHolder.getAdapterPosition()), viewHolder.getAdapterPosition());
        }


        @Override
        public boolean isItemViewSwipeEnabled() {
            return super.isItemViewSwipeEnabled();
        }



        @Override
        public void clearView(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder) {
            getDefaultUIUtil().clearView(((mViewHolder) viewHolder).mMainContainer);
        }

        @Override
        public void onChildDraw(Canvas c, RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, float dX, float dY, int actionState, boolean isCurrentlyActive) {
            //super.onChildDraw(c, recyclerView, viewHolder, dX, dY, actionState, isCurrentlyActive);
            if (actionState == ItemTouchHelper.ACTION_STATE_SWIPE){
                int sDirection;
                if (dX > 0){
                    sDirection = 1;
                }else if (dX < 0){
                    sDirection = 0;
                }else{
                    sDirection = 2;
                }
                getDefaultUIUtil().onDraw(c, recyclerView, ((mViewHolder) viewHolder).mMainContainer, dX, dY, actionState, isCurrentlyActive);
                ((mViewHolder)viewHolder).setIndicatorVisibility(sDirection);
            } else {
                super.onChildDraw(c, recyclerView, viewHolder, dX, dY, actionState, isCurrentlyActive);
            }
        }

        @Override
        public int getSwipeDirs(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder) {
            if (mList.get(viewHolder.getAdapterPosition()).mBeneficio.getTipoBeneficio().getCodigo() == Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE)
                return ItemTouchHelper.LEFT;
            return super.getSwipeDirs(recyclerView, viewHolder);
        }

        @Override
        public float getSwipeEscapeVelocity(float defaultValue) {
            return 10 * defaultValue;
        }

        @Override
        public void onChildDrawOver(Canvas c, RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, float dX, float dY, int actionState, boolean isCurrentlyActive) {
            if (actionState == ItemTouchHelper.ACTION_STATE_SWIPE) {
                getDefaultUIUtil().onDrawOver(c, recyclerView,
                        ((mViewHolder) viewHolder).mMainContainer, dX, dY,
                        actionState, isCurrentlyActive);
            }else {
                getDefaultUIUtil().onDraw(c, recyclerView,
                        ((mViewHolder) viewHolder).mMainContainer, dX, dY,
                        actionState, isCurrentlyActive);
            }
        }
    };

    @Override
    public int getItemCount() {
        return (mList != null) ? mList.size() : 0;
    }

    public ItemTouchHelper getIh(){
        return ith;
    }
    protected class mViewHolder extends RecyclerView.ViewHolder implements View.OnClickListener, CompoundButton.OnCheckedChangeListener{
        ImageView mImage;
        TextView Title, Description;
        CheckBox ToBuy;
        ViewGroup mMainContainer;
        ViewGroup mLeftIndicator, mRightIndicator;
        public mViewHolder(View itemView) {
            super(itemView);
            mImage = (ImageView) itemView.findViewById(R.id.buycar_icon);
            Title = (TextView) itemView.findViewById(R.id.buycar_title);
            Description = (TextView) itemView.findViewById(R.id.buycar_detail);
            ToBuy = (CheckBox) itemView.findViewById(R.id.checkToBuy);
            mLeftIndicator = (ViewGroup) itemView.findViewById(R.id.mLeftIndicator);
            mRightIndicator = (ViewGroup) itemView.findViewById(R.id.mRightIndicator);
            mMainContainer = (ViewGroup) itemView.findViewById(R.id.item_buycar_container);
            itemView.setOnClickListener(this);
            ToBuy.setOnCheckedChangeListener(this);
        }
        public void unRegisterClickListener(){
            itemView.setOnClickListener(null);
        }
        public void RegisterClickListener(){
            itemView.setOnClickListener(this);
        }
        public ImageView getImage() {
            return mImage;
        }

        public TextView getTitle() {
            return Title;
        }

        public TextView getDescription() {
            return Description;
        }

        public CheckBox getToBuy() {
            return ToBuy;
        }

        @Override
        public void onClick(View v) {
            ToBuy.setChecked(!ToBuy.isChecked());
            mList.get(getAdapterPosition()).mBeneficio.setmVentaDisponible(ToBuy.isChecked());
            mCallback.onCheckItem();
        }
        public void setIndicatorVisibility(int sDirection){
            switch (sDirection){
                case 0:
                    mLeftIndicator.setVisibility(View.INVISIBLE);
                    mRightIndicator.setVisibility(View.VISIBLE);
                    mMainContainer.bringToFront();
                    break;
                case 1:
                    mLeftIndicator.setVisibility(View.VISIBLE);
                    mRightIndicator.setVisibility(View.INVISIBLE);
                    mMainContainer.bringToFront();
                    break;
                case 2:
                    mLeftIndicator.setVisibility(View.INVISIBLE);
                    mRightIndicator.setVisibility(View.INVISIBLE);
                    break;
            }
        }

        @Override
        public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
            ToBuy.setChecked(ToBuy.isChecked());
            mList.get(getAdapterPosition()).mBeneficio.setmVentaDisponible(ToBuy.isChecked());
            mCallback.onCheckItem();
        }
    }
    public interface BuyCardAdapterCallback{
        void onEditBenefit (Compra pCompra, int positionList);
        void onEraseBenefit (int positionList);
        void onCheckItem();
    }
    public void swapData(ArrayList<Compra> pData){
        mList = pData;
        notifyDataSetChanged();
    }
    public ArrayList<Compra> getBenefitToBuy(){
        ArrayList<Compra> subArray = new ArrayList<>();
        if (mList != null)
            for (Compra x : mList)
                if (x.mBeneficio.ismVentaDisponible() && x.mVenta.get(0).getCantidad() > 0) subArray.add(x);

        return subArray;
    }
    public int getTotalItemsToBuy(){
        int cantidad = 0;
        if (mList != null)
            for (Compra x : mList)
                if (x.mBeneficio.ismVentaDisponible() && x.mVenta.get(0).getCantidad() > 0) cantidad += x.mVenta.get(0).getCantidad();

        return cantidad;
    }
}
