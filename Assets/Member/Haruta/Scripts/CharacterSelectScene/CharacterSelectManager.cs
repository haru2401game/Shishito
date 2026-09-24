using System.Collections;
using UnityEngine;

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
    // Mobile
    // =============================

    [Header("モバイル")]
    [SerializeField]
    private float m_doubleTapTime = 0.3f;

    private float m_lastTapTime = -1f;


    // =============================
    // Selection
    // =============================

    /// <summary>
    /// 各プレイヤーがキャラクターを
    /// 決定済みかどうか
    /// </summary>
    private bool[] m_isSelected =
    {
        false,
        false
    };


    /// <summary>
    /// 各プレイヤーが選択した
    /// キャラクター
    /// </summary>
    private CharacterData[] m_selectedCharacters =
    {
        null,
        null
    };


    // =============================
    // Selection Lock
    // =============================

    /// <summary>
    /// シーン遷移などを開始したあとに
    /// 入力を受け付けないようにする
    /// </summary>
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
        // Keyboard
        // =============================

        UpdateSelect();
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


    // =============================
    // 1P Input
    // =============================

    private void UpdatePlayer1Input()
    {
        // =============================
        // キーボード移動
        // =============================

        if (!m_isSelected[0])
        {
            Vector2 direction =
                Vector2.zero;


            if (Input.GetKey(KeyCode.W))
                direction.y += 1f;

            if (Input.GetKey(KeyCode.S))
                direction.y -= 1f;

            if (Input.GetKey(KeyCode.A))
                direction.x -= 1f;

            if (Input.GetKey(KeyCode.D))
                direction.x += 1f;


            if (direction.sqrMagnitude > 0f)
            {
                m_ui.MoveCursor(
                    0,
                    direction);
            }


            // =============================
            // Character Preview
            // =============================

            UpdateCharacterPreview(0);
        }


        // =============================
        // キーボード決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ConfirmCursor(0);
        }
    }


    // =============================
    // 2P Input
    // =============================

    private void UpdatePlayer2Input()
    {
        // =============================
        // キーボード移動
        // =============================

        if (!m_isSelected[1])
        {
            Vector2 direction =
                Vector2.zero;


            if (Input.GetKey(KeyCode.UpArrow))
                direction.y += 1f;

            if (Input.GetKey(KeyCode.DownArrow))
                direction.y -= 1f;

            if (Input.GetKey(KeyCode.LeftArrow))
                direction.x -= 1f;

            if (Input.GetKey(KeyCode.RightArrow))
                direction.x += 1f;


            if (direction.sqrMagnitude > 0f)
            {
                m_ui.MoveCursor(
                    1,
                    direction);
            }


            // =============================
            // Character Preview
            // =============================

            UpdateCharacterPreview(1);
        }


        // =============================
        // キーボード決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Return))
        {
            ConfirmCursor(1);
        }
    }


    // =============================
    // Character Preview
    // =============================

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


        m_ui.ShowNotSelected(
            player);
    }


    // =============================
    // Confirm
    // =============================

    private void ConfirmCursor(
        int player)
    {
        if (player < 0 ||
            player > 1)
        {
            return;
        }


        // =============================
        // すでに決定済み
        // =============================

        if (m_isSelected[player])
        {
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
        // 戻る判定
        // =============================

        if (m_ui.IsCursorOverBack(
            player))
        {
            StartCoroutine(
                BackToModeSelect());

            return;
        }
    }


    // =============================
    // Character Select Cancel
    // =============================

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


        m_ui.SetReady(
            player,
            false);


        m_ui.ShowNotSelected(
            player);


        m_ui.SetCursorVisible(
            player,
            true);
    }


    // =============================
    // Character Select
    // =============================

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


        m_isSelected[player] =
            true;


        m_selectedCharacters[player] =
            m_characterData[
                characterIndex];


        m_ui.UpdateCharacter(
            player,
            m_characterData[
                characterIndex]);


        m_ui.SetReady(
            player,
            true);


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

                StartGame();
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


    // =============================
    // CPU
    // =============================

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


    // =============================
    // All Ready
    // =============================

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


    // =============================
    // Game Start
    // =============================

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


    // =============================
    // Selected Character
    // =============================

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


    // =============================
    // Game Start Coroutine
    // =============================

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


    // =============================
    // VS CPU
    // =============================

    private bool IsVSCPU()
    {
        return
            GameDataManager.Instance.CurrentGameMode
            == GameMode.VSCPU;
    }


    // =============================
    // Back
    // =============================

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


    // =============================
    // Mobile Touch
    // =============================

    private void UpdateMobileTouch()
    {
        if (Input.touchCount <= 0)
            return;


        Touch touch =
            Input.GetTouch(0);


        if (touch.phase !=
            TouchPhase.Began)
        {
            return;
        }


        // =============================
        // タップ位置
        // =============================

        Vector2 tapPosition =
            touch.position;


        // =============================
        // カーソル移動
        // =============================

        m_ui.MoveCursorToScreenPosition(
            0,
            tapPosition);


        // =============================
        // ダブルタップ判定
        // =============================

        float currentTime =
            Time.unscaledTime;


        bool isDoubleTap =
            currentTime -
            m_lastTapTime <=
            m_doubleTapTime;


        m_lastTapTime =
            currentTime;


        // =============================
        // 決定
        // =============================

        if (isDoubleTap)
        {
            ConfirmCursor(0);

            m_lastTapTime =
                -1f;
        }
    }
}