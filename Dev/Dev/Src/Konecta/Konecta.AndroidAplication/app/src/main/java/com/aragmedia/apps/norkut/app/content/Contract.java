package com.aragmedia.apps.norkut.app.content;

import android.net.Uri;

/**
 * Created by Rafael on 27/01/2015.
 */
public interface Contract {

    public static final int CODIGO_MEDIO_DIFUSION = 5;

    public static final String NET_AUTHORITY = "com.aragmedia.apps.norkut.net.provider";

    public static final String BASE_PATH = "net_api";
    public static final String BENEFITS_PATH = "benefits";
    public static final String FAVORITES_PATH = "favorites";
    public static final String PROFILE_EVENTS_PATH = "profile_events";
    public static final String FRIENDS_ACTIVITIES_PATH = "friends_activities";
    public static final String INVALIDATE_CACHE_PATH = "invalidate_all_cache";
    public static final String GET_NEW_BENEFITS_PATH = "new_benefits";
    public static final String GET_ALLIEDS_PATH = "allieds";
    public static final String GET_SERVICES_PATH = "services";

    public static final Uri NET_CONTENT_URI = Uri.parse("content://" + NET_AUTHORITY + "/" + BASE_PATH);
    public static final Uri NET_BENEFITS_URI = Uri.withAppendedPath(NET_CONTENT_URI, BENEFITS_PATH);
    public static final Uri NET_BENEFIT_PROMOTIONS_URI = Uri.parse(NET_BENEFITS_URI.toString() + "#" + 1);
    public static final Uri NET_BENEFIT_COUPONS_URI = Uri.parse(NET_BENEFITS_URI.toString() + "#" + 2);
    public static final Uri NET_BENEFIT_EVENTS_URI = Uri.parse(NET_BENEFITS_URI.toString() + "#" + 3);
    public static final Uri NET_BENEFIT_PRODUCTS_URI = Uri.parse(NET_BENEFITS_URI.toString() + "#" + 4);
    public static final Uri NET_FAVORITES_URI = Uri.withAppendedPath(NET_CONTENT_URI, FAVORITES_PATH);
    public static final Uri NET_PROFILE_EVENTS_URI = Uri.withAppendedPath(NET_CONTENT_URI, PROFILE_EVENTS_PATH);
    public static final Uri NET_FRIENDS_ACTIVITIES_URI = Uri.withAppendedPath(NET_CONTENT_URI,FRIENDS_ACTIVITIES_PATH);
    public static final Uri INVALIDATE_CACHE = Uri.withAppendedPath(NET_CONTENT_URI,INVALIDATE_CACHE_PATH);
    public static final Uri GET_NEW_BENEFITS_URI = Uri.withAppendedPath(NET_CONTENT_URI, GET_NEW_BENEFITS_PATH);
    public static final Uri GET_ALLIEDS_URI = Uri.withAppendedPath(NET_CONTENT_URI, GET_ALLIEDS_PATH);
    public static final Uri GET_SERVICES_URI = Uri.withAppendedPath(NET_CONTENT_URI, GET_SERVICES_PATH);

    public static final String COLUMN_ID = "_id";
    public static final String COLUMN_TITLE = "title";
    public static final String COLUMN_TYPE = "type";
    public static final String COLUMN_DESCRIPTION = "description";
    public static final String COLUMN_AVAILABLE  = "available";
    public static final String COLUMN_NAME = "name";
    public static final String COLUMN_COMPANY = "company";
    public static final String COLUMN_BEGIN = "begin";
    public static final String COLUMN_END = "end";
    public static final String COLUMN_EVENTDAY = "eventday";
    public static final String COLUMN_DATE = "date";
    public static final String COLUMN_IMAGE_URL = "image_url";
    public static final String COLUMN_URL = "url";
    public static final String COLUMN_BUY_DISPONIBILITY = "buy_disponibility";


    //Columna de Aliados
    public static final String COLUMN_CATEGORY = "category";
    public static final String COLUMN_ID_COMPANY = "id_company";
    public static final String COLUMN_ADDRESS = "address";
    public static final String COLUMN_CONTACT = "contact";
    public static final String COLUMN_PRIMARY = "primary";


    public static final long CONST_SHOW_AVAILABLE_INDICATOR = 7;
    public static final int CONST_FAVORITE_REQUEST_TYPE = 0;
    public static final int CONST_PROFILE_EVENTS_REQUEST_TYPE = 5;
    public static final int CONST_PROFILE_PRODUCTS_REQUEST_TYPE = 9;


}
