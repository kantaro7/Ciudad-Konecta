package com.aragmedia.apps.norkut.app.social;

import android.app.Activity;
import android.content.Context;
import android.net.Uri;
import android.widget.Toast;

import com.facebook.share.model.ShareLinkContent;
import com.facebook.share.widget.ShareDialog;

/**
 * Created by Ervin.LaRosa on 03-07-2015.
 */
public class ShareSocialHelper {
    private Activity mActivity;

    public ShareSocialHelper(Activity _context) {
        this.mActivity = _context;
    }

    public void ShareWithFaceBook(String title, String Description, Uri imgURL) {
        Toast.makeText(mActivity, "Compartiendo por: Facebook", Toast.LENGTH_LONG).show();
        if (ShareDialog.canShow(ShareLinkContent.class)) {
            ShareLinkContent linkContent = new ShareLinkContent.Builder()
                    .setContentTitle(title)
                    .setContentDescription(Description)
                    .setContentUrl(Uri.parse("www.CiudadKonecta.com"))
                    .setImageUrl(imgURL)
                    .build();
            ShareDialog.show(mActivity, linkContent);
        }
    }
}
