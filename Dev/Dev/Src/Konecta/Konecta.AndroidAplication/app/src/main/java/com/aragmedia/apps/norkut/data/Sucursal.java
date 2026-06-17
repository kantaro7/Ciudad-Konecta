package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by Ervin.LaRosa on 02-02-2016. to CiudadKonectaReloaded-Norkut
 */
public class Sucursal {
    /// Corresponde a la coordenada en el eje X
    @SerializedName("Longitud")
    public float Longitud;
    /// Corresponde a la coordenada en el eje Y
    @SerializedName("Latitud")
    public float Latitud;

    public Sucursal(float longitud, float latitud) {
        Longitud = longitud;
        Latitud = latitud;
    }

    public float getLongitud() {
        return Longitud;
    }

    public void setLongitud(float longitud) {
        Longitud = longitud;
    }

    public float getLatitud() {
        return Latitud;
    }

    public void setLatitud(float latitud) {
        Latitud = latitud;
    }
}
