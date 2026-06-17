package com.aragmedia.apps.norkut.app.content;

import android.annotation.SuppressLint;
import android.content.ContentProvider;
import android.content.ContentValues;
import android.content.Context;
import android.content.SharedPreferences;
import android.content.UriMatcher;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.util.Log;

import com.aragmedia.apps.norkut.app.api.ServerApiUrl;
import com.aragmedia.apps.norkut.app.api.ServiceApi;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.aragmedia.apps.norkut.data.Beneficio;
import com.aragmedia.apps.norkut.data.Favorito;
import com.aragmedia.apps.norkut.data.PerfilAliado;
import com.aragmedia.apps.norkut.data.RequestActividadKonexiones;
import com.aragmedia.apps.norkut.data.RequestBeneficiosKonectado;
import com.aragmedia.apps.norkut.data.RequestFavoritesKonectado;
import com.aragmedia.apps.norkut.data.RequestObtenerAliados;
import com.aragmedia.apps.norkut.data.RequestObtenerListaServicios;
import com.aragmedia.apps.norkut.data.ResponseBeneficioKonectado;
import com.aragmedia.apps.norkut.data.ResponseBeneficiosFavoritosKonectado;
import com.aragmedia.apps.norkut.data.ResponseFavoritesKonectado;
import com.aragmedia.apps.norkut.data.ResponseNewBenefits;
import com.aragmedia.apps.norkut.data.TipoServicio;
import com.aragmedia.apps.norkut.data.Usuario;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.concurrent.TimeUnit;

import retrofit.RestAdapter;
import retrofit.converter.GsonConverter;


public class NetworkProvider extends ContentProvider implements Contract{

    private static final UriMatcher URI_MATCHER = new UriMatcher(UriMatcher.NO_MATCH);

    private static final int BENEFITS_CODE = 0;
    private static final int FAVORITES_CODE = 1;
    private static final int FRIENDS_ACTIVITIES_CODE = 2;
    private static final int PROFILE_EVENTS_CODE = 3;
    private static final int INVALIDATE_CACHE_CODE = 4;
    private static final int GET_NEW_BENEFITS_CODE = 5;
    private static final int GET_ALLIEDS_CODE = 6;
    private static final int GET_SERVICES_CODE = 7;

