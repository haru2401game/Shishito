using UnityEngine;

public class ModeSelectSceneManager : SceneManagerBase
{
    private static ModeSelectSceneManager m_instance;
    public static ModeSelectSceneManager Instance => m_instance;


    public enum SelectMode
    {
        Local,
        AI,
        BackToTitle
    }


    [Header("UI")]
    [SerializeField]
    private ModeSelectUI m_ui;


    private SelectMode m_currentMode;

    // 「タイトルに戻る」を選択する直前のモード
    private SelectMode m_previousMode;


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

        // 最初はローカルを選択
        m_previousMode = SelectMode.Local;

        ChangeMode(SelectMode.Local);

        if (FadeManager.Instance != null)
        {
            FadeManager.Instance.FadeIn();
        }
    }


    private void Update()
    {
        // A / 左キー → ローカル
        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SelectLocalMode();
        }


        // D / 右キー → AI
        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            SelectAIMode();
        }


        // W / 上キー → タイトルに戻る
        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            SelectBackToTitle();
        }


        // S / 下キー → 元のモードに戻る
        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
        {
            ReturnToPreviousMode();
        }


        // Space / Enter → 決定
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            ConfirmMode();
        }
    }


    private void SelectLocalMode()
    {
        // 背景アニメーション中は入力を無視
        if (m_ui != null &&
            m_ui.IsBackgroundAnimating())
        {
            return;
        }


        // 「タイトルに戻る」選択中は入力を無視
        if (m_currentMode == SelectMode.BackToTitle)
        {
            return;
        }


        // すでにローカルなら何もしない
        if (m_currentMode == SelectMode.Local)
        {
            return;
        }


        ChangeMode(SelectMode.Local);
    }


    private void SelectAIMode()
    {
        // 背景アニメーション中は入力を無視
        if (m_ui != null &&
            m_ui.IsBackgroundAnimating())
        {
            return;
        }


        // 「タイトルに戻る」選択中は入力を無視
        if (m_currentMode == SelectMode.BackToTitle)
        {
            return;
        }


        // すでにAIなら何もしない
        if (m_currentMode == SelectMode.AI)
        {
            return;
        }


        ChangeMode(SelectMode.AI);
    }


    private void SelectBackToTitle()
    {
        // すでに戻るを選択している場合は何もしない
        if (m_currentMode == SelectMode.BackToTitle)
        {
            return;
        }


        // 現在のモードを記憶
        m_previousMode = m_currentMode;


        ChangeMode(
            SelectMode.BackToTitle);
    }


    private void ReturnToPreviousMode()
    {
        // 「タイトルに戻る」選択中のみ戻す
        if (m_currentMode != SelectMode.BackToTitle)
        {
            return;
        }


        // 背景をスライドさせずに元のモードへ戻る
        ChangeMode(
            m_previousMode,
            false);
    }


    public void ChangeMode(
        SelectMode mode,
        bool slideBackground = true)
    {
        m_currentMode = mode;


        if (m_ui != null)
        {
            m_ui.UpdateMode(
                m_currentMode,
                slideBackground);
        }
    }


    public void ConfirmMode()
    {
        switch (m_currentMode)
        {
            case SelectMode.Local:
                SelectLocal();
                break;


            case SelectMode.AI:
                SelectAI();
                break;


            case SelectMode.BackToTitle:
                BackToTitle();
                break;
        }
    }


    private void SelectLocal()
    {
        GameDataManager.Instance.CurrentGameMode =
            GameMode.VSPlayer;


        StartCharacterSelect();
    }


    private void SelectAI()
    {
        GameDataManager.Instance.CurrentGameMode =
            GameMode.VSCPU;


        StartCharacterSelect();
    }


    private void StartCharacterSelect()
    {
        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance.ChangeScene(
                "CharacterSelectScene");

            return;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "CharacterSelectScene");
        });
    }


    private void BackToTitle()
    {
        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance.ChangeScene(
                "TitleScene");

            return;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "TitleScene");
        });
    }
}