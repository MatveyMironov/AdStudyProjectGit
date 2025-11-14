using UnityEngine;
using UnityEngine.Advertisements;

public class BannerAdsLoaderMB : AAdsLoaderMB
{
    [SerializeField] private BannerPosition bannerPosition;

    protected override void Awake()
    {
        base.Awake();

        Advertisement.Banner.SetPosition(bannerPosition);
    }

    public void LoadBannerAd()
    {
        BannerLoadOptions options = new()
        {
            loadCallback = OnBannerLoaded,
            errorCallback = OnBannerLoadFailed
        };

        Advertisement.Banner.Load(AdUnitId, options);
    }

    public void ShowBannerAd()
    {
        BannerOptions options = new()
        {
            showCallback = OnBannerShown,
            clickCallback = OnBannerClicked,
            hideCallback = OnBannerHidden
        };

        Advertisement.Banner.Show(AdUnitId, options);
    }

    public void HideBannerAd()
    {
        Advertisement.Banner.Hide();
    }

    #region Banner Load Callbacks
    private void OnBannerLoaded()
    {
        Debug.Log("Banner loaded.");
    }

    private void OnBannerLoadFailed(string message)
    {
        Debug.Log($"Banner load failed - {message}.");
    }
    #endregion

    #region Banner Show Callbacks
    private void OnBannerShown()
    {
        Debug.Log("Banner loaded.");
    }

    private void OnBannerClicked()
    {
        Debug.Log("Banner clicked.");
    }

    private void OnBannerHidden()
    {
        Debug.Log("Banner hidden.");
    }
    #endregion
}
