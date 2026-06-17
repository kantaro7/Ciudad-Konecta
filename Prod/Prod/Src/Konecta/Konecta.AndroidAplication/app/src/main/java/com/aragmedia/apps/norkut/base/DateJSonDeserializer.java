package com.aragmedia.apps.norkut.base;

import android.util.Log;

import com.google.gson.JsonDeserializationContext;
import com.google.gson.JsonDeserializer;
import com.google.gson.JsonElement;
import com.google.gson.JsonParseException;

import java.lang.reflect.Type;
import java.util.Date;

/**
 * Created by 1 on 04-11-2014.
 */
public class DateJSonDeserializer implements JsonDeserializer<Date> {
    @Override
    public Date deserialize(JsonElement json, Type typeOfT, JsonDeserializationContext context) throws JsonParseException {
        String date = json.getAsString();

/*        Log.i(DateJSonDeserializer.class.toString(),"date str = " + date);

        date = date.replace("/Date(", "").replace(")/", "");

        int plusIndex = date.lastIndexOf("+");
        int minusIndex = date.lastIndexOf("-");
        int index = Math.max(plusIndex, minusIndex);

        Log.i(DateJSonDeserializer.class.toString(),"plusIndex = " + plusIndex + ", minusIndex = " + minusIndex + ", index = " + index);

        date = date.substring(0, index - 1);
*/
        long timestamp = 0;
        if(date != null && date.length()>0)
            timestamp = Long.valueOf(date);

        return new Date(timestamp);
    }
}
