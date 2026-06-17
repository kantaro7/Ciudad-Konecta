package com.aragmedia.apps.norkut.app.content;

import android.annotation.SuppressLint;
import android.app.AlertDialog;
import android.app.Dialog;
import android.os.Bundle;
import android.support.annotation.NonNull;
import android.support.v4.app.DialogFragment;

/**
 * Created by Rafael on 04/02/2015.
 */
public class DialogFragmentWithBuilder extends DialogFragment {

    private AlertDialog.Builder mBuilder;

    public DialogFragmentWithBuilder(){
        super();
    }

    @SuppressLint("ValidFragment")
    public DialogFragmentWithBuilder(AlertDialog.Builder builder){
        super();
        mBuilder = builder;
    }

    @NonNull
    @Override
    public Dialog onCreateDialog(Bundle savedInstanceState) {
        return mBuilder.create();
    }
}
