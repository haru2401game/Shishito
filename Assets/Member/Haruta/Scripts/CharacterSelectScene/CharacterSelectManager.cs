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

    [SerializeField]
    private GameObject m_mobileCanvas;

    [Header("キャラクター")]
    [SerializeField]
    private CharacterData[] m_characterData;

    [SerializeField]
    private CharacterSelectUI m_ui;


    // =============================
    // Select
    // =============================

    private enum SelectArea
    {
        Character,
        Back
    }

    public enum MobileInput
    {
        Up,
        Down,
        Left,
        Right,
        Success
    }


    private SelectArea[] m_currentArea =
    {
        SelectArea.Character,
        SelectArea.Character
    };


    // =============================
    // Network
    // =============================

    private bool m_isNetworkInitialized;


    // =============================
    // 選択位置
    // =============================

    private Vector2Int[] m_selectPosition =
    {
        new Vector2Int(0, 0),
        new Vector2Int(0, 0)
    };


    // =============================
    // 初回入力
    // =============================

    private bool[] m_isFirstInput =
    {
        false,
        false
    };


    // =============================
    // Ready
    // =============================

    private bool[] m_isSelected =
    {
        false,
        false
    };


    private bool m_isSelectionLocked;


    // =============================
    // Character Index
    // =============================

    private int GetCharacterIndex(int player)
    {
        if (player < 0 || player > 1)
            return -1;

        if (m_characterData == null ||
            m_characterData.Length == 0)
            return -1;

        int x =
            m_selectPosition[player].x;

        int y =
            m_selectPosition[player].y;


        int index =
            y * 4 + x;


        if (index < 0 ||
            index >= m_characterData.Length)
        {
            return -1;
        }


        return index;
    }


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
        // UI初期化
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


        m_ui.Initialize(
            m_characterData);


        UpdateCharacterUIWithoutCursor(0);
        UpdateCharacterUIWithoutCursor(1);

        UpdateBackUI();


        // =============================
        // CPU
        // =============================

        if (IsVSCPU())
        {
            m_ui.SetCPUCharacter();
        }


        // =============================
        // Mobile
        // =============================

        if (m_mobileCanvas != null)
        {
            m_mobileCanvas.SetActive(
                IsMobile());
        }


        // =============================
        // Fade
        // =============================

        if (FadeManager.Instance != null)
        {
            FadeManager.Instance.FadeIn();
        }


        // =============================
        // Online
        // =============================

        if (IsOnline())
        {
            Debug.Log(
                "[CharacterSelect] Onlineモードです。");

            StartCoroutine(
                WaitForOnlineGameData());
        }
        else
        {
            Debug.Log(
                "[CharacterSelect] Offlineモードです。");
        }
    }


    // =============================
    // OnlineGameData待機
    // =============================

    private IEnumerator WaitForOnlineGameData()
    {
        Debug.Log(
            "[CharacterSelect] OnlineGameData待機開始");


        float waitTime = 0f;

        const float maxWaitTime = 10f;


        while (OnlineGameData.Instance == null)
        {
            waitTime += Time.deltaTime;


            if (waitTime >= maxWaitTime)
            {
                Debug.LogError(
                    "[CharacterSelect] " +
                    "10秒経過してもOnlineGameDataが見つかりません。");

                yield break;
            }


            yield return null;
        }


        Debug.Log(
            "[CharacterSelect] OnlineGameData Instance取得");


        // Runnerが有効になるまで待つ

        OnlineGameData network =
            OnlineGameData.Instance;


        while (network.Runner == null ||
               !network.Runner.IsRunning)
        {
            waitTime += Time.deltaTime;


            if (waitTime >= maxWaitTime)
            {
                Debug.LogError(
                    "[CharacterSelect] " +
                    "OnlineGameDataは存在しますが、Runnerが有効になりません。");

                yield break;
            }


            yield return null;
        }


        Debug.Log(
            "[CharacterSelect] Runner準備完了\n" +
            $"IsServer = {network.Runner.IsServer}\n" +
            $"LocalPlayer = {network.Runner.LocalPlayer}\n" +
            $"P1Character = {network.Player1Character}\n" +
            $"P2Character = {network.Player2Character}\n" +
            $"P1Ready = {network.Player1Ready}\n" +
            $"P2Ready = {network.Player2Ready}");


        InitializeOnline();


        m_isNetworkInitialized = true;


        Debug.Log(
            "[CharacterSelect] Online初期化完了");
    }


    // =============================
    // Online初期化
    // =============================

    private void InitializeOnline()
    {
        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
        {
            Debug.LogError(
                "[CharacterSelect] OnlineGameDataがありません。");

            return;
        }


        int player =
            network.LocalPlayerIndex;


        if (player < 0 ||
            player > 1)
        {
            Debug.LogError(
                "[CharacterSelect] " +
                $"LocalPlayerIndexが不正です : {player}");

            return;
        }


        Debug.Log(
            "[CharacterSelect] " +
            $"自分は{player + 1}P");


        // =============================
        // 自分の選択状態
        // =============================

        int networkCharacter =
            network.GetCharacter(player);


        if (networkCharacter >= 0 &&
            networkCharacter < m_characterData.Length)
        {
            m_selectPosition[player] =
                new Vector2Int(
                    networkCharacter % 4,
                    networkCharacter / 4);
        }
        else
        {
            m_selectPosition[player] =
                new Vector2Int(0, 0);


            // 初期キャラクターをネットワークへ登録
            network.ChangeCharacter(0);
        }


        m_isFirstInput[player] =
            false;


        m_isSelected[player] =
            network.GetReady(player);


        m_currentArea[player] =
            SelectArea.Character;


        // =============================
        // UI
        // =============================

        UpdateCharacterUIWithoutCursor(0);
        UpdateCharacterUIWithoutCursor(1);


        m_ui.SetReady(
            0,
            network.Player1Ready);

        m_ui.SetReady(
            1,
            network.Player2Ready);


        UpdateBackUI();


        Debug.Log(
            "[CharacterSelect] Onlineキャラクター選択開始 : " +
            $"{player + 1}P");
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        if (m_isSelectionLocked)
            return;


        if (IsOnline())
        {
            if (!m_isNetworkInitialized)
                return;


            UpdateOnlineSelect();

            UpdateOnlineNetworkState();

            return;
        }


        UpdateSelect();
    }


    // =============================
    // Online Select
    // =============================

    private void UpdateOnlineSelect()
    {
        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
            return;


        int player =
            network.LocalPlayerIndex;


        if (player < 0 ||
            player > 1)
            return;


        // =============================
        // 初回入力
        // =============================

        if (!m_isFirstInput[player])
        {
            bool input =
                Input.GetKeyDown(KeyCode.A) ||
                Input.GetKeyDown(KeyCode.D) ||
                Input.GetKeyDown(KeyCode.W) ||
                Input.GetKeyDown(KeyCode.S) ||
                Input.GetKeyDown(KeyCode.LeftArrow) ||
                Input.GetKeyDown(KeyCode.RightArrow) ||
                Input.GetKeyDown(KeyCode.UpArrow) ||
                Input.GetKeyDown(KeyCode.DownArrow);


            if (input)
            {
                m_isFirstInput[player] = true;

                m_currentArea[player] =
                    SelectArea.Character;


                UpdateCharacterUI(player);

                UpdateBackUI();


                Debug.Log(
                    $"[CharacterSelect] " +
                    $"{player + 1}P 初回入力");
            }
        }


        // Ready後は操作禁止
        if (m_isSelected[player])
            return;


        // =============================
        // Back
        // =============================

        if (m_currentArea[player] ==
            SelectArea.Back)
        {
            if (Input.GetKeyDown(KeyCode.S) ||
                Input.GetKeyDown(KeyCode.DownArrow))
            {
                m_currentArea[player] =
                    SelectArea.Character;

                m_selectPosition[player].y =
                    0;


                UpdateCharacterUI(player);

                UpdateBackUI();

                return;
            }


            if (Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return))
            {
                StartCoroutine(
                    BackToModeSelect());

                return;
            }


            return;
        }


        // =============================
        // 左
        // =============================

        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveSelect(
                player,
                -1,
                0);
        }


        // =============================
        // 右
        // =============================

        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveSelect(
                player,
                1,
                0);
        }


        // =============================
        // 上
        // =============================

        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
        {
            MoveSelect(
                player,
                0,
                -1);
        }


        // =============================
        // 下
        // =============================

        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
        {
            MoveSelect(
                player,
                0,
                1);
        }


        // =============================
        // 決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            ToggleOnlineSelect(player);
        }
    }


    // =============================
    // Network State
    // =============================

    private void UpdateOnlineNetworkState()
    {
        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
            return;


        // =============================
        // P1
        // =============================

        UpdateRemotePlayerState(
            network,
            0);


        // =============================
        // P2
        // =============================

        UpdateRemotePlayerState(
            network,
            1);


        UpdateBackUI();


        // =============================
        // 両者Ready
        // =============================

        if (network.IsBothReady())
        {
            Debug.Log(
                "[CharacterSelect] " +
                "両プレイヤーReady");


            if (network.Runner != null &&
                network.Runner.IsServer)
            {
                StartOnlineGame();
            }
        }
    }


    private void UpdateRemotePlayerState(
        OnlineGameData network,
        int player)
    {
        int character =
            network.GetCharacter(player);


        if (character >= 0 &&
            character < m_characterData.Length)
        {
            // 自分以外だけネットワーク値でカーソルを更新
            if (network.LocalPlayerIndex != player)
            {
                Vector2Int position =
                    new Vector2Int(
                        character % 4,
                        character / 4);


                if (m_selectPosition[player] != position)
                {
                    m_selectPosition[player] =
                        position;


                    UpdateCharacterUI(player);
                }
            }
        }


        bool ready =
            network.GetReady(player);


        if (m_isSelected[player] != ready)
        {
            m_isSelected[player] =
                ready;


            m_ui.SetReady(
                player,
                ready);
        }
    }


    // =============================
    // Online Game Start
    // =============================

    private void StartOnlineGame()
    {
        if (m_isSelectionLocked)
            return;


        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
            return;


        if (network.Runner == null)
            return;


        if (!network.Runner.IsServer)
            return;


        if (!network.IsBothReady())
            return;


        int player1 =
            network.Player1Character;

        int player2 =
            network.Player2Character;


        if (player1 < 0 ||
            player1 >= m_characterData.Length ||
            player2 < 0 ||
            player2 >= m_characterData.Length)
        {
            Debug.LogError(
                "[CharacterSelect] " +
                $"キャラクター値が不正です P1={player1}, P2={player2}");

            return;
        }


        m_isSelectionLocked = true;


        StartCoroutine(
            StartOnlineGameCoroutine());
    }


    private IEnumerator StartOnlineGameCoroutine()
    {
        while (m_ui.IsVoicePlaying())
        {
            yield return null;
        }


        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
            yield break;


        if (network.Runner == null ||
            !network.Runner.IsServer)
            yield break;


        int player1Index =
            network.Player1Character;

        int player2Index =
            network.Player2Character;


        if (player1Index < 0 ||
            player1Index >= m_characterData.Length ||
            player2Index < 0 ||
            player2Index >= m_characterData.Length)
        {
            Debug.LogError(
                "[CharacterSelect] " +
                "キャラクター選択値が不正です。");

            m_isSelectionLocked = false;

            yield break;
        }


        GameDataManager.Instance.Player1Character =
            m_characterData[player1Index];

        GameDataManager.Instance.Player2Character =
            m_characterData[player2Index];


        Debug.Log(
            "[CharacterSelect] " +
            $"Game開始 P1={player1Index}, P2={player2Index}");


        FadeManager.Instance.FadeOut(() =>
        {
            if (network.Runner != null &&
                network.Runner.IsServer)
            {
                network.Runner.LoadScene(
                    "GamePlayScene",
                    UnityEngine.SceneManagement.LoadSceneMode.Single);
            }
        });
    }


    // =============================
    // Offline Select
    // =============================

    private void UpdateSelect()
    {
        // =============================
        // 1P 初回入力
        // =============================

        if (!m_isFirstInput[0])
        {
            if (Input.anyKeyDown)
            {
                m_isFirstInput[0] = true;

                m_selectPosition[0] =
                    new Vector2Int(0, 0);

                m_currentArea[0] =
                    SelectArea.Character;


                UpdateCharacterUI(0);

                UpdateBackUI();
            }
        }


        // =============================
        // 1P
        // =============================

        if (!m_isSelected[0])
        {
            if (m_currentArea[0] ==
                SelectArea.Back)
            {
                if (Input.GetKeyDown(KeyCode.S))
                {
                    m_currentArea[0] =
                        SelectArea.Character;

                    m_selectPosition[0].y =
                        0;

                    UpdateCharacterUI(0);

                    UpdateBackUI();

                    return;
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    MoveSelect(
                        0,
                        0,
                        -1);

                    return;
                }


                if (Input.GetKeyDown(KeyCode.S))
                {
                    MoveSelect(
                        0,
                        0,
                        1);

                    return;
                }
            }
        }


        // =============================
        // 2P 初回入力
        // =============================

        if (!IsVSCPU())
        {
            if (!m_isFirstInput[1])
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow) ||
                    Input.GetKeyDown(KeyCode.RightArrow) ||
                    Input.GetKeyDown(KeyCode.UpArrow) ||
                    Input.GetKeyDown(KeyCode.DownArrow))
                {
                    m_isFirstInput[1] = true;

                    m_selectPosition[1] =
                        new Vector2Int(0, 0);

                    m_currentArea[1] =
                        SelectArea.Character;


                    UpdateCharacterUI(1);

                    UpdateBackUI();
                }
            }
        }


        // =============================
        // 2P
        // =============================

        if (!IsVSCPU())
        {
            if (!m_isSelected[1])
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    MoveSelect(
                        1,
                        -1,
                        0);
                }

                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    MoveSelect(
                        1,
                        1,
                        0);
                }

                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    MoveSelect(
                        1,
                        0,
                        -1);
                }

                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    MoveSelect(
                        1,
                        0,
                        1);
                }
            }
        }


        // =============================
        // 1P左右
        // =============================

        if (m_currentArea[0] ==
            SelectArea.Character)
        {
            if (!m_isSelected[0])
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    MoveSelect(
                        0,
                        -1,
                        0);
                }


                if (Input.GetKeyDown(KeyCode.D))
                {
                    MoveSelect(
                        0,
                        1,
                        0);
                }
            }
        }


        // =============================
        // 1P決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (m_currentArea[0] ==
                SelectArea.Back)
            {
                StartCoroutine(
                    BackToModeSelect());

                return;
            }


            ToggleSelect(0);
        }


        // =============================
        // 2P決定
        // =============================

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (m_currentArea[1] ==
                SelectArea.Back)
            {
                StartCoroutine(
                    BackToModeSelect());

                return;
            }


            ToggleSelect(1);
        }
    }


    // =============================
    // Select Move
    // =============================

    private void MoveSelect(
        int player,
        int x,
        int y)
    {
        if (player < 0 ||
            player > 1)
            return;


        Vector2Int pos =
            m_selectPosition[player];


        pos.x += x;
        pos.y += y;


        // =============================
        // 左右ループ
        // =============================

        if (pos.x < 0)
            pos.x = 3;

        if (pos.x > 3)
            pos.x = 0;


        // =============================
        // 上へ行ったらBack
        // =============================

        if (pos.y < 0)
        {
            m_currentArea[player] =
                SelectArea.Back;


            UpdateBackUI();

            return;
        }


        // =============================
        // 下限
        // =============================

        if (pos.y > 1)
            pos.y = 1;


        m_selectPosition[player] =
            pos;


        UpdateCharacterUI(player);


        // =============================
        // Online
        // =============================

        if (IsOnline())
        {
            OnlineGameData network =
                OnlineGameData.Instance;


            if (network == null)
                return;


            int localPlayer =
                network.LocalPlayerIndex;


            // 自分のカーソルだけ送信
            if (player != localPlayer)
                return;


            int index =
                GetCharacterIndex(player);


            if (index >= 0)
            {
                network.ChangeCharacter(index);
            }
        }
    }


    // =============================
    // UI
    // =============================

    private void UpdateCharacterUI(
        int player)
    {
        int index =
            GetCharacterIndex(player);


        if (index < 0)
        {
            m_ui.ShowNotSelected(player);

            return;
        }


        m_ui.UpdateCharacter(
            player,
            m_characterData[index],
            index);
    }


    private void UpdateCharacterUIWithoutCursor(
        int player)
    {
        int index =
            GetCharacterIndex(player);


        if (index < 0)
            return;


        m_ui.UpdateCharacterWithoutCursor(
            player,
            m_characterData[index]);
    }


    // =============================
    // Offline Ready
    // =============================

    private void ToggleSelect(
        int player)
    {
        int index =
            GetCharacterIndex(player);


        if (index < 0)
            return;


        m_isSelected[player] =
            !m_isSelected[player];


        m_ui.SetReady(
            player,
            m_isSelected[player]);


        if (m_isSelected[player])
        {
            m_ui.PlayCharacterVoice(
                m_characterData[index]);
        }


        // =============================
        // CPU
        // =============================

        if (IsVSCPU())
        {
            if (player == 0 &&
                m_isSelected[0])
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
    // Online Ready
    // =============================

    private void ToggleOnlineSelect(
        int player)
    {
        if (!IsOnline())
            return;


        OnlineGameData network =
            OnlineGameData.Instance;


        if (network == null)
            return;


        int localPlayer =
            network.LocalPlayerIndex;


        if (player != localPlayer)
            return;


        int index =
            GetCharacterIndex(player);


        if (index < 0)
            return;


        bool newReady =
            !m_isSelected[player];


        m_isSelected[player] =
            newReady;


        m_ui.SetReady(
            player,
            newReady);


        if (newReady)
        {
            m_ui.PlayCharacterVoice(
                m_characterData[index]);
        }


        network.ChangeCharacter(index);

        network.SetReady(
            newReady);


        Debug.Log(
            "[CharacterSelect] " +
            $"{player + 1}P Ready={newReady}");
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


        m_selectPosition[1] =
            new Vector2Int(
                random % 4,
                random / 4);


        m_isSelected[1] =
            true;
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
                return false;
        }


        return true;
    }


    // =============================
    // Offline Game
    // =============================

    private void StartGame()
    {
        m_isSelectionLocked =
            true;


        GameDataManager.Instance.Player1Character =
            m_characterData[
                GetCharacterIndex(0)];


        GameDataManager.Instance.Player2Character =
            m_characterData[
                GetCharacterIndex(1)];


        StartCoroutine(
            StartGameCoroutine());
    }


    private IEnumerator StartGameCoroutine()
    {
        while (m_ui.IsVoicePlaying())
        {
            yield return null;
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
    // Back UI
    // =============================

    private void UpdateBackUI()
    {
        bool backSelected =
            m_currentArea[0] ==
                SelectArea.Back ||
            (!IsVSCPU() &&
             m_currentArea[1] ==
                SelectArea.Back);


        m_ui.UpdateBack(
            backSelected,
            m_isFirstInput[0],
            !IsVSCPU() &&
            m_isFirstInput[1]);
    }


    // =============================
    // Back
    // =============================

    private IEnumerator BackToModeSelect()
    {
        m_isSelectionLocked =
            true;


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "ModeSelectScene");
        });


        yield break;
    }


    // =============================
    // Mobile
    // =============================

    public void OnMobileInput(
        MobileInput input)
    {
        if (!IsMobile())
            return;


        if (IsOnline())
        {
            // オンライン中はスマホ側も1Pだけ操作
            if (!m_isNetworkInitialized)
                return;


            OnlineGameData network =
                OnlineGameData.Instance;


            if (network == null)
                return;


            if (network.LocalPlayerIndex != 0)
                return;
        }


        switch (input)
        {
            case MobileInput.Up:

                MoveSelect(
                    0,
                    0,
                    -1);

                break;


            case MobileInput.Down:

                if (m_currentArea[0] ==
                    SelectArea.Back)
                {
                    m_currentArea[0] =
                        SelectArea.Character;

                    m_selectPosition[0].y =
                        0;

                    UpdateCharacterUI(0);
                }
                else
                {
                    MoveSelect(
                        0,
                        0,
                        1);
                }

                break;


            case MobileInput.Left:

                if (m_currentArea[0] ==
                    SelectArea.Character)
                {
                    MoveSelect(
                        0,
                        -1,
                        0);
                }

                break;


            case MobileInput.Right:

                if (m_currentArea[0] ==
                    SelectArea.Character)
                {
                    MoveSelect(
                        0,
                        1,
                        0);
                }

                break;


            case MobileInput.Success:

                if (m_currentArea[0] ==
                    SelectArea.Back)
                {
                    StartCoroutine(
                        BackToModeSelect());
                }
                else
                {
                    if (IsOnline())
                    {
                        if (!m_isSelected[0])
                        {
                            ToggleOnlineSelect(0);
                        }
                    }
                    else
                    {
                        if (!m_isSelected[0])
                        {
                            ToggleSelect(0);
                        }
                    }
                }

                break;
        }


        UpdateBackUI();
    }


    // =============================
    // Mode
    // =============================

    private bool IsOnline()
    {
        return
            GameDataManager.Instance.CurrentGameMode
            == GameMode.Online;
    }
}