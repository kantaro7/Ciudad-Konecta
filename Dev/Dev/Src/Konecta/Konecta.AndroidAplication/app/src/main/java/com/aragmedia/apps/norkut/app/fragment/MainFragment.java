package com.aragmedia.apps.norkut.app.fragment;

import android.app.Activity;
import android.content.Context;
import android.database.Cursor;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.os.Build;
import android.os.Bundle;
import android.support.v4.app.DialogFragment;
import android.support.v4.app.Fragment;
import android.support.v4.app.LoaderManager;
import android.support.v4.content.CursorLoader;
import android.support.v4.content.Loader;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.RelativeLayout;
import android.widget.TextView;

import com.aragmedia.apps.norkut.R;
import com.aragmedia.apps.norkut.app.AlliedProfileActivity;
import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.app.adapter.AlliedsAdapter;
import com.aragmedia.apps.norkut.app.adapter.CategoryAdapter;
import com.aragmedia.apps.norkut.app.adapter.RecyclerItemClickListener;
import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.notification.AlarmInitializer;
import com.aragmedia.apps.norkut.app.adapter.BenefitAdapter;
import com.aragmedia.apps.norkut.app.content.Contract;
import com.aragmedia.apps.norkut.base.CenterHorizontalLayoutManager;
import com.aragmedia.apps.norkut.base.LollipopListSeparator;
import com.aragmedia.apps.norkut.base.WrapContentLinearLayoutManager;


/**
 * Created by RafaelAgustin on 27-10-2014.
 */
public class MainFragment extends Fragment implements LoaderManager.LoaderCallbacks<Cursor> {


    public static final int PROMOCIONES = 0x0;
    public static final int ARTICULOS = 0x1;
    public static final int CUPONES = 0x2;
    public static final int EVENTOS = 0x3;
    public static final int ALIADOS = 0x4;

    private RecyclerView mListCategory;
    private RecyclerView mListOne;
    private RecyclerView mListTwo;
    private RecyclerView mListThree;
    private RecyclerView mListFour;
    private RecyclerView mListFive;
    private View mProgressOne;
    private View mProgressTwo;
    private View mProgressThree;
    private View mProgressFour;
    private View mProgressFive;

    private ViewGroup mListOneDataZero;
    private ViewGroup mListTwoDataZero;
    private ViewGroup mListThreeDataZero;
    private ViewGroup mListFourDataZero;
    private ViewGroup mListFiveDataZero;

    private TextView mTextOneDataZero;
    private TextView mTextTwoDataZero;
    private TextView mTextThreeDataZero;
    private TextView mTextFourDataZero;
    private TextView mTextFiveDataZero;
    private TextView mCategoryText;

    private BenefitAdapter mListOneAdapter;
    private BenefitAdapter mListTwoAdapter;
    private BenefitAdapter mListThreeAdapter;
    private BenefitAdapter mListFourAdapter;
    //private AlliedsAdapter mListFiveAdapter;
    private RecyclerView.OnItemTouchListener mTouch;

    private View NBOContainer;
    public Bundle mFiltro;
    public int mFilterCode;

