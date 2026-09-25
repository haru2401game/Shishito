using UnityEngine;
using UnityEngine.UI;

public class UISpriteLoop : MonoBehaviour
{
    // =============================
    // Sprite
    // =============================

    [Header("スプライト")]
    [SerializeField]
    private Sprite[] m_sprites;


    // =============================
    // Settings
    // =============================

    [Header("設定")]
    [SerializeField]
    private float m_interval = 0.2f;


    // =============================
    // Component
    // =============================

    private Image m_image;


    // =============================
    // Current
    // =============================

    private int m_currentIndex;


    // =============================
    // Timer
    // =============================

    private float m_timer;


    // =============================
    // Start
    // =============================

    private void Start()
    {
        m_image =
            GetComponent<Image>();


        if (m_image == null)
            return;


        if (m_sprites == null ||
            m_sprites.Length == 0)
            return;


        // 最初のSpriteを表示
        m_currentIndex = 0;

        m_image.sprite =
            m_sprites[m_currentIndex];
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        if (m_image == null)
            return;


        if (m_sprites == null ||
            m_sprites.Length <= 1)
            return;


        m_timer +=
            Time.deltaTime;


        if (m_timer >= m_interval)
        {
            m_timer = 0f;

            NextSprite();
        }
    }


    // =============================
    // Next Sprite
    // =============================

    private void NextSprite()
    {
        m_currentIndex++;


        if (m_currentIndex >=
            m_sprites.Length)
        {
            m_currentIndex = 0;
        }


        m_image.sprite =
            m_sprites[m_currentIndex];
    }
}