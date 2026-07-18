using UnityEngine;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField]
    private GameObject m_fadeCanvasPrefab;


    private void Awake()
    {
        // SceneChangeManager生成
        _ = SceneChangeManager.Instance;

        // FadeManager生成
        FadeManager fadeManager = FadeManager.Instance;

        // Fade用Canvas登録
        fadeManager.Initialize(m_fadeCanvasPrefab);

        // FadeIn開始
        FadeManager.Instance.FadeIn();
    }
}