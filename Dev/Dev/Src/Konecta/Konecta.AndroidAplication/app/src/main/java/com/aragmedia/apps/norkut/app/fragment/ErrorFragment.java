package com.aragmedia.apps.norkut.app.fragment;

import android.app.DialogFragment;
import android.graphics.Color;
import android.graphics.drawable.ColorDrawable;
import android.os.Bundle;
import android.support.annotation.Nullable;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.Button;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;

/**
 * Created by Ervin.LaRosa on 17-05-2016. to CiudadKonecta-Norkut
 */
public class ErrorFragment extends DialogFragment {
    public static final String ERROR_TITLE = "title_error";
    public static final String ERROR_SUBTITLE = "title_suberror";
    public ErrorFragment() {
        super();
    }
    public static ErrorFragment newInstance(String TitleError, String DescriptionError){
        ErrorFragment fragment = new ErrorFragment();
        Bundle mBundle = new Bundle();
        mBundle.putString(ERROR_TITLE, TitleError);
        mBundle.putString(ERROR_SUBTITLE, DescriptionError);
        fragment.setArguments(mBundle);
        return fragment;
    }
    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.dialog_error, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        getDialog().requestWindowFeature(Window.FEATURE_NO_TITLE);
        getDialog().getWindow().setBackgroundDrawable(new ColorDrawable(Color.TRANSPARENT));
        ((TextView) view.findViewById(R.id.errordialog_title)).setText(getArguments().getString(ERROR_TITLE));
        ((TextView) view.findViewById(R.id.errordialog_subtitle)).setText(getArguments().getString(ERROR_SUBTITLE));
        (view.findViewById(R.id.bt_errordialog)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                getDialog().dismiss();
            }
        });
    }
}
