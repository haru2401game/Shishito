using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectSceneManager : SceneManagerBase
{
    private static CharacterSelectSceneManager m_instance;
    public static CharacterSelectSceneManager Instance => m_instance;

    private enum SelectArea
    {
        Character,
        Back
    }

    private SelectArea[] m_currentArea =
{
    SelectArea.Character,
    SelectArea.Character
};

    [Header("キャラクター")]
    [SerializeField]
    private CharacterData[] m_characterData;

    [SerializeField]
    private Image[] m_characterIcons;


    [Header("キャラクター表示")]
    [SerializeField]
    private Image[] m_characterFullImages;

    [SerializeField]
    private TMP_Text[] m_characterNames;

    [SerializeField]
    private TMP_Text[] m_characterDescriptions;


    [Header("選択カーソル")]
    [SerializeField]
    private RectTransform[] m_selectFrames;


    // CPU専用カーソル
    [SerializeField]
    private RectTransform m_cpuSelectFrame;


    [Header("Ready表示")]
    [SerializeField]
    private Image[] m_readyImages;

    [SerializeField]
    private Sprite m_notReadySprite;

    [SerializeField]
    private Sprite m_readySprite;


    [Header("未選択画像")]
    [SerializeField]
    private Sprite m_1PNotSelectedCharacterImage;

    [SerializeField]
    private Sprite m_2PNotSelectedCharacterImage;

    [Header("戻る")]
    [SerializeField]
    private Image m_backImage;

    [SerializeField]
    private Color m_normalColor = Color.white;

    [SerializeField]
    private Color m_selectedColor = Color.yellow;

    // 選択位置
    private Vector2Int[] m_selectPosition =
    {
    new Vector2Int(0,0),
    new Vector2Int(0,0)
};


    // 戻る選択中
    private bool[] m_isBackSelected =
    {
        false,
        false
    };

    // 初回選択済み
    private bool[] m_isFirstInput =
    {
        false,
        false
    };


    // Ready状態
    private bool[] m_isSelected = new bool[2];


    private bool m_isSelectionLocked = false;

    private int GetCharacterIndex(int player)
    {
        int x = m_selectPosition[player].x;
        int y = m_selectPosition[player].y;


        int index =
            y * 4 + x;


        if (index >= m_characterData.Length)
            return -1;


        return index;
    }

    // CPU選択フェーズ
    // 0 = 1P選択
    // 1 = CPU選択
    private int m_cpuSelectPhase = 0;



    [Header("SE")]
    [SerializeField]
    private AudioSource m_audioSource;



    protected override void Awake()
    {
        if (m_instance != null && m_instance != this)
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

        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }


        InitializeCharacterIcons();


        // 初期UIのみ更新（カーソル非表示）
        UpdateCharacterUIWithoutCursor(0);
        UpdateCharacterUIWithoutCursor(1);


        SetReadyImage(0);
        SetReadyImage(1);


        // カーソル非表示
        m_selectFrames[0].gameObject.SetActive(false);
        m_selectFrames[1].gameObject.SetActive(false);
        m_cpuSelectFrame.gameObject.SetActive(false);


        UpdateBackUI();
    }



    private void Update()
    {
        if (m_isSelectionLocked)
            return;



        if (IsVSCPU())
        {
            UpdateCPUSelect();
        }
        else
        {
            UpdatePlayerSelect();
        }
    }



    /// <summary>
    /// VSPlayer選択処理
    /// </summary>
    private void UpdatePlayerSelect()
    {
        // =======================
        // 1P 戻る・上下移動
        // =======================

        // 初回入力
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

            return;
        }

        if (!m_isSelected[0])
        {
            if (m_currentArea[0] == SelectArea.Back)
            {
                if (Input.GetKeyDown(KeyCode.S))
                {
                    m_currentArea[0] = SelectArea.Character;

                    m_selectPosition[0].y = 0;

                    UpdateCharacterUI(0);
                    UpdateBackUI();

                    return;
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    MoveSelect(0, 0, -1);
                    return;
                }


                if (Input.GetKeyDown(KeyCode.S))
                {
                    MoveSelect(0, 0, 1);
                    return;
                }
            }
        }



        // =======================
        // 2P 戻る・上下移動
        // =======================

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

            return;
        }

        if (!m_isSelected[1])
        {
            if (m_currentArea[1] == SelectArea.Back)
            {
                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    m_currentArea[1] =
                        SelectArea.Character;

                    m_selectPosition[1].y = 0;

                    UpdateCharacterUI(1);
                    UpdateBackUI();

                    return;
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    MoveSelect(1, 0, -1);
                    return;
                }


                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    MoveSelect(1, 0, 1);
                    return;
                }
            }
        }

        // 1P
        if (m_currentArea[0] == SelectArea.Character)
        {
            if (!m_isSelected[0])
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    MoveSelect(0, -1, 0);
                }


                if (Input.GetKeyDown(KeyCode.D))
                {
                    MoveSelect(0, 1, 0);
                }
            }
        }



        // 2P
        if (!m_isSelected[1])
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                MoveSelect(1, -1, 0);
            }


            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                MoveSelect(1, 1, 0);
            }
        }



        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (m_currentArea[0] == SelectArea.Back)
            {
                StartCoroutine(
                    BackToModeSelect());

                return;
            }

            ToggleSelect(0);
        }


        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (m_currentArea[1] == SelectArea.Back)
            {
                StartCoroutine(
                    BackToModeSelect());

                return;
            }

            ToggleSelect(1);
        }
    }



    /// <summary>
    /// VSCPU選択処理
    /// </summary>
    private void UpdateCPUSelect()
    {
        int player = m_cpuSelectPhase;


        if (m_isSelected[player])
            return;

        if (!m_isFirstInput[player])
        {
            if (Input.anyKeyDown)
            {
                m_isFirstInput[player] = true;

                m_selectPosition[player] =
                    new Vector2Int(0, 0);


                m_currentArea[player] =
                    SelectArea.Character;


                UpdateCharacterUI(player);

                UpdateBackUI();
            }

            return;
        }

        // 戻る選択中
        if (m_currentArea[player] == SelectArea.Back)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                m_currentArea[player] = SelectArea.Character;
                m_selectPosition[player].y = 0; // 1行目へ戻す
                UpdateCharacterUI(player);
                UpdateBackUI();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartCoroutine(BackToModeSelect());
                return;
            }

            return;
        }



        // 左右移動
        if (Input.GetKeyDown(KeyCode.A))
        {
            MoveSelect(player, -1, 0);
        }


        if (Input.GetKeyDown(KeyCode.D))
        {
            MoveSelect(player, 1, 0);
        }



        // 上下移動
        if (Input.GetKeyDown(KeyCode.W))
        {
            MoveSelect(player, 0, -1);
        }


        if (Input.GetKeyDown(KeyCode.S))
        {
            MoveSelect(player, 0, 1);
        }



        // 決定
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 戻るを選択中
            if (m_currentArea[player] == SelectArea.Back)
            {
                StartCoroutine(BackToModeSelect());
                return;
            }

            ToggleSelect(player);

            if (m_isSelected[player] &&
                player == 0)
            {
                m_cpuSelectPhase = 1;

                m_cpuSelectFrame.gameObject.SetActive(true);

                UpdateCharacterUI(1);
            }
        }
    }

    /// <summary>
    /// キャラクター移動
    /// </summary>
    private void MoveSelect(
        int player,
        int x,
        int y)
    {
        Vector2Int pos =
            m_selectPosition[player];


        pos.x += x;
        pos.y += y;



        // 左右4列ループ
        if (pos.x < 0)
            pos.x = 3;

        if (pos.x > 3)
            pos.x = 0;



        // 上段から上へ行ったら戻る
        if (pos.y < 0)
        {
            m_currentArea[player] = SelectArea.Back;

            UpdateBackUI();

            return;
        }



        // 下段より下には行かない
        if (pos.y > 1)
            pos.y = 1;



        m_selectPosition[player] = pos;


        UpdateCharacterUI(player);
    }

    /// <summary>
    /// UI更新
    /// </summary>
    private void UpdateCharacterUI(int player)
    {
        int index =
            GetCharacterIndex(player);


        // 未選択
        if (index < 0)
        {
            if (player == 0)
            {
                m_characterFullImages[player].sprite =
                    m_1PNotSelectedCharacterImage;
            }
            else
            {
                m_characterFullImages[player].sprite =
                    m_2PNotSelectedCharacterImage;
            }


            m_characterNames[player].text =
                "[未選択]";


            m_characterDescriptions[player].text =
                "選択されていません";



            if (IsVSCPU() && player == 1)
            {
                m_cpuSelectFrame.gameObject
                    .SetActive(false);
            }
            else
            {
                m_selectFrames[player]
                    .gameObject.SetActive(false);
            }


            return;
        }



        CharacterData data =
            m_characterData[index];



        m_characterFullImages[player].sprite =
            data.CharacterFullImage;


        m_characterNames[player].text =
            data.CharacterName;


        m_characterDescriptions[player].text =
            data.Description;



        // CPUカーソル
        // VSCPU
        if (IsVSCPU())
        {
            if (player == 0)
            {
                m_selectFrames[0].position =
                    m_characterIcons[index].rectTransform.position;
            }
            else
            {
                m_cpuSelectFrame.position =
                    m_characterIcons[index].rectTransform.position;
            }
        }
        // VSPlayer
        else
        {
            m_selectFrames[player].position =
                m_characterIcons[index].rectTransform.position;
        }
    }

    private void UpdateCharacterUIWithoutCursor(int player)
    {
        int index = GetCharacterIndex(player);


        if (index < 0)
            return;


        CharacterData data =
            m_characterData[index];


        m_characterFullImages[player].sprite =
            data.CharacterFullImage;


        m_characterNames[player].text =
            data.CharacterName;


        m_characterDescriptions[player].text =
            data.Description;
    }


    /// <summary>
    /// 選択決定
    /// </summary>
    private void ToggleSelect(int player)
    {
        int index = GetCharacterIndex(player);

        if (index < 0)
            return;


        m_isSelected[player] =
            !m_isSelected[player];


        SetReadyImage(player);


        if (m_isSelected[player])
        {
            PlayCharacterVoice(
                m_characterData[index]
            );
        }


        if (IsAllSelected())
        {
            StartGame();
        }
    }




    private void SetReadyImage(int player)
    {
        m_readyImages[player].sprite =
            m_isSelected[player]
            ? m_readySprite
            : m_notReadySprite;
    }




    private void PlayCharacterVoice(
        CharacterData data)
    {
        if (m_audioSource == null)
            return;


        if (data == null)
            return;


        if (data.CharacterVoice == null)
            return;



        m_audioSource.PlayOneShot(
            data.CharacterVoice);
    }




    private bool IsAllSelected()
    {
        foreach (bool selected in m_isSelected)
        {
            if (!selected)
                return false;
        }


        return true;
    }




    private void StartGame()
    {
        m_isSelectionLocked = true;


        GameDataManager.Instance.Player1Character =
            m_characterData[
                GetCharacterIndex(0)
            ];


        GameDataManager.Instance.Player2Character =
            m_characterData[
                GetCharacterIndex(1)
            ];


        StartCoroutine(StartGameCoroutine());
    }

    private IEnumerator StartGameCoroutine()
    {
        while (m_audioSource != null && m_audioSource.isPlaying)
        {
            yield return null;
        }

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene("GamePlayScene");
        });
    }


    private void InitializeCharacterIcons()
    {
        for (int i = 0; i < m_characterIcons.Length; i++)
        {
            if (i >= m_characterData.Length)
                break;


            m_characterIcons[i].sprite =
                m_characterData[i].CharacterImage;
        }
    }




    private bool IsVSCPU()
    {
        return GameDataManager.Instance.CurrentGameMode
            == GameMode.VSCPU;
    }

    private void UpdateBackUI()
    {
        bool backSelected =
            m_currentArea[0] == SelectArea.Back ||
            m_currentArea[1] == SelectArea.Back;

        m_backImage.color =
            backSelected
            ? m_selectedColor
            : m_normalColor;

        if (IsVSCPU())
        {
            // 1Pカーソル
            m_selectFrames[0].gameObject.SetActive(
                m_currentArea[0] == SelectArea.Character);

            // CPUカーソル
            m_cpuSelectFrame.gameObject.SetActive(
                m_cpuSelectPhase == 1 &&
                m_currentArea[1] == SelectArea.Character);
        }
        else
        {
            m_selectFrames[0].gameObject.SetActive(
                m_currentArea[0] == SelectArea.Character);

            m_selectFrames[1].gameObject.SetActive(
                m_currentArea[1] == SelectArea.Character);
        }
    }

    private IEnumerator BackToModeSelect()
    {
        m_isSelectionLocked = true;

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "ModeSelectScene");
        });

        yield break;
    }
}