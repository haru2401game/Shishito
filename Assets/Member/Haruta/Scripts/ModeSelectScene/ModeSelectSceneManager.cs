using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ModeSelectSceneManager : SceneManagerBase
{
    private static ModeSelectSceneManager m_instance;


    /// <summary>
    /// 前回決定したモード。
    /// キャラ選択などから戻ってきたとき、このモードを選んだ状態で始める。
    /// </summary>
    private static SelectMode? s_lastConfirmedMode;


    /// <summary>
    /// エディタで再生し直したときに前回の値が残らないようにする
    /// </summary>
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        s_lastConfirmedMode = null;
    }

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
    // Input State
    // =============================

    /// <summary>
    /// 前フレームの方向入力（-1 / 0 / +1）。
    ///
    /// キーやスティックを倒しっぱなしにした場合、
    /// 毎フレームモード変更されるのを防ぐ。
    /// </summary>
    private int m_lastHorizontal;
    private int m_lastVertical;


    // =============================
    // Pointer State
    // =============================

    /// <summary>
    /// 背景スライド中にマウスが乗ったモード。
    /// スライドが終わったら選択する（カーソルの位置と選択がずれないようにする）。
    /// </summary>
    private SelectMode? m_pendingPointerMode;


    // =============================
    // Background State
    // =============================

    /// <summary>
    /// 一度でも背景をスライドさせたか。
    /// 最初のスライドを待っている間にモードを切り替えた場合、
    /// そちらで背景が動くので最初のスライドは行わない。
    /// </summary>
    private bool m_hasSlidBackground;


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


        // =============================
        // マウスカーソル
        // =============================

        // PCではマウスで選択・決定できるので表示する（キャラ選択では非表示に戻す）
        Cursor.visible = !IsMobile();


        // =============================
        // Input
        // =============================

        // 前のシーンから押しっぱなしのキーで、いきなり選択が変わらないようにする
        m_lastHorizontal =
            MenuInput.ReadHorizontal(m_controllerStickThreshold);

        m_lastVertical =
            MenuInput.ReadVertical(m_controllerStickThreshold);


        // =============================
        // 初期状態
        // =============================

        // スマホはAI対戦のみ。PCは前回決定したモード（初回は2人対戦）
        SelectMode initialMode =
            IsMobile()
            ? SelectMode.AI
            : s_lastConfirmedMode ?? SelectMode.Local;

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

        // ChangeMode() は「同じモードなら何もしない」ため、
        // 初期値（Local）と同じモードだとUIが更新されない。
        // 初期化時はモードを直接設定してUIを更新する（SEは鳴らさない）。
        m_currentMode =
            initialMode;

        if (m_ui != null)
        {
            // ボタンの拡大はすぐ行い、背景はフェードイン後にスライドさせる
            m_ui.UpdateMode(
                m_currentMode,
                false);

            StartCoroutine(PlayInitialBackgroundSlide());
        }


        // フェードインは SceneManagerBase.Start() で行うので、ここでは呼ばない
        // （二重に呼ぶとフェード用Canvasが2枚生成されていた）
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
        // マウスで選んだモード（背景スライド待ち）
        // =============================

        UpdatePendingPointerMode();


        // =============================
        // Input（キーボード・全コントローラー共通）
        // =============================

        UpdateInput();
    }


    // =============================
    // Input
    // =============================

    /// <summary>
    /// キーボード・コントローラーの入力。
    /// コントローラーはInput Systemで読むので、Windowsでも十字キーが効く。
    ///
    /// ・左右（A/D・←/→・十字キー・左スティック）：2人対戦 / AI対戦
    /// ・上（W・↑）：タイトルに戻るを選択
    /// ・下（S・↓）：直前のモードに戻る
    /// ・決定（Space・Enter・Aボタン）
    /// ・戻る（Esc・Backspace・Bボタン）：タイトルへ戻る
    /// </summary>
    private void UpdateInput()
    {
        if (MenuInput.IsCancelPressed())
        {
            CancelToTitle();
            return;
        }


        if (MenuInput.IsDecidePressed())
        {
            ConfirmMode();
            return;
        }


        int horizontal =
            MenuInput.ReadHorizontal(m_controllerStickThreshold);

        int vertical =
            MenuInput.ReadVertical(m_controllerStickThreshold);


        // 押した瞬間だけ反応する
        bool horizontalPressed =
            horizontal != 0 &&
            horizontal != m_lastHorizontal;

        bool verticalPressed =
            vertical != 0 &&
            vertical != m_lastVertical;


        m_lastHorizontal = horizontal;
        m_lastVertical = vertical;


        // キー操作を優先し、マウスの選択待ちは取り消す
        if (horizontalPressed || verticalPressed)
        {
            m_pendingPointerMode = null;
        }


        // 横方向を優先
        if (horizontalPressed)
        {
            if (horizontal < 0)
            {
                SelectLocalMode();
            }
            else
            {
                SelectAIMode();
            }

            return;
        }


        if (verticalPressed)
        {
            // MenuInputは 上=-1 / 下=+1
            if (vertical < 0)
            {
                SelectBackToTitle();
            }
            else
            {
                ReturnToPreviousMode();
            }
        }
    }


    // =============================
    // Initial Background
    // =============================

    /// <summary>
    /// シーン開始時の背景スライド。
    /// フェードイン中に終わると見えないので、フェードインが終わってから動かす。
    /// </summary>
    private IEnumerator PlayInitialBackgroundSlide()
    {
        // シーン読み込み直後のフレームは経過時間が大きく飛ぶので1フレーム待つ
        yield return null;


        while (FadeManager.Instance != null &&
               FadeManager.Instance.IsFading)
        {
            yield return null;
        }


        if (m_isChangingScene ||
            m_hasSlidBackground)
            yield break;


        // 「タイトルに戻る」選択中なら、背景は直前のモードのもの
        SelectMode backgroundMode =
            m_currentMode == SelectMode.BackToTitle
            ? m_previousMode
            : m_currentMode;


        m_hasSlidBackground = true;

        m_ui.SlideBackgroundTo(backgroundMode);
    }


    // =============================
    // Pointer（マウス）
    // =============================

    /// <summary>
    /// マウスカーソルがボタンに重なったとき（ModeSelectButtonから呼ばれる）
    /// </summary>
    public void SelectModeByPointer(SelectMode mode)
    {
        if (m_isChangingScene || IsMobile())
            return;


        if (mode == m_currentMode)
        {
            m_pendingPointerMode = null;
            return;
        }


        // 背景スライド中は、終わってから選択する
        if (m_ui != null &&
            m_ui.IsBackgroundAnimating() &&
            ShouldSlideBackground(mode))
        {
            m_pendingPointerMode = mode;
            return;
        }


        m_pendingPointerMode = null;

        ApplyPointerMode(mode, true);
    }


    /// <summary>
    /// ボタンを左クリックしたとき（ModeSelectButtonから呼ばれる）
    /// </summary>
    public void ConfirmModeByPointer(SelectMode mode)
    {
        if (m_isChangingScene || IsMobile())
            return;


        m_pendingPointerMode = null;


        // クリックしたボタンを選んだ状態にしてから決定する
        if (mode != m_currentMode)
        {
            ApplyPointerMode(mode, false);
        }


        ConfirmMode();
    }


    private void UpdatePendingPointerMode()
    {
        if (!m_pendingPointerMode.HasValue)
            return;


        if (m_ui != null &&
            m_ui.IsBackgroundAnimating())
            return;


        SelectMode mode =
            m_pendingPointerMode.Value;

        m_pendingPointerMode = null;

        SelectModeByPointer(mode);
    }


    /// <summary>
    /// マウスで選んだモードに切り替える。
    /// マウスはどのボタンにも直接移動できるので、キー操作の制限
    /// （「タイトルに戻る」選択中は左右に動けない等）は適用しない。
    /// </summary>
    private void ApplyPointerMode(
        SelectMode mode,
        bool playSE)
    {
        bool slideBackground =
            ShouldSlideBackground(mode);


        // 「タイトルに戻る」へ移るときは、背景のモードを覚えておく
        if (mode == SelectMode.BackToTitle &&
            m_currentMode != SelectMode.BackToTitle)
        {
            m_previousMode =
                m_currentMode;
        }


        ChangeMode(
            mode,
            slideBackground,
            playSE);
    }


    /// <summary>
    /// そのモードを選んだときに背景をスライドさせるか。
    /// 「タイトルに戻る」選択中も背景は直前のモードのままなので、
    /// 同じモードに戻るときはスライドさせない。
    /// </summary>
    private bool ShouldSlideBackground(SelectMode mode)
    {
        if (mode == SelectMode.BackToTitle)
            return false;


        SelectMode backgroundMode =
            m_currentMode == SelectMode.BackToTitle
            ? m_previousMode
            : m_currentMode;


        return mode != backgroundMode;
    }


    // =============================
    // Cancel
    // =============================

    /// <summary>
    /// Esc・Bボタン：タイトルへ戻る
    /// </summary>
    private void CancelToTitle()
    {
        if (m_isChangingScene)
            return;


        // 「タイトルに戻る」を選んだ状態にしてから決定する
        // （背景はスライドさせず、選択SEも鳴らさない）
        if (m_currentMode != SelectMode.BackToTitle)
        {
            m_previousMode =
                m_currentMode;

            ChangeMode(
                SelectMode.BackToTitle,
                false,
                false);
        }


        ConfirmMode();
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


        if (slideBackground &&
            m_currentMode != SelectMode.BackToTitle)
        {
            m_hasSlidBackground = true;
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


        // 決定したボタンの文字を点滅させる（音が出ていなくても押したことが分かるように）
        if (m_ui != null)
        {
            m_ui.PlayConfirmBlink(m_currentMode);
        }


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

        s_lastConfirmedMode =
            SelectMode.Local;


        StartCharacterSelect();
    }


    // =============================
    // AI
    // =============================

    private void SelectAI()
    {
        GameDataManager.Instance.CurrentGameMode =
            GameMode.VSCPU;

        s_lastConfirmedMode =
            SelectMode.AI;


        StartCharacterSelect();
    }


    // =============================
    // Character Select
    // =============================

    private void StartCharacterSelect()
    {
        // キャラ選択ではマウスカーソルを使わない
        Cursor.visible = false;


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
