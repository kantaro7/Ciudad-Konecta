package com.aragmedia.apps.norkut.app.fragment;

import android.app.DatePickerDialog;
import android.app.Fragment;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.text.TextUtils;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.DatePicker;
import android.widget.SimpleAdapter;
import android.widget.Spinner;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;

import org.w3c.dom.Text;

import java.lang.reflect.Field;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.List;

/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class CardInfoFragment extends Fragment {
    String[] Nacionalidad = {"Venezolano", "Extranjero"};
    Spinner spNation, spMonth, spYear;
    TextView tvNombre, tvCedula, tvNumeroTarjeta, tvCVV;
    private Calendar mCalendar;
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_cardinfo, container, false);
    }
    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        spNation = (Spinner) view.findViewById(R.id.nationality);
        spMonth = (Spinner) view.findViewById(R.id.cardinfo_monthSelector);
        spYear = (Spinner) view.findViewById(R.id.cardinfo_yearSelector);
        tvNombre = (TextView) view.findViewById(R.id.cardUser_Name);
        tvCedula = (TextView) view.findViewById(R.id.cardUser_Ced);
        tvNumeroTarjeta = (TextView) view.findViewById(R.id.cardUser_CardNumber);
        tvCVV = (TextView) view.findViewById(R.id.cardUser_CardCVV);

        mCalendar = Calendar.getInstance();
        ((Button) view.findViewById(R.id.dasdasd)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                showDatePicker().show();
            }
        });
        spNation.setAdapter(new ArrayAdapter<String>(getActivity(), android.R.layout.simple_list_item_1, Nacionalidad));
        spMonth.setAdapter(new ArrayAdapter<String>(getActivity(), android.R.layout.simple_list_item_1, prepareMonths()));
        spYear.setAdapter(new ArrayAdapter<String>(getActivity(), android.R.layout.simple_list_item_1, prepareYears(mCalendar.get(Calendar.YEAR))));
        //spNacionalidad.setAdapter(new SimpleAdapter(getActivity(), null, android.R.layout.simple_list_item_1, Nacionalidad, null));
    }
    private DatePickerDialog showDatePicker() {


        DatePickerDialog datePickerDialog = new DatePickerDialog(getActivity(), new DatePickerDialog.OnDateSetListener() {

            @Override
            public void onDateSet(DatePicker view, int year, int monthOfYear, int dayOfMonth) {
                view.setMinDate(mCalendar.getTimeInMillis());
                mCalendar.set(Calendar.YEAR, year);
                mCalendar.set(Calendar.MONTH, monthOfYear);
                mCalendar.set(Calendar.DAY_OF_MONTH, dayOfMonth);
                //updateDateButtonText();
            }
        }, mCalendar.get(Calendar.YEAR), mCalendar.get(Calendar.MONTH), mCalendar.get(Calendar.DAY_OF_MONTH));

     /*   try{
                Field[] DialogFields = datePickerDialog.getClass().getDeclaredFields();
                for (Field DialogField : DialogFields) {
                    if (DialogField.getName().equals("mDatePicker")) {
                        DialogField.setAccessible(true);
                        DatePicker datePicker = (DatePicker) DialogField.get(datePickerDialog);
                        Field Fields[] = DialogField.getType().getDeclaredFields();
                        for (Field datePickerField : Fields) {
                            if ("mDayPicker".equals(datePickerField.getName())) {
                                datePickerField.setAccessible(true);
                                Object dayPicker = new Object();
                                dayPicker = datePickerField.get(datePicker);
                                ((View) dayPicker).setVisibility(View.GONE);
                            }
                        }
                    }

                }
        }catch(Exception ex){
        }*/
        return datePickerDialog;
    }
    protected String[] prepareMonths(){
        return new String[]{
                "Enero", "Febrero", "Marzo",
                "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre",
                "Octubre", "Noviembre", "Diciembre"
        };
    }
    protected String[] prepareYears(int pActualYear){
        if (pActualYear < 2016)
            pActualYear = 2016;

        List<String> mList = new ArrayList<>();
        for (int i = pActualYear; i < pActualYear + 101; i++){
            mList.add(String.valueOf(i));
        }
        Object[] objetos = mList.toArray();
        if (objetos.length > 0){
            String[] Years = new String[objetos.length];
            for (int o = 0; o < objetos.length; o++){
                Years[o] = String.valueOf(objetos[o]);
            }
            return Years;
        }
        return null;
    }
    public boolean VerificarDatosIngresados(){
        Boolean IsCorrect = true;
        if (tvNombre.length() < 3){
            tvNombre.setError("Nombre de Persona Incorrecto");
            IsCorrect = false;
        }
        if (tvCedula.length() < 6){
            tvCedula.setError("Numero de Cedula Incorrecto");
            IsCorrect = false;
        }
        if (tvNumeroTarjeta.length() < 8 || !TextUtils.isDigitsOnly(tvNumeroTarjeta.getText())){
            tvNumeroTarjeta.setError("Numero de Tarjeta Incorrecto");
            IsCorrect = false;
        }
        if (tvCVV.length() < 3 || !TextUtils.isDigitsOnly(tvCVV.getText())){
            tvCVV.setError("Numero CVV Incorrecto");
            IsCorrect = false;
        }
        return IsCorrect;
    }
}