    static{
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + BENEFITS_PATH,BENEFITS_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + FAVORITES_PATH,FAVORITES_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + FRIENDS_ACTIVITIES_PATH,FRIENDS_ACTIVITIES_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + PROFILE_EVENTS_PATH,PROFILE_EVENTS_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + INVALIDATE_CACHE_PATH,INVALIDATE_CACHE_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + GET_NEW_BENEFITS_PATH, GET_NEW_BENEFITS_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + GET_ALLIEDS_PATH, GET_ALLIEDS_CODE);
        URI_MATCHER.addURI(NET_AUTHORITY,BASE_PATH + "/" + GET_SERVICES_PATH, GET_SERVICES_CODE);
    }

    private ServiceApi mApi;
    private SharedPreferences mMetaData;
    private Usuario mUser;

    @Override
    public boolean onCreate() {
        Gson gson = new GsonBuilder().registerTypeAdapter(Date.class,
                new DateJSonDeserializer()).create();

        mApi = new RestAdapter.Builder()
                .setLogLevel(RestAdapter.LogLevel.FULL)
                .setEndpoint(ServerApiUrl.URL)
                .setConverter(new GsonConverter(gson))
                .build()
                .create(ServiceApi.class);


        mUser = Usuario.getUserFromDefaultUsing(getContext());

        mMetaData = getContext().getSharedPreferences("cache_metadata", Context.MODE_PRIVATE);

        return false;
    }


    @Override
    public int delete(Uri uri, String selection, String[] selectionArgs) {
        final String lastPath = uri.getFragment();

        switch (URI_MATCHER.match(uri)) {
            case BENEFITS_CODE:
                final String benefitKey = BENEFITS_CODE + "#" + lastPath;
                List<Beneficio> benefits;
                try {
                    benefits = CacheHelper.getFromCache(benefitKey, Beneficio.TYPE_TOKEN.getType());
                }catch(Exception e){
                    benefits = null;
                }
                if(benefits == null)
                    return 0;

                Beneficio tmp = new Beneficio();
                tmp.setCodigo(Long.parseLong(selectionArgs[0]));
                benefits.remove(tmp);

                try {
                    CacheHelper.saveToCache(benefits, benefitKey);
                    updateTime(benefitKey);
                }catch(Exception e){}

                break;
            case FAVORITES_CODE:
                invalidateCache("favorite");
                invalidateCache("profile_events");
                invalidateCache(BENEFITS_CODE + "#2");
                getContext().getContentResolver().notifyChange(NET_BENEFIT_COUPONS_URI,null);
                break;
            case PROFILE_EVENTS_CODE:
                invalidateCache("favorite");
                invalidateCache("profile_events");
                invalidateCache(BENEFITS_CODE + "#3");
                getContext().getContentResolver().notifyChange(NET_BENEFIT_EVENTS_URI,null);
                break;
        }

        getContext().getContentResolver().notifyChange(uri,null);
        if(uri.equals(NET_FAVORITES_URI))
            getContext().getContentResolver().notifyChange(Contract.NET_PROFILE_EVENTS_URI,null);

        return 1;
    }

    @Override
    public String getType(Uri uri) {
        // TODO: Implement this to handle requests for the MIME type of the data
        // at the given URI.
        throw new UnsupportedOperationException("Not yet implemented");
    }

    @Override
    public Uri insert(Uri uri, ContentValues values) {
        return null;
    }

    @SuppressWarnings({"unchecked", "InstantiatingObjectToGetClassObject"})
    @Override
    public Cursor query(Uri uri, String[] projection, String selection,
                        String[] selectionArgs, String sortOrder) {

        if(mUser == null){
            mUser = Usuario.getUserFromDefaultUsing(getContext());
            return null;
        }

        final String lastPath = uri.getFragment();
        Cursor result = null;

        try {
            switch (URI_MATCHER.match(uri)) {
                //URI DE BENEFICIOS
                case BENEFITS_CODE:

                    if (lastPath == null)
                        throw new Exception("no uri fragment");
                    final String benefitKey = BENEFITS_CODE + "#" + lastPath;
                    List<Beneficio> benefits;

                    if(projection != null)
                        Log.w("networkprovider",projection[0]);

                    if (needUpdate(benefitKey) &&
                            (projection==null ||
                                    (!projection[0].equals("force") || mMetaData.getLong(benefitKey,-1)==-1))) {

                        ResponseBeneficioKonectado response = mApi
                                .getBeneficiosKonectado(new RequestBeneficiosKonectado(mUser.getCodigo(),
                                        Integer.parseInt(lastPath)));
                        benefits = response.getData();
                        if(benefits == null)
                            throw new Exception("no benefits");

                        CacheHelper.saveToCache(benefits, benefitKey);
                        updateTime(benefitKey);
                    } else {
                        benefits = CacheHelper.getFromCache(benefitKey, Beneficio.TYPE_TOKEN.getType());
                    }
                    result = benefitsToCursor(benefits);
                    if (sortOrder != null){
                        try{
                            long CodCategoria = Long.valueOf(sortOrder);
                            ArrayList<Beneficio> filterList = new ArrayList<>();
                            for (Beneficio x : benefits){
                                if (x.getmCategoria() == CodCategoria)
                                    filterList.add(x);
                            }
                            result = benefitsToCursor(filterList);
                        }catch (NumberFormatException ex){
                            return null;
                        }
                    }else if (selection != null){
                        try{
                            long CodEmpresa = Long.valueOf(selection);
                            ArrayList<Beneficio> filterList = new ArrayList<>();
                            for (Beneficio x : benefits){
                                if (x.getEmpresa().getCodigo() == CodEmpresa)
                                    filterList.add(x);
                            }
                            result = benefitsToCursor(filterList);
                        }catch (NumberFormatException ex){
                            return null;
                        }
                    }
                    Log.i(NetworkProvider.class.toString(),"Code: " + lastPath + " - size: " + ((benefits == null)? 0 : benefits.size()));
                    break;
                //URI DE FAVORITOS
                case FAVORITES_CODE:

                    List<Favorito> favorites;
                    //List<Beneficio> favorites;
                    if(projection != null)
                        Log.w("networkprovider",projection[0]);

                    if(needUpdate("favorite") &&
                        (projection==null ||
                            (!projection[0].equals("force")
                                    || mMetaData.getLong("favorite",-1)==-1))) {


                        ResponseFavoritesKonectado response = mApi
                                .getFavoritosWithCode(new RequestFavoritesKonectado(mUser.getCodigo(),
                                        CONST_FAVORITE_REQUEST_TYPE));
                        favorites = response.getData();
                        if (favorites.size() < 6){
                            favorites.addAll(Favorito.RellenarFavoritos(6 - favorites.size()));
                        }
                    //VIEJO
                     /*ResponseBeneficiosFavoritosKonectado response = mApi
                                .getFavoritosBeneficioKonectado(
                                    new RequestBeneficiosKonectado(mUser.getCodigo(),
                                                CONST_FAVORITE_REQUEST_TYPE));
                        favorites = response.getData();*/

                        CacheHelper.saveToCache(favorites,"favorite");
                        updateTime("favorite");
                    }else{
                        favorites = CacheHelper.getFromCache("favorite",Favorito.TYPE_TOKEN.getType());
                        Log.i("GetCache: ", "Favoritos tomados desde chaché");
                    }

                        result = favoriteToCursor(favorites);
                    //result = benefitsToCursor(favorites);
                    break;
                case FRIENDS_ACTIVITIES_CODE:
                    break;
                case PROFILE_EVENTS_CODE:

                    List<Beneficio> events = null;

                    if(needUpdate("profile_events") &&
                            (projection==null ||
                                    (!projection[0].equals("force")
                                            || mMetaData.getLong("profile_events",-1)==-1))) {

                        ResponseBeneficiosFavoritosKonectado response3 = mApi
                                .getFavoritosBeneficioKonectado(
                                        new RequestBeneficiosKonectado(mUser.getCodigo(),
                                                CONST_PROFILE_EVENTS_REQUEST_TYPE));


                        events = response3.getData();

                        CacheHelper.saveToCache(events,"profile_events");
                        updateTime("profile_events");
                    }else{
                        events = CacheHelper.getFromCache("profile_events",Beneficio.TYPE_TOKEN.getType());
                    }

                    result = benefitsToCursor(events);

                    break;
                case INVALIDATE_CACHE_CODE:
                    break;
                case GET_NEW_BENEFITS_CODE:
                    final int COUPON_CODE = 2;
                    List<Beneficio> oldbenefits;
                    List<Beneficio> newBenefits = null;
                    List<Long> mCodes = null;
                    ResponseNewBenefits codes = mApi.getNewBenefitCode(new RequestActividadKonexiones(mUser.getCodigo(),
                            COUPON_CODE));

                    if (codes.getResult()!=null && codes.isEmpty()) {
                        mCodes = codes.getResult();
                        Log.i("Alarma ", "Codigos Cargados Total: "+mCodes.size());
                    }else {
                        Log.i("Alarma ", "Ningun Codigo Cargado");
                        return null;
                    }
                    Log.i("Alarma ", "Cargando Beneficios");
                    ResponseBeneficioKonectado response = mApi
                            .getBeneficiosKonectado(new RequestBeneficiosKonectado(mUser.getCodigo(),
                                    COUPON_CODE));

                    oldbenefits = response.getData();

                    if(oldbenefits == null) {
                        Log.i("Alarma ", "Ningun Beneficio Cargado");
                        return null;
                    }else {
                        Log.i("Alarma ", "Beneficios totales: "+oldbenefits.size()+ " Guardando en cache");
                        CacheHelper.saveToCache(oldbenefits, BENEFITS_CODE + "#" + COUPON_CODE);
                        updateTime(BENEFITS_CODE + "#" + COUPON_CODE);
                    }
                    newBenefits = new ArrayList<>();

                        for (int i = 0; i < oldbenefits.size(); i++) {
                            for (long x : mCodes) {
                                if (x == oldbenefits.get(i).getCodigo()) {
                                    oldbenefits.get(i).setCantidadDisponible(i);
                                    newBenefits.add(oldbenefits.get(i));
                                    Log.i("Alarma ", "El beneficio Coincide");
                                }
                            }
                        }

                    result = benefitsToCursor(newBenefits);
                    break;
                case GET_ALLIEDS_CODE:
                    ArrayList<PerfilAliado> mAliados;
                        //TODO mosca aqui con el need for update
                    if(needUpdate("allieds") && (projection == null || (!projection[0].equals("force") || mMetaData.getLong("allieds",-1)==-1))) {
                        mAliados = mApi.getAllieds(new RequestObtenerAliados(mUser.getCodigo())).getmListData();
                        if (mAliados == null)
                            throw new Exception("no hay aliados");

                        CacheHelper.saveToCache(mAliados, "aliados");
                        updateTime("allieds");
                    }else{
                        mAliados = CacheHelper.getFromCache("aliados", PerfilAliado.TYPE_TOKEN.getType());
                    }
                    result = alliedsToCursor(mAliados);
                    Log.i(NetworkProvider.class.toString(),"Allies - size: " + ((mAliados == null)? 0 : mAliados.size()));
                    break;
                case GET_SERVICES_CODE:
                    ArrayList<TipoServicio> mServicios;
                    if (needUpdate("services")) {
                        mServicios = mApi.getServicesList(new RequestObtenerListaServicios(Long.parseLong(sortOrder))).getData();
                        if (mServicios == null)
                            throw new Exception("no se trajo servicios del servicio");
                    }else{
                        mServicios = CacheHelper.getFromCache("services", TipoServicio.TYPE_TOKEN.getType());
                        mServicios.add(new TipoServicio(0, "|", 0));
                    }
                    result = TipoServicio.ServicesToCursor(mServicios);
                    Log.i(NetworkProvider.class.toString(),"Services - size: " + ((mServicios == null)? 0 : mServicios.size()));
                    break;
            }
        }catch(Exception e){
            e.printStackTrace();
            return null;
        }

        if(result != null)
            result.setNotificationUri(getContext().getContentResolver(),uri);

        return result;
    }

    @Override
    public int update(Uri uri, ContentValues values, String selection,
                      String[] selectionArgs) {
        switch (URI_MATCHER.match(uri)){
            case INVALIDATE_CACHE_CODE:
                mMetaData.edit().clear().apply();
                break;
        }
        return 0;
    }


    private boolean needUpdate(String key){
        return (TimeUnit.MILLISECONDS.toMinutes(System.currentTimeMillis() - mMetaData.getLong(key,0)) > 10);
    }

    @SuppressLint("CommitPrefEdits")
    private void updateTime(String key){
        SharedPreferences.Editor editor = mMetaData.edit();
        editor.putLong(key,System.currentTimeMillis())
                .commit();
    }

    @SuppressLint("CommitPrefEdits")
    private void invalidateCache(String key){
        SharedPreferences.Editor editor = mMetaData.edit();
        editor.putLong(key,-1)
                .commit();
    }

    private Cursor benefitsToCursor(List<Beneficio> benefits){

        final MatrixCursor cursor = new MatrixCursor(
                new String[]{
                        COLUMN_ID,
                        COLUMN_TYPE,
                        COLUMN_TITLE,
                        COLUMN_DESCRIPTION,
                        COLUMN_ID_COMPANY,
                        COLUMN_AVAILABLE,
                        COLUMN_IMAGE_URL,
                        COLUMN_BEGIN,
                        COLUMN_END,
                        COLUMN_EVENTDAY,
                        COLUMN_CATEGORY,
                        COLUMN_COMPANY,
                        COLUMN_BUY_DISPONIBILITY

                }
        );

        for(Beneficio benefit : benefits)
            cursor.addRow(benefit);

        return cursor;
    }
    private Cursor favoriteToCursor(List<Favorito> favorites){
        final MatrixCursor cursor = new MatrixCursor(
            new String[]{
                    COLUMN_ID,
                    COLUMN_TYPE,
                    COLUMN_TITLE,
                    COLUMN_DESCRIPTION,
                    COLUMN_COMPANY,
                    COLUMN_AVAILABLE,
                    COLUMN_IMAGE_URL,
                    COLUMN_BEGIN,
                    COLUMN_END,
                    COLUMN_EVENTDAY,
                    COLUMN_BUY_DISPONIBILITY
            }
        );
        for (Favorito favorite : favorites)
            cursor.addRow(favorite);
        return cursor;
    }
    private Cursor alliedsToCursor(List<PerfilAliado> allieds){
        final MatrixCursor mcursor = new MatrixCursor(
                new String[]{
                        COLUMN_ID,
                        COLUMN_ID_COMPANY,
                        COLUMN_NAME,
                        COLUMN_DESCRIPTION,
                        COLUMN_ADDRESS,
                        COLUMN_CONTACT,
                        COLUMN_IMAGE_URL,
                        COLUMN_PRIMARY,
                        COLUMN_CATEGORY
                }
        );
        for (PerfilAliado perfil : allieds)
            mcursor.addRow(perfil);
        return mcursor;
    }

   /* public static String ConvertirURL(String pURL){
        if (true)
            return pURL;
        else {
            String[] sURL = pURL.split("/");
            return (pURL != null) ? "http://10.0.2.2:21778/" + sURL[sURL.length - 3] + "/" + sURL[sURL.length - 2] + "/" + sURL[sURL.length - 1] : null;
        }
    }*/

}
