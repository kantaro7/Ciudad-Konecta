package com.aragmedia.apps.norkut.base.view;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.util.AttributeSet;
import android.util.Log;
import android.widget.ImageView;

import java.io.IOException;
import java.io.InputStream;

/**
 * Subclass of ImageView to display rounded Images (like user avatars) using the
 * RoundedImageDrawable class.
 *
 * @author Jesus Aguilera
 *
 */
public class RoundedImageView extends ImageView {

    private static final String LOG_TAG = "RoundedImageView";

    RoundedImageDrawable roundedDrawable;

    public RoundedImageView(Context context) {
        super(context);
    }
    public RoundedImageView(Context context, AttributeSet attrs){
        super(context, attrs);
    }

    public RoundedImageView(Context context, AttributeSet attrs, int defStyle){
        super(context, attrs, defStyle);
    }

    @Override
    public void setImageDrawable(Drawable image) {
        if (image!=null) {
            Bitmap bitmap = ((BitmapDrawable) image).getBitmap();
            createFromBitmap(cropBitmap(bitmap));
        }
    }

    @Override
    public void setImageBitmap(Bitmap bitmap) {
        createFromBitmap(cropBitmap(bitmap));
    }

    @Override
    public void setImageResource(int resId) {
        Bitmap resBitmap = BitmapFactory.decodeResource(this.getContext()
                .getResources(), resId);

        createFromBitmap(cropBitmap(resBitmap));

    }

    /**
     * @author Ervin La Rosa
     * display Image to RoundedImageView from Uri
     * @param uri
     */
    @Override
    public void setImageURI(Uri uri) {
        Bitmap bitmap = ((BitmapDrawable) getDrawableFromUri(uri)).getBitmap();
        createFromBitmap(cropBitmap(bitmap));
        //Log.e(LOG_TAG, "Method setImageURI() isn't currently supported.");
    }

    private void createFromBitmap(Bitmap bitmap) {
        if(isInEditMode() == false){
            roundedDrawable = new RoundedImageDrawable(bitmap, true);
            super.setImageDrawable(roundedDrawable);
        }
    }
    private Drawable getDrawableFromUri(Uri mUri){
        InputStream stream = null;
        Drawable d = null;
        try {
            stream = getContext().getContentResolver().openInputStream(mUri);
            d = Drawable.createFromStream(stream, null);
        } catch (Exception e) {
            Log.w("ImageView", "Unable to open content: " + mUri, e);
        } finally {
            if (stream != null) {
                try {
                    stream.close();
                } catch (IOException e) {
                    Log.w("ImageView", "Unable to close content: " + mUri, e);
                }
            }

        }
        return d;
    }
    private Bitmap cropBitmap(Bitmap srcBmp){

        if (srcBmp.getWidth() >= srcBmp.getHeight()){

            return Bitmap.createBitmap(
                    srcBmp,
                    srcBmp.getWidth()/2 - srcBmp.getHeight()/2,
                    0,
                    srcBmp.getHeight(),
                    srcBmp.getHeight()
            );

        }else{

            return Bitmap.createBitmap(
                    srcBmp,
                    0,
                    srcBmp.getHeight()/2 - srcBmp.getWidth()/2,
                    srcBmp.getWidth(),
                    srcBmp.getWidth()
            );
        }
    }
}
