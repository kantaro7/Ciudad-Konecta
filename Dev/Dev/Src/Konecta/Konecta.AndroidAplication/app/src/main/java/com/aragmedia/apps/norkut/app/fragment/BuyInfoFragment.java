package com.aragmedia.apps.norkut.app.fragment;

import android.app.AlertDialog;
import android.app.Dialog;
import android.app.Fragment;
import android.content.DialogInterface;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ListView;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.data.Compra;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Locale;
import java.util.TimeZone;

/**
 * Created by Ervin.LaRosa on 24-02-2016. to ciudadKonecta-Norkut
 */
public class BuyInfoFragment extends Fragment {
    Compra mCompra;
    TextView TvPlace, TvDate, TvHour;
    Button btMoreTicket;
    SimpleDateFormat DayFormat, HourFormat;
    ListView mListTickets;
    Calendar mCalendar;
    View dateContainerView;
    public BuyInfoFragment() {
        super();
    }
    public static BuyInfoFragment newInstance(Compra pCompra){
       BuyInfoFragment fragment = new BuyInfoFragment();
        Bundle mBundle = new Bundle();
        mBundle.putParcelable("Compra", pCompra);
        fragment.setArguments(mBundle);
        return fragment;
    }
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_buyinfo, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        DayFormat = new SimpleDateFormat("dd-MM-yyyy", Locale.US);
        HourFormat = new SimpleDateFormat("hh:mm:ss", Locale.US);
        DayFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        HourFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        mCompra = getArguments().getParcelable("Compra");
        if (mCompra != null)
            mCompra.mVenta.get(0).setCantidad((mCompra.mVenta.get(0).getmTickets() != null) ? mCompra.mVenta.get(0).getmTickets().size() : 0);
        TvPlace = (TextView) view.findViewById(R.id.buyinfo_place);
        TvDate = (TextView) view.findViewById(R.id.buyinfo_date);
        TvHour = (TextView) view.findViewById(R.id.buyinfo_hour);
        btMoreTicket = (Button) view.findViewById(R.id.btMoreTickets);
        mListTickets = (ListView) view.findViewById(R.id.list_tickets);
        dateContainerView = view.findViewById(R.id.buyinfo_date_container);
        mCalendar = Calendar.getInstance();
        mCalendar.setTimeInMillis(mCompra.mBeneficio.getmFechaEvento().getTime());
        TvDate.setText(DayFormat.format(mCalendar.getTime()));
        TvHour.setText(HourFormat.format(mCalendar.getTime()));
        TvPlace.setText((mCompra.mBeneficio.getDescripcion()!=null) ? mCompra.mBeneficio.getDescripcion() : "");
        dateContainerView.setVisibility((mCompra.mBeneficio.getTipoBeneficio().getCodigo() != Contract.CONST_PROFILE_PRODUCTS_REQUEST_TYPE) ? View.VISIBLE : View.GONE);
        mListTickets.setAdapter(new ArrayAdapter<>(getActivity(), R.layout.dialog_bigtext, ArrayToList(mCompra.mVenta.get(0).getmTickets())));
        if (mCompra.mVenta.get(0).getCantidad() > 3){
            final View mViewList = LayoutInflater.from(getActivity()).inflate(R.layout.dialog_listview, null, false);
            ListView mList = (ListView) mViewList.findViewById(R.id.list);
            mList.setAdapter(new ArrayAdapter<>(getActivity(), R.layout.dialog_bigtext, ArrayToList(mCompra.mVenta.get(0).getmTickets())));
            final Dialog mListTicketsDialog = new AlertDialog.Builder(getActivity()).setTitle("Lista de Items").setView(mViewList).setPositiveButton("Aceptar", new DialogInterface.OnClickListener() {
                @Override
                public void onClick(DialogInterface dialog, int which) {
                    dialog.dismiss();
                }
            }).create();
            btMoreTicket.setVisibility(View.VISIBLE);
            btMoreTicket.setOnClickListener(new View.OnClickListener() {
                @Override
                public void onClick(View v) {
                    mListTicketsDialog.show();
                }
            });
        }
    }

    private String[] ArrayToList(ArrayList<String> pListTickets){
        if (pListTickets.size() > 0) {
            String[] ArrayTickets = new String[pListTickets.size()];
            for (int i = 0; i < pListTickets.size(); i++) {
                ArrayTickets[i] = pListTickets.get(i);
            }
            return ArrayTickets;
        }else{
            return  new String[0];
        }

    }
}
