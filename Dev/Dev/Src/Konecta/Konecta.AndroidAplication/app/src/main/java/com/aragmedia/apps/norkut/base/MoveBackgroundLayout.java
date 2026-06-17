package com.aragmedia.apps.norkut.base;

import android.annotation.TargetApi;
import android.content.Context;
import android.os.Build;
import android.util.AttributeSet;
import android.widget.RelativeLayout;

/**
 * Created by 1 on 21-10-2014.
 */
public class MoveBackgroundLayout extends RelativeLayout {

    public MoveBackgroundLayout(Context context) {
        super(context);
    }

    public MoveBackgroundLayout(Context context, AttributeSet attrs) {
        super(context, attrs);
    }

    public MoveBackgroundLayout(Context context, AttributeSet attrs, int defStyleAttr) {
        super(context, attrs, defStyleAttr);
    }

    @TargetApi(Build.VERSION_CODES.LOLLIPOP)
    public MoveBackgroundLayout(Context context, AttributeSet attrs, int defStyleAttr, int defStyleRes) {
        super(context, attrs, defStyleAttr, defStyleRes);
    }
}
