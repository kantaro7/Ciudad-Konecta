package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.database.Cursor;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.support.v4.app.Fragment;
import android.support.v4.app.FragmentActivity;
import android.support.v4.app.FragmentTransaction;
import android.support.v4.app.FragmentManager;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.support.v4.view.ViewPager;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.util.Pair;
import android.util.TypedValue;
import android.view.LayoutInflater;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.animation.Animation;
import android.view.animation.DecelerateInterpolator;
import android.view.animation.Transformation;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.RelativeLayout;
import android.widget.TextView;
import android.widget.Toast;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.MessageActivity;
import com.aragmedia.apps.norkut.app.adapter.BaseGetData;
import com.aragmedia.apps.norkut.app.adapter.RecyclerItemClickListener;
import com.aragmedia.apps.norkut.app.adapter.ViewPagerImageAdapter;
import com.aragmedia.apps.norkut.app.adapter.ViewPagerImageCursorAdapter;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.app.content.ServerOperationsHelper;
import com.aragmedia.apps.norkut.base.SimpleGestureFilter;
import com.aragmedia.apps.norkut.data.ActivarBeneficioRequest;
import com.aragmedia.apps.norkut.data.AddRemoveRequest;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.Usuario;
import com.facebook.CallbackManager;
import com.facebook.FacebookCallback;
import com.facebook.FacebookException;
import com.facebook.share.Sharer;
import com.facebook.share.model.ShareLinkContent;
import com.facebook.share.widget.ShareDialog;
import com.getbase.floatingactionbutton.AddFloatingActionButton;
import com.getbase.floatingactionbutton.FloatingActionsMenu;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import retrofit.RestAdapter;

/**
 * Created by Rafael on 15/11/2014.
 */
