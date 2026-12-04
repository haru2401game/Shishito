using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CharacterSelectSceneManager : SceneManagerBase
{
    private static CharacterSelectSceneManager m_instance;

    public static CharacterSelectSceneManager Instance =>
        m_instance;


    // =============================
    // UI
    // =============================

    [Header("キャラクター")]
    [SerializeField]
    private CharacterData[] m_characterData;

    [SerializeField]
    private CharacterSelectUI m_ui;


    // =============================
    // Controller Operation UI
    // =============================

    [Header("コントローラー操作説明")]
    [SerializeField]
    private Image m_controllerOperationImage;


    // =============================
    // Mobile
    // =============================

    [Header("モバイル")]
    [SerializeField]
    private float m_doubleTapTime = 0.3f;

    private float m_lastTapTime = -1f;

    private const int MobileNoTarget = -1;
    private const int MobileBackTarget = -2;
    private int m_lastTapTarget = MobileNoTarget;

    [Tooltip("キャラクターボイス終了後、選択解除を受け付ける時間")]
    [SerializeField]
    private float m_mobileConfirmGraceTime = 0.5f;

    private Coroutine m_mobileStartCoroutine;


    // =============================
    // Controller
    // =============================

    [Header("コントローラー")]
    [SerializeField]
    private float m_controllerDeadZone = 0.2f;

    [SerializeField]
    private float m_controllerMoveSpeedMultiplier = 2.0f;


    // =============================
    // Audio
    // =============================

    [Header("Audio")]
    [Tooltip("モードセレクトに戻るを決定したときに再生するSE")]
    [SerializeField]
    private AudioSource m_audioSource;

    [Tooltip("モードセレクトに戻る決定SE")]
    [SerializeField]
    private AudioClip m_confirmSE;


    // =============================
    // Selection
    // =============================

    private bool[] m_isSelected =
    {
        false,
        false
    };


    private CharacterData[] m_selectedCharacters =
    {
        null,
        null
    };


    // =============================
    // Selection Lock
    // =============================

    private bool m_isSelectionLocked;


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
        // 勝数リセット
        // =============================

        // キャラ選択に来た時点で新しい試合なので、前の試合の勝数を残さない
        StockManager.Instance.ResetWins();


        // =============================
        // マウスカーソル非表示
        // =============================

        // モード選択ではカーソルを表示しているので、キャラ選択では必ず隠す
        Cursor.visible = false;


        Debug.Log(
            "[CharacterSelect] Start");


        // =============================
        // UI Check
        // =============================

        if (m_ui == null)
        {
            Debug.LogError(
                "[CharacterSelect] CharacterSelectUIが設定されていません。");

            return;
        }


        if (m_characterData == null ||
            m_characterData.Length == 0)
        {
            Debug.LogError(
                "[CharacterSelect] CharacterDataが設定されていません。");

            return;
        }


        // =============================
        // 初期化
        // =============================

        m_isSelected[0] = false;
        m_isSelected[1] = false;

        m_selectedCharacters[0] = null;
        m_selectedCharacters[1] = null;

        m_isSelectionLocked = false;

        m_lastTapTime = -1f;
        m_lastTapTarget = MobileNoTarget;


        // =============================
        // UI Initialize
        // =============================

        m_ui.Initialize(
            m_characterData);


        // =============================
        // Character初期表示
        // =============================

        m_ui.ShowNotSelected(0);
        m_ui.ShowNotSelected(1);


        // =============================
        // Controller Operation UI
        // =============================

        UpdateControllerOperationUI();


        // =============================
        // CPU
        // =============================

        if (IsVSCPU())
        {
            m_ui.SetCPUCharacter();
        }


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
        // Controller Operation UI
        // =============================

        UpdateControllerOperationUI();


        // =============================
        // Selection Lock
        // =============================

        if (m_isSelectionLocked)
            return;


        // =============================
        // Mobile
        // =============================

        if (IsMobile())
        {
            UpdateMobileTouch();
            return;
        }


        // =============================
        // PC
        // =============================

        UpdateSelect();
    }


    // =============================
    // Controller Operation UI
    // =============================

    private void UpdateControllerOperationUI()
    {
        if (m_controllerOperationImage == null)
            return;


        bool controllerConnected =
            Gamepad.all.Count > 0;


        m_controllerOperationImage.gameObject.SetActive(
            controllerConnected);
    }


    // =============================
    // Select
    // =============================

    private void UpdateSelect()
    {
        // =============================
        // 1P
        // =============================

        UpdatePlayer1Input();


        // =============================
        // 2P
        // =============================

        if (!IsVSCPU())
        {
            UpdatePlayer2Input();
        }
    }


    // =========================================================
    // 1P Input
    // =========================================================

    private void UpdatePlayer1Input()
    {
        if (!m_isSelected[0])
        {
            Vector2 direction =
                Vector2.zero;


            // =============================
            // キーボード
            // =============================

            if (Input.GetKey(KeyCode.W))
                direction.y += 1f;

            if (Input.GetKey(KeyCode.S))
                direction.y -= 1f;

            if (Input.GetKey(KeyCode.A))
                direction.x -= 1f;

            if (Input.GetKey(KeyCode.D))
                direction.x += 1f;


            // =============================
            // コントローラー
            // =============================

            Gamepad gamepad =
                GetGamepad(0);


            float speedMultiplier =
                1.0f;


            if (gamepad != null)
            {
                // =============================
                // 左スティック
                // =============================

                Vector2 leftStick =
                    gamepad.leftStick.ReadValue();


                if (leftStick.magnitude >=
                    m_controllerDeadZone)
                {
                    direction += leftStick;
                }


                // =============================
                // 右スティック
                // =============================

                Vector2 rightStick =
                    gamepad.rightStick.ReadValue();


                if (rightStick.magnitude >=
                    m_controllerDeadZone)
                {
                    direction += rightStick;
                }


                // =============================
                // LT / RT 加速
                // =============================

                bool speedUp =
                    gamepad.leftTrigger.isPressed ||
                    gamepad.rightTrigger.isPressed;


                if (speedUp)
                {
                    speedMultiplier =
                        m_controllerMoveSpeedMultiplier;
                }
            }


            // =============================
            // カーソル移動
            // =============================

            if (direction.sqrMagnitude > 0f)
            {
                m_ui.MoveCursor(
                    0,
                    direction,
                    speedMultiplier);
            }


            // =============================
            // キャラクターPreview
            // =============================

            UpdateCharacterPreview(0);
        }


        // =============================
        // 決定
        // =============================

        bool keyboardConfirm =
            Input.GetKeyDown(
                KeyCode.Space);


        bool controllerConfirm =
            IsControllerConfirmPressed(0);


        if (keyboardConfirm ||
            controllerConfirm)
        {
            ConfirmCursor(0);
        }
    }


    // =========================================================
    // 2P Input
    // =========================================================

    private void UpdatePlayer2Input()
    {
        if (!m_isSelected[1])
        {
            Vector2 direction =
                Vector2.zero;


            // =============================
            // キーボード
            // =============================

            if (Input.GetKey(KeyCode.UpArrow))
                direction.y += 1f;

            if (Input.GetKey(KeyCode.DownArrow))
                direction.y -= 1f;

            if (Input.GetKey(KeyCode.LeftArrow))
                direction.x -= 1f;

            if (Input.GetKey(KeyCode.RightArrow))
                direction.x += 1f;


            // =============================
            // コントローラー
            // =============================

            Gamepad gamepad =
                GetGamepad(1);


            float speedMultiplier =
                1.0f;


            if (gamepad != null)
            {
                // =============================
                // 左スティック
                // =============================

                Vector2 leftStick =
                    gamepad.leftStick.ReadValue();


                if (leftStick.magnitude >=
                    m_controllerDeadZone)
                {
                    direction += leftStick;
                }


                // =============================
                // 右スティック
                // =============================

                Vector2 rightStick =
                    gamepad.rightStick.ReadValue();


                if (rightStick.magnitude >=
                    m_controllerDeadZone)
                {
                    direction += rightStick;
                }


                // =============================
                // LT / RT 加速
                // =============================

                bool speedUp =
                    gamepad.leftTrigger.isPressed ||
                    gamepad.rightTrigger.isPressed;


                if (speedUp)
                {
                    speedMultiplier =
                        m_controllerMoveSpeedMultiplier;
                }
            }


            // =============================
            // カーソル移動
            // =============================

            if (direction.sqrMagnitude > 0f)
            {
                m_ui.MoveCursor(
                    1,
                    direction,
                    speedMultiplier);
            }


            // =============================
            // キャラクターPreview
            // =============================

            UpdateCharacterPreview(1);
        }


        // =============================
        // 決定
        // =============================

        bool keyboardConfirm =
            Input.GetKeyDown(
                KeyCode.Return);


        bool controllerConfirm =
            IsControllerConfirmPressed(1);


        if (keyboardConfirm ||
            controllerConfirm)
        {
            ConfirmCursor(1);
        }
    }


    // =========================================================
    // Gamepad
    // =========================================================

    private Gamepad GetGamepad(
        int player)
    {
        if (Gamepad.all.Count <= player)
            return null;


        return Gamepad.all[player];
    }


    // =========================================================
    // Controller Confirm
    // =========================================================

    private bool IsControllerConfirmPressed(
        int player)
    {
        Gamepad gamepad =
            GetGamepad(player);


        if (gamepad == null)
            return false;


        // XboxコントローラーのAボタン
        return gamepad.buttonSouth.wasPressedThisFrame;
    }


    // =========================================================
    // Confirm SE
    // =========================================================

    private void PlayConfirmSE()
    {
        if (m_audioSource == null)
            return;


        if (m_confirmSE == null)
            return;


        m_audioSource.PlayOneShot(
            m_confirmSE);
    }


    // =========================================================
    // Character Preview
    // =========================================================

    private void UpdateCharacterPreview(
        int player)
    {
        if (m_characterData == null)
            return;


        for (int i = 0;
             i < m_characterData.Length;
             i++)
        {
            if (m_ui.IsCursorOverCharacter(
                player,
                i))
            {
                m_ui.UpdateCharacter(
                    player,
                    m_characterData[i]);

                return;
            }
        }


        // =============================
        // キャラクターから外れた
        // =============================

        m_ui.ShowNotSelected(
            player);
    }


    // =========================================================
    // Confirm
    // =========================================================

    private void ConfirmCursor(
        int player)
    {
        if (player < 0 ||
            player > 1)
        {
            return;
        }


        // =============================
        // 決定済み
        // =============================

        if (m_isSelected[player])
        {
            // VS Playerならキャンセル可能
            if (!IsVSCPU())
            {
                CancelCharacterSelect(
                    player);
            }

            return;
        }


        // =============================
        // キャラクター判定
        // =============================

        for (int i = 0;
             i < m_characterData.Length;
             i++)
        {
            if (m_ui.IsCursorOverCharacter(
                player,
                i))
            {
                SelectCharacter(
                    player,
                    i);

                return;
            }
        }


        // =============================
        // 戻る
        // =============================

        if (m_ui.IsCursorOverBack(
            player))
        {
            // =============================
            // モードセレクトに戻る決定SE
            // =============================

            PlayConfirmSE();


            StartCoroutine(
                BackToModeSelect());

            return;
        }
    }


    // =========================================================
    // Character Select Cancel
    // =========================================================

    private void CancelCharacterSelect(
        int player)
    {
        if (player < 0 ||
            player > 1)
        {
            return;
        }


        m_isSelected[player] =
            false;


        m_selectedCharacters[player] =
            null;

        if (IsMobile())
        {
            StopMobileGameStart();
            m_ui.StopCharacterVoice();

            if (IsVSCPU() && player == 0)
            {
                m_isSelected[1] = false;
                m_selectedCharacters[1] = null;
                m_ui.SetCPUCharacter();
            }
        }


        m_ui.SetReady(
            player,
            false);


        m_ui.ShowNotSelected(
            player);


        m_ui.SetCursorVisible(
            player,
            true);


        Debug.Log(
            $"[CharacterSelect] Player {player + 1} の選択をキャンセルしました。");
    }


    // =========================================================
    // Character Select
    // =========================================================

    private void SelectCharacter(
        int player,
        int characterIndex)
    {
        if (player < 0 ||
            player > 1)
        {
            return;
        }


        if (characterIndex < 0 ||
            characterIndex >= m_characterData.Length)
        {
            return;
        }


        // =============================
        // 選択
        // =============================

        m_isSelected[player] =
            true;


        m_selectedCharacters[player] =
            m_characterData[
                characterIndex];


        // =============================
        // UI
        // =============================

        m_ui.UpdateCharacter(
            player,
            m_characterData[
                characterIndex]);


        m_ui.SetReady(
            player,
            true);


        // =============================
        // Voice
        // =============================

        m_ui.PlayCharacterVoice(
            m_characterData[
                characterIndex]);


        // =============================
        // CPU
        // =============================

        if (IsVSCPU())
        {
            if (player == 0)
            {
                DecideRandomCPUCharacter();

                if (IsMobile())
                {
                    StopMobileGameStart();
                    m_mobileStartCoroutine =
                        StartCoroutine(StartMobileGameCoroutine());
                }
                else
                {
                    StartGame();
                }
            }

            return;
        }


        // =============================
        // VS Player
        // =============================

        if (IsAllSelected())
        {
            StartGame();
        }
    }


    // =========================================================
    // CPU
    // =========================================================

    private void DecideRandomCPUCharacter()
    {
        int random =
            Random.Range(
                0,
                m_characterData.Length);


        m_isSelected[1] =
            true;


        m_selectedCharacters[1] =
            m_characterData[random];


        m_ui.UpdateCharacter(
            1,
            m_characterData[random]);


        m_ui.SetReady(
            1,
            true);
    }


    // =========================================================
    // All Selected
    // =========================================================

    private bool IsAllSelected()
    {
        foreach (bool selected
                 in m_isSelected)
        {
            if (!selected)
            {
                return false;
            }
        }


        return true;
    }


    // =========================================================
    // Start Game
    // =========================================================

    private void StartGame()
    {
        if (m_isSelectionLocked)
            return;


        m_isSelectionLocked =
            true;


        int player1Index =
            FindSelectedCharacterIndex(0);


        int player2Index =
            FindSelectedCharacterIndex(1);


        if (player1Index < 0 ||
            player2Index < 0)
        {
            Debug.LogError(
                "[CharacterSelect] キャラクター情報の取得に失敗しました。");

            m_isSelectionLocked =
                false;

            return;
        }


        GameDataManager.Instance.Player1Character =
            m_characterData[
                player1Index];


        GameDataManager.Instance.Player2Character =
            m_characterData[
                player2Index];


        StartCoroutine(
            StartGameCoroutine());
    }


    // =========================================================
    // Selected Character
    // =========================================================

    private int FindSelectedCharacterIndex(
        int player)
    {
        if (player < 0 ||
            player > 1)
        {
            return -1;
        }


        CharacterData selected =
            m_selectedCharacters[player];


        if (selected == null)
            return -1;


        for (int i = 0;
             i < m_characterData.Length;
             i++)
        {
            if (m_characterData[i] ==
                selected)
            {
                return i;
            }
        }


        return -1;
    }


    // =========================================================
    // Start Game Coroutine
    // =========================================================

    private IEnumerator StartGameCoroutine()
    {
        while (m_ui.IsVoicePlaying())
        {
            yield return null;
        }


        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance.ChangeScene(
                "GamePlayScene");

            yield break;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "GamePlayScene");
        });
    }


    // =========================================================
    // VS CPU
    // =========================================================

    private bool IsVSCPU()
    {
        return
            GameDataManager.Instance.CurrentGameMode
            == GameMode.VSCPU;
    }


    // =========================================================
    // Back
    // =========================================================

    private IEnumerator BackToModeSelect()
    {
        if (m_isSelectionLocked)
            yield break;


        m_isSelectionLocked =
            true;


        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance.ChangeScene(
                "ModeSelectScene");

            yield break;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "ModeSelectScene");
        });


        yield break;
    }


    // =========================================================
    // Mobile Touch
    // =========================================================

    private void UpdateMobileTouch()
    {
        if (Input.touchCount <= 0)
            return;


        Touch touch =
            Input.GetTouch(0);


        if (touch.phase !=
            UnityEngine.TouchPhase.Began)
        {
            return;
        }


        Vector2 tapPosition =
            touch.position;


        int target =
            m_ui.GetCharacterIndexAtScreenPosition(tapPosition);

        if (target >= m_characterData.Length)
            target = MobileNoTarget;

        if (target == MobileNoTarget &&
            m_ui.IsScreenPositionOverBack(tapPosition))
        {
            target = MobileBackTarget;
        }

        // 決定済みのキャラクターは、同じキャラクターのダブルタップで解除する。
        if (m_isSelected[0] && target >= 0 &&
            m_selectedCharacters[0] != m_characterData[target])
        {
            ResetMobileTap();
            return;
        }

        if (!m_isSelected[0] || target != MobileNoTarget)
        {
            m_ui.MoveCursorToScreenPosition(0, tapPosition);
        }

        if (!m_isSelected[0])
        {
            UpdateCharacterPreview(0);
        }

        if (target == MobileNoTarget)
        {
            ResetMobileTap();
            return;
        }

        float currentTime =
            Time.unscaledTime;


        bool isDoubleTap =
            m_lastTapTime >= 0f &&
            m_lastTapTarget == target &&
            currentTime - m_lastTapTime <= m_doubleTapTime;


        m_lastTapTime =
            currentTime;
        m_lastTapTarget = target;


        // =============================
        // 決定
        // =============================

        if (isDoubleTap)
        {
            ResetMobileTap();

            if (target == MobileBackTarget)
            {
                StopMobileGameStart();
                m_ui.StopCharacterVoice();
                PlayConfirmSE();
                StartCoroutine(BackToModeSelect());
            }
            else if (m_isSelected[0])
            {
                CancelCharacterSelect(0);
                UpdateCharacterPreview(0);
            }
            else
            {
                SelectCharacter(0, target);
            }
        }
    }

    private void ResetMobileTap()
    {
        m_lastTapTime = -1f;
        m_lastTapTarget = MobileNoTarget;
    }

    private void StopMobileGameStart()
    {
        if (m_mobileStartCoroutine == null)
            return;

        StopCoroutine(m_mobileStartCoroutine);
        m_mobileStartCoroutine = null;
    }

    private IEnumerator StartMobileGameCoroutine()
    {
        while (m_ui.IsVoicePlaying())
        {
            yield return null;
        }

        float elapsed = 0f;
        float graceTime = Mathf.Max(0f, m_mobileConfirmGraceTime);

        while (elapsed < graceTime)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        m_mobileStartCoroutine = null;

        if (m_isSelected[0] && IsAllSelected())
        {
            StartGame();
        }
    }
}
