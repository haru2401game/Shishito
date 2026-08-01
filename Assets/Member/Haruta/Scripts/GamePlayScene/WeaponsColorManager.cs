using UnityEngine;

public class WeaponsColorManager : MonoBehaviour
{
    [Header("設定可能な色")]
    [SerializeField]
    private Color[] m_colors;

    [Header("色を変更する武器")]
    [SerializeField]
    private SpriteRenderer[] m_weaponRenderers;

    [Header("色を変更するTrail")]
    [SerializeField]
    private TrailRenderer[] m_trailRenderers;

    private void Start()
    {
        if (m_colors == null || m_colors.Length == 0)
        {
            Debug.LogWarning($"{name} : 武器カラーが設定されていません。");
            return;
        }

        Color selectedColor =
            m_colors[Random.Range(0, m_colors.Length)];

        ApplyColor(selectedColor);
    }

    /// <summary>
    /// 武器とTrailへ色を適用
    /// </summary>
    private void ApplyColor(Color color)
    {
        // 武器
        foreach (SpriteRenderer renderer in m_weaponRenderers)
        {
            if (renderer == null)
                continue;

            renderer.color = color;
        }

        // Trail
        foreach (TrailRenderer trail in m_trailRenderers)
        {
            if (trail == null)
                continue;

            Color endColor = color;
            endColor.a = 0.0f;

            trail.startColor = color;
            trail.endColor = endColor;
        }
    }
}