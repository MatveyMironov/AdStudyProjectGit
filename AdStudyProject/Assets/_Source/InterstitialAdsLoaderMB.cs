using UnityEngine;
using UnityEngine.Advertisements;

public class InterstitialAdsLoaderMB : AAdsLoaderMB, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public void LoadInterstitialAd()
    {
        Advertisement.Load(AdUnitId, this);
    }

    public void ShowInterstitialAd()
    {
        Advertisement.Show(AdUnitId, this);
        LoadInterstitialAd();
    }

    #region Load Ad Callbacks
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log($"Ad loaded. Placement Id: {placementId}");
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Failed to load ad: {error} - {message}. Placement Id: {placementId}");
    }
    #endregion

    #region Show Ad Callbacks
    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {

    }

    public void OnUnityAdsShowStart(string placementId)
    {

    }

    public void OnUnityAdsShowClick(string placementId)
    {

    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId == AdUnitId && showCompletionState.Equals(UnityAdsCompletionState.COMPLETED))
        {
            Debug.Log("Ad fully watched.");
        }
    }
    #endregion
}
