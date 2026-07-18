using UnityEngine;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField]
    private GameObject m_fadeCanvasPrefab;


    private bool m_isChangingScene;


    private void Awake()
    {
        // Manager生成
        _ = SceneChangeManager.Instance;

        FadeManager fadeManager = FadeManager.Instance;

        // Fade登録
        fadeManager.Initialize(m_fadeCanvasPrefab);

        // 開始時FadeIn
        FadeManager.Instance.FadeIn();
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !m_isChangingScene)
        {
            m_isChangingScene = true;

            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance.ChangeScene(
                    "CharacterSelectScene"
                );
            });
        }
    }
}