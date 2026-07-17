using UnityEngine;

public class FadeManager : MonoBehaviour
{
    private static FadeManager m_instance;

    public static FadeManager Instance
    {
        get
        {
            if (m_instance == null)
            {
                GameObject obj = new GameObject("FadeManager");
                m_instance = obj.AddComponent<FadeManager>();

                DontDestroyOnLoad(obj);
            }

            return m_instance;
        }
    }


    // Fade用Canvas Prefab
    [SerializeField]
    private GameObject m_fadeCanvasPrefab;


    private void Awake()
    {
        // 重複防止
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void Initialize(GameObject fadeCanvasPrefab)
    {
        m_fadeCanvasPrefab = fadeCanvasPrefab;
    }


    /// <summary>
    /// FadeCanvas生成
    /// </summary>
    private FadeImage CreateFadeCanvas()
    {
        if (m_fadeCanvasPrefab == null)
        {
            Debug.LogError("FadeCanvasPrefabが設定されていません");
            return null;
        }

        GameObject canvas = Instantiate(m_fadeCanvasPrefab);

        FadeImage fadeImage = canvas.GetComponentInChildren<FadeImage>();

        if (fadeImage == null)
        {
            Debug.LogError("FadeImageがCanvas内に存在しません");
            Destroy(canvas);
            return null;
        }

        return fadeImage;
    }


    /// <summary>
    /// FadeIn実行
    /// </summary>
    public void FadeIn()
    {
        FadeImage fadeImage = CreateFadeCanvas();

        if (fadeImage != null)
        {
            fadeImage.FadeIn();
        }
    }


    /// <summary>
    /// FadeOut実行
    /// </summary>
    public void FadeOut()
    {
        FadeImage fadeImage = CreateFadeCanvas();

        if (fadeImage != null)
        {
            fadeImage.FadeOut();
        }
    }
}