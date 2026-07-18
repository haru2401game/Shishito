using UnityEngine;
using System;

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


    // フェード中フラグ
    private bool m_isFading;

    public bool IsFading => m_isFading;


    private void Awake()
    {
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

        if (fadeImage == null)
            return;


        m_isFading = true;

        fadeImage.FadeIn(() =>
        {
            m_isFading = false;
        });
    }


    /// <summary>
    /// FadeOut実行
    /// </summary>
    public void FadeOut(Action onComplete = null)
    {
        FadeImage fadeImage = CreateFadeCanvas();

        if (fadeImage == null)
            return;


        m_isFading = true;

        fadeImage.FadeOut(() =>
        {
            m_isFading = false;

            onComplete?.Invoke();
        });
    }
}