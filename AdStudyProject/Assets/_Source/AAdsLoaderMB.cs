using UnityEngine;

public abstract class AAdsLoaderMB : MonoBehaviour
{
    [SerializeField] private string androidAdUnitId;
    [SerializeField] private string iOSAdUnitId;

    protected string AdUnitId { get; private set; }

    protected virtual void Awake()
    {
#if UNITY_ANDROID
        AdUnitId = androidAdUnitId;
#elif UNITY_IOS
        AdUnitId = iOSAdUnitId;
#elif UNITY_EDITOR
        AdUnitId = androidAdUnitId;
#endif
    }
}