public class DetailsFragment extends Fragment implements ViewPager.OnPageChangeListener,
        View.OnClickListener, SimpleGestureFilter.SimpleGestureListener, LoaderManager.LoaderCallbacks<Cursor> {

    public static final int BASE_STATE = 0;
    public static final int EXPANDED_STATE = 1;


    private LinearLayout mDetailsLayout;
    ShareFacebookCallback shareFacebookCallback;
    private ViewPagerImageCursorAdapter mAdapter;
    private ViewPager mPager;
    private TextView mTitle;
    private TextView mDescription;
    private TextView mDate;
    private SimpleDateFormat mDateFormat;
    private View mBtn;
    private FloatingActionsMenu btn = null;

    private TextView mAvailableCount;
    private ImageView mAvailableBkg;

    private SimpleGestureFilter gestureDetector;

    private int mState = BASE_STATE;

    private Uri mUri;

    private boolean mInit;

    private Handler mHandler;

    @Override
    public void onCreate(Bundle savedInstanceState){
        super.onCreate(savedInstanceState);
        setRetainInstance(true);
        mDateFormat = new SimpleDateFormat("dd-MM-yyyy");
        mUri = getArguments().getParcelable("uri");
        mHandler = new Handler(Looper.getMainLooper());
        mInit = false;
    }

    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        shareFacebookCallback = (ShareFacebookCallback)activity;
    }

    @Override
    public View onCreateView(LayoutInflater layoutInflater,ViewGroup parent, Bundle savedInstanceState){

        ViewGroup view = null;

        if(mUri.equals(Contract.NET_BENEFIT_EVENTS_URI)
                || mUri.equals(Contract.NET_PROFILE_EVENTS_URI)
                || getArguments().getBoolean("showDate")){
            view = (RelativeLayout) layoutInflater.inflate(R.layout.fragment_details, parent, false);
            //mDate = (TextView) view.findViewById(R.id.date);
        }else{
            view = (RelativeLayout) layoutInflater.inflate(R.layout.fragment_details, parent, false);
        }

        mPager=(ViewPager)view.findViewById(R.id.pager);
        mTitle=(TextView)view.findViewById(R.id.title);
        mDescription=(TextView)view.findViewById(R.id.description);
        mAvailableCount = (TextView) view.findViewById(R.id.available_text);
        mAvailableBkg = (ImageView) view.findViewById(R.id.available_bkg);

        gestureDetector = new SimpleGestureFilter(getActivity(), this);

        mDetailsLayout = (LinearLayout)view.findViewById(R.id.container);

//        view.setOnTouchListener(new View.OnTouchListener() {
//            @Override
//            public boolean onTouch(View view, MotionEvent motionEvent) {
//                gestureDetector.onTouchEvent(motionEvent);
//                return true;
//            }
//        });

        mDetailsLayout.setOnClickListener(this);

        if(mUri.equals(Contract.NET_PROFILE_EVENTS_URI)) {
            btn = (FloatingActionsMenu)layoutInflater
                    .inflate(R.layout.menu_profile_events, view, false);
        }else if(mUri.equals(Contract.NET_FAVORITES_URI)) {
            btn = (FloatingActionsMenu)layoutInflater
                    .inflate(R.layout.menu_profile_favorites, view, false);
        }else if(mUri.equals(Contract.NET_BENEFIT_PRODUCTS_URI)){
            btn = (FloatingActionsMenu) layoutInflater
                    .inflate(R.layout.menu_main_products,view, false);
        }else{
            btn = (FloatingActionsMenu) layoutInflater
                    .inflate(R.layout.menu_main, view, false);
        }
        mBtn = btn;
        btn.setVisibility(View.GONE);

        view.addView(btn);

        for(int i=0; i< btn.getChildCount(); ++i) {
            View child = btn.getChildAt(i);
            if(child instanceof AddFloatingActionButton)
                continue;
            child.setOnClickListener(this);
        }

        return view;
    }

    @Override
    public void onViewCreated(final View view,Bundle savedInstanceState){
        super.onViewCreated(view,savedInstanceState);

        mAdapter = new ViewPagerImageCursorAdapter(null);
        mPager.setAdapter(mAdapter);
        mPager.setOnPageChangeListener(DetailsFragment.this);
        mPager.setOffscreenPageLimit(1);

        view.postDelayed(new Runnable() {
            @Override
            public void run() {
                if(isAdded() && getArguments() != null && getLoaderManager() != null)
                    getLoaderManager().initLoader(0,getArguments(),DetailsFragment.this);
            }
        },500);

    }

    public void showAvailableCount(int count){
        if(mAvailableCount != null && mAvailableBkg != null) {
            mAvailableCount.setVisibility(View.VISIBLE);
            mAvailableBkg.setVisibility(View.VISIBLE);
            mAvailableCount.setText(String.valueOf(count));
        } else if(mAvailableCount != null && mAvailableBkg != null) {
            mAvailableCount.setVisibility(View.GONE);
            mAvailableBkg.setVisibility(View.GONE);
        }
    }

    public void hideAvailableCount(){
        if(mAvailableBkg != null && mAvailableCount != null) {
            mAvailableCount.setVisibility(View.GONE);
            mAvailableBkg.setVisibility(View.GONE);
        }
    }

    @Override
    public void onPageScrolled(int i, float v, int i2) {
    }

    @Override
    public void onPageSelected(int i) {
        final Cursor current = mAdapter.getCursorAt(i);

        if(current == null)
            return;

        mTitle.setText(current.getString(current.getColumnIndex(Contract.COLUMN_TITLE)));
        mDescription.setText(current.getString(current.getColumnIndex(Contract.COLUMN_DESCRIPTION)));

        if(mDate != null){
            mDate.setText(mDateFormat.format(new Date(current.getLong(current.getColumnIndex(Contract.COLUMN_BEGIN)))));
        }

        if(!mUri.equals(Contract.NET_FAVORITES_URI) &&
                current.getLong(current.getColumnIndex(Contract.COLUMN_TYPE)) == Contract.CONST_SHOW_AVAILABLE_INDICATOR){
            showAvailableCount(current.getInt(current.getColumnIndex(Contract.COLUMN_AVAILABLE)));
        }else{
            hideAvailableCount();
        }

        mBtn.setVisibility((current.getLong(current.getColumnIndex(Contract.COLUMN_ID))==0)?
                                View.GONE :
                                View.VISIBLE);


    }

    @Override
    public void onPageScrollStateChanged(int i) {
    }

    public static boolean hide(ActionBarActivity activity){
        final FragmentManager fragmentManager = activity.getSupportFragmentManager();
        final DetailsFragment fragment = (DetailsFragment) fragmentManager.findFragmentByTag("details");

        if(fragment == null)
            return false;


        if(activity.getSupportActionBar()!=null)
            activity.getSupportActionBar().show();

        final FragmentTransaction fragmentTransaction =fragmentManager.beginTransaction()
                .setCustomAnimations(R.anim.abc_fade_in, R.anim.abc_fade_out)
                .remove(fragment);
        fragmentTransaction.commit();

        return true;
    }

    @Override
    public void onClick(View view) {
        Cursor current = mAdapter.getCursorAt(mPager.getCurrentItem());
        if(current !=  null)
            switch (view.getId()){
                case R.id.action_add_to_profile:
                    ServerOperationsHelper.addToProfile(
                            mUri,
                            current.getLong(current.getColumnIndex(Contract.COLUMN_ID)),
                            current.getLong(current.getColumnIndex(Contract.COLUMN_TYPE)),
                            view.getContext(),
                            getChildFragmentManager());
                    break;
                case R.id.action_not_show:
                    ServerOperationsHelper.hideBenefit(
                            mUri,
                            current.getLong(current.getColumnIndex(Contract.COLUMN_ID)),
                            current.getLong(current.getColumnIndex(Contract.COLUMN_TYPE)),
                            view.getContext(),
                            getChildFragmentManager());
                    break;
                case R.id.action_delete_from_profile:
                    ServerOperationsHelper.removeFromProfile(
                            current.getLong(current.getColumnIndex(Contract.COLUMN_ID)),
                            current.getLong(current.getColumnIndex(Contract.COLUMN_TYPE)),
                            view.getContext(),
                            getChildFragmentManager());
                    break;
                case R.id.action_apply:
                    ServerOperationsHelper.applyBenefit(
                            current.getLong(current.getColumnIndex(Contract.COLUMN_ID)),
                            current.getLong(current.getColumnIndex(Contract.COLUMN_TYPE)),
                            view.getContext(),
                            getChildFragmentManager());
                    break;
                case R.id.action_share:
                    SocialChooserDialog(current).show();
                    break;
                case R.id.container:
                    toggleState();
                    break;
            }
    }

    @Override
    public Loader<Cursor> onCreateLoader(int id, Bundle args) {
        return new CursorLoader(getActivity(),(Uri)args.getParcelable("uri"),new String[]{"force"},null,null,null);
    }

    @Override
    public void onLoadFinished(Loader<Cursor> loader, Cursor data) {
        if(data != null && !mInit && data.moveToFirst()) {
            mTitle.setText(data.getString(data.getColumnIndex(Contract.COLUMN_TITLE)));
            mDescription.setText(data.getString(data.getColumnIndex(Contract.COLUMN_DESCRIPTION)));
            if (mDate != null) {
                mDate.setText(mDateFormat.format(new Date(data.getLong(data.getColumnIndex(Contract.COLUMN_BEGIN)))));
            }
            if(!mUri.equals(Contract.NET_FAVORITES_URI) &&
                    data.getLong(data.getColumnIndex(Contract.COLUMN_TYPE)) == Contract.CONST_SHOW_AVAILABLE_INDICATOR){
                showAvailableCount(data.getInt(data.getColumnIndex(Contract.COLUMN_AVAILABLE)));
            }else{
                hideAvailableCount();
            }
            mBtn.setVisibility((data.getLong(data.getColumnIndex(Contract.COLUMN_ID)) == 0) ?
                    View.GONE :
                    View.VISIBLE);

       }

        if(!mInit) {
            mAdapter.swapCursor(data);
            mPager.setCurrentItem(getArguments().getInt("current", 0));
            mInit = true;
        }else{
            int current = mPager.getCurrentItem();
            mPager.setAdapter(null);
            mAdapter.swapCursor(data);
            mPager.setAdapter(mAdapter);
            mPager.setCurrentItem(current);
            if(current == 0 && (data != null && data.moveToFirst())) {
                mTitle.setText(data.getString(data.getColumnIndex(Contract.COLUMN_TITLE)));
                mDescription.setText(data.getString(data.getColumnIndex(Contract.COLUMN_DESCRIPTION)));
                if (mDate != null) {
                    mDate.setText(mDateFormat.format(new Date(data.getLong(data.getColumnIndex(Contract.COLUMN_BEGIN)))));
                }
                if (data.getLong(data.getColumnIndex(Contract.COLUMN_TYPE)) == Contract.CONST_SHOW_AVAILABLE_INDICATOR) {
                    showAvailableCount(data.getInt(data.getColumnIndex(Contract.COLUMN_AVAILABLE)));
                } else {
                    hideAvailableCount();
                }
                mBtn.setVisibility((data.getLong(data.getColumnIndex(Contract.COLUMN_ID))==0)?
                        View.GONE :
                        View.VISIBLE);
            }

        }

        if(data == null){
            mBtn.setVisibility(View.GONE);
            getLoaderManager().restartLoader(0,getArguments(),this);
        }else if(data.getCount() == 0){
            mHandler.postDelayed(new Runnable(){
                @Override
                public void run() {
                    if(getActivity() != null)
                        hide((ActionBarActivity)getActivity());
                }
            },100);
        }


    }

    @Override
    public void onLoaderReset(Loader<Cursor> loader) {

    }

    /**
     * SimpleGestureListener methods
     */

    @Override
    public void onSwipe(int direction) {
        if (direction == SimpleGestureFilter.SWIPE_UP) {
            switchToExpandedState();
        } else if (direction == SimpleGestureFilter.SWIPE_DOWN) {
            switchToBaseState();
        }
    }

    @Override
    public void onDoubleTap() {

    }

    /**
     * View States (BigDetails/Regular) stuff
     */

    private void switchToExpandedState() {

        final int duration = 300;

        final int contentHeightInPX = getResources()
                .getDimensionPixelSize(R.dimen.detail_view_content_height);

        final int totalHeight = getView().getBottom();
        final int destViewHeight = totalHeight - contentHeightInPX;
        final int difference = destViewHeight - contentHeightInPX;

        if (mState == EXPANDED_STATE) {
            return;
        }

//        final int buttonTargetMargin = getResources()
//                .getDimensionPixelSize(R.dimen.detail_button_expanded_margin_bottom);

//        int buttonMarginT = 0;
//        if (null != btn) {
//            buttonMarginT = ((RelativeLayout.LayoutParams)btn.getLayoutParams()).bottomMargin;
//        }
//
//        final int buttonMargin = buttonMarginT;
//
//        final int buttonDifference = buttonMargin - buttonTargetMargin;

        Animation animExpansion = new Animation() {
            @Override
            protected void applyTransformation(float interpolatedTime, Transformation t) {
                final int step = (int) Math.round(difference * interpolatedTime);

                ViewGroup.LayoutParams params = mDetailsLayout.getLayoutParams();
                params.height = contentHeightInPX + step;
                mDetailsLayout.setLayoutParams(params);
                mDetailsLayout.invalidate();

//                if (null != btn) {
//                    RelativeLayout.LayoutParams rlParams = (RelativeLayout.LayoutParams)
//                            btn.getLayoutParams();
//                    rlParams.bottomMargin = (int) Math.round(buttonMargin - (difference * interpolatedTime));
//                    btn.setLayoutParams(rlParams);
//                }
            }
        };

        animExpansion.setDuration(duration);

        animExpansion.setInterpolator(new DecelerateInterpolator());

        mDetailsLayout.startAnimation(animExpansion);

        new Handler().postDelayed(new Runnable() {
            @Override
            public void run() {
                mState = EXPANDED_STATE;
            }
        },
        duration);
    }


    private void switchToBaseState() {

        final int duration = 300;

        final int contentHeightInPX = getResources()
                .getDimensionPixelSize(R.dimen.detail_view_content_height);

        final int totalHeight = getView().getBottom();
        final int destViewHeight = totalHeight - contentHeightInPX;
        final int difference = destViewHeight - contentHeightInPX;

        if (mState == BASE_STATE) {
            return;
        }


        Animation animContraction = new Animation() {
            @Override
            protected void applyTransformation(float interpolatedTime, Transformation t) {
                final int step = (int) Math.round(difference * (1-interpolatedTime));

                ViewGroup.LayoutParams params = mDetailsLayout.getLayoutParams();
                params.height = contentHeightInPX + step;
                mDetailsLayout.setLayoutParams(params);
                mDetailsLayout.invalidate();

            }

        };

        animContraction.setInterpolator(new DecelerateInterpolator());


        animContraction.setDuration(duration);

        mDetailsLayout.startAnimation(animContraction);

        new Handler().postDelayed(new Runnable() {
                  @Override
                  public void run() {
                      mState = BASE_STATE;
                  }
              },
            duration);
    }

    private void toggleState(){

        if (mState == BASE_STATE) {
            switchToExpandedState();
        } else {
            switchToBaseState();
        }
    }

    public Dialog SocialChooserDialog(final Cursor cursor) {
        AlertDialog.Builder ChooserDialog = new AlertDialog.Builder(getActivity());
        ChooserDialog.setTitle("Compartir por:");
        View view = getActivity().getLayoutInflater().inflate(R.layout.dialog_listview, null);
        ChooserDialog.setView(view);
        ListView SocialList = (ListView) view.findViewById(R.id.list);
        ArrayList<SocialListItem> ChooserOptions = new ArrayList<>();
        ChooserOptions.add(new SocialListItem(getString(R.string.facebook),
                R.drawable.facebook_icon, getActivity()));
        ChooserOptions.add(new SocialListItem(getString(R.string.otros),
                R.drawable.ic_action_share, getActivity()));
        SocialList.setAdapter(new SocialChooserDialogAdapter(getActivity(), ChooserOptions));
        SocialList.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> parent, View view, int position, long id) {
                onSocialtoShareSelected(cursor, position);
            }
        });
        return ChooserDialog.create();
    }
    private class SocialChooserDialogAdapter extends ArrayAdapter<SocialListItem>{

        public SocialChooserDialogAdapter(Context context, ArrayList<SocialListItem> objects) {
            super(context, 0, objects);
        }

        @Override
        public View getView(int position, View convertView, ViewGroup parent) {

            convertView = getActivity().getLayoutInflater().inflate(R.layout.socialchooser_item_layout, null);
            ImageView icon = (ImageView) convertView.findViewById(R.id.icons);
            TextView title = (TextView) convertView.findViewById(R.id.texts);
            icon.setImageDrawable(getItem(position).getIcon());
            title.setText(getItem(position).getTitle());

            return convertView;
        }
    }
    public void onSocialtoShareSelected(Cursor current, int socialId){
        switch (socialId){
            case 0:
                shareFacebookCallback.onShareFacebook(current.getString(current.getColumnIndex(Contract.COLUMN_TITLE))
                        ,getString(R.string.facebook_publicity)
                        ,Uri.parse(current.getString(current.getColumnIndex(Contract.COLUMN_IMAGE_URL))));
                break;
            default:
                final Intent i = new Intent(Intent.ACTION_SEND);
                i.putExtra(Intent.EXTRA_TEXT,
                        "Busca " +
                                current.getString(current.getColumnIndex(Contract.COLUMN_TITLE)) +
                                " en http://www.ciudadkonecta.com/"
                );
                i.setType("text/plain");
                startActivity(Intent.createChooser(i,"Compartir"));
                break;
        }
    }
    public static class RecyclerItemClickListenerImpl extends RecyclerItemClickListener{

        private Uri mUri;
        private int mContainerId;

        public RecyclerItemClickListenerImpl(Context context,Uri uri,int containerId) {
            super(context);
            mUri = uri;
            mContainerId = containerId;
        }

        @Override
        public void onItemClick(RecyclerView recyclerView, int position, Context context) {
            final ActionBarActivity activity = (ActionBarActivity) context;
            if(activity!=null){
                if(activity.getSupportFragmentManager().findFragmentByTag("details") != null)
                    return;
                Fragment details=new DetailsFragment();
                Bundle args=new Bundle();
                args.putInt("current",position);
                args.putParcelable("uri", mUri);
                details.setArguments(args);
                FragmentTransaction transaction = activity.getSupportFragmentManager().beginTransaction()
                        .setCustomAnimations(R.anim.abc_slide_in_bottom,R.anim.abc_fade_out)
                        .add(mContainerId, details, "details");
                transaction.commitAllowingStateLoss();
                if(activity.getSupportActionBar()!=null)
                    activity.getSupportActionBar().hide();
            }
        }

    }

    public interface ShareFacebookCallback{
        public void onShareFacebook(String title, String Description, Uri imgURL);
    }
    class SocialListItem{
        private Drawable icon;
        private String title;

        public SocialListItem(String title, Drawable icon){
            this.title = title;
            this.icon = icon;
        }

        public SocialListItem(String title, int resId, Context context){
            this.title = title;
            this.icon = context.getResources().getDrawable(resId);
        }

        public Drawable getIcon() {
            return icon;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

    }
}
