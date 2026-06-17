package com.aragmedia.apps.norkut.app.content;

import android.app.ActionBar;
import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.support.annotation.NonNull;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;

/**
 * Created by 1 on 24-02-2015.
 */
public class ExtendedDialogBuilder extends AlertDialog.Builder {

    private String mMessage;

    public ExtendedDialogBuilder(Context context) {
        super(context);
    }

    public ExtendedDialogBuilder(Context context, int theme) {
        super(context, theme);
    }

    @NonNull
    @Override
    public AlertDialog.Builder setMessage(int messageId) {
        return setMessage(getContext().getString(messageId));
    }
//nbmnbmbmnb
    @NonNull
    @Override
    public AlertDialog.Builder setMessage(CharSequence message) {
        mMessage = message.toString();
        return this;
    }

    @NonNull
    @Override
    public AlertDialog create() {
        final TextView textView = (TextView)LayoutInflater.from(getContext()).inflate(R.layout.dialog_textview,null,false);

        textView.setText(mMessage);

        setView(textView);


        AlertDialog dialog = super.create();

        dialog.getWindow().setLayout(ViewGroup.LayoutParams.WRAP_CONTENT,ViewGroup.LayoutParams.WRAP_CONTENT);

        return dialog;
    }
    public static Dialog IniciaticeLoadingDialog(Context pContext){
        Dialog mloadingDialog;
        View progressView = LayoutInflater.from(pContext).inflate(R.layout.fragment_loading, null, false);
        progressView.findViewById(R.id.tv_loadingText).setVisibility(View.VISIBLE);
        mloadingDialog = new Dialog(pContext);
        mloadingDialog.requestWindowFeature(Window.FEATURE_NO_TITLE);
        mloadingDialog.setContentView(progressView);
        mloadingDialog.setCancelable(false);
        return mloadingDialog;
    }
    public static Dialog IniciaticeLoadingDialogWithText(Context pContext, String pContenido){
        Dialog mloadingDialog = IniciaticeLoadingDialog(pContext);
        ((TextView)mloadingDialog.findViewById(R.id.tv_loadingText)).setText(pContenido);
        return mloadingDialog;
    }
}
