using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectSceneManager : SceneManagerBase
{
    private static CharacterSelectSceneManager m_instance;
    public static CharacterSelectSceneManager Instance => m_instance;

    [SerializeField]
    private CharacterData[] m_characterData;

    [SerializeField]
    private Image[] m_characterIcons;

    // 1P表示用
    [SerializeField]
    private Image m_1PCharacterFullImage;

    [SerializeField]
    private TMP_Text m_1PCharacterName;

    [SerializeField]
    private TMP_Text m_1PCharacterDescription;

    // 1Pが現在選択中のキャラクター番号
    private int m_1PSelectIndex = 0;

    // 2P表示用
    [SerializeField]
    private Image m_2PCharacterFullImage;

    [SerializeField]
    private TMP_Text m_2PCharacterName;

    [SerializeField]
    private TMP_Text m_2PCharacterDescription;

    // 2Pが現在選択中のキャラクター番号
    private int m_2PSelectIndex = 0;

    [SerializeField]
    private RectTransform m_1PSelectFrame;

    [SerializeField]
    private RectTransform m_2PSelectFrame;

    // 1P Ready表示
    [SerializeField]
    private Image m_1PReadyImage;

    // 2P Ready表示
    [SerializeField]
    private Image m_2PReadyImage;

    [SerializeField]
    private Sprite m_notReadySprite;

    [SerializeField]
    private Sprite m_readySprite;

    // プレイヤーごとの選択完了フラグ
    private bool[] m_isSelected = new bool[2];

    // キャラクター選択が確定したか
    private bool m_isSelectionLocked = false;

    [SerializeField]
    private AudioSource m_audioSource;

    private AudioClip m_characterVoice;

    public AudioClip CharacterVoice => m_characterVoice;



    protected override void Awake()
    {
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
        base.Awake();

        // 初期状態ではどちらも未選択
        m_isSelected[0] = false;
        m_isSelected[1] = false;
    }

    protected override void Start()
    {
        base.Start();

        InitializeCharacterIcons();
        if (!m_isSelected[0])
        {
            m_1PReadyImage.sprite = m_notReadySprite;
        }
        else
        {
            m_1PReadyImage.sprite = m_readySprite;
        }
        if (!m_isSelected[1])
        {
            m_2PReadyImage.sprite = m_notReadySprite;
        }
        else
        {
            m_2PReadyImage.sprite = m_readySprite;
        }
    }

    private void Update()
    {
        // === 1Pセレクト === //
        if (!m_isSelected[0])
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                m_1PSelectIndex--;

                if (m_1PSelectIndex < 0)
                {
                    m_1PSelectIndex = m_characterData.Length - 1;
                }

                Update1PCharacterUI();
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                m_1PSelectIndex++;

                if (m_1PSelectIndex >= m_characterData.Length)
                {
                    m_1PSelectIndex = 0;
                }

                Update1PCharacterUI();
            }
        }
        // ================== //

        // === 2Pセレクト === //
        if (!m_isSelected[1])
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                m_2PSelectIndex--;

                if (m_2PSelectIndex < 0)
                {
                    m_2PSelectIndex = m_characterData.Length - 1;
                }

                Update2PCharacterUI();
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                m_2PSelectIndex++;

                if (m_2PSelectIndex >= m_characterData.Length)
                {
                    m_2PSelectIndex = 0;
                }

                Update2PCharacterUI();
            }
        }
        // ================== //

        if (!m_isSelectionLocked)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ToggleSelect(0);
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                ToggleSelect(1);
            }
        }
    }

    private void ToggleSelect(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= m_isSelected.Length)
            return;

        m_isSelected[playerIndex] = !m_isSelected[playerIndex];

        if (playerIndex == 0)
        {
            m_1PReadyImage.sprite =
                m_isSelected[0] ? m_readySprite : m_notReadySprite;

            // Readyになった瞬間だけ再生
            if (m_isSelected[0])
            {
                PlayCharacterVoice(m_characterData[m_1PSelectIndex]);
            }
        }
        else
        {
            m_2PReadyImage.sprite =
                m_isSelected[1] ? m_readySprite : m_notReadySprite;

            if (m_isSelected[1])
            {
                PlayCharacterVoice(m_characterData[m_2PSelectIndex]);
            }
        }

        if (IsAllSelected())
        {
            m_isSelectionLocked = true;

            GameDataManager.Instance.Player1Character =
                m_characterData[m_1PSelectIndex];

            GameDataManager.Instance.Player2Character =
                m_characterData[m_2PSelectIndex];

            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance.ChangeScene("GamePlayScene");
            });
        }
    }

    private void PlayCharacterVoice(CharacterData data)
    {
        if (m_audioSource == null)
            return;

        if (data == null)
            return;

        if (data.CharacterVoice == null)
            return;

        m_audioSource.PlayOneShot(data.CharacterVoice);
    }

    /// <summary>
    /// 全プレイヤーの選択が完了したか
    /// </summary>
    public bool IsAllSelected()
    {
        foreach (bool isSelected in m_isSelected)
        {
            if (!isSelected)
                return false;
        }

        return true;
    }

    /// <summary>
    /// キャラクター一覧の画像を設定
    /// </summary>
    private void InitializeCharacterIcons()
    {
        for (int i = 0; i < m_characterIcons.Length; i++)
        {
            if (i >= m_characterData.Length)
                break;

            m_characterIcons[i].sprite = m_characterData[i].CharacterImage;
        }
    }

    /// <summary>
    /// 1Pの選択キャラクター表示更新
    /// </summary>
    private void Update1PCharacterUI()
    {
        CharacterData data = m_characterData[m_1PSelectIndex];

        m_1PCharacterFullImage.sprite = data.CharacterFullImage;
        m_1PCharacterName.text = data.CharacterName;
        m_1PCharacterDescription.text = data.Description;
        m_1PSelectFrame.position = m_characterIcons[m_1PSelectIndex].rectTransform.position;
    }

    private void Update2PCharacterUI()
    {
        CharacterData data = m_characterData[m_2PSelectIndex];

        m_2PCharacterFullImage.sprite = data.CharacterFullImage;
        m_2PCharacterName.text = data.CharacterName;
        m_2PCharacterDescription.text = data.Description;
        m_2PSelectFrame.position = m_characterIcons[m_2PSelectIndex].rectTransform.position;
    }
}