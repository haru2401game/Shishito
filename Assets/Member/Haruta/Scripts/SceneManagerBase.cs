using UnityEngine;

public class SceneManagerBase : MonoBehaviour
{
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
}