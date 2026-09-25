using UnityEngine;
using UnityEngine.UI;

public class BackCursorScale : MonoBehaviour
{
    // =============================
    // Cursor
    // =============================

    [Header("プレイヤーカーソル")]
    [SerializeField]
    private RectTransform m_1PCursor;

    [SerializeField]
    private RectTransform m_2PCursor;


    // =============================
    // Scale
    // =============================

    [Header("スケール")]

    [SerializeField]
    private float m_normalScale = 1.0f;

    [SerializeField]
    private float m_selectedScale = 1.1f;

    [SerializeField]
    private float m_scaleSpeed = 8f;


    // =============================
    // Image
    // =============================

    private Image m_image;


    // =============================
    // Initialize
    // =============================

    private void Awake()
    {
        m_image = GetComponent<Image>();
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        bool isHovered = false;


        // =============================
        // 1P
        // =============================

        if (m_1PCursor != null &&
            IsCursorOver(
                m_1PCursor))
        {
            isHovered = true;
        }


        // =============================
        // 2P
        // =============================

        if (m_2PCursor != null &&
            IsCursorOver(
                m_2PCursor))
        {
            isHovered = true;
        }


        // =============================
        // Target Scale
        // =============================

        float targetScale =
            isHovered
            ? m_selectedScale
            : m_normalScale;


        // =============================
        // Smooth Scale
        // =============================

        Vector3 target =
            Vector3.one *
            targetScale;


        transform.localScale =
            Vector3.Lerp(
                transform.localScale,
                target,
                m_scaleSpeed *
                Time.deltaTime);
    }


    // =============================
    // Cursor Hit Check
    // =============================

    private bool IsCursorOver(
        RectTransform cursor)
    {
        if (m_image == null)
            return false;


        Vector2 screenPosition =
            RectTransformUtility
                .WorldToScreenPoint(
                    GetEventCamera(),
                    cursor.position);


        return RectTransformUtility
            .RectangleContainsScreenPoint(
                m_image.rectTransform,
                screenPosition,
                GetEventCamera());
    }


    // =============================
    // Event Camera
    // =============================

    private Camera GetEventCamera()
    {
        Canvas canvas =
            GetComponentInParent<Canvas>();


        if (canvas == null)
            return null;


        if (canvas.renderMode ==
            RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }


        return canvas.worldCamera;
    }


    // =============================
    // Reset Scale
    // =============================

    private void OnEnable()
    {
        transform.localScale =
            Vector3.one *
            m_normalScale;
    }
}