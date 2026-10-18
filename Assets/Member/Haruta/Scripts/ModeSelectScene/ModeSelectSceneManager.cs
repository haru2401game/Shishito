using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    // Controller Operation UI
    // =============================

    [Header("コントローラー操作説明")]
    [Tooltip("コントローラー接続時のみ表示するImage")]
    [SerializeField]
    private Image m_controllerOperationImage;


    // =============================
    // Controller
    // =============================

    [Header("コントローラー")]
    [Tooltip("左スティックを入力したと判定するしきい値")]
    [SerializeField]
    private float m_controllerStickThreshold = 0.5f;


    // =============================
    // Audio
    // =============================

    [Header("Audio")]
    [Tooltip("モード選択を切り替えたときに再生するSE")]
    [SerializeField]
    private AudioSource m_audioSource;

    [Tooltip("モード選択切り替えSE")]
    [SerializeField]
    private AudioClip m_selectModeSE;

    [Tooltip("モードを決定したときに再生するSE")]
    [SerializeField]
    private AudioClip m_confirmSE;


    // =============================
    // Current Mode
    // =============================

    private SelectMode m_currentMode;


    // =============================
    // Previous Mode
    // =============================

    /// <summary>
    /// 「タイトルに戻る」を選択する直前のモード
    /// </summary>
    private SelectMode m_previousMode;


    // =============================
    // Controller Stick State
    // =============================

    /// <summary>
    /// 左スティックが一度入力されたかどうか。
    ///
    /// スティックを倒しっぱなしにした場合、
    /// 毎フレームモード変更されるのを防ぐ。
    /// </summary>
    private bool m_controllerStickUsed;


    // =============================
    // Scene Change
    // =============================

    private bool m_isChangingScene;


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
        // Controller
        // =============================

        m_controllerStickUsed = false;


        // =============================
        // 初期状態
        // =============================

        SelectMode initialMode =
            IsMobile()
            ? SelectMode.AI
            : SelectMode.Local;

        m_previousMode =
            initialMode;


        // =============================
        // モバイル用Image初期化
        // =============================

        UpdateMobileLocalOverlay();


        // =============================
        // コントローラー操作説明UI
        // =============================

        UpdateControllerOperationUI();


        // =============================
        // モバイルはAI、PCはローカル
        // =============================

        // 初期化時なのでSEは鳴らさない
        ChangeMode(
            initialMode,
            IsMobile(),
            false);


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
        if (m_isChangingScene)
            return;

        // =============================
        // コントローラー操作説明UI
        // =============================

        UpdateControllerOperationUI();


        // =============================
        // Keyboard
        // =============================

        UpdateKeyboardInput();

        if (m_isChangingScene)
            return;


        // =============================
        // Controller
        // =============================

        UpdateControllerInput();
    }


    // =============================
    // Controller Operation UI
    // =============================

    private void UpdateControllerOperationUI()
    {
        if (m_controllerOperationImage == null)
            return;


        // =============================
        // コントローラー接続確認
        // =============================

        bool controllerConnected =
            Gamepad.all.Count > 0;


        // =============================
        // 表示 / 非表示
        // =============================

        m_controllerOperationImage.gameObject.SetActive(
            controllerConnected);
    }


    // =============================
    // Keyboard Input
    // =============================

    private void UpdateKeyboardInput()
    {
        // =============================
        // A / 左キー
        // ローカル
        // =============================

        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SelectLocalMode();
        }


        // =============================
        // D / 右キー
        // AI
        // =============================

        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            SelectAIMode();
        }


        // =============================
        // W / 上キー
        // タイトルに戻る
        // =============================

        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            SelectBackToTitle();
        }


        // =============================
        // S / 下キー
        // 元のモードに戻る
        // =============================

        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
        {
            ReturnToPreviousMode();
        }


        // =============================
        // Space / Enter
        // 決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            ConfirmMode();
        }
    }


    // =============================
    // Controller Input
    // =============================

    private void UpdateControllerInput()
    {
        // =============================
        // 決定
        // Xbox Aボタン
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton0))
        {
            ConfirmMode();

            return;
        }


        // =============================
        // 十字キー
        // =============================

        UpdateControllerDPad();


        // =============================
        // 左スティック
        // =============================

        UpdateControllerStick();
    }


    // =============================
    // Controller D-Pad
    // =============================

    private void UpdateControllerDPad()
    {
        // =============================
        // 左
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton14))
        {
            SelectLocalMode();
        }


        // =============================
        // 右
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton15))
        {
            SelectAIMode();
        }


        // =============================
        // 上
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton13))
        {
            SelectBackToTitle();
        }


        // =============================
        // 下
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton12))
        {
            ReturnToPreviousMode();
        }
    }


    // =============================
    // Controller Stick
    // =============================

    private void UpdateControllerStick()
    {
        float horizontal =
            Input.GetAxis("Horizontal");

        float vertical =
            Input.GetAxis("Vertical");


        Vector2 stick =
            new Vector2(
                horizontal,
                vertical);


        // =============================
        // ニュートラル判定
        // =============================

        if (stick.magnitude <
            m_controllerStickThreshold)
        {
            m_controllerStickUsed =
                false;

            return;
        }


        // =============================
        // 入力済みなら無視
        // =============================

        if (m_controllerStickUsed)
        {
            return;
        }


        m_controllerStickUsed =
            true;


        // =============================
        // 入力方向判定
        // =============================

        // 横方向を優先
        if (Mathf.Abs(horizontal) >
            Mathf.Abs(vertical))
        {
            if (horizontal < 0f)
            {
                SelectLocalMode();
            }
            else
            {
                SelectAIMode();
            }

            return;
        }


        // =============================
        // 縦方向
        // =============================

        if (vertical > 0f)
        {
            SelectBackToTitle();
        }
        else
        {
            ReturnToPreviousMode();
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
        bool slideBackground = true,
        bool playSE = true)
    {
        if (m_isChangingScene)
            return;

        if (IsMobile() && mode == SelectMode.Local)
            return;

        // =============================
        // モードが変わっていない
        // =============================

        if (m_currentMode ==
            mode)
        {
            return;
        }


        // =============================
        // 選択変更SE
        // =============================

        if (playSE)
        {
            PlaySelectModeSE();
        }


        // =============================
        // モード更新
        // =============================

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
    // Select Mode SE
    // =============================

    private void PlaySelectModeSE()
    {
        if (m_audioSource == null)
            return;


        if (m_selectModeSE == null)
            return;


        m_audioSource.PlayOneShot(
            m_selectModeSE);
    }


    // =============================
    // Confirm Mode SE
    // =============================

    private void PlayConfirmSE()
    {
        if (m_audioSource == null)
            return;


        if (m_confirmSE == null)
            return;


        m_audioSource.PlayOneShot(
            m_confirmSE);
    }


    // =============================
    // Mobile Local Overlay
    // =============================

    private void UpdateMobileLocalOverlay()
    {
        if (m_mobileLocalOverlay == null)
            return;


        // =============================
        // 表示
        // =============================

        m_mobileLocalOverlay.SetActive(
            IsMobile());
    }


    // =============================
    // Confirm
    // =============================

    public void ConfirmMode()
    {
        if (m_isChangingScene)
            return;

        if (IsMobile() && m_currentMode == SelectMode.Local)
            return;

        m_isChangingScene = true;

        // =============================
        // 決定SE
        // =============================

        PlayConfirmSE();


        // =============================
        // 現在のモードを決定
        // =============================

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
