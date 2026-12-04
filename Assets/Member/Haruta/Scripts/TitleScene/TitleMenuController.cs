using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// タイトル画面のメニュー（スタート／設定／遊び方／クレジット／ゲーム終了）。
///
/// ・選択：W/S・↑/↓・コントローラーの十字キー/左スティック・マウスを乗せる
/// ・決定：Space・Enter・Aボタン・クリック・タップ
/// ・戻る：Esc・Backspace・Bボタン・パネルの「もどる」ボタン
/// ・ゲーム終了：確認パネルで「はい」→終了／「いいえ」→閉じる
///
/// ボタンのOnClickはこのスクリプトが実行時に登録するので、Inspectorでの設定は不要。
/// </summary>
public class TitleMenuController : MonoBehaviour
{
    // ※Inspectorでは番号で保存されるので、追加するときは末尾に足すこと
    public enum MenuAction
    {
        Start,
        Settings,
        HowToPlay,
        Credit,
        Quit
    }

    private enum State
    {
        Menu,
        Settings,
        HowToPlay,
        Credit,
        QuitConfirm,
        Starting
    }


    [Serializable]
    private class MenuItem
    {
        [Tooltip("このボタンを押したときの動作")]
        public MenuAction Action;

        [Tooltip("ボタン")]
        public Button Button;

        [Tooltip("選択中だけ表示するオブジェクト（▶など）。無くても可")]
        public GameObject SelectedMark;

        [NonSerialized] public Image Image;
        [NonSerialized] public TMP_Text Label;
        [NonSerialized] public Vector3 BaseScale;
        [NonSerialized] public bool IsHidden;
    }


    [Header("参照")]
    [SerializeField]
    private TitleSceneManager m_titleSceneManager;


    [Header("メニュー（上から順に）")]
    [SerializeField]
    private MenuItem[] m_items;


    [Header("パネル")]
    [SerializeField]
    private TitleSettingsPanel m_settingsPanel;

    [SerializeField]
    private GameObject m_howToPlayPanel;

    [SerializeField]
    private Button m_howToPlayBackButton;

    [SerializeField]
    private GameObject m_creditPanel;

    [SerializeField]
    private Button m_creditBackButton;


    [Header("ゲーム終了確認")]
    [SerializeField]
    private GameObject m_quitConfirmPanel;

    [SerializeField]
    private Button m_quitYesButton;

    [SerializeField]
    private Button m_quitNoButton;

    [Tooltip("WebGL（unityroom・スマホ）ではゲームを終了できないので、ゲーム終了ボタンを隠す")]
    [SerializeField]
    private bool m_hideQuitOnWebGL = true;


    [Header("選択中の見た目")]
    [SerializeField]
    private float m_selectedScale = 1.08f;

    [Tooltip("拡大・縮小の速さ")]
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
    [SerializeField]
    private AudioSource m_seSource;

    [SerializeField]
    private AudioClip m_moveSE;

    [SerializeField]
    private AudioClip m_openSE;

    [SerializeField]
    private AudioClip m_closeSE;


    [Header("操作")]
    [Tooltip("スティックを倒したと判定する量")]
    [SerializeField]
    private float m_stickThreshold = 0.5f;

    [Tooltip("押しっぱなしでリピートが始まるまでの時間（秒）")]
    [SerializeField]
    private float m_repeatDelay = 0.35f;

    [Tooltip("リピートの間隔（秒）")]
    [SerializeField]
    private float m_repeatInterval = 0.12f;

    [Tooltip("PCでマウスカーソルを表示する")]
    [SerializeField]
    private bool m_showMouseCursor = true;


    [Header("スタート決定時の点滅")]
    [Tooltip("文字を消す／表示するの切り替え間隔（秒）")]
    [SerializeField]
    private float m_startBlinkInterval = 0.08f;

    [Tooltip("点滅する回数（消えて→表示されるで1回）")]
    [SerializeField]
    private int m_startBlinkCount = 5;


    private State m_state = State.Menu;

    private int m_selectedIndex;

    // 確認パネルで「はい」を選択中か（開いたときは「いいえ」）
    private bool m_quitYesSelected;

    private readonly RepeatInput m_verticalInput = new RepeatInput();
    private readonly RepeatInput m_horizontalInput = new RepeatInput();


    // =============================
    // Unity
    // =============================

    private void Start()
    {
        if (m_titleSceneManager == null)
        {
            m_titleSceneManager = FindAnyObjectByType<TitleSceneManager>();
        }

        InitializeItems();

        InitializePanels();

        if (!SceneManagerBase.IsMobile())
        {
            Cursor.visible = m_showMouseCursor;
        }

        m_selectedIndex = 0;
    }


