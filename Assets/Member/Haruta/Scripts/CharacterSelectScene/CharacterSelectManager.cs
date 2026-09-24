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
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        if (m_isSelectionLocked)
            return;

        UpdateSelect();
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
    // Ready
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
    // Game Start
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
                    if (!m_isSelected[0])
                    {
                        ToggleSelect(0);
                    }
                }

                break;
        }

        UpdateBackUI();
    }
}