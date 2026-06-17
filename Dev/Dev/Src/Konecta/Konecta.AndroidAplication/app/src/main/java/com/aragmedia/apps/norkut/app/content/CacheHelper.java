package com.aragmedia.apps.norkut.app.content;

import android.os.Environment;
import android.support.annotation.NonNull;

import com.aragmedia.apps.norkut.app.App;
import com.aragmedia.apps.norkut.base.DateJSonDeserializer;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.reflect.TypeToken;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.FileReader;
import java.io.FileWriter;
import java.io.IOError;
import java.io.IOException;
import java.lang.reflect.Type;
import java.util.Date;

/**
 * Created by Rafael on 27/01/2015.
 */
public class CacheHelper {
    static final String fileCodeName = "codes";
    static final Gson GSON = new GsonBuilder()
            //.registerTypeAdapter(Date.class,new DateJSonDeserializer())
            .create();


    public static void saveToCache(@NonNull Object data, @NonNull String name) throws IOException{
        final String jsonObject = GSON.toJson(data);
        final File outputFile = App.getInstance().getFileStreamPath(name + ".cache");
        if(!outputFile.exists())
            outputFile.createNewFile();
        FileWriter writer = new FileWriter(outputFile, false);
        writer.write(jsonObject);
        writer.close();
    }

    public static <T> T getFromCache(@NonNull String name,
                                     @NonNull Type type) throws IOException {
        final File file = App.getInstance().getFileStreamPath(name + ".cache");
        FileReader reader = new FileReader(file);
        try {
            return GSON.fromJson(reader, type);
        }finally {
            reader.close();
        }
    }

    public static void saveCodetoCache(int code) throws IOException{
        final File outputFile = App.getInstance().getFileStreamPath(fileCodeName + ".cache");
        if (!outputFile.exists())
            outputFile.createNewFile();
        FileWriter fileWriter = new FileWriter(outputFile, true);
        fileWriter.write(String.valueOf(code) + ",");
        fileWriter.close();
    }
    public static Boolean checkCodeinCache(int code) throws IOException{
        try {
            final File inputFile = App.getInstance().getFileStreamPath(fileCodeName + ".cache");
            BufferedReader bufferedReader = new BufferedReader(new FileReader(inputFile));
            String line = bufferedReader.readLine();
            for (String x : line.split(",")) {
                if (Integer.parseInt(x)==(code))
                    return false;
            }
            return true;
        }catch (IOException ex){
            saveCodetoCache(code);
            return true;
        }

    }
}
