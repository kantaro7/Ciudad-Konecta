package com.aragmedia.apps.norkut.data;

/**
 * Created by Ervin.LaRosa on 23-10-2015. to ciudadKonecta-Norkut
 */
public class Tarjeta {
    private String Tipo;
    private String Numero;
    private String Titular;
    private String Expiracion;

    public Tarjeta(String tipo, String numero, String titular, String expiracion) {
        Tipo = tipo;
        Numero = numero;
        Titular = titular;
        Expiracion = expiracion;
    }

    public String getTipo() {
        return Tipo;
    }

    public void setTipo(String tipo) {
        Tipo = tipo;
    }

    public String getNumero() {
        return Numero;
    }

    public void setNumero(String numero) {
        Numero = numero;
    }

    public String getTitular() {
        return Titular;
    }

    public void setTitular(String titular) {
        Titular = titular;
    }

    public String getExpiracion() {
        return Expiracion;
    }

    public void setExpiracion(String expiracion) {
        Expiracion = expiracion;
    }
}
