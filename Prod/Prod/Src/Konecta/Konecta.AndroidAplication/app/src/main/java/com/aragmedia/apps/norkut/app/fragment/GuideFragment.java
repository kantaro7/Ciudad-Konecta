package com.aragmedia.apps.norkut.app.fragment;

import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.support.v4.app.Fragment;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;

import com.aragmedia.apps.norkut.R;

/**
 * Created by jdal on 12/5/14.
 */
public class GuideFragment extends Fragment {

    private int pageNumber;
    private Drawable drawable;

    public static GuideFragment newInstance(int pageNumber, Drawable drawable) {
        GuideFragment fragment = new GuideFragment();
        fragment.setPageNumber(pageNumber);
        fragment.setDrawable(drawable);
        return fragment;
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container,
                             Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_guide_item, container,
                false);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        ImageView image = (ImageView) getView().findViewById(R.id.image);

        if (drawable != null) {
            image.setImageDrawable(drawable);
        } else {
            image.setVisibility(View.INVISIBLE);
        }
    }

    public void setPageNumber(int pageNumber) {
        this.pageNumber = pageNumber;
    }

    public void setDrawable(Drawable drawable) {
        this.drawable = drawable;
    }
}