    public RecyclerView.OnItemTouchListener mCategoryListener;
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    }


    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstance) {
        return inflater.inflate(R.layout.fragment_main, container, false);
    }

    @Override
    public void onViewCreated(View view, Bundle savedInstance) {
        final LollipopListSeparator decor = new LollipopListSeparator(0,false);
        view.findViewById(R.id.tvdevelop_indicator).setVisibility((ServerApiUrl.isDevelopScheme) ? View.VISIBLE : View.GONE);
        NBOContainer = view.findViewById(R.id.NBO_container);
        mCategoryText = (TextView)view.findViewById(R.id.tv_filterIndicator);
        mListCategory = (RecyclerView) view.findViewById(R.id.list_category);
        mListCategory.setAdapter(new CategoryAdapter(getActivity()));
        //mListCategory.setLayoutManager(new CenterHorizontalLayoutManager(getActivity()));
        mListCategory.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));


        mListCategory.setHasFixedSize(true);
        mCategoryListener = new RecyclerItemClickListener(getActivity()) {
            @Override
            public void onItemClick(RecyclerView recyclerView, int position, Context context) {
                if (((CategoryAdapter) mListCategory.getAdapter()).onItemCategoryChecked(position)) {
                    mFiltro = new Bundle();
                    mFiltro.putLong("CategoryID", ((CategoryAdapter) mListCategory.getAdapter()).getSelectedCategoryId(position));
                    getLoaderManager().restartLoader(CUPONES, mFiltro, MainFragment.this);
                    mCategoryText.setText("Categoria: ".concat(((CategoryAdapter) mListCategory.getAdapter()).getSelectedCategoryName(position)));
                    mCategoryText.setVisibility(View.VISIBLE);
                    mFilterCode = ((CategoryAdapter) mListCategory.getAdapter()).getSelectedCategoryId(position);
                } else {
                    getLoaderManager().restartLoader(CUPONES, null, MainFragment.this);
                    mCategoryText.setText("");
                    mCategoryText.setVisibility(View.GONE);
                    mFilterCode = 0;
                }
            }

            @Override
            public void onRequestDisallowInterceptTouchEvent(boolean disallowIntercept) {

            }
        };

        mListOneAdapter = new BenefitAdapter(null);
        mListOne = (RecyclerView) view.findViewById(R.id.list_one);
        mListOne.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        mListOne.setAdapter(mListOneAdapter);

        mListOne.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                        Contract.NET_BENEFIT_PROMOTIONS_URI,
                        R.id.primary_content, null));

        mListOneDataZero = (ViewGroup) view.findViewById(R.id.list_one_data_zero);
        mListTwoDataZero = (ViewGroup) view.findViewById(R.id.list_two_data_zero);
        mListThreeDataZero = (ViewGroup) view.findViewById(R.id.list_three_data_zero);
        mListFourDataZero = (ViewGroup) view.findViewById(R.id.list_four_data_zero);
        //mListFiveDataZero = (ViewGroup) view.findViewById(R.id.list_five_data_zero);

        mTextTwoDataZero = (TextView) view.findViewById(R.id.text_two_data_zero);
        mTextThreeDataZero = (TextView) view.findViewById(R.id.text_three_data_zero);
        mTextFourDataZero = (TextView) view.findViewById(R.id.text_four_data_zero);
        //mTextFiveDataZero = (TextView) view.findViewById(R.id.text_five_data_zero);

        mListTwoAdapter = new BenefitAdapter(null);
        mListTwo = (RecyclerView) view.findViewById(R.id.list_two);
        mListTwo.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        mListTwo.setAdapter(mListTwoAdapter);

        mListTwo.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                        Contract.NET_BENEFIT_COUPONS_URI,
                        R.id.primary_content, this));

        mListThreeAdapter = new BenefitAdapter(null);
        mListThree = (RecyclerView) view.findViewById(R.id.list_three);
        mListThree.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        mListThree.setAdapter(mListThreeAdapter);

        mListThree.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                        Contract.NET_BENEFIT_EVENTS_URI,
                        R.id.primary_content, null));

        mListFourAdapter = new BenefitAdapter(null);
        mListFour = (RecyclerView) view.findViewById(R.id.list_four);
        mListFour.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        mListFour.setAdapter(mListFourAdapter);

        mListFour.addOnItemTouchListener(
                new DetailsFragment
                        .RecyclerItemClickListenerImpl(getActivity(),
                        Contract.NET_BENEFIT_PRODUCTS_URI,
                        R.id.primary_content, null));

        //mListFiveAdapter = new AlliedsAdapter(null);
        //mListFive = (RecyclerView) view.findViewById(R.id.list_five);
        //mListFive.setLayoutManager(new LinearLayoutManager(getActivity(), LinearLayoutManager.HORIZONTAL, false));
        //mListFive.setAdapter(mListFiveAdapter);
        //mTouch = new AlliedProfileActivity
        //        .RecyclerClickListenerI(getActivity(),
        //        null);
        //mListFive.addOnItemTouchListener(mTouch);


        mProgressOne =  view.findViewById(R.id.list_one_progress);
        mProgressTwo =  view.findViewById(R.id.list_two_progress);
        mProgressThree =  view.findViewById(R.id.list_three_progress);
        mProgressFour =  view.findViewById(R.id.list_four_progress);
        //mProgressFive = view.findViewById(R.id.list_five_progress);
        StartLoaders(true, true, true, true, false);

        if(Build.VERSION.SDK_INT >= Build.VERSION_CODES.LOLLIPOP){
            mListOne.addItemDecoration(decor);
            mListTwo.addItemDecoration(decor);
            mListThree.addItemDecoration(decor);
            mListFour.addItemDecoration(decor);
        }
    }

    private void StartLoaders(Boolean StartPromotions, Boolean StartCoupons,Boolean StartEvents, Boolean StartArticles, Boolean StartAllieds){
        if (StartPromotions){
            if (getLoaderManager().getLoader(PROMOCIONES) != null)
                getLoaderManager().restartLoader(PROMOCIONES, null, this);
            else
                getLoaderManager().initLoader(PROMOCIONES, null, this);
        }
        if (StartCoupons){
            if (getLoaderManager().getLoader(CUPONES) != null)
                getLoaderManager().restartLoader(CUPONES,null,this);
            else
                getLoaderManager().initLoader(CUPONES, null, this);
        }
        if (StartEvents){
            if(getLoaderManager().getLoader(EVENTOS) != null)
                getLoaderManager().restartLoader(EVENTOS,null,this);
            else
                getLoaderManager().initLoader(EVENTOS, null, this);
        }
        if (StartArticles){
            if (getLoaderManager().getLoader(ARTICULOS) != null)
                getLoaderManager().restartLoader(ARTICULOS, null, this);
            else
                getLoaderManager().initLoader(ARTICULOS, null, this);
        }
        if (StartAllieds){
            if (getLoaderManager().getLoader(ALIADOS) != null)
                getLoaderManager().restartLoader(ALIADOS, null, this);
            else
                getLoaderManager().initLoader(ALIADOS, null, this);
        }
    }
    public static boolean isNetworkAvailable(Context mContext) {
        ConnectivityManager connectivityManager =
                 (ConnectivityManager) mContext.getSystemService(Context.CONNECTIVITY_SERVICE);
        NetworkInfo activeNetworkInfo = connectivityManager.getActiveNetworkInfo();
        return activeNetworkInfo != null && activeNetworkInfo.isConnectedOrConnecting();
    }
    private boolean haveNetworkConnection() {
        boolean haveConnectedWifi = false;
        boolean haveConnectedMobile = false;

        ConnectivityManager cm = (ConnectivityManager) getActivity().getSystemService(Context.CONNECTIVITY_SERVICE);
        NetworkInfo[] netInfo = cm.getAllNetworkInfo();
        for (NetworkInfo ni : netInfo) {
            if (ni.getType() == ConnectivityManager.TYPE_WIFI){Log.i("Tipo de Conexion:", "WIFI");}
            else if(ni.getType() == ConnectivityManager.TYPE_MOBILE){Log.i("Tipo de Conexion:", "MOBILE");}
            else if(ni.getType() == ConnectivityManager.TYPE_ETHERNET){Log.i("Tipo de Conexion:", "ETHERNET");}

            if (ni.getTypeName().equalsIgnoreCase("WIFI"))
                if (ni.isConnected())
                    haveConnectedWifi = true;
            if (ni.getTypeName().equalsIgnoreCase("MOBILE"))
                if (ni.isConnected())
                    haveConnectedMobile = true;
        }
        return haveConnectedWifi || haveConnectedMobile;
    }
    @Override
    public void onResume() {
        super.onResume();
        if (getLoaderManager().getLoader(PROMOCIONES) != null)
            getLoaderManager().restartLoader(PROMOCIONES, null, this);
        if (getLoaderManager().getLoader(ARTICULOS) != null)
            getLoaderManager().restartLoader(ARTICULOS, null, this);
        if (getLoaderManager().getLoader(CUPONES) != null)
            getLoaderManager().restartLoader(CUPONES,null,this);
        if(getLoaderManager().getLoader(EVENTOS) != null)
            getLoaderManager().restartLoader(EVENTOS,null,this);
        if(getLoaderManager().getLoader(ALIADOS) != null)
            getLoaderManager().restartLoader(ALIADOS,null,this);
        if (mListCategory.getAdapter() != null){
            ((CategoryAdapter) mListCategory.getAdapter()).resetCheckets();
            mCategoryText.setText("");
            mCategoryText.setVisibility(View.GONE);
        }
    }

    @Override
    public void onAttach(Activity activity) {
        super.onAttach(activity);
    }


    @Override
    public Loader<Cursor> onCreateLoader(int i, Bundle bundle) {
        CursorLoader loader=null;
        switch (i) {
            case PROMOCIONES:
                loader = new CursorLoader(getActivity(), Contract.NET_BENEFIT_PROMOTIONS_URI, null, null, null, null);
                break;
            case CUPONES:
                loader = new CursorLoader(getActivity(), Contract.NET_BENEFIT_COUPONS_URI,
                        (bundle != null) ? new String[]{"force"} : null,
                        null,
                        null,
                        (bundle != null) ? String.valueOf(bundle.getLong("CategoryID")) : null);
                break;
            case EVENTOS:
                loader = new CursorLoader(getActivity(), Contract.NET_BENEFIT_EVENTS_URI, null, null, null, null);
                break;
            case ARTICULOS:
                loader = new CursorLoader(getActivity(), Contract.NET_BENEFIT_PRODUCTS_URI, null, null, null, null);
                break;
            case ALIADOS:
                //loader = new CursorLoader(getActivity(), Contract.GET_ALLIEDS_URI, null, null, null, null);
                break;
        }
        return loader;
    }

    @Override
    public void onLoadFinished(Loader<Cursor> listLoader, Cursor data) {

            switch (listLoader.getId()) {
                case PROMOCIONES:
                    mProgressOne.setVisibility(View.GONE);
                    mListOneAdapter.swapCursor(data);

                    if (data != null && data.getCount() > 0) {
                        NBOContainer.setVisibility(View.VISIBLE);
                        mListOneDataZero.setVisibility(View.GONE);
                        mListOne.setVisibility(View.VISIBLE);
                    } else if (data == null){
                        NBOContainer.setVisibility(View.GONE);
                        mListOneDataZero.setVisibility(View.VISIBLE);
                        mListOne.setVisibility(View.GONE);
                    } else if (data.getCount()<=0){
                        NBOContainer.setVisibility(View.GONE);
                        mListOneDataZero.setVisibility(View.VISIBLE);
                        mListOne.setVisibility(View.GONE);
                    }
                    break;
                case CUPONES:
                    mListTwoAdapter.swapCursor(data);
                    mProgressTwo.setVisibility(View.GONE);

                    if (data != null && data.getCount()>0) {
                        mListTwo.setVisibility(View.VISIBLE);
                        mListTwoDataZero.setVisibility(View.GONE);
                        mListCategory.removeOnItemTouchListener(mCategoryListener);
                        mListCategory.addOnItemTouchListener(mCategoryListener);
                    } else if (data == null){
                        mListCategory.removeOnItemTouchListener(mCategoryListener);
                        mListTwo.setVisibility(View.GONE);
                        mListTwoDataZero.setVisibility(View.VISIBLE);
                        mTextTwoDataZero.setClickable(true);
                        if (!isNetworkAvailable(getActivity())){
                            mTextTwoDataZero.setText(getString(R.string.have_no_internet));
                        }else{
                            mTextTwoDataZero.setText(getString(R.string.can_not_connect_to_service));
                        }
                        mTextTwoDataZero.setOnClickListener(new View.OnClickListener() {
                            @Override
                            public void onClick(View v) {
                                getLoaderManager().restartLoader(CUPONES, null, MainFragment.this);
                                mListTwoDataZero.setVisibility(View.GONE);
                                mTextTwoDataZero.setClickable(false);
                                mProgressTwo.setVisibility(View.VISIBLE);
                            }
                        });
                    } else if (data.getCount()<=0){
                        mListTwo.setVisibility(View.GONE);
                        mListTwoDataZero.setVisibility(View.VISIBLE);
                        mTextTwoDataZero.setText(getString(R.string.no_benefits_taken_from_service));
                        mTextTwoDataZero.setClickable(false);
                    }
                    break;
                case EVENTOS:
                    mListThreeAdapter.swapCursor(data);
                    mProgressThree.setVisibility(View.GONE);

                    if (data!=null && data.getCount()>0){
                        mListThree.setVisibility(View.VISIBLE);
                        mListThreeDataZero.setVisibility(View.GONE);
                    } else if (data == null) {
                        mListThree.setVisibility(View.GONE);
                        mListThreeDataZero.setVisibility(View.VISIBLE);
                        mTextThreeDataZero.setClickable(true);
                        if (!isNetworkAvailable(getActivity())){
                            mTextThreeDataZero.setText(getString(R.string.have_no_internet));
                        }else{
                            mTextThreeDataZero.setText(getString(R.string.can_not_connect_to_service));
                        }
                        mTextThreeDataZero.setOnClickListener(new View.OnClickListener() {
                            @Override
                            public void onClick(View v) {
                                getLoaderManager().restartLoader(EVENTOS, null, MainFragment.this);
                                mListThreeDataZero.setVisibility(View.GONE);
                                mTextThreeDataZero.setClickable(false);
                                mProgressThree.setVisibility(View.VISIBLE);
                            }
                        });
                    } else if (data.getCount()<=0) {
                        mListThree.setVisibility(View.GONE);
                        mListThreeDataZero.setVisibility(View.VISIBLE);
                        mTextThreeDataZero.setText(getString(R.string.no_events_taken_from_service));
                        mTextThreeDataZero.setClickable(false);
                    }
                    break;
                case ARTICULOS:
                    mListFourAdapter.swapCursor(data);
                    mProgressFour.setVisibility(View.GONE);

                    if (data!=null && data.getCount()>0){
                        mListFour.setVisibility(View.VISIBLE);
                        mListFourDataZero.setVisibility(View.GONE);
                    } else if (data == null) {
                        mListFour.setVisibility(View.GONE);
                        mListFourDataZero.setVisibility(View.VISIBLE);
                        mTextFourDataZero.setClickable(true);
                        if (!isNetworkAvailable(getActivity())){
                            mTextFourDataZero.setText(getString(R.string.have_no_internet));
                        }else{
                            mTextFourDataZero.setText(getString(R.string.can_not_connect_to_service));
                        }
                        mTextFourDataZero.setOnClickListener(new View.OnClickListener() {
                            @Override
                            public void onClick(View v) {
                                getLoaderManager().restartLoader(ARTICULOS, null, MainFragment.this);
                                mListFourDataZero.setVisibility(View.GONE);
                                mTextFourDataZero.setClickable(false);
                                mProgressFour.setVisibility(View.VISIBLE);
                            }
                        });
                    } else if (data.getCount()<=0){
                        mListFour.setVisibility(View.GONE);
                        mListFourDataZero.setVisibility(View.VISIBLE);
                        mTextFourDataZero.setText(getString(R.string.no_articles_taken_from_service));
                        mTextFourDataZero.setClickable(false);
                    }
                    break;
                case ALIADOS:
                    //mListFiveAdapter.swapData(data);
                    mProgressFive.setVisibility(View.GONE);

                    if (data!=null && data.getCount()>0){
                        mListFive.setVisibility(View.VISIBLE);
                        mListFiveDataZero.setVisibility(View.GONE);
                        ((AlliedProfileActivity.RecyclerClickListenerI)mTouch).swapData(data);
                    } else if (data == null) {
                        mListFive.setVisibility(View.GONE);
                        mListFiveDataZero.setVisibility(View.VISIBLE);
                        mTextFiveDataZero.setClickable(true);
                        if (!isNetworkAvailable(getActivity())){
                            mTextFiveDataZero.setText(getString(R.string.have_no_internet));
                        }else{
                            mTextFiveDataZero.setText(getString(R.string.can_not_connect_to_service));
                        }
                        mTextFiveDataZero.setOnClickListener(new View.OnClickListener() {
                            @Override
                            public void onClick(View v) {
                                getLoaderManager().restartLoader(ALIADOS, null, MainFragment.this);
                                mListFiveDataZero.setVisibility(View.GONE);
                                mTextFiveDataZero.setClickable(false);
                                mProgressFive.setVisibility(View.VISIBLE);
                            }
                        });
                    } else if (data.getCount()<=0){
                        mListFive.setVisibility(View.GONE);
                        mListFiveDataZero.setVisibility(View.VISIBLE);
                        mTextFiveDataZero.setText(getString(R.string.no_allieds_taken_from_service));
                        mTextFiveDataZero.setClickable(false);
                    }
                    break;
            }
       // }
    }

    @Override
    public void onLoaderReset(Loader<Cursor> listLoader) {

    }
}
