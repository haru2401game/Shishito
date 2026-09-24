using UnityEngine;

public class CharacterSelectIconScale : MonoBehaviour
{
    [Header("Scale Settings")]
    [SerializeField]
    private float normalScale = 1.0f;

    [SerializeField]
    private float hoverScale = 1.1f;

    [SerializeField]
    private float scaleSpeed = 40.0f;

    private Vector3 m_targetScale;
    private Vector3 m_scaleVelocity;

    private void Start()
    {
        m_targetScale =
            Vector3.one * normalScale;

        transform.localScale =
            m_targetScale;
    }

    private void Update()
    {
        transform.localScale =
            Vector3.SmoothDamp(
                transform.localScale,
                m_targetScale,
                ref m_scaleVelocity,
                1f / scaleSpeed);
    }

    /// <summary>
    /// カーソルが重なっているか設定
    /// </summary>
    public void SetHover(bool isHover)
    {
        m_targetScale =
            Vector3.one *
            (isHover
                ? hoverScale
                : normalScale);
    }
}