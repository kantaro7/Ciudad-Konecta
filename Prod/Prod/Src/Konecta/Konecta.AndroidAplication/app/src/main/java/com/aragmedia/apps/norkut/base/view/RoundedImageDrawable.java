package com.aragmedia.apps.norkut.base.view;

import android.graphics.Bitmap;
import android.graphics.BitmapShader;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.ColorFilter;
import android.graphics.Paint;
import android.graphics.PixelFormat;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.Shader;
import android.graphics.drawable.Drawable;

/**
 * A Drawable that draws an oval with given {@link android.graphics.Bitmap}
 */
public class RoundedImageDrawable extends Drawable {
    private final Bitmap mBitmap;
    private final Paint mPaint;
    private final RectF mRectF;
    private final int mBitmapWidth;
    private final int mBitmapHeight;

    /*private Paint borderPaint;*/
    private float borderSize;

    public RoundedImageDrawable(Bitmap bitmap, boolean squared) {
        int size;

        mBitmap = bitmap;
        mRectF = new RectF();
        mPaint = new Paint();
        mPaint.setAntiAlias(true);
        mPaint.setDither(true);
        final BitmapShader shader = new BitmapShader(bitmap, Shader.TileMode.CLAMP, Shader.TileMode.CLAMP);
        mPaint.setShader(shader);
        mPaint.setStrokeWidth(4);
        mPaint.setColor(Color.GREEN);

        if(mBitmap.getWidth() > mBitmap.getHeight()){
            size = mBitmap.getWidth();
        }else{
            size = mBitmap.getHeight();
        }

        borderSize = (size * 0.04f);

        // border
       /* borderPaint = new Paint();
        borderPaint.setAntiAlias(true);
        borderPaint.setStyle(Paint.Style.STROKE);

        borderPaint.setColor(Color.WHITE);
        borderPaint.setStrokeWidth(borderSize);

        // shadow
        borderPaint.setShadowLayer(borderSize * 0.4f, borderSize * 0.2f, borderSize * 0.2f, Color.GRAY);*/

        if(squared == true){
            mBitmapWidth = size;
            mBitmapHeight = size;

        }else{
            // NOTE: we assume bitmap is properly scaled to current density
            mBitmapWidth = mBitmap.getWidth();
            mBitmapHeight = mBitmap.getHeight();
        }
    }

    /*public void setShadowLayer(float radiusMultiplier, float dxMultiplier, float dyMultiplier, int color){
        borderPaint.setShadowLayer(borderSize * radiusMultiplier, borderSize * dxMultiplier, borderSize * dyMultiplier, color);
    }*/

    public void setBorderThickness(float thickness){
        borderSize = thickness;
    }

   /* public void setBorderColor(int color){
        if(borderPaint == null){
            borderPaint = new Paint();
            borderPaint.setAntiAlias(true);
            borderPaint.setStyle(Paint.Style.STROKE);
        }

        borderPaint.setColor(color);
    }*/

/*    public void unsetBorder(){
        borderPaint = null;
    }*/

    @Override
    public void draw(Canvas canvas) {
        /*if(borderPaint != null){
            canvas.drawOval(mRectF, borderPaint);
        }*/
        canvas.drawOval(mRectF, mPaint);
        //canvas.drawCircle(mRectF.width()/2, mRectF.height()/2, 2, mPaint);
    }

    @Override
    protected void onBoundsChange(Rect bounds) {
        super.onBoundsChange(bounds);

      /* Rect newBounds = new Rect();

        int diff;

        diff = Math.round( (float) Math.ceil( borderSize * 2) );

        newBounds.set(bounds);

        newBounds.left += diff;
        newBounds.right -= diff;
        newBounds.top += diff;
        newBounds.bottom -= diff;*/

        mRectF.set(bounds);
    }

    @Override
    public void setAlpha(int alpha) {
        if (mPaint.getAlpha() != alpha) {
            mPaint.setAlpha(alpha);
            invalidateSelf();
        }
    }

    @Override
    public void setColorFilter(ColorFilter cf) {
        mPaint.setColorFilter(cf);
    }

    @Override
    public int getOpacity() {
        return PixelFormat.TRANSLUCENT;
    }

    @Override
    public int getIntrinsicWidth() {
        return mBitmapWidth;
    }

    @Override
    public int getIntrinsicHeight() {
        return mBitmapHeight;
    }

    public void setAntiAlias(boolean aa) {
        mPaint.setAntiAlias(aa);
        invalidateSelf();
    }

    @Override
    public void setFilterBitmap(boolean filter) {
        mPaint.setFilterBitmap(filter);
        invalidateSelf();
    }

    @Override
    public void setDither(boolean dither) {
        mPaint.setDither(dither);
        invalidateSelf();
    }

    public Bitmap getBitmap() {
        return mBitmap;
    }

    // TODO allow set and use target density, mutate, constant state, changing configurations, etc.
}
