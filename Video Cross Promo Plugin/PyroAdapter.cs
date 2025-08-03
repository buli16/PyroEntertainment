using Pyro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PyroAdapter : MonoBehaviour
{
    public static PyroAdapter Instance;

    private IEnumerator Start()
    {
        yield return CrossPromoManager.Instance.LoadPyro();
        Instance = this;

        SubscribeCallbacks();
    }

    public void ShowAd(UnityAction onClose = null)
    {
        if (IsAdsReady())
        {
            CrossPromoManager.Instance.Show(onClose);
        }
        else
        {
            CrossPromoNotReadyCallback();
        }
    }

    public void AddReward()
    {
        Debug.Log("Reward");
    }

    public bool IsAdsReady() => CrossPromoManager.Instance.IsReady;
    #region Callbacks
    string PyroDebugText = "<color=aqua><b>Pyro</b></color>: ";
    private void SubscribeCallbacks()
    {
        CrossPromoManager.Instance.NoFillCallback += NoFillCallBack;
        CrossPromoManager.Instance.OnPlayErrorCallback += OnPlayErrorCallback;
        CrossPromoManager.Instance.AdCloseCallback += AdCloseCallBack;
    }
    private void NoFillCallBack()
    {
        Debug.Log(PyroDebugText + "plugin did not provide any ad because of video weight settings");
    }
    private void OnPlayErrorCallback(string error)
    {
        Debug.Log(PyroDebugText + "there is an error when trying to play the selected video");
    }
    private void AdCloseCallBack()
    {
        Debug.Log(PyroDebugText + "ad video closed");
    }
    private void CrossPromoNotReadyCallback()
    {
        Debug.Log(PyroDebugText + "plugin is not ready");
    }
    #endregion
}