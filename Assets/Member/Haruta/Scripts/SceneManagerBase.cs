using UnityEngine;
using System.Runtime.InteropServices;

public class SceneManagerBase : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int IsMobileBrowser();
#endif

    [SerializeField]
    private GameObject m_fadeCanvasPrefab;

    protected virtual void Awake()
    {
        _ = SceneChangeManager.Instance;

        FadeManager fadeManager = FadeManager.Instance;
        fadeManager.Initialize(m_fadeCanvasPrefab);
    }

    protected virtual void Start()
    {
        FadeManager.Instance.FadeIn();
    }

    public static bool IsMobile()
    {
#if UNITY_EDITOR
        return false;

#elif UNITY_ANDROID || UNITY_IOS
    return true;

#elif UNITY_WEBGL

#if UNITY_EDITOR
    return false;
#else
    return IsMobileBrowser() == 1;
#endif

#else
    return false;
#endif
    }

    protected bool IsTouch()
    {
        return Input.touchCount > 0 &&
               Input.GetTouch(0).phase == TouchPhase.Began;
    }
}