using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 試合中のポーズメニュー（GamePlaySceneのみ）。
///
/// ・開く  ：Esc・Startボタン（どのプレイヤーでも可）
/// ・閉じる：「つづける」・Esc・Startボタン・Bボタン
/// ・項目  ：つづける／キャラ選択へ／モード選択へ／タイトルへ
/// ・つづける以外は確認パネルを出し、「はい」で試合をやめてシーン移動
///   CPU戦で途中でやめた場合は負け扱いとしてレートを下げる
///
/// READY/FIGHT中・KO演出中・決着後・ヒットストップ中は開けない。
/// ボタンのOnClickはこのスクリプトが実行時に登録するので、Inspectorでの設定は不要。
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    // ※Inspectorでは番号で保存されるので、追加するときは末尾に足すこと
    public enum PauseAction
    {
        Resume,
        CharacterSelect,
        ModeSelect,
        Title
    }

    private enum State
    {
        Closed,
        Menu,
        Confirm,
        Leaving
    }


    [Serializable]
    private class MenuItem
    {
        [Tooltip("このボタンを押したときの動作")]
        public PauseAction Action;

        [Tooltip("ボタン")]
        public Button Button;

        [NonSerialized] public Image Image;
        [NonSerialized] public TMP_Text Label;
        [NonSerialized] public Vector3 BaseScale;
    }


    [Header("ポーズパネル")]
    [SerializeField]
    private GameObject m_pausePanel;

    [Tooltip("上から順に")]
    [SerializeField]
    private MenuItem[] m_items;


    [Header("確認パネル")]
    [SerializeField]
    private GameObject m_confirmPanel;

    [Tooltip("確認メッセージを表示するテキスト")]
    [SerializeField]
    private TMP_Text m_confirmMessageText;

    [SerializeField]
    private Button m_confirmYesButton;

    [SerializeField]
    private Button m_confirmNoButton;


    [Header("選択中の見た目")]
    [SerializeField]
    private float m_selectedScale = 1.08f;

    [SerializeField]
    private float m_scaleSpeed = 15.0f;

    [SerializeField]
    private Color m_normalColor = new Color(0.0f, 0.0f, 0.0f, 0.39f);

    [SerializeField]
    private Color m_selectedColor = new Color(0.0f, 0.0f, 0.0f, 0.8f);

    [SerializeField]
    private Color m_normalTextColor = Color.white;

    [SerializeField]
    private Color m_selectedTextColor = new Color(1.0f, 0.85f, 0.2f, 1.0f);


    [Header("音（無くても可）")]
    [Tooltip("SE用のAudioSource（OutputはSEグループに）")]
    [SerializeField]
    private AudioSource m_seSource;

    [SerializeField]
    private AudioClip m_openSE;

    [SerializeField]
    private AudioClip m_moveSE;

    [SerializeField]
    private AudioClip m_decideSE;

    [SerializeField]
    private AudioClip m_closeSE;


    [Header("操作")]
    [SerializeField]
    private float m_stickThreshold = 0.5f;

    [SerializeField]
    private float m_repeatDelay = 0.35f;

    [SerializeField]
    private float m_repeatInterval = 0.12f;

    [Tooltip("ポーズ中にマウスカーソルを表示する")]
    [SerializeField]
    private bool m_showMouseCursor = true;


    private const string CharacterSelectSceneName = "CharacterSelectScene";
    private const string ModeSelectSceneName = "ModeSelectScene";
    private const string TitleSceneName = "TitleScene";


    private State m_state = State.Closed;

    private int m_selectedIndex;

    private bool m_confirmYesSelected;

    // 確認パネルで「はい」を押したときの行き先
    private PauseAction m_pendingAction;

    private readonly MenuRepeatInput m_verticalInput = new MenuRepeatInput();
    private readonly MenuRepeatInput m_horizontalInput = new MenuRepeatInput();


    /// <summary>
    /// ポーズ中か
    /// </summary>
    public bool IsPaused =>
        m_state == State.Menu ||
        m_state == State.Confirm;


    // =============================
    // Unity
    // =============================

    private void Start()
    {
        InitializeItems();

        InitializeConfirmButton(m_confirmYesButton, true);
        InitializeConfirmButton(m_confirmNoButton, false);

        if (m_pausePanel != null)
        {
            m_pausePanel.SetActive(false);
        }

        if (m_confirmPanel != null)
        {
            m_confirmPanel.SetActive(false);
        }
    }


    private void OnDestroy()
    {
        // ポーズ中にシーンが切り替わっても時間が止まったままにならないようにする
        if (IsPaused)
        {
            Time.timeScale = 1.0f;
        }
    }


    private void Update()
    {
        switch (m_state)
        {
            case State.Closed:
                if (MenuInput.IsPausePressed() &&
                    CanPause())
                {
                    Pause();
                }
                return;

            case State.Leaving:
                return;
        }

        MenuInput.ClearUISelection();

        float deltaTime = Time.unscaledDeltaTime;

        int vertical =
            m_verticalInput.Update(
                MenuInput.ReadVertical(m_stickThreshold),
                deltaTime, m_repeatDelay, m_repeatInterval);

        int horizontal =
            m_horizontalInput.Update(
                MenuInput.ReadHorizontal(m_stickThreshold),
                deltaTime, m_repeatDelay, m_repeatInterval);

        bool decide = MenuInput.IsDecidePressed();

        bool cancel =
            MenuInput.IsCancelPressed() ||
            MenuInput.IsPausePressed();

        if (m_state == State.Menu)
        {
            UpdateMenu(vertical, decide, cancel);
        }
        else if (m_state == State.Confirm)
        {
            UpdateConfirm(vertical, horizontal, decide, cancel);
        }
    }


    private void LateUpdate()
    {
        if (!IsPaused)
            return;

        UpdateVisuals(Time.unscaledDeltaTime);
    }


    // =============================
    // Initialize
    // =============================

    private void InitializeItems()
    {
        if (m_items == null)
            return;

        for (int i = 0; i < m_items.Length; i++)
        {
            MenuItem item = m_items[i];

            if (item == null || item.Button == null)
                continue;

            int index = i;

            item.Image = item.Button.targetGraphic as Image;

            if (item.Image == null)
            {
                item.Image = item.Button.GetComponent<Image>();
            }

            item.Label = item.Button.GetComponentInChildren<TMP_Text>(true);

            item.BaseScale = item.Button.transform.localScale;

            item.Button.navigation =
                new Navigation { mode = Navigation.Mode.None };

            item.Button.onClick.AddListener(() =>
            {
                if (m_state != State.Menu)
                    return;

                m_selectedIndex = index;
                Execute(index);
            });

            TitleMenuPointerRelay relay =
                item.Button.gameObject.AddComponent<TitleMenuPointerRelay>();

            relay.Initialize(() =>
            {
                if (m_state != State.Menu || m_selectedIndex == index)
                    return;

                m_selectedIndex = index;
                PlaySE(m_moveSE);
            });
        }
    }


    private void InitializeConfirmButton(
        Button button,
        bool isYes)
    {
        if (button == null)
            return;

        button.navigation =
            new Navigation { mode = Navigation.Mode.None };

        button.onClick.AddListener(() =>
        {
            if (m_state != State.Confirm)
                return;

            if (isYes)
            {
                Leave(m_pendingAction);
            }
            else
            {
                CloseConfirm();
            }
        });

        TitleMenuPointerRelay relay =
            button.gameObject.AddComponent<TitleMenuPointerRelay>();

        relay.Initialize(() =>
        {
            if (m_state != State.Confirm || m_confirmYesSelected == isYes)
                return;

            m_confirmYesSelected = isYes;
            PlaySE(m_moveSE);
        });
    }


    // =============================
    // Pause / Resume
    // =============================

    /// <summary>
    /// 今ポーズしてよいか
    /// </summary>
    private bool CanPause()
    {
        GamePlaySceneManager manager = GamePlaySceneManager.Instance;

        // 試合開始前（READY/FIGHT中）
        if (manager == null || !manager.IsBattleStarted)
            return false;

        if (BattleIntro.Instance != null &&
            BattleIntro.Instance.IsPlayingIntro)
            return false;

        // KO演出中・決着後（決着後もKO状態のまま）
        if (manager.IsKO())
            return false;

        // ヒットストップ・スロー演出中など
        if (!Mathf.Approximately(Time.timeScale, 1.0f))
            return false;

        if (FadeManager.Instance != null &&
            FadeManager.Instance.IsFading)
            return false;

        return true;
    }


    private void Pause()
    {
        m_state = State.Menu;

        Time.timeScale = 0.0f;

        m_selectedIndex = 0;

        // 開いたときのキー入力でそのまま動かないようにする
        m_verticalInput.Reset();
        m_horizontalInput.Reset();

        if (m_pausePanel != null)
        {
            m_pausePanel.SetActive(true);
        }

        if (m_showMouseCursor)
        {
            Cursor.visible = true;
        }

        PlaySE(m_openSE);
    }


    private void Resume()
    {
        m_state = State.Closed;

        if (m_confirmPanel != null)
        {
            m_confirmPanel.SetActive(false);
        }

        if (m_pausePanel != null)
        {
            m_pausePanel.SetActive(false);
        }

        Cursor.visible = false;

        Time.timeScale = 1.0f;

        PlaySE(m_closeSE);
    }


    // =============================
    // Menu
    // =============================

    private void UpdateMenu(
        int vertical,
        bool decide,
        bool cancel)
    {
        if (cancel)
        {
            Resume();
            return;
        }

        if (m_items == null || m_items.Length == 0)
            return;

        if (vertical != 0)
        {
            m_selectedIndex =
                (m_selectedIndex + vertical + m_items.Length) % m_items.Length;

            PlaySE(m_moveSE);
        }

        if (decide)
        {
            Execute(m_selectedIndex);
        }
    }


    private void Execute(int index)
    {
        MenuItem item = m_items[index];

        if (item == null)
            return;

        if (item.Action == PauseAction.Resume)
        {
            Resume();
            return;
        }

        OpenConfirm(item.Action);
    }


    // =============================
    // Confirm
    // =============================

    private void OpenConfirm(PauseAction action)
    {
        if (m_confirmPanel == null)
        {
            // 確認パネル未設定ならそのまま移動
            Leave(action);
            return;
        }

        m_pendingAction = action;

        m_state = State.Confirm;

        // 誤操作で試合をやめないよう「いいえ」を選択した状態で開く
        m_confirmYesSelected = false;

        m_verticalInput.Reset();
        m_horizontalInput.Reset();

        if (m_confirmMessageText != null)
        {
            m_confirmMessageText.text = BuildConfirmMessage(action);
        }

        m_confirmPanel.SetActive(true);

        PlaySE(m_decideSE);
    }


    private void CloseConfirm()
    {
        m_state = State.Menu;

        m_verticalInput.Reset();
        m_horizontalInput.Reset();

        if (m_confirmPanel != null)
        {
            m_confirmPanel.SetActive(false);
        }

        PlaySE(m_closeSE);
    }


    private void UpdateConfirm(
        int vertical,
        int horizontal,
        bool decide,
        bool cancel)
    {
        if (cancel)
        {
            CloseConfirm();
            return;
        }

        // 「はい」「いいえ」の2択なので、上下左右どれでも切り替え
        if (vertical != 0 || horizontal != 0)
        {
            m_confirmYesSelected = !m_confirmYesSelected;
            PlaySE(m_moveSE);
        }

        if (decide)
        {
            if (m_confirmYesSelected)
            {
                Leave(m_pendingAction);
            }
            else
            {
                CloseConfirm();
            }
        }
    }


    private string BuildConfirmMessage(PauseAction action)
    {
        string destination;

        switch (action)
        {
            case PauseAction.CharacterSelect: destination = "キャラ選択"; break;
            case PauseAction.ModeSelect: destination = "モード選択"; break;
            default: destination = "タイトル"; break;
        }

        string message =
            $"試合をやめて{destination}に戻りますか？";

        if (IsCPUMode())
        {
            message +=
                $"\n<size=80%>CPU戦を途中でやめると負けになり、レートが {AIRatingManager.GetLoseAmount()} 下がります。</size>";
        }

        return message;
    }


    // =============================
    // Leave
    // =============================

    /// <summary>
    /// 試合をやめてシーンを移動する
    /// </summary>
    private void Leave(PauseAction action)
    {
        if (m_state == State.Leaving)
            return;

        m_state = State.Leaving;

        PlaySE(m_decideSE);

        // CPU戦の途中退出は負け扱い
        if (IsCPUMode())
        {
            AIRatingManager.UpdateRating(false);
        }

        // ラウンド勝数をリセット（次の試合に持ち越さない）
        StockManager.Instance.ResetWins();

        // フェード中に物理が動いても、KOや操作が起きないようにする
        if (GamePlaySceneManager.Instance != null)
        {
            GamePlaySceneManager.Instance.SetKOState(true);
        }

        DisableAllPlayerInput();

        Cursor.visible = false;

        // フェードはTime.deltaTimeで進むので先に時間を戻す
        Time.timeScale = 1.0f;

        string sceneName = GetSceneName(action);

        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance.ChangeScene(sceneName);
            return;
        }

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(sceneName);
        });
    }


    private static string GetSceneName(PauseAction action)
    {
        switch (action)
        {
            case PauseAction.CharacterSelect: return CharacterSelectSceneName;
            case PauseAction.ModeSelect: return ModeSelectSceneName;
            default: return TitleSceneName;
        }
    }


    private static void DisableAllPlayerInput()
    {
        PlayerController[] players =
            FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        foreach (PlayerController player in players)
        {
            IPlayerInput input = player.GetComponent<IPlayerInput>();

            input?.SetActive(false);
        }
    }


    private static bool IsCPUMode()
    {
        return GameDataManager.Instance.CurrentGameMode == GameMode.VSCPU;
    }


    // =============================
    // Visual
    // =============================

    private void UpdateVisuals(float deltaTime)
    {
        if (m_items != null)
        {
            float t = 1.0f - Mathf.Exp(-m_scaleSpeed * deltaTime);

            for (int i = 0; i < m_items.Length; i++)
            {
                MenuItem item = m_items[i];

                if (item == null || item.Button == null)
                    continue;

                bool selected = i == m_selectedIndex;

                Transform buttonTransform = item.Button.transform;

                buttonTransform.localScale =
                    Vector3.Lerp(
                        buttonTransform.localScale,
                        item.BaseScale * (selected ? m_selectedScale : 1.0f),
                        t);

                if (item.Image != null)
                {
                    item.Image.color = selected ? m_selectedColor : m_normalColor;
                }

                if (item.Label != null)
                {
                    item.Label.color = selected ? m_selectedTextColor : m_normalTextColor;
                }
            }
        }

        if (m_state == State.Confirm)
        {
            ApplyButtonLook(m_confirmYesButton, m_confirmYesSelected);
            ApplyButtonLook(m_confirmNoButton, !m_confirmYesSelected);
        }
    }


    private void ApplyButtonLook(
        Button button,
        bool selected)
    {
        if (button == null)
            return;

        if (button.targetGraphic != null)
        {
            button.targetGraphic.color = selected ? m_selectedColor : m_normalColor;
        }

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);

        if (label != null)
        {
            label.color = selected ? m_selectedTextColor : m_normalTextColor;
        }
    }


    private void PlaySE(AudioClip clip)
    {
        if (m_seSource == null || clip == null)
            return;

        m_seSource.PlayOneShot(clip);
    }
}
