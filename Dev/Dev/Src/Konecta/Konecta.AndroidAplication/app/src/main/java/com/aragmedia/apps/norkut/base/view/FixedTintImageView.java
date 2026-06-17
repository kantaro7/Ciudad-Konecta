package com.aragmedia.apps.norkut.base.view;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.support.v7.widget.AppCompatImageView;
import android.util.AttributeSet;

import com.aragmedia.apps.norkut.R;

public class FixedTintImageView extends AppCompatImageView {
    private ColorStateList mTintList;

    public FixedTintImageView(Context context) {
        super(context);
    }

    public FixedTintImageView(Context context, AttributeSet attrs) {
        this(context, attrs, 0);
    }

    public FixedTintImageView(Context context, AttributeSet attrs, int defStyleAttr) {
        super(context, attrs, defStyleAttr);
        init(context, attrs, defStyleAttr);
    }


    private void init(Context context, AttributeSet attrs, int defStyle) {
        TypedArray a = context.obtainStyledAttributes(attrs, R.styleable.FixedTintImageView, defStyle, 0);
        mTintList = a.getColorStateList(R.styleable.FixedTintImageView_tintColor);
        a.recycle();
    }

    @Override
    protected void drawableStateChanged() {
        super.drawableStateChanged();
        if(mTintList != null) {
            if (mTintList.isStateful())
                updateTintColor();
            else {
                setColorFilter(mTintList.getDefaultColor());
            }
        }
    }

    private void updateTintColor() {
        int color = mTintList.getColorForState(getDrawableState(), mTintList.getDefaultColor());
        setColorFilter(color);
    }


}
