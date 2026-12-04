using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectUI : MonoBehaviour
{
    // =============================
    // Character
    // =============================

    [Header("キャラクター")]
    [SerializeField]
    private Image[] m_characterIcons;

    [SerializeField]
    private Image[] m_characterFullImages;

    [SerializeField]
    private TMP_Text[] m_characterNames;

    [SerializeField]
    private TMP_Text[] m_characterDescriptions;


    // =============================
    // Player Cursor
    // =============================

    [Header("プレイヤーカーソル")]
    [SerializeField]
    private RectTransform m_1PCursor;

    [SerializeField]
    private RectTransform m_2PCursor;

    [SerializeField]
    private float m_cursorMoveSpeed = 1000f;


    // =============================
    // Canvas
    // =============================

    [Header("Canvas")]
    [SerializeField]
    private Canvas m_canvas;


    // =============================
    // Ready
    // =============================

    [Header("Ready")]
    [SerializeField]
    private Image[] m_readyImages;

    [SerializeField]
    private Sprite m_notReadySprite;

    [SerializeField]
    private Sprite m_readySprite;


    // =============================
    // Not Selected
    // =============================

    [Header("未選択")]
    [SerializeField]
    private Sprite m_1PNotSelectedCharacterImage;

    [SerializeField]
    private Sprite m_2PNotSelectedCharacterImage;


    // =============================
    // Back
    // =============================

    [Header("戻る")]
    [SerializeField]
    private Image m_backImage;


    // =============================
    // Color
    // =============================

    [Header("カラー")]
    [SerializeField]
    private Color m_normalColor;

    [SerializeField]
    private Color m_selectedColor;


    // =============================
    // Audio
    // =============================

    [Header("Audio")]
    [SerializeField]
    private AudioSource m_audioSource;


    // =============================
    // Character Icon Scale
    // =============================

    private CharacterSelectIconScale[] m_iconScales;


    // =============================
    // Initialize
    // =============================

    public void Initialize(
        CharacterData[] characters)
    {
        InitializeIcons(
            characters);

        InitializeIconScales();

        SetReady(
            0,
            false);

        SetReady(
            1,
            false);


        // =============================
        // カーソル
        // =============================
        //
        // 初期位置は変更しない。
        // Unity Inspectorで設定した位置を
        // そのまま使用する。
        // =============================

        SetCursorVisible(
            0,
            true);

        SetCursorVisible(
            1,
            true);


        // =============================
        // Back
        // =============================

        if (m_backImage != null)
        {
            m_backImage.color =
                m_normalColor;
        }
    }


    // =============================
    // Icon Scale Initialize
    // =============================

    private void InitializeIconScales()
    {
        if (m_characterIcons == null)
            return;


        m_iconScales =
            new CharacterSelectIconScale[
                m_characterIcons.Length];


        for (int i = 0;
             i < m_characterIcons.Length;
             i++)
        {
            if (m_characterIcons[i] == null)
                continue;


            m_iconScales[i] =
                m_characterIcons[i]
                    .GetComponent<CharacterSelectIconScale>();
        }
    }


    // =============================
    // Character Icons
    // =============================

    private void InitializeIcons(
        CharacterData[] characters)
    {
        if (characters == null)
            return;


        if (m_characterIcons == null)
            return;


        for (int i = 0;
             i < m_characterIcons.Length;
             i++)
        {
            if (i >= characters.Length)
                break;


            if (m_characterIcons[i] == null)
                continue;


            m_characterIcons[i].sprite =
                characters[i].CharacterImage;
        }
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        UpdateIconScale();
    }


    // =============================
    // Icon Scale
    // =============================

    private void UpdateIconScale()
    {
        if (m_characterIcons == null)
            return;


        if (m_iconScales == null)
            return;


        for (int i = 0;
             i < m_characterIcons.Length;
             i++)
        {
            if (m_iconScales[i] == null)
                continue;


            bool isHovered = false;


            // =============================
            // 1P
            // =============================

            if (IsCursorOverCharacter(
                0,
                i))
            {
                isHovered = true;
            }


            // =============================
            // 2P
            // =============================

            if (IsCursorOverCharacter(
                1,
                i))
            {
                isHovered = true;
            }


            // =============================
            // Scale
            // =============================

            m_iconScales[i].SetHover(
                isHovered);
        }
    }


    // =============================
    // Cursor
    // =============================

    public void MoveCursor(
        int player,
        Vector2 direction,
        float speedMultiplier = 1.0f)
    {
        RectTransform cursor =
            GetCursor(player);


        if (cursor == null)
            return;


        if (direction.sqrMagnitude <= 0f)
            return;


        // =============================
        // 方向だけ正規化
        // =============================

        direction.Normalize();


        // =============================
        // 移動速度
        // =============================

        float moveSpeed =
            m_cursorMoveSpeed *
            Mathf.Max(
                0f,
                speedMultiplier);


        // =============================
        // 移動
        // =============================

        Vector2 screenPosition =
            GetCursorScreenPosition(
                cursor);


        screenPosition +=
            direction *
            moveSpeed *
            Time.deltaTime;


        // =============================
        // 画面外制限
        // =============================

        screenPosition.x =
            Mathf.Clamp(
                screenPosition.x,
                0f,
                Screen.width);

        screenPosition.y =
            Mathf.Clamp(
                screenPosition.y,
                0f,
                Screen.height);


        SetCursorScreenPosition(
            cursor,
            screenPosition);
    }


    // =============================
    // Cursor Move To Screen Position
    // =============================

    public void MoveCursorToScreenPosition(
        int player,
        Vector2 screenPosition)
    {
        RectTransform cursor =
            GetCursor(player);


        if (cursor == null)
            return;


        screenPosition.x =
            Mathf.Clamp(
                screenPosition.x,
                0f,
                Screen.width);

        screenPosition.y =
            Mathf.Clamp(
                screenPosition.y,
                0f,
                Screen.height);


        SetCursorScreenPosition(
            cursor,
            screenPosition);
    }


    // =============================
    // Cursor Screen Position
    // =============================

    private Vector2 GetCursorScreenPosition(
        RectTransform cursor)
    {
        Camera camera =
            GetEventCamera();


        return RectTransformUtility
            .WorldToScreenPoint(
                camera,
                cursor.position);
    }


    private void SetCursorScreenPosition(
        RectTransform cursor,
        Vector2 screenPosition)
    {
        RectTransform parent =
            cursor.parent as RectTransform;


        if (parent == null)
            return;


        Camera camera =
            GetEventCamera();


        if (RectTransformUtility
            .ScreenPointToWorldPointInRectangle(
                parent,
                screenPosition,
                camera,
                out Vector3 worldPosition))
        {
            cursor.position =
                worldPosition;
        }
    }


    // =============================
    // Event Camera
    // =============================

    private Camera GetEventCamera()
    {
        if (m_canvas == null)
            return null;


        if (m_canvas.renderMode ==
            RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }


        return m_canvas.worldCamera;
    }


    // =============================
    // Cursor Visibility
    // =============================

    public void SetCursorVisible(
        int player,
        bool visible)
    {
        RectTransform cursor =
            GetCursor(player);


        if (cursor == null)
            return;


        cursor.gameObject.SetActive(
            visible);
    }


    // =============================
    // Get Cursor
    // =============================

    private RectTransform GetCursor(
        int player)
    {
        if (player == 0)
        {
            return m_1PCursor;
        }


        if (player == 1)
        {
            return m_2PCursor;
        }


        return null;
    }


    // =============================
    // Cursor Hit Check
    // =============================

    public bool IsCursorOverCharacter(
        int player,
        int characterIndex)
    {
        if (m_characterIcons == null)
            return false;


        if (characterIndex < 0 ||
            characterIndex >= m_characterIcons.Length)
        {
            return false;
        }


        if (m_characterIcons[
            characterIndex] == null)
        {
            return false;
        }


        RectTransform cursor =
            GetCursor(player);


        if (cursor == null)
            return false;


        // =============================
        // カーソルが非表示の場合
        // =============================

        if (!cursor.gameObject.activeInHierarchy)
            return false;


        Vector2 screenPosition =
            GetCursorScreenPosition(
                cursor);


        return RectTransformUtility
            .RectangleContainsScreenPoint(
                m_characterIcons[
                    characterIndex].rectTransform,
                screenPosition,
                GetEventCamera());
    }


    // =============================
    // Back Hit Check
    // =============================

    public bool IsCursorOverBack(
        int player)
    {
        if (m_backImage == null)
            return false;


        RectTransform cursor =
            GetCursor(player);


        if (cursor == null)
            return false;


        // =============================
        // 非表示カーソルは判定しない
        // =============================

        if (!cursor.gameObject.activeInHierarchy)
            return false;


        Vector2 screenPosition =
            GetCursorScreenPosition(
                cursor);


        return RectTransformUtility
            .RectangleContainsScreenPoint(
                m_backImage.rectTransform,
                screenPosition,
                GetEventCamera());
    }


    // =============================
    // Mobile Hit Check
    // =============================

    public int GetCharacterIndexAtScreenPosition(Vector2 screenPosition)
    {
        if (m_characterIcons == null)
            return -1;

        for (int i = 0; i < m_characterIcons.Length; i++)
        {
            Image icon = m_characterIcons[i];

            if (icon == null || !icon.gameObject.activeInHierarchy)
                continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                icon.rectTransform, screenPosition, GetEventCamera()))
            {
                return i;
            }
        }

        return -1;
    }

    public bool IsScreenPositionOverBack(Vector2 screenPosition)
    {
        return m_backImage != null &&
            m_backImage.gameObject.activeInHierarchy &&
            RectTransformUtility.RectangleContainsScreenPoint(
                m_backImage.rectTransform, screenPosition, GetEventCamera());
    }

    // =============================
    // Character Information
    // =============================

    public void UpdateCharacter(
        int player,
        CharacterData data)
    {
        if (m_characterFullImages == null)
            return;


        if (player < 0 ||
            player >= m_characterFullImages.Length)
        {
            return;
        }


        if (data == null)
            return;


        if (m_characterFullImages[player] != null)
        {
            m_characterFullImages[player].sprite =
                data.CharacterFullImage;
        }


        if (m_characterNames != null &&
            player < m_characterNames.Length &&
            m_characterNames[player] != null)
        {
            m_characterNames[player].text =
                data.CharacterName;
        }


        if (m_characterDescriptions != null &&
            player < m_characterDescriptions.Length &&
            m_characterDescriptions[player] != null)
        {
            m_characterDescriptions[player].text =
                data.Description;
        }
    }


    // =============================
    // Ready
    // =============================

    public void SetReady(
        int player,
        bool ready)
    {
        if (m_readyImages == null)
            return;


        if (player < 0 ||
            player >= m_readyImages.Length)
        {
            return;
        }


        if (m_readyImages[player] == null)
            return;


        m_readyImages[player].sprite =
            ready
            ? m_readySprite
            : m_notReadySprite;
    }


    // =============================
    // Voice
    // =============================

    public void PlayCharacterVoice(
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


    // =============================
    // Not Selected
    // =============================

    public void ShowNotSelected(
        int player)
    {
        if (m_characterFullImages == null)
            return;


        if (player < 0 ||
            player >= m_characterFullImages.Length)
        {
            return;
        }


        if (m_characterFullImages[player] != null)
        {
            m_characterFullImages[player].sprite =
                player == 0
                ? m_1PNotSelectedCharacterImage
                : m_2PNotSelectedCharacterImage;
        }


        if (m_characterNames != null &&
            player < m_characterNames.Length &&
            m_characterNames[player] != null)
        {
            m_characterNames[player].text =
                "[未選択]";
        }


        if (m_characterDescriptions != null &&
            player < m_characterDescriptions.Length &&
            m_characterDescriptions[player] != null)
        {
            m_characterDescriptions[player].text =
                "選択されていません";
        }
    }


    // =============================
    // Voice Playing
    // =============================

    public bool IsVoicePlaying()
    {
        if (m_audioSource == null)
            return false;


        return m_audioSource.isPlaying;
    }

    public void StopCharacterVoice()
    {
        if (m_audioSource != null)
        {
            m_audioSource.Stop();
        }
    }


    // =============================
    // CPU
    // =============================

    public void SetCPUCharacter()
    {
        // =============================
        // 2Pカーソル非表示
        // =============================

        SetCursorVisible(
            1,
            false);


        // =============================
        // 2P Ready
        // =============================

        if (m_readyImages != null &&
            m_readyImages.Length > 1 &&
            m_readyImages[1] != null)
        {
            m_readyImages[1].sprite =
                m_readySprite;
        }


        // =============================
        // 2P キャラクター画像
        // =============================

        if (m_characterFullImages != null &&
            m_characterFullImages.Length > 1 &&
            m_characterFullImages[1] != null)
        {
            m_characterFullImages[1].sprite =
                m_2PNotSelectedCharacterImage;
        }


        // =============================
        // 名前
        // =============================

        if (m_characterNames != null &&
            m_characterNames.Length > 1 &&
            m_characterNames[1] != null)
        {
            m_characterNames[1].text =
                "CPU";
        }


        // =============================
        // 説明
        // =============================

        if (m_characterDescriptions != null &&
            m_characterDescriptions.Length > 1 &&
            m_characterDescriptions[1] != null)
        {
            m_characterDescriptions[1].text =
                "ランダム";
        }
    }
}
