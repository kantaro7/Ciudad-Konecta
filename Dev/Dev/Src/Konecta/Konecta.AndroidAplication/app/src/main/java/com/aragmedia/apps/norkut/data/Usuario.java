package com.aragmedia.apps.norkut.data;

import android.content.Context;
import android.content.SharedPreferences;

import com.aragmedia.apps.norkut.app.App;
import com.google.gson.annotations.SerializedName;

/**
 * Created by RafaelAgustin on 13-10-2014.
 */
public class Usuario {

    public static final String CODE = "Codigo";
    public static final String NAME = "NombreUsuario";
    public static final String LAST_NAME = "Apellidos";
    public static final String USER_NAME = "Alias";
    public static final String ACTIVE = "Activo";
    public static final String ROLE = "Roles";
    public static final String ID_NUMBER = "NumeroDocumento";
    public static final String EMAIL = "Correo";
    public static final String PHONE = "Telefono";

    private static Usuario sDefault = null;

    @SerializedName(value = CODE)
    private Long Codigo;

    @SerializedName(value = NAME)
    private String Nombre;

    @SerializedName(value = LAST_NAME)
    private String Apellido;

    @SerializedName(value = USER_NAME)
    private String UserName;

    @SerializedName(value = ID_NUMBER)
    private String NumeroDocumento;

    @SerializedName("MiImagen")
    private ImgData mPhoto;

    @SerializedName(value = EMAIL)
    private String mCorreo;

    @SerializedName(value = PHONE)
    private String mPhone;
/*
    @SerializedName(ACTIVE)
    private Boolean Activo;
*/

    public Usuario() {
    }

    public void toSharedPreferences(SharedPreferences preferences) {
        SharedPreferences.Editor editor = preferences.edit();
        editor.putLong(CODE, Codigo);
        editor.putString(NAME, Nombre);
        editor.putString(LAST_NAME, Apellido);
        editor.putString(USER_NAME, UserName);
        editor.putString(ID_NUMBER, NumeroDocumento);
        editor.putString(EMAIL, mCorreo);
        editor.putString(PHONE, mPhone);
        if(mPhoto!= null && mPhoto.getUrl()!= null)
            editor.putString("photoUrl",mPhoto.mUrl);
        editor.commit();
    }

    public static Usuario getUserFromSharedPreferences(SharedPreferences preferences) {
        if (preferences.getString(USER_NAME, null) == null)
            return null;
        final Usuario user = new Usuario();
        user.UserName = preferences.getString(USER_NAME, null);
        user.Nombre = preferences.getString(NAME, null);
        user.Apellido = preferences.getString(LAST_NAME, null);
        user.Codigo = preferences.getLong(CODE, 0);
        user.NumeroDocumento = preferences.getString(ID_NUMBER, null);
        user.mPhoto = new ImgData();
        user.mPhoto.mUrl = preferences.getString("photoUrl",null);
        user.mCorreo = preferences.getString(EMAIL, null);
        user.mPhone = preferences.getString(PHONE, null);
        return user;
    }


    public static void deleteUserFromSharedPreferences(SharedPreferences preferences){
        SharedPreferences.Editor editor = preferences.edit();
        editor.putString(USER_NAME,null);
        editor.commit();
    }

    public static void deleteUserFromDefault(){
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("USER_DATA", Context.MODE_PRIVATE);
        deleteUserFromSharedPreferences(preferences);
        sDefault = null;
    }


    public static Usuario getUserFromDefault() {
        if (sDefault != null)
            return sDefault;
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("USER_DATA", Context.MODE_PRIVATE);
        return sDefault = getUserFromSharedPreferences(preferences);
    }

    public static Usuario getUserFromDefaultUsing(Context context){
        final SharedPreferences preferences = context.getSharedPreferences("USER_DATA", Context.MODE_PRIVATE);
        return getUserFromSharedPreferences(preferences);
    }

    public static void saveUserInDefault(Usuario user) {
        final SharedPreferences preferences = App.getInstance().getSharedPreferences("USER_DATA", Context.MODE_PRIVATE);
        user.toSharedPreferences(preferences);
    }

    public String getDecoredName(){
        String mNombre = "";
        String mApellido = "";
        if (Nombre.length() > 1){
            mNombre = Nombre.substring(0, 1).toUpperCase() + Nombre.substring(1).toLowerCase();
        }
        if (Apellido.length() > 1){
            mApellido = Apellido.substring(0, 1).toUpperCase() + Apellido.substring(1).toLowerCase();
        }
        return mNombre + " " + mApellido;
    }
    public Long getCodigo() {
        return Codigo;
    }

    public String getName() {
        return Nombre;
    }

    public String getLastName() {
        return Apellido;
    }

    public String getUserName() {
        return UserName;
    }

    public String getNumeroDocumento() { return NumeroDocumento; }

    public String getCorreo() {
        return mCorreo;
    }

    public String getTelefono(){
        return mPhone;
    }

    public static class ImgData{

        @SerializedName("URL")
        private String mUrl;

        public String getUrl() {
            return mUrl;
        }

        public void setUrl(String url) {
            this.mUrl = url;
        }
    }


    public ImgData getPhoto() {
        return mPhoto;
    }

    public void setPhoto(ImgData photo) {
        this.mPhoto = photo;
    }
}


