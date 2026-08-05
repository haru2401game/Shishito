using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectUI : MonoBehaviour
{
    [SerializeField]
    private Image[] m_characterIcons;

    [SerializeField]
    private Image[] m_characterFullImages;

    [SerializeField]
    private TMP_Text[] m_characterNames;

    [SerializeField]
    private TMP_Text[] m_characterDescriptions;

    [SerializeField]
    private RectTransform[] m_selectFrames;

    [SerializeField]
    private Image[] m_readyImages;

    [SerializeField]
    private Sprite m_notReadySprite;

    [SerializeField]
    private Sprite m_readySprite;

    [SerializeField]
    private Sprite m_1PNotSelectedCharacterImage;

    [SerializeField]
    private Sprite m_2PNotSelectedCharacterImage;

    [SerializeField]
    private Image m_backImage;

    [SerializeField]
    private Color m_normalColor;

    [SerializeField]
    private Color m_selectedColor;

    [SerializeField]
    private AudioSource m_audioSource;

    public void Initialize(
    CharacterData[] characters)
    {
        HideCursor();

        InitializeIcons(characters);

        SetReady(0, false);
        SetReady(1, false);
    }

    public void InitializeIcons(CharacterData[] characters)
    {
        for (int i = 0; i < m_characterIcons.Length; i++)
        {
            if (i >= characters.Length)
                break;

            m_characterIcons[i].sprite =
                characters[i].CharacterImage;
        }
    }

    public void UpdateCharacter(
    int player,
    CharacterData data,
    int index)
    {
        m_characterFullImages[player].sprite =
            data.CharacterFullImage;

        m_characterNames[player].text =
            data.CharacterName;

        m_characterDescriptions[player].text =
            data.Description;

        m_selectFrames[player].position =
            m_characterIcons[index].rectTransform.position;
    }

    public void UpdateCharacterWithoutCursor(
    int player,
    CharacterData data)
    {
        m_characterFullImages[player].sprite =
            data.CharacterFullImage;

        m_characterNames[player].text =
            data.CharacterName;

        m_characterDescriptions[player].text =
            data.Description;
    }

    public void SetReady(
    int player,
    bool ready)
    {
        m_readyImages[player].sprite =
            ready
            ? m_readySprite
            : m_notReadySprite;
    }

    public void UpdateBack(
        bool backSelected,
        bool p1CursorVisible,
        bool p2CursorVisible)
    {
        m_backImage.color =
            backSelected
            ? m_selectedColor
            : m_normalColor;


        // 戻る選択中はキャラクターカーソルを消す
        if (backSelected)
        {
            m_selectFrames[0].gameObject.SetActive(false);
            m_selectFrames[1].gameObject.SetActive(false);
            return;
        }


        m_selectFrames[0].gameObject.SetActive(
            p1CursorVisible);

        m_selectFrames[1].gameObject.SetActive(
            p2CursorVisible);
    }

    public void PlayCharacterVoice(CharacterData data)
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

    public void ShowNotSelected(int player)
    {
        m_characterFullImages[player].sprite =
            player == 0
            ? m_1PNotSelectedCharacterImage
            : m_2PNotSelectedCharacterImage;

        m_characterNames[player].text =
            "[未選択]";

        m_characterDescriptions[player].text =
            "選択されていません";

        m_selectFrames[player].gameObject.SetActive(false);
    }

    public bool IsVoicePlaying()
    {
        if (m_audioSource == null)
            return false;

        return m_audioSource.isPlaying;
    }

    public void HideCursor()
    {
        Cursor.visible = false;
    }

    public void SetCPUCharacter()
    {
        // 2P Ready表示
        m_readyImages[1].sprite =
            m_readySprite;


        // 2P キャラクター画像
        m_characterFullImages[1].sprite =
            m_2PNotSelectedCharacterImage;


        // 名前
        m_characterNames[1].text =
            "AI";


        // 説明
        m_characterDescriptions[1].text =
            "ランダム";
    }
}