    private void OnDestroy()
    {
        // 次のシーンでカーソルが残らないようにする
        Cursor.visible = false;
    }


    private void Update()
    {
        ClearUISelection();

        if (m_state == State.Starting)
            return;

        float deltaTime = Time.unscaledDeltaTime;

        int vertical =
            m_verticalInput.Update(ReadVertical(), deltaTime, m_repeatDelay, m_repeatInterval);

        int horizontal =
            m_horizontalInput.Update(ReadHorizontal(), deltaTime, m_repeatDelay, m_repeatInterval);

        bool decide = IsDecidePressed();

        bool cancel = IsCancelPressed();

        switch (m_state)
        {
            case State.Menu:
                UpdateMenu(vertical, decide);
                break;

            case State.Settings:
                if (cancel ||
                    m_settingsPanel == null ||
                    m_settingsPanel.HandleInput(vertical, horizontal, decide))
                {
                    ClosePanel();
                }
                break;

            case State.HowToPlay:
            case State.Credit:
                if (cancel || decide)
                {
                    ClosePanel();
                }
                break;

            case State.QuitConfirm:
                UpdateQuitConfirm(vertical, horizontal, decide, cancel);
                break;
        }
    }


    private void LateUpdate()
    {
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

            // WebGLではApplication.Quit()が効かないのでボタンごと隠す
            // （#if で切り替えると他の環境で m_hideQuitOnWebGL が未使用扱いになり
            //   警告CS0414が出るため、実行時に判定する）
            if (item.Action == MenuAction.Quit &&
                m_hideQuitOnWebGL &&
                Application.platform == RuntimePlatform.WebGLPlayer)
            {
                item.IsHidden = true;
                item.Button.gameObject.SetActive(false);
                continue;
            }

            item.Image =
                item.Button.targetGraphic as Image;

            if (item.Image == null)
            {
                item.Image = item.Button.GetComponent<Image>();
            }

            item.Label =
                item.Button.GetComponentInChildren<TMP_Text>(true);

            item.BaseScale =
                item.Button.transform.localScale;

            // キー操作はこのスクリプトで行うのでUI標準のナビゲーションは切る
            item.Button.navigation =
                new Navigation { mode = Navigation.Mode.None };

            item.Button.onClick.AddListener(
                () => OnItemClicked(index));

            TitleMenuPointerRelay relay =
                item.Button.gameObject.AddComponent<TitleMenuPointerRelay>();

            relay.Initialize(() => OnItemHovered(index));
        }
    }


    private void InitializePanels()
    {
        if (m_settingsPanel != null)
        {
            m_settingsPanel.gameObject.SetActive(false);

            m_settingsPanel.BackRequested += OnBackButtonClicked;
        }

        if (m_howToPlayPanel != null)
        {
            m_howToPlayPanel.SetActive(false);
        }

        if (m_creditPanel != null)
        {
            m_creditPanel.SetActive(false);
        }

        if (m_howToPlayBackButton != null)
        {
            m_howToPlayBackButton.onClick.AddListener(OnBackButtonClicked);
        }

        if (m_creditBackButton != null)
        {
            m_creditBackButton.onClick.AddListener(OnBackButtonClicked);
        }

        if (m_quitConfirmPanel != null)
        {
            m_quitConfirmPanel.SetActive(false);
        }

        InitializeQuitButton(m_quitYesButton, true);
        InitializeQuitButton(m_quitNoButton, false);
    }


    private void InitializeQuitButton(
        Button button,
        bool isYes)
    {
        if (button == null)
            return;

        button.navigation =
            new Navigation { mode = Navigation.Mode.None };

        button.onClick.AddListener(() =>
        {
            if (m_state != State.QuitConfirm)
                return;

            if (isYes)
            {
                QuitGame();
            }
            else
            {
                ClosePanel();
            }
        });

        TitleMenuPointerRelay relay =
            button.gameObject.AddComponent<TitleMenuPointerRelay>();

        relay.Initialize(() =>
        {
            if (m_state != State.QuitConfirm ||
                m_quitYesSelected == isYes)
                return;

            m_quitYesSelected = isYes;
            PlaySE(m_moveSE);
        });
    }


    // =============================
    // Menu
    // =============================

    private void UpdateMenu(
        int vertical,
        bool decide)
    {
        if (m_items == null || m_items.Length == 0)
            return;

        if (vertical != 0)
        {
            Select(
                FindNextVisibleIndex(m_selectedIndex, vertical),
                true);
        }

        if (decide)
        {
            Execute(m_selectedIndex);
        }
    }


    /// <summary>
    /// 隠れているボタンを飛ばして次の項目を探す（端まで行ったら反対側へループ）
    /// </summary>
    private int FindNextVisibleIndex(
        int current,
        int direction)
    {
        int count = m_items.Length;

        for (int step = 1; step <= count; step++)
        {
            int index = ((current + direction * step) % count + count) % count;

            MenuItem item = m_items[index];

            if (item != null &&
                item.Button != null &&
                !item.IsHidden)
            {
                return index;
            }
        }

        return current;
    }


    private void Select(
        int index,
        bool playSE)
    {
        if (index == m_selectedIndex)
            return;

        m_selectedIndex = index;

        if (playSE)
        {
            PlaySE(m_moveSE);
        }
    }


    private void OnItemHovered(int index)
    {
        if (m_state != State.Menu)
            return;

        Select(index, true);
    }


    private void OnItemClicked(int index)
    {
        if (m_state != State.Menu)
            return;

        m_selectedIndex = index;

        Execute(index);
    }


    private void Execute(int index)
    {
        MenuItem item = m_items[index];

        if (item == null)
            return;

        switch (item.Action)
        {
            case MenuAction.Start:
                StartGame();
                break;

            case MenuAction.Settings:
                OpenPanel(State.Settings);
                break;

            case MenuAction.HowToPlay:
                OpenPanel(State.HowToPlay);
                break;

            case MenuAction.Credit:
                OpenPanel(State.Credit);
                break;

            case MenuAction.Quit:
                OpenPanel(State.QuitConfirm);
                break;
        }
    }


    // =============================
    // Quit
    // =============================

    private void UpdateQuitConfirm(
        int vertical,
        int horizontal,
        bool decide,
        bool cancel)
    {
        if (cancel)
        {
            ClosePanel();
            return;
        }

        // 「はい」「いいえ」の2択なので、上下左右どれでも切り替え
        if (vertical != 0 || horizontal != 0)
        {
            m_quitYesSelected = !m_quitYesSelected;
            PlaySE(m_moveSE);
        }

        if (decide)
        {
            if (m_quitYesSelected)
            {
                QuitGame();
            }
            else
            {
                ClosePanel();
            }
        }
    }


    private void QuitGame()
    {
        m_state = State.Starting;

        // 終了前に音量設定を保存
        AudioVolumeManager.Instance.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }


    private void StartGame()
    {
        if (m_titleSceneManager == null)
        {
            Debug.LogError("[TitleMenu] TitleSceneManagerが設定されていません。");
            return;
        }

        m_state = State.Starting;

        Cursor.visible = false;

        // 音が出ない環境でも押したことが分かるよう、選んだボタンの文字を点滅させる
        StartCoroutine(BlinkSelectedLabel());

        // SE・フェード・シーン遷移は今まで通りTitleSceneManagerが行う
        m_titleSceneManager.RequestStart();
    }


    /// <summary>
    /// 選択中のボタンの文字を指定回数点滅させる（最後は表示した状態で終わる）
    /// </summary>
    private IEnumerator BlinkSelectedLabel()
    {
        MenuItem item = m_items[m_selectedIndex];

        if (item == null || item.Label == null)
            yield break;

        WaitForSecondsRealtime wait =
            new WaitForSecondsRealtime(m_startBlinkInterval);

        for (int i = 0; i < m_startBlinkCount; i++)
        {
            item.Label.enabled = false;

            yield return wait;

            item.Label.enabled = true;

            yield return wait;
        }
    }


    // =============================
    // Panel
    // =============================

    private void OpenPanel(State state)
    {
        switch (state)
        {
            case State.Settings:
                if (m_settingsPanel == null) return;
                m_settingsPanel.Open();
                break;

            case State.HowToPlay:
                if (m_howToPlayPanel == null) return;
                m_howToPlayPanel.SetActive(true);
                break;

            case State.Credit:
                if (m_creditPanel == null) return;
                m_creditPanel.SetActive(true);
                break;

            case State.QuitConfirm:
                if (m_quitConfirmPanel == null) return;
                m_quitConfirmPanel.SetActive(true);
                // 誤操作で終了しないよう「いいえ」を選択した状態で開く
                m_quitYesSelected = false;
                break;

            default:
                return;
        }

        m_state = state;

        // パネルを開いたキー入力で、そのまま閉じたりリピートしたりしないようにする
        m_verticalInput.Reset();
        m_horizontalInput.Reset();

        PlaySE(m_openSE);
    }


    private void ClosePanel()
    {
        switch (m_state)
        {
            case State.Settings:
                if (m_settingsPanel != null) m_settingsPanel.Close();
                break;

            case State.HowToPlay:
                if (m_howToPlayPanel != null) m_howToPlayPanel.SetActive(false);
                break;

            case State.Credit:
                if (m_creditPanel != null) m_creditPanel.SetActive(false);
                break;

            case State.QuitConfirm:
                if (m_quitConfirmPanel != null) m_quitConfirmPanel.SetActive(false);
                break;

            default:
                return;
        }

        m_state = State.Menu;

        m_verticalInput.Reset();
        m_horizontalInput.Reset();

        PlaySE(m_closeSE);
    }


    private void OnBackButtonClicked()
    {
        ClosePanel();
    }


    // =============================
    // Visual
    // =============================

    private void UpdateVisuals(float deltaTime)
    {
        if (m_items == null)
            return;

        float t = 1.0f - Mathf.Exp(-m_scaleSpeed * deltaTime);

        for (int i = 0; i < m_items.Length; i++)
        {
            MenuItem item = m_items[i];

            if (item == null || item.Button == null)
                continue;

            bool selected = i == m_selectedIndex;

            Vector3 targetScale =
                item.BaseScale * (selected ? m_selectedScale : 1.0f);

            Transform buttonTransform = item.Button.transform;

            buttonTransform.localScale =
                Vector3.Lerp(buttonTransform.localScale, targetScale, t);

            if (item.Image != null)
            {
                item.Image.color = selected ? m_selectedColor : m_normalColor;
            }

            if (item.Label != null)
            {
                item.Label.color = selected ? m_selectedTextColor : m_normalTextColor;
            }

            if (item.SelectedMark != null &&
                item.SelectedMark.activeSelf != selected)
            {
                item.SelectedMark.SetActive(selected);
            }
        }

        if (m_state == State.QuitConfirm)
        {
            ApplyButtonLook(m_quitYesButton, m_quitYesSelected);
            ApplyButtonLook(m_quitNoButton, !m_quitYesSelected);
        }
    }


    /// <summary>
    /// 確認パネルの「はい」「いいえ」の見た目（背景色・文字色）
    /// </summary>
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


    // =============================
    // Input
    // =============================

    /// <summary>
    /// UI標準の選択状態を外す。
    /// （残っているとEnter/Spaceや矢印キーでUI側も反応し、二重に動くため）
    /// </summary>
    private static void ClearUISelection()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem != null &&
            eventSystem.currentSelectedGameObject != null)
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }


    /// <summary>
    /// 上=-1 / 下=+1
    /// </summary>
    private int ReadVertical()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            return -1;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            return 1;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.dpad.up.isPressed ||
                gamepad.leftStick.ReadValue().y > m_stickThreshold)
                return -1;

            if (gamepad.dpad.down.isPressed ||
                gamepad.leftStick.ReadValue().y < -m_stickThreshold)
                return 1;
        }

        return 0;
    }


    /// <summary>
    /// 左=-1 / 右=+1
    /// </summary>
    private int ReadHorizontal()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            return -1;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            return 1;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.dpad.left.isPressed ||
                gamepad.leftStick.ReadValue().x < -m_stickThreshold)
                return -1;

            if (gamepad.dpad.right.isPressed ||
                gamepad.leftStick.ReadValue().x > m_stickThreshold)
                return 1;
        }

        return 0;
    }


    private static bool IsDecidePressed()
    {
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
            return true;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame)
                return true;
        }

        return false;
    }


    private static bool IsCancelPressed()
    {
        if (Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetKeyDown(KeyCode.Backspace))
            return true;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.buttonEast.wasPressedThisFrame)
                return true;
        }

        return false;
    }


    private void PlaySE(AudioClip clip)
    {
        if (m_seSource == null || clip == null)
            return;

        m_seSource.PlayOneShot(clip);
    }


    // =============================
    // Repeat Input
    // =============================

    /// <summary>
    /// 押した瞬間に1回、押しっぱなしなら一定間隔でリピートする方向入力
    /// </summary>
    private class RepeatInput
    {
        private int m_lastDirection;
        private float m_timer;

        public int Update(
            int direction,
            float deltaTime,
            float repeatDelay,
            float repeatInterval)
        {
            if (direction == 0)
            {
                m_lastDirection = 0;
                return 0;
            }

            if (direction != m_lastDirection)
            {
                m_lastDirection = direction;
                m_timer = repeatDelay;
                return direction;
            }

            m_timer -= deltaTime;

            if (m_timer > 0.0f)
                return 0;

            m_timer = repeatInterval;
            return direction;
        }

        /// <summary>
        /// 押しっぱなし中の入力を「すでに処理済み」扱いにする
        /// </summary>
        public void Reset()
        {
            m_timer = float.MaxValue;
        }
    }
}
