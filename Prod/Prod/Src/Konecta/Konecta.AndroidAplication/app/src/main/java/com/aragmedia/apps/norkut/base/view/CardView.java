package com.aragmedia.apps.norkut.base.view;

import android.annotation.TargetApi;
import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.util.AttributeSet;

import com.aragmedia.apps.norkut.R;

import java.util.Arrays;

/**
 * Created by Rafael on 15/11/2014.
 */
public class CardView extends android.support.v7.widget.CardView {
    private Drawable mSelector;

    public CardView(Context context) {
        this(context, null);
    }

    public CardView(Context context, AttributeSet attrs) {
        this(context, attrs, 0);
    }

    public CardView(Context context, AttributeSet attrs, int defStyleAttr) {
        super(context, attrs, defStyleAttr);
        TypedArray array = context.obtainStyledAttributes(attrs,new int[]{R.attr.selectableItemBackground},0,0);
        mSelector= array.getDrawable(0);
        array.recycle();
        setClickable(true);
        if(mSelector!=null){
            setWillNotDraw(false);
            mSelector.setCallback(this);
        }
    }

    @Override
    protected void drawableStateChanged() {
        super.drawableStateChanged();

        if(mSelector!=null && mSelector.isStateful()){
            mSelector.setState(getDrawableState());
        }
    }

    @Override
    public void jumpDrawablesToCurrentState() {
        super.jumpDrawablesToCurrentState();
        if (mSelector != null) {
            mSelector.jumpToCurrentState();
        }
    }

    @Override
    @TargetApi(Build.VERSION_CODES.LOLLIPOP)
    public void drawableHotspotChanged(float x, float y) {
        super.drawableHotspotChanged(x, y);
        if (mSelector != null) {
            mSelector.setHotspot(x, y);
        }
    }

    @Override
    public void draw(Canvas canvas) {
        super.draw(canvas);
        if (mSelector != null) {
            mSelector.setBounds(0, 0, getWidth(), getHeight());
            mSelector.draw(canvas);
        }
    }

    @Override
    public boolean verifyDrawable(Drawable drawable){
        return (drawable==mSelector || super.verifyDrawable(drawable));
    }

}
