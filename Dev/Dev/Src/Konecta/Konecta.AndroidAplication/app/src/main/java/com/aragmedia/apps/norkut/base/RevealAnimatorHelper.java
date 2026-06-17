package com.aragmedia.apps.norkut.base;

import android.animation.Animator;
import android.os.Build;
import android.view.View;
import android.view.ViewAnimationUtils;
import android.view.animation.AccelerateDecelerateInterpolator;

import io.codetail.animation.SupportAnimator;

/**
 * Created by Ervin.LaRosa on 20-05-2016. to CiudadKonecta-Norkut
 */
public class RevealAnimatorHelper {
    private View mRevealView;
    private final int ANITAMTION_TIME = 400;
    public RevealAnimatorHelper(View RevealView){
        mRevealView = RevealView;
    }
    public void RunAnimation(final boolean isToOpen){
        int cx = (mRevealView.getLeft());
        int cy = (mRevealView.getTop());
        int radius = Math.max(mRevealView.getWidth(), mRevealView.getHeight());
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.LOLLIPOP) {
            SupportAnimator supAnimator = io.codetail.animation.ViewAnimationUtils.createCircularReveal(mRevealView, cx, cy, 0, radius);
            supAnimator.setInterpolator(new AccelerateDecelerateInterpolator());
            supAnimator.setDuration(ANITAMTION_TIME);
            SupportAnimator supAnimator_reverse = supAnimator.reverse();
            if (isToOpen) {
                mRevealView.setVisibility(View.VISIBLE);
                supAnimator.start();
            } else {
                supAnimator_reverse.addListener(new SupportAnimator.AnimatorListener() {

                    @Override
                    public void onAnimationStart() {

                    }

                    @Override
                    public void onAnimationEnd() {
                        mRevealView.setVisibility((View.GONE));
                    }

                    @Override
                    public void onAnimationCancel() {

                    }

                    @Override
                    public void onAnimationRepeat() {

                    }
                });
                supAnimator_reverse.start();
            }
        }else{
            android.animation.Animator animator;
            if (isToOpen) {
                animator = ViewAnimationUtils.createCircularReveal(mRevealView, cx, cy, 0, radius);
                mRevealView.setVisibility(View.VISIBLE);
                animator.start();
            } else {
                animator = ViewAnimationUtils.createCircularReveal(mRevealView, cx, cy, radius, 0);
                animator.addListener(new Animator.AnimatorListener() {
                    @Override
                    public void onAnimationStart(Animator animation) {

                    }

                    @Override
                    public void onAnimationEnd(Animator animation) {
                        mRevealView.setVisibility((View.GONE));
                    }

                    @Override
                    public void onAnimationCancel(Animator animation) {

                    }

                    @Override
                    public void onAnimationRepeat(Animator animation) {

                    }
                });
                animator.start();
            }
        }
    }
}
