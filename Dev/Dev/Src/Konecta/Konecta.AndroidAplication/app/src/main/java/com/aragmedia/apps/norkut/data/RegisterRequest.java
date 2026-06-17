package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Rafael on 01/12/2014.
 */
public class RegisterRequest {

    @SerializedName("correo")
    private String mEmail;

    @SerializedName("contrasenia")
    private String mPassword;

    @SerializedName("fechaNacimiento")
    private String mBirthDate;

    @SerializedName("nombre")
    private String mName;

    @SerializedName("apellido")
    private String mLastName;

    @SerializedName("numerotelefonico")
    private String mPhone;

    @SerializedName("cedula")
    private String mId;



    public String getEmail() {
        return mEmail;
    }

    public void setEmail(String email) {
        this.mEmail = email;
    }

    public String getPassword() {
        return mPassword;
    }

    public void setPassword(String password) {
        this.mPassword = password;
    }

    public String getName() {
        return mName;
    }

    public void setName(String name) {
        this.mName = name;
    }

    public String getLastName() {
        return mLastName;
    }

    public void setLastName(String lastName) {
        this.mLastName = lastName;
    }

    public String getPhone() {
        return mPhone;
    }

    public void setPhone(String phone) {
        this.mPhone = phone;
    }

    public String getId() {
        return mId;
    }

    public void setId(String id) {
        this.mId = id;
    }

    public String getBirthDate() {
        return mBirthDate;
    }

    public void setBirthDate(String date) {
        this.mBirthDate = date;
    }
}
