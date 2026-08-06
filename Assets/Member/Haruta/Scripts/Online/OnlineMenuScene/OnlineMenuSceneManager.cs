using UnityEngine;

public class OnlineMenuSceneManager : SceneManagerBase
{
    private static OnlineMenuSceneManager m_instance;

    public static OnlineMenuSceneManager Instance =>
        m_instance;


    public enum OnlineMode
    {
        RoomMatch,
        RankMatch
    }


    [Header("UI")]
    [SerializeField]
    private OnlineMenuUI m_ui;


    private OnlineMode m_currentMode;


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


        // 初期選択
        ChangeMode(
            OnlineMode.RoomMatch);


        FadeManager.Instance.FadeIn();
    }


    private void Update()
    {
        if (IsMobile())
            return;


        if (Input.GetKeyDown(KeyCode.A))
        {
            ChangeMode(
                OnlineMode.RoomMatch);
        }


        if (Input.GetKeyDown(KeyCode.D))
        {
            ChangeMode(
                OnlineMode.RankMatch);
        }


        if (Input.GetKeyDown(KeyCode.Space))
        {
            ConfirmMode();
        }
    }



    public void ChangeMode(
        OnlineMode mode)
    {
        m_currentMode = mode;


        m_ui.UpdateMode(
            m_currentMode);
    }



    public void ConfirmMode()
    {
        switch (m_currentMode)
        {
            case OnlineMode.RoomMatch:

                OpenRoomMatch();

                break;


            case OnlineMode.RankMatch:

                OpenRankMatch();

                break;
        }
    }



    private void OpenRoomMatch()
    {
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "RoomMatchScene");
        });
    }



    private void OpenRankMatch()
    {
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "RankMatchScene");
        });
    }
}