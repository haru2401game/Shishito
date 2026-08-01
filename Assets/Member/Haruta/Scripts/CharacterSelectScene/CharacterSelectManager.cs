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

    // 選択中キャラクター番号
    private int[] m_selectIndex = { -1, -1 };


    // Ready状態
    private bool[] m_isSelected = new bool[2];


    private bool m_isSelectionLocked = false;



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


        InitializeCharacterIcons();


        UpdateCharacterUI(0);
        UpdateCharacterUI(1);


        SetReadyImage(0);
        SetReadyImage(1);

        UpdateBackUI();

        if (IsVSCPU())
        {
            m_selectFrames[1]
                .gameObject.SetActive(false);

            m_cpuSelectFrame
                .gameObject.SetActive(false);
        }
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
        if (!m_isSelected[0])
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                m_currentArea[0] = SelectArea.Back;

                UpdateBackUI();
                return;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                m_currentArea[0] = SelectArea.Character;

                UpdateBackUI();
                return;
            }
        }
        if (!m_isSelected[1])
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                m_currentArea[1] = SelectArea.Back;

                UpdateBackUI();
                return;
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                m_currentArea[1] = SelectArea.Character;

                UpdateBackUI();
                return;
            }
        }

        // 1P
        if (m_currentArea[0] == SelectArea.Character)
        {
            if (!m_isSelected[0])
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    MoveSelect(0, -1);
                }


                if (Input.GetKeyDown(KeyCode.D))
                {
                    MoveSelect(0, 1);
                }
            }
        }



        // 2P
        if (!m_isSelected[1])
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                MoveSelect(1, -1);
            }


            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                MoveSelect(1, 1);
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
        // 1P選択
        if (m_cpuSelectPhase == 0)
        {
            if (!m_isSelected[0])
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    m_currentArea[0] =
                        SelectArea.Back;

                    UpdateBackUI();
                    return;
                }

                if (Input.GetKeyDown(KeyCode.S))
                {
                    m_currentArea[0] =
                        SelectArea.Character;

                    UpdateBackUI();
                    return;
                }
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                MoveSelect(0, -1);
            }


            if (Input.GetKeyDown(KeyCode.D))
            {
                MoveSelect(0, 1);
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


                if (m_isSelected[0])
                {
                    m_cpuSelectPhase = 1;


                    // CPUカーソル表示
                    m_cpuSelectFrame.gameObject
                        .SetActive(true);


                    // CPU初期選択
                    MoveSelect(1, 0);
                }
            }
        }

        // CPU選択
        else
        {
            if (!m_isSelected[1])
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    m_currentArea[1] =
                        SelectArea.Back;

                    UpdateBackUI();
                    return;
                }

                if (Input.GetKeyDown(KeyCode.S))
                {
                    m_currentArea[1] =
                        SelectArea.Character;

                    UpdateBackUI();
                    return;
                }
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                MoveSelect(1, -1);
            }


            if (Input.GetKeyDown(KeyCode.D))
            {
                MoveSelect(1, 1);
            }



            if (Input.GetKeyDown(KeyCode.Space))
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
    }

    /// <summary>
    /// キャラクター移動
    /// </summary>
    private void MoveSelect(
        int player,
        int direction)
    {
        if (m_selectIndex[player] == -1)
        {
            m_selectIndex[player] = 0;
        }
        else
        {
            m_selectIndex[player] += direction;


            if (m_selectIndex[player] < 0)
            {
                m_selectIndex[player] =
                    m_characterData.Length - 1;
            }


            if (m_selectIndex[player] >=
                m_characterData.Length)
            {
                m_selectIndex[player] = 0;
            }
        }


        UpdateCharacterUI(player);
    }

    /// <summary>
    /// UI更新
    /// </summary>
    private void UpdateCharacterUI(int player)
    {
        int index = m_selectIndex[player];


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




    /// <summary>
    /// 選択決定
    /// </summary>
    private void ToggleSelect(int player)
    {
        if (m_selectIndex[player] < 0)
            return;



        m_isSelected[player] =
            !m_isSelected[player];



        SetReadyImage(player);



        if (m_isSelected[player])
        {
            PlayCharacterVoice(
                m_characterData[m_selectIndex[player]]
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
            m_characterData[m_selectIndex[0]];

        GameDataManager.Instance.Player2Character =
            m_characterData[m_selectIndex[1]];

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