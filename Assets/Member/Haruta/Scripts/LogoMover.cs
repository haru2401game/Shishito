using UnityEngine;

public class LogoMover : MonoBehaviour
{
    [Header("上下移動量")]
    [SerializeField]
    private float m_moveRange = 20.0f;

    [Header("移動速度")]
    [SerializeField]
    private float m_moveSpeed = 2.0f;


    private RectTransform m_rectTransform;

    private Vector2 m_startPosition;


    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();

        // 初期位置保存
        m_startPosition = m_rectTransform.anchoredPosition;
    }


    private void Update()
    {
        float offset = Mathf.Sin(
            Time.time * m_moveSpeed
        ) * m_moveRange;


        m_rectTransform.anchoredPosition =
            m_startPosition + new Vector2(0.0f, offset);
    }
}