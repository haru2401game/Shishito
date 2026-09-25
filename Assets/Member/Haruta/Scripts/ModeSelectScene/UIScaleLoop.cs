using UnityEngine;

public class UIScaleLoop : MonoBehaviour
{
    // =============================
    // Scale
    // =============================

    [Header("スケール")]
    [SerializeField]
    private float m_scaleAmount = 0.05f;

    [SerializeField]
    private float m_speed = 1f;


    // =============================
    // Initialize
    // =============================

    private Vector3 m_initialScale;


    // =============================
    // Start
    // =============================

    private void Start()
    {
        m_initialScale =
            transform.localScale;
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        float scaleOffset =
            Mathf.Sin(
                Time.time * m_speed)
            * m_scaleAmount;


        transform.localScale =
            m_initialScale
            * (1f + scaleOffset);
    }
}