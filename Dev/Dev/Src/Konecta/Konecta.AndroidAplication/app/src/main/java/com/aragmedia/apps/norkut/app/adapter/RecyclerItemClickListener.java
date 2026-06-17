package com.aragmedia.apps.norkut.app.adapter;

import android.content.Context;
import android.support.v7.widget.RecyclerView;
import android.view.GestureDetector;
import android.view.MotionEvent;
import android.view.View;

/**
 * Created by Rafael on 23/11/2014.
 */
public abstract class RecyclerItemClickListener implements RecyclerView.OnItemTouchListener {


    private GestureDetector mGestureDetector;
    private Context mContext;

    public RecyclerItemClickListener(Context context){
        mGestureDetector=new GestureDetector(context, new GestureDetector.SimpleOnGestureListener() {
            @Override
            public boolean onSingleTapUp(MotionEvent e) {
                return true;
            }
        });
        mContext=context;
    }


    @Override
    public boolean onInterceptTouchEvent(RecyclerView recyclerView, MotionEvent motionEvent) {
        View view=recyclerView.findChildViewUnder(motionEvent.getX(),motionEvent.getY());
        if(view!=null && mGestureDetector.onTouchEvent(motionEvent))
            onTouchEvent(recyclerView,motionEvent);
        return false;
    }

    @Override
    public void onTouchEvent(RecyclerView recyclerView, MotionEvent motionEvent) {
        final View view = recyclerView.findChildViewUnder(motionEvent.getX(),motionEvent.getY());
        if(view!=null)
            onItemClick(recyclerView,recyclerView.getChildPosition(view),mContext);
    }

    public abstract void onItemClick(RecyclerView recyclerView,int position,Context context);

}
