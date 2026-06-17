package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.app.Fragment;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.adapter.CardInfoAdapter;
import com.aragmedia.apps.norkut.data.Tarjeta;

import java.util.ArrayList;

/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class SelectCardFragment extends Fragment implements View.OnClickListener, CardInfoAdapter.cardinfoCallback{
    RecyclerView mRecyclerView;
    selectCardCallback mCallback;
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_select_card, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mRecyclerView = (RecyclerView) view.findViewById(R.id.list_cards);
        mRecyclerView.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.VERTICAL, false));
        ArrayList<Tarjeta> mTarjetas = new ArrayList<>();
        mTarjetas.add(new Tarjeta("VISA", "****-0900", "Sergio Toro", "20-11-2019"));
        mTarjetas.add(new Tarjeta("MASTER CARD", "****-1520", "Sergio Toro", "20-03-2020"));
        mTarjetas.add(new Tarjeta("MASTER CARD", "****-5211", "Sergio Toro", "20-11-2017"));
        mTarjetas.add(new Tarjeta("VISA", "****-4211", "Sergio Toro", "20-11-2017"));
        mRecyclerView.setAdapter(new CardInfoAdapter(getActivity(), mTarjetas, this));
        //view.findViewById(R.id.finish_buy);
    }

    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try {
            mCallback = (selectCardCallback)activity;
        }catch (ClassCastException ex){
            throw new ClassCastException ("Error");
        }
    }

    @Override
    public void onClick(View v) {
    /*    switch (v.getId()){
            case R.id.finish_buy:
                try {
                    Dialog x = charging();
                    x.show();
                    Thread.sleep(3000);
                    x.dismiss();
                }catch (Exception ex){

                }

                break;
        }*/
    }

    @Override
    public void onSelected() {
        try {
            final Dialog x = charging();
            x.show();
            Thread.sleep(3000);
            x.dismiss();
            Toast.makeText(getActivity(), "Su Pago se ha realizado Correctamente", Toast.LENGTH_LONG).show();
            mCallback.onCardSelected();
        }catch (Exception ex){

    }
    }
    private Dialog charging (){
        return new AlertDialog.Builder(getActivity()).setTitle("Procesando Datos").setView(LayoutInflater.from(getActivity()).inflate(R.layout.fragment_loading, null)).setCancelable(false).create();
    }
    public interface selectCardCallback{
        void onCardSelected();
    }
}
