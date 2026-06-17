package com.aragmedia.apps.norkut.app.adapter;

import android.database.Cursor;
import android.database.DataSetObserver;
import android.support.v4.view.PagerAdapter;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.fragment.DetailsFragment;

import java.util.List;

/**
 * Created by Rafael on 15/11/2014.
 */
public class ViewPagerImageCursorAdapter extends PagerAdapter {
    private Cursor mCursor;
    private DataObserverImpl mObserver;
    private DetailViewPagerCallback mCallback;

    public ViewPagerImageCursorAdapter(Cursor data, DetailsFragment parent){
        mCursor=data;
        mObserver = new DataObserverImpl();
        if(mCursor != null && !mCursor.isClosed()){
            mCursor.moveToFirst();
            mCursor.registerDataSetObserver(mObserver);
        }
        mCallback = parent;
    }

    @Override
    public int getCount() {
        return ((mCursor==null || mCursor.isClosed()) ? 0 : mCursor.getCount());
    }

    public Cursor getCursorAt(int position){
        if(mCursor == null)
            return null;
        return (mCursor.moveToPosition(position))? mCursor : null;
    }

    @Override
    public boolean isViewFromObject(View view, Object o) {
        return (view==o);
    }

    @Override
    public Object instantiateItem(ViewGroup parent,int position){

        View view = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.details_item_layout, parent, false);

        if(mCursor.moveToPosition(position)) {
            final ImageView image = (ImageView) view.findViewById(R.id.image);
            parent.addView(view);

            App.getInstance().getPicasso()
                    .load(mCursor.getString(mCursor.getColumnIndex(Contract.COLUMN_IMAGE_URL)))
                    .fit().into(image);

        }
        return view;
    }

    @Override
    public void destroyItem(ViewGroup container,int position,Object object){
        container.removeView((View) object);
    }

    public void swapCursor(Cursor cursor){
        if(mCursor != null){
            mCursor.unregisterDataSetObserver(mObserver);
        }
        mCursor = cursor;
        if(mCursor != null)
            mCursor.registerDataSetObserver(mObserver);
        notifyDataSetChanged();
        mCallback.onDataSwiped();
    }

    public interface DetailViewPagerCallback{
        void onDataSwiped();
    }

    private class DataObserverImpl extends DataSetObserver{
        @Override
        public void onChanged() {
            notifyDataSetChanged();
            mCallback.onDataSwiped();
        }

        @Override
        public void onInvalidated() {
            notifyDataSetChanged();
            mCallback.onDataSwiped();
        }
    }
}
