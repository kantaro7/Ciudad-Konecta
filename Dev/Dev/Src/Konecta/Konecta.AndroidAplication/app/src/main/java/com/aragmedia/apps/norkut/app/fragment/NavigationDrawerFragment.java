package com.aragmedia.apps.norkut.app.fragment;


import android.app.ActionBar;
import android.app.Activity;
import android.app.AlertDialog;
import android.app.Fragment;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.res.Configuration;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.provider.MediaStore;
import android.support.v4.graphics.drawable.DrawableCompat;
import android.support.v4.view.GravityCompat;
import android.support.v4.widget.DrawerLayout;
import android.support.v7.app.ActionBarActivity;
import android.support.v7.app.ActionBarDrawerToggle;
import android.view.LayoutInflater;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.RelativeLayout;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.EditProfileActivity;
import com.aragmedia.apps.norkut.app.GuideActivity;
import com.aragmedia.apps.norkut.app.LoginActivity;
import com.aragmedia.apps.norkut.app.TutorialActivity;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.base.ToolbarActivity;
import com.aragmedia.apps.norkut.data.Usuario;
import com.squareup.picasso.Picasso;

import java.io.File;
import java.util.ArrayList;

public class NavigationDrawerFragment extends Fragment {
    ImageView profileImg;
    /**
     * Remember the position of the selected item.
     */
    private static final String STATE_SELECTED_POSITION = "selected_navigation_drawer_position";

    /**
     * Per the design guidelines, you should show the drawer on launch until the user manually
     * expands it. This shared preference tracks this.
     */
    private static final String PREF_USER_LEARNED_DRAWER = "navigation_drawer_learned";

    /**
     * A pointer to the current callbacks instance (the Activity).
     */
    private NavigationDrawerCallbacks mCallbacks;

    /**
     * Helper component that ties the action bar to the navigation drawer.
     */
    private ActionBarDrawerToggle mDrawerToggle;

    private DrawerLayout mDrawerLayout;
    private ListView mDrawerListView;
    private View mFragmentContainerView;

    private int mCurrentSelectedPosition = 0;
    private boolean mFromSavedInstanceState;
    private boolean mUserLearnedDrawer;

    public NavigationDrawerFragment() {
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        // Read in the flag indicating whether or not the user has demonstrated awareness of the
        // drawer. See PREF_USER_LEARNED_DRAWER for details.
        SharedPreferences sp = PreferenceManager.getDefaultSharedPreferences(getActivity());
        mUserLearnedDrawer = sp.getBoolean(PREF_USER_LEARNED_DRAWER, false);

        if (savedInstanceState != null) {
            mCurrentSelectedPosition = savedInstanceState.getInt(STATE_SELECTED_POSITION);
            mFromSavedInstanceState = true;
        }

        // Select either the default item (0) or the last selected item.
        selectItem(mCurrentSelectedPosition);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        // Indicate that this fragment would like to influence the set of actions in the action bar.
        setHasOptionsMenu(true);
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container,
                             Bundle savedInstanceState) {

        View drawerView = inflater.inflate(R.layout.fragment_navigation_drawer, container, false);


        final Usuario user=Usuario.getUserFromDefault();

        final Button logout = (Button) drawerView.findViewById(R.id.logout);
        final ImageView view = (ImageView) drawerView.findViewById(R.id.user_avatar);

        profileImg=view;
        if (user.getPhoto()!=null && user.getPhoto().getUrl()!=null &&
                !user.getPhoto().getUrl().isEmpty()) {
                    Picasso.with(getActivity()).load(user.getPhoto().getUrl()).into(view);
        }
      /*  view.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {

                getActivity().startActivity(new Intent(getActivity(), EditProfileActivity.class));
            }
        });*/
        logout.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {

                DialogInterface.OnClickListener dialogClickListener = new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        switch (which){
                            case DialogInterface.BUTTON_POSITIVE:
                                final Intent i = new Intent(getActivity(), LoginActivity.class);
                                Usuario.deleteUserFromDefault();
                                getActivity().getContentResolver().update(Contract.INVALIDATE_CACHE,null,null,null);
                                startActivity(i);
                                getActivity().finish();
                                break;

                            case DialogInterface.BUTTON_NEGATIVE:

                                break;
                        }
                    }
                };

