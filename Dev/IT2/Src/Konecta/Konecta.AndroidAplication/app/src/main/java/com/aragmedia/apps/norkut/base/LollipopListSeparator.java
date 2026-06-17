package com.aragmedia.apps.norkut.base;

import android.app.ActionBar;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.support.v7.widget.RecyclerView;
import android.util.TypedValue;
import android.view.View;

import com.aragmedia.apps.norkut.R;

/**
 * Created by Rafael on 14/11/2014.
 */
public class LollipopListSeparator extends RecyclerView.ItemDecoration{

    private Drawable mDrawable;
    private int mCount;
    private boolean mHorizontal;


    public LollipopListSeparator(){
        this(3,true);
    }

    public LollipopListSeparator(int count,boolean horizontal){
        mCount = count;
        mHorizontal = horizontal;
    }


    @Override
    public void getItemOffsets (Rect outRect, View view, RecyclerView parent, RecyclerView.State state) {
        super.getItemOffsets(outRect,view,parent,state);
        float offset=TypedValue.applyDimension(TypedValue.COMPLEX_UNIT_DIP,4,parent.getContext().getResources().getDisplayMetrics());
        int position = parent.getChildPosition(view)+1;

        if(mHorizontal) {
            if (position % 3 == 1) {
                outRect.left += offset;
            } else if (position % 3 == 0)
                outRect.right += offset;
            outRect.bottom+=offset*2;
        }
        outRect.right+=offset;
        outRect.left+=offset;
    }
}
