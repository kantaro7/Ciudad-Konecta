package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

import java.util.List;

/**
 * Created by 1 on 14-10-2014.
 */
public class Estados extends CodigoDescripcion {

    @SerializedName(value = "Ciudades")
    private List<Ciudad> mCiudades;

    public List<Ciudad> getCiudades() {
        return mCiudades;
    }

    public void setCiudades(List<Ciudad> ciudades) {
        mCiudades = ciudades;
    }
}
