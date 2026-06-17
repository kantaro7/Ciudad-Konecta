package com.aragmedia.apps.norkut.app.adapter;

import com.aragmedia.apps.norkut.data.Beneficio;

import java.util.List;

/**
 * Created by Rafael on 23/11/2014.
 */
public interface BaseGetData {
    public List<Beneficio> getData();
    public void genericNotifyChange();
}
