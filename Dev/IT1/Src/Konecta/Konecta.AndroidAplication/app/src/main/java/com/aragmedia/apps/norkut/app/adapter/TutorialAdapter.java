package com.aragmedia.apps.norkut.app.adapter;

import android.support.v4.view.PagerAdapter;
import android.support.v4.view.ViewPager;
import android.util.DisplayMetrics;
import android.util.TypedValue;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import android.widget.ImageView;

import com.aragmedia.apps.norkut.R;

import java.util.zip.Inflater;

/**
 * Created by Rafael on 22/02/2015.
 */
public class TutorialAdapter extends PagerAdapter {

    private final int mResIds[] = new int[]{
            R.drawable.screen_1,
            R.drawable.screen_2,
            R.drawable.screen_3,
            R.drawable.screen_4
    };

    @Override
    public int getCount() {
        return mResIds.length;
    }

    @Override
    public Object instantiateItem(ViewGroup container, int position) {

        ImageView image = new ImageView(container.getContext());
        ViewGroup.MarginLayoutParams params = new ViewGroup.MarginLayoutParams(ViewGroup.LayoutParams.MATCH_PARENT,
                                                                               ViewGroup.LayoutParams.MATCH_PARENT);

        DisplayMetrics metrics = container.getContext().getResources().getDisplayMetrics();

        image.setPadding(
                dpToPx(12,metrics),
                dpToPx(12,metrics),
                dpToPx(12,metrics),
                dpToPx(12,metrics)
        );


        image.setLayoutParams(params);
        image.setImageResource(mResIds[position]);

        ((ViewPager)container).addView(image);

        return image;
    }

    @Override
    public boolean isViewFromObject(View view, Object object) {
        return view==object;
    }

    @Override
    public void destroyItem(ViewGroup container, int position, Object object) {
        if(object instanceof ImageView)
            container.removeView((View)object);
    }

    private int dpToPx(float dp,DisplayMetrics metrics){
        return (int) TypedValue.applyDimension(TypedValue.COMPLEX_UNIT_DIP,dp,metrics);
    }

}
