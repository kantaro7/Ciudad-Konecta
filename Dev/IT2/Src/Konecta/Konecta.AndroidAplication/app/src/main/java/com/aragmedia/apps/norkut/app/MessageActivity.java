package com.aragmedia.apps.norkut.app;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.DialogInterface;
import android.support.annotation.NonNull;
import android.support.v4.app.DialogFragment;
import android.support.v7.app.ActionBarActivity;
import android.os.Bundle;
import android.view.ViewGroup;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.content.ExtendedDialogBuilder;

public class MessageActivity extends ActionBarActivity {

    public static final String EXTRA_TITLE = "title";
    public static final String EXTRA_MESSAGE = "message";

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        if(getSupportFragmentManager().findFragmentByTag("dialog") == null){
            DialogFragment dialogFragment = new InternalDialogFragment();
            dialogFragment.setArguments(getIntent().getExtras());
            dialogFragment.show(getSupportFragmentManager(), "dialog");
        }

    }


    public static class InternalDialogFragment extends DialogFragment{

        @NonNull
        @Override
        public Dialog onCreateDialog(Bundle savedInstanceState) {
            AlertDialog.Builder builder =
                    new ExtendedDialogBuilder(getActivity(),R.style.Theme_AppCompat_Light_Dialog);

            builder .setMessage(getArguments().getString(EXTRA_MESSAGE))
                    .setPositiveButton(R.string.ok,new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            dismiss();
                        }
                    });

            return builder.create();
        }

        @Override
        public void onDismiss(DialogInterface dialog) {
            super.onDismiss(dialog);
            if(getActivity() != null)
                getActivity().finish();
        }
    }

}
