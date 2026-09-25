using UnityEngine;

public class ModeSelectSceneManager : SceneManagerBase
{
    private static ModeSelectSceneManager m_instance;

    public static ModeSelectSceneManager Instance =>
        m_instance;


    // =============================
    // Select Mode
    // =============================

    public enum SelectMode
    {
        Local,
        AI,
        BackToTitle
    }


    // =============================
    // UI
    // =============================

    [Header("UI")]
    [SerializeField]
    private ModeSelectUI m_ui;


    // =============================
    // Mobile UI
    // =============================

    [Header("モバイルUI")]
    [Tooltip("モバイル版でローカル対戦の上に表示するImage")]
    [SerializeField]
    private GameObject m_mobileLocalOverlay;


    // =============================
    // Current Mode
    // =============================

    private SelectMode m_currentMode;


    // =============================
    // Previous Mode
    // =============================

    // 「タイトルに戻る」を選択する直前のモード
    private SelectMode m_previousMode;


    // =============================
    // Awake
    // =============================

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


    // =============================
    // Start
    // =============================

    protected override void Start()
    {
        base.Start();

        Cursor.visible = false;


        // =============================
        // 初期状態
        // =============================

        m_previousMode =
            SelectMode.Local;


        // =============================
        // モバイル用Image初期化
        // =============================

        UpdateMobileLocalOverlay();


        // =============================
        // 最初はローカル
        // =============================

        ChangeMode(
            SelectMode.Local);


        // =============================
        // Fade
        // =============================

        if (FadeManager.Instance != null)
        {
            FadeManager.Instance.FadeIn();
        }
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        // =============================
        // A / 左キー
        // ローカル
        // =============================

        if (Input.GetKeyDown(
            KeyCode.A) ||
            Input.GetKeyDown(
            KeyCode.LeftArrow))
        {
            SelectLocalMode();
        }


        // =============================
        // D / 右キー
        // AI
        // =============================

        if (Input.GetKeyDown(
            KeyCode.D) ||
            Input.GetKeyDown(
            KeyCode.RightArrow))
        {
            SelectAIMode();
        }


        // =============================
        // W / 上キー
        // タイトルに戻る
        // =============================

        if (Input.GetKeyDown(
            KeyCode.W) ||
            Input.GetKeyDown(
            KeyCode.UpArrow))
        {
            SelectBackToTitle();
        }


        // =============================
        // S / 下キー
        // 元のモードに戻る
        // =============================

        if (Input.GetKeyDown(
            KeyCode.S) ||
            Input.GetKeyDown(
            KeyCode.DownArrow))
        {
            ReturnToPreviousMode();
        }


        // =============================
        // Space / Enter
        // 決定
        // =============================

        if (Input.GetKeyDown(
            KeyCode.Space) ||
            Input.GetKeyDown(
            KeyCode.Return))
        {
            ConfirmMode();
        }
    }


    // =============================
    // Select Local
    // =============================

    private void SelectLocalMode()
    {
        // =============================
        // 背景アニメーション中
        // =============================

        if (m_ui != null &&
            m_ui.IsBackgroundAnimating())
        {
            return;
        }


        // =============================
        // タイトルに戻る選択中
        // =============================

        if (m_currentMode ==
            SelectMode.BackToTitle)
        {
            return;
        }


        // =============================
        // すでにローカル
        // =============================

        if (m_currentMode ==
            SelectMode.Local)
        {
            return;
        }


        ChangeMode(
            SelectMode.Local);
    }


    // =============================
    // Select AI
    // =============================

    private void SelectAIMode()
    {
        // =============================
        // 背景アニメーション中
        // =============================

        if (m_ui != null &&
            m_ui.IsBackgroundAnimating())
        {
            return;
        }


        // =============================
        // タイトルに戻る選択中
        // =============================

        if (m_currentMode ==
            SelectMode.BackToTitle)
        {
            return;
        }


        // =============================
        // すでにAI
        // =============================

        if (m_currentMode ==
            SelectMode.AI)
        {
            return;
        }


        ChangeMode(
            SelectMode.AI);
    }


    // =============================
    // Select Back
    // =============================

    private void SelectBackToTitle()
    {
        // =============================
        // すでに戻るを選択
        // =============================

        if (m_currentMode ==
            SelectMode.BackToTitle)
        {
            return;
        }


        // =============================
        // 現在のモードを保存
        // =============================

        m_previousMode =
            m_currentMode;


        ChangeMode(
            SelectMode.BackToTitle);
    }


    // =============================
    // Return Previous Mode
    // =============================

    private void ReturnToPreviousMode()
    {
        // =============================
        // 戻る選択中ではない
        // =============================

        if (m_currentMode !=
            SelectMode.BackToTitle)
        {
            return;
        }


        // =============================
        // 背景を動かさず戻す
        // =============================

        ChangeMode(
            m_previousMode,
            false);
    }


    // =============================
    // Change Mode
    // =============================

    public void ChangeMode(
        SelectMode mode,
        bool slideBackground = true)
    {
        m_currentMode =
            mode;


        // =============================
        // UI更新
        // =============================

        if (m_ui != null)
        {
            m_ui.UpdateMode(
                m_currentMode,
                slideBackground);
        }


        // =============================
        // モバイル用Image更新
        // =============================

        UpdateMobileLocalOverlay();
    }


    // =============================
    // Mobile Local Overlay
    // =============================

    private void UpdateMobileLocalOverlay()
    {
        if (m_mobileLocalOverlay == null)
            return;


        // =============================
        // モバイル版か
        // =============================

        bool isMobile =
            IsMobile();


        // =============================
        // ローカル選択中か
        // =============================

        bool isLocal =
            m_currentMode ==
            SelectMode.Local;


        // =============================
        // 表示
        // =============================

        m_mobileLocalOverlay.SetActive(
            isMobile &&
            isLocal);
    }


    // =============================
    // Confirm
    // =============================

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


    // =============================
    // Local
    // =============================

    private void SelectLocal()
    {
        GameDataManager.Instance.CurrentGameMode =
            GameMode.VSPlayer;


        StartCharacterSelect();
    }


    // =============================
    // AI
    // =============================

    private void SelectAI()
    {
        GameDataManager.Instance.CurrentGameMode =
            GameMode.VSCPU;


        StartCharacterSelect();
    }


    // =============================
    // Character Select
    // =============================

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


    // =============================
    // Back To Title
    // =============================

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