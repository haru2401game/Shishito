using UnityEngine;

public class ModeSelectSceneManager : SceneManagerBase
{
    private static ModeSelectSceneManager m_instance;
    public static ModeSelectSceneManager Instance => m_instance;

    public enum SelectMode
    {
        Local,
        Online,
        AI
    }

    [Header("UI")]
    [SerializeField]
    private ModeSelectUI m_ui;

    [Header("モバイル")]
    [SerializeField]
    private GameObject m_localDisableImage;
    [SerializeField]
    private GameObject m_onlineDisableImage;

    private SelectMode m_currentMode;

    protected override void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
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

        Cursor.visible = false;

        bool mobile = Application.isMobilePlatform;

        if (m_localDisableImage != null)
        {
            m_localDisableImage.SetActive(mobile);
        }

#if UNITY_WEBGL
        if (m_onlineDisableImage != null)
        {
            m_onlineDisableImage.SetActive(true);
        }
#else
if (m_onlineDisableImage != null)
{
    m_onlineDisableImage.SetActive(mobile);
}
#endif

        // モバイルはAIを初期選択、PCはローカルを初期選択
        ChangeMode(
            mobile
                ? SelectMode.AI
                : SelectMode.Local);

        FadeManager.Instance.FadeIn();
    }

    private void Update()
    {
        if (Application.isMobilePlatform)
            return;

        if (Input.GetKeyDown(KeyCode.W))
        {
            ChangeMode(SelectMode.Local);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            ChangeMode(SelectMode.AI);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            ChangeMode(SelectMode.Online);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ConfirmMode();
        }
    }

    public void ChangeMode(SelectMode mode)
    {
        m_currentMode = mode;

        m_ui.UpdateMode(m_currentMode);
    }

    public void ConfirmMode()
    {
        if (!CanSelectMode(m_currentMode))
        {
            return;
        }


        GameDataManager.Instance.CurrentGameMode =
            ConvertGameMode(m_currentMode);

        if (m_currentMode != SelectMode.Online)
        {
            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance.ChangeScene(
                    "CharacterSelectScene");
            });
        }
        else
        {
            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance.ChangeScene(
                    "OnlineMenuScene");
            });
        }
    }

    private GameMode ConvertGameMode(
        SelectMode mode)
    {
        return mode switch
        {
            SelectMode.Local => GameMode.VSPlayer,
            SelectMode.AI => GameMode.VSCPU,
            SelectMode.Online => GameMode.Online,
            _ => GameMode.VSPlayer
        };
    }

    private bool CanSelectMode(SelectMode mode)
    {
        // モバイルではAIのみ
        if (Application.isMobilePlatform)
        {
            return mode == SelectMode.AI;
        }

#if UNITY_WEBGL
        // WebGLではOnline不可
        if (mode == SelectMode.Online)
        {
            return false;
        }
#endif

        return true;
    }
}