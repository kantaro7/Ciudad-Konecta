package com.aragmedia.apps.norkut.base;

import android.annotation.TargetApi;
import android.app.Activity;
import android.content.Context;
import android.graphics.Rect;
import android.os.Build;
import android.support.v4.widget.DrawerLayout;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsets;

/**
 * Created by RafaelAgustin on 11-10-2014.
 */
public class ExtendedDrawerLayout extends DrawerLayout {

    public ExtendedDrawerLayout(Context context) {
        super(context);
    }

    public ExtendedDrawerLayout(Context context, AttributeSet attrs) {
        super(context, attrs);
    }

    public ExtendedDrawerLayout(Context context, AttributeSet attrs, int defStyle) {
        super(context, attrs, defStyle);
    }

    @SuppressWarnings("deprecation")
    @Override
    protected boolean fitSystemWindows(Rect insets) {
        fixDrawerMargin(getChildAt(1), insets.top);
        return super.fitSystemWindows(insets);
    }

    @TargetApi(Build.VERSION_CODES.KITKAT_WATCH)
    @Override
    public WindowInsets onApplyWindowInsets(WindowInsets windowInsets) {
        fixDrawerMargin(getChildAt(1), windowInsets.getSystemWindowInsetTop());
        return super.onApplyWindowInsets(windowInsets);
    }

    private static void fixDrawerMargin(View child, int inset) {
        if (child != null) {
            LayoutParams params = ((LayoutParams) child.getLayoutParams());
            int bottom = params.bottomMargin;
            int left = params.leftMargin;
            int right = params.rightMargin;
            params.setMargins(left, inset, right, bottom);
        }
    }

    public static ExtendedDrawerLayout moveDrawerOverActionBar(Activity activity, int drawerLayoutResourceId, int contentId) {
        final LayoutInflater inflater = (LayoutInflater) activity.getSystemService(Context.LAYOUT_INFLATER_SERVICE);
        final ExtendedDrawerLayout drawerLayout = (ExtendedDrawerLayout) inflater.inflate(drawerLayoutResourceId, null);
        final ViewGroup container = (ViewGroup) drawerLayout.findViewById(contentId);
        final ViewGroup decor = (ViewGroup) activity.getWindow().getDecorView();
        final View child = decor.getChildAt(0);
        decor.removeView(child);
        container.addView(child);
        decor.addView(drawerLayout);

        if (Build.VERSION.SDK_INT > Build.VERSION_CODES.KITKAT)
            drawerLayout.requestApplyInsets();

        return drawerLayout;
    }

}
