using UnityEngine;

public class SpriteLoopAnimator : MonoBehaviour
{
    [Header("Animation Sprites")]
    [SerializeField]
    private Sprite[] m_sprites;


    [Header("Animation Settings")]
    [SerializeField]
    private float m_interval = 0.1f;


    private SpriteRenderer m_spriteRenderer;
    private float m_timer;
    private int m_index;


    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void Start()
    {
        if (m_sprites.Length > 0)
        {
            m_spriteRenderer.sprite = m_sprites[0];
        }
    }


    private void Update()
    {
        if (m_sprites.Length <= 1)
            return;


        m_timer += Time.deltaTime;


        if (m_timer >= m_interval)
        {
            m_timer = 0f;

            m_index++;

            // 最後まで行ったら最初へ戻る
            if (m_index >= m_sprites.Length)
            {
                m_index = 0;
            }


            m_spriteRenderer.sprite = m_sprites[m_index];
        }
    }
}