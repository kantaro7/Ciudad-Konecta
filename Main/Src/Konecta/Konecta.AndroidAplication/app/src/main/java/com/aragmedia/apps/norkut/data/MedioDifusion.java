package com.aragmedia.apps.norkut.data;

import com.google.gson.annotations.SerializedName;

/**
 * Created by 1 on 14-10-2014.
 */
public class MedioDifusion extends CodigoDescripcion {

    @SerializedName(value = "Contenido")
    private Contenido mContenido;

    public Contenido getContenido() {
        return mContenido;
    }

    public void setContenido(Contenido contenido) {
        mContenido = contenido;
    }
}
