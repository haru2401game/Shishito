using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectSceneManager : SceneManagerBase
{
    private static CharacterSelectSceneManager m_instance;
    public static CharacterSelectSceneManager Instance => m_instance;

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

    // 選択中キャラクター番号
    private int[] m_selectIndex = { -1, -1 };

    // Ready状態
    private bool[] m_isSelected = new bool[2];

    private bool m_isSelectionLocked = false;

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

        // 初期表示
        UpdateCharacterUI(0);
        UpdateCharacterUI(1);

        SetReadyImage(0);
        SetReadyImage(1);
    }

    private void Update()
    {
        if (m_isSelectionLocked)
            return;

        // 1P操作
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

        // 2P操作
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

        // 決定
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleSelect(0);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            ToggleSelect(1);
        }
    }

    /// キャラクター移動
    private void MoveSelect(int player, int direction)
    {
        if (m_selectIndex[player] == -1)
        {
            // 初回選択
            m_selectIndex[player] = 0;
        }
        else
        {
            m_selectIndex[player] += direction;

            if (m_selectIndex[player] < 0)
            {
                m_selectIndex[player] = m_characterData.Length - 1;
            }

            if (m_selectIndex[player] >= m_characterData.Length)
            {
                m_selectIndex[player] = 0;
            }
        }

        UpdateCharacterUI(player);
    }

    /// キャラクター表示更新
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

            m_characterNames[player].text = "[未選択]";
            m_characterDescriptions[player].text =
                "選択されていません";

            m_selectFrames[player].gameObject.SetActive(false);

            return;
        }

        CharacterData data = m_characterData[index];

        m_characterFullImages[player].sprite =
            data.CharacterFullImage;

        m_characterNames[player].text =
            data.CharacterName;

        m_characterDescriptions[player].text =
            data.Description;

        m_selectFrames[player].gameObject.SetActive(true);

        m_selectFrames[player].position =
            m_characterIcons[index].rectTransform.position;
    }

    /// 選択確定
    private void ToggleSelect(int player)
    {
        // 未選択なら決定不可
        if (m_selectIndex[player] < 0)
            return;

        m_isSelected[player] =
            !m_isSelected[player];

        SetReadyImage(player);

        // Readyになった時だけボイス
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


    private void PlayCharacterVoice(CharacterData data)
    {
        if (m_audioSource == null)
            return;

        if (data == null)
            return;

        if (data.CharacterVoice == null)
            return;

        m_audioSource.PlayOneShot(
            data.CharacterVoice
        );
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

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "GamePlayScene"
            );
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
}