                AlertDialog.Builder builder = new AlertDialog.Builder(getActivity());
                builder.setMessage(getString(R.string.logout_prompt)).setPositiveButton(getString(R.string.yes), dialogClickListener)
                        .setNegativeButton(getString(R.string.no), dialogClickListener).show();
            }
        });

        mDrawerListView = (ListView) drawerView.findViewById(R.id.drawer_list_view);
        mDrawerListView.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> parent, View view, int position, long id) {
                selectItem(position);
            }
        });

        Context context = getActivity().getApplicationContext();

        ArrayList<DrawerMenuItem> menuItems = new ArrayList<>();
        menuItems.add(new DrawerMenuItem(getString(R.string.home),
                R.drawable.ic_home, context));
        menuItems.add(new DrawerMenuItem(getString(R.string.profile),
              R.drawable.ic_profile, context));
        menuItems.add(new DrawerMenuItem(getString(R.string.map),
              android.R.drawable.ic_menu_mylocation,context));
        menuItems.add(new DrawerMenuItem(getString(R.string.setting),
                R.drawable.ic_action_settings, context));

        mDrawerListView.setAdapter(new DrawerMenuAdapter(context, menuItems));
        mDrawerListView.setItemChecked(mCurrentSelectedPosition, true);


        Button guideButton = (Button) drawerView.findViewById(R.id.help_button);

        Drawable guideDrawable = guideButton.getCompoundDrawables()[0];

        DrawableCompat.setTintList(guideDrawable,getResources().getColorStateList(R.color.drawer_text_color_selector));

        guideButton.setCompoundDrawables(guideDrawable,null,null,null);

        guideButton.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                openGuide();
            }
        });


        RelativeLayout layout=(RelativeLayout) drawerView.findViewById(R.id.drawer_profile_container);

        if(user!=null) {
            TextView name = (TextView) layout.findViewById(R.id.user_name);
            name.setText(user.getName() + " " + user.getLastName());
        }

        if(Build.VERSION.SDK_INT<=Build.VERSION_CODES.LOLLIPOP) {
            Drawable drawable = getResources().getDrawable(R.drawable.profile_background);
            drawable.setColorFilter(getResources().getColor(R.color.alpha_primary_color), PorterDuff.Mode.ADD);

            if (Build.VERSION.SDK_INT < Build.VERSION_CODES.JELLY_BEAN)
                layout.setBackgroundDrawable(drawable);
            else
                layout.setBackground(drawable);
        }
        return drawerView;
    }


    public boolean isDrawerOpen() {
        return mDrawerLayout != null && mDrawerLayout.isDrawerOpen(mFragmentContainerView);
    }

    public void openTutorial() {
        Intent i = new Intent(getActivity().getApplicationContext(), TutorialActivity.class);
        getActivity().startActivity(i);
    }

    public void openGuide() {
        Intent i = new Intent(getActivity().getApplicationContext(), GuideActivity.class);
        getActivity().startActivity(i);
    }

    /**
     * Users of this fragment must call this method to set up the navigation drawer interactions.
     *
     * @param fragmentId   The android:id of this fragment in its activity's layout.
     * @param drawerLayout The DrawerLayout containing this fragment's UI.
     */
    public void setUp(int fragmentId, DrawerLayout drawerLayout) {
        mFragmentContainerView = getActivity().findViewById(fragmentId);
        mDrawerLayout = drawerLayout;

        // set a custom shadow that overlays the main content when the drawer opens
        mDrawerLayout.setDrawerShadow(R.drawable.drawer_shadow, GravityCompat.START);
        // set up the drawer's list view with items and click listener

        android.support.v7.app.ActionBar actionBar = ((ActionBarActivity) getActivity()).getSupportActionBar();
        actionBar.setDisplayHomeAsUpEnabled(true);
        actionBar.setHomeButtonEnabled(true);
        actionBar.setDisplayShowHomeEnabled(true);

        // ActionBarDrawerToggle ties together the the proper interactions
        // between the navigation drawer and the action bar app icon.

        mDrawerToggle = new ActionBarDrawerToggle(getActivity(), mDrawerLayout, ((ToolbarActivity) getActivity()).getToolbar(), R.string.navigation_drawer_open, R.string.navigation_drawer_close);

        // If the user hasn't 'learned' about the drawer, open it to introduce them to the drawer,
        // per the navigation drawer design guidelines.
        if (!mUserLearnedDrawer && !mFromSavedInstanceState) {
            mDrawerLayout.openDrawer(mFragmentContainerView);
        }

        mDrawerLayout.setDrawerListener(mDrawerToggle);
        mDrawerToggle.setDrawerIndicatorEnabled(true);

        // Defer code dependent on restoration of previous instance state.
        mDrawerLayout.post(new Runnable() {
            @Override
            public void run() {
                // mDrawerToggle.syncState();
            }
        });
    }

    public void selectItem(int position) {
        boolean doIt=true;
        if (mCallbacks != null) {
            doIt=mCallbacks.onNavigationDrawerItemSelected(position);
        }
        if(doIt) {
            mCurrentSelectedPosition = position;
            if (mDrawerListView != null) {
                mDrawerListView.setItemChecked(position, true);
            }
            if (mDrawerLayout != null) {
                mDrawerLayout.closeDrawer(mFragmentContainerView);
            }
        }else{
            if (mDrawerListView != null) {
                mDrawerListView.setItemChecked(mCurrentSelectedPosition, true);
            }
        }
    }

    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
        try {
            mCallbacks = (NavigationDrawerCallbacks) activity;
        } catch (ClassCastException e) {
            throw new ClassCastException("Activity must implement NavigationDrawerCallbacks.");
        }
    }

    @Override
    public void onDetach() {
        super.onDetach();
        mCallbacks = null;
    }

    @Override
    public void onSaveInstanceState(Bundle outState) {
        super.onSaveInstanceState(outState);
        outState.putInt(STATE_SELECTED_POSITION, mCurrentSelectedPosition);
    }

    @Override
    public void onConfigurationChanged(Configuration newConfig) {
        super.onConfigurationChanged(newConfig);
    }

    @Override
    public void onCreateOptionsMenu(Menu menu, MenuInflater inflater) {
        // If the drawer is open, show the global app actions in the action bar. See also
        // showGlobalContextActionBar, which controls the top-left area of the action bar.
        if (mDrawerLayout != null && isDrawerOpen()) {
            inflater.inflate(R.menu.global, menu);
            showGlobalContextActionBar();
        }
        super.onCreateOptionsMenu(menu, inflater);
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        return super.onOptionsItemSelected(item);
    }

    public ActionBarDrawerToggle getDrawerToggle() {
        return mDrawerToggle;
    }

    /**
     * Per the navigation drawer design guidelines, updates the action bar to show the global app
     * 'context', rather than just what's in the current screen.
     */
    private void showGlobalContextActionBar() {
        ActionBar actionBar = getActionBar();
        actionBar.setDisplayShowTitleEnabled(true);
        actionBar.setTitle(R.string.app_name);
    }

    private ActionBar getActionBar() {
        return getActivity().getActionBar();
    }

    /**
     * Callbacks interface that all activities using this fragment must implement.
     */
    public static interface NavigationDrawerCallbacks {
        /**
         * Called when an item in the navigation drawer is selected.
         */
        boolean onNavigationDrawerItemSelected(int position);
    }

    class DrawerMenuAdapter extends ArrayAdapter<DrawerMenuItem> {

        public DrawerMenuAdapter(Context context,
                                 ArrayList<DrawerMenuItem> items){
            super(context,0,items);
        }

        @Override
        public View getView(int position, View convertView, ViewGroup parent) {
            DrawerMenuItem item = getItem(position);
            // Check if an existing view is being reused, otherwise inflate the view
            if (convertView == null) {
                convertView = LayoutInflater.from(getContext()).inflate(
                        R.layout.drawer_item_layout, parent, false);
            }

            ImageView icon = (ImageView) convertView.findViewById(R.id.ico);
            TextView title = (TextView) convertView.findViewById(R.id.text);

            icon.setImageDrawable(item.icon);
            title.setText(item.title);

            return convertView;
        }


    }

    class DrawerMenuItem{
        private Drawable icon;
        private String title;

        public DrawerMenuItem(String title, Drawable icon){
            this.title = title;
            this.icon = icon;
        }

        public DrawerMenuItem(String title, int resId, Context context){
            this.title = title;
            this.icon = context.getResources().getDrawable(resId);;
        }

        public Drawable getIcon() {
            return icon;
        }

        public void setIcon(Drawable icon) {
            this.icon = icon;
        }

        public void setIcon(int resId, Context context) {
            this.icon = context.getResources().getDrawable(resId);
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

    }
}
