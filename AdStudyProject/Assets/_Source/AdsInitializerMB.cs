using UnityEngine;
using UnityEngine.Advertisements;

public class AdsInitializerMB : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] private string androidGameId;
    [SerializeField] private string iOSGameId;
    [SerializeField] private bool isInTestMode = true;

    private string _gameId;

    private void Awake()
    {
#if UNITY_ANDROID
        _gameId = androidGameId;
#elif UNITY_IOS
        _gameId = iOsGameId;
#elif UNITY_EDITOR
        _gameId = androidGameId;
#endif

        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(_gameId, isInTestMode, this);
        }
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads initialization failed: {error} - {message}");
    }
}
