package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.BitmapShader;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Shader;
import android.net.Uri;
import android.os.Bundle;
import android.provider.MediaStore;
import android.support.annotation.Nullable;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ImageView;
import android.widget.ProgressBar;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.data.Usuario;
import com.squareup.picasso.Callback;
import com.squareup.picasso.Picasso;

import java.io.IOException;


/**
 * Created by Ervin.LaRosa on 07-08-2015.
 */

public class EditProfileFragment extends Fragment {
    private final int PHOTO_REQUEST = 43;
    public EditProfileFragment() {
        super();
    }
    EditFragmentCallback editCallback;
    private ImageView mimage;
    private ProgressBar mprogres;
    private EditText etEmail, etName, etLastName, etIDNumber, etPhone;
    Usuario mUser;
    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try{
            editCallback = (EditFragmentCallback)activity;
        }catch (ClassCastException e){
            throw new ClassCastException("unImplemenet");
        }
    }

    @Nullable
    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_editprofile, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        mUser = Usuario.getUserFromDefault();
        Button ChangePass = (Button) view.findViewById(R.id.change_pass_button);
        etEmail = (EditText) view.findViewById(R.id.edit_email);
        etName = (EditText) view.findViewById(R.id.edit_name);
        etLastName = (EditText) view.findViewById(R.id.edit_last_name);
        etIDNumber = (EditText) view.findViewById(R.id.edit_id);
        etPhone = (EditText) view.findViewById(R.id.edit_phone);
        mprogres = (ProgressBar) view.findViewById(R.id.progress_user_avatar);
        mimage =(ImageView)view.findViewById(R.id.edit_user_avatar);
        mimage.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                Intent mIntent = new Intent(Intent.ACTION_PICK,
                        MediaStore.Images.Media.INTERNAL_CONTENT_URI);
                startActivityForResult(mIntent, PHOTO_REQUEST);
            }
        });
        ChangePass.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                editCallback.OnPasswordChangeIntent();
            }
        });
        fillUserData();
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        if (resultCode == Activity.RESULT_OK && requestCode == PHOTO_REQUEST){
            if (data.getData()!=null) {
                Uri imageUri = data.getData();
                mprogres.setVisibility(View.VISIBLE);
                mimage.setVisibility(View.GONE);
                Picasso.with(getActivity()).load(imageUri).into(mimage, new Callback() {
                    @Override
                    public void onSuccess() {
                        mprogres.setVisibility(View.GONE);
                        mimage.setVisibility(View.VISIBLE);
                    }

                    @Override
                    public void onError() {
                        mprogres.setVisibility(View.GONE);
                        mimage.setVisibility(View.VISIBLE);
                        mimage.setImageDrawable(getResources().getDrawable(R.drawable.ic_default_user_avatar));
                        //Toast.makeText(getActivity(), getString(R.string.error_getting_img), Toast.LENGTH_LONG).show();
                    }
                });
            }
        }
    }
    private void fillUserData(){
        etEmail.setText(mUser.getCorreo());
        etName.setText(mUser.getName());
        etLastName.setText(mUser.getLastName());
        etIDNumber.setText(mUser.getNumeroDocumento());
        etPhone.setText(mUser.getTelefono());
    }
    public interface EditFragmentCallback{
        void OnPasswordChangeIntent();
    }
}
