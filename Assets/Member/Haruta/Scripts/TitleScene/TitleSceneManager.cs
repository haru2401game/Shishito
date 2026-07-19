using UnityEngine;

public class TitleSceneManager : SceneManagerBase
{
    private bool m_isChangingScene;

    private static TitleSceneManager m_instance;

    public static TitleSceneManager Instance => m_instance;

    protected override void Awake()
    {
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;

        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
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