using UnityEngine;

public class AdsManagerMB : MonoBehaviour
{
    [SerializeField] private AdsInitializerMB adsInitializer;
    [SerializeField] private InterstitialAdsLoaderMB interstitialAdsLoader;
    [SerializeField] private BannerAdsLoaderMB bannerAdsLoader;

    public static AdsManagerMB Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        interstitialAdsLoader.LoadInterstitialAd();
        bannerAdsLoader.LoadBannerAd();
    }
}
