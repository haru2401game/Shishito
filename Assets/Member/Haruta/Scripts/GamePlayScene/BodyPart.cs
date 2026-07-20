using UnityEngine;

public class BodyPart : MonoBehaviour
{
    public enum PartType
    {
        Head,
        LeftArm,
        RightArm,
        LeftLeg,
        RightLeg
    }

    [SerializeField]
    private PartType m_partType;

    // この部位に含まれるSpriteRenderer
    [SerializeField]
    private SpriteRenderer[] m_spriteRenderers;

    [SerializeField]
    private float m_rotateSpeedMultiplier = 1.0f;

    private bool m_isBroken = false;

    public PartType Type => m_partType;
    public bool IsBroken => m_isBroken;
    public float RotateSpeedMultiplier => m_rotateSpeedMultiplier;

    private PlayerController m_player;

    private void Awake()
    {
        m_player = GetComponentInParent<PlayerController>();
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    public void Damage()
    {
        if (m_isBroken)
            return;

        if (m_partType == PartType.Head)
        {
            Debug.Log("Head Hit!");

            // TODO : GameOver処理
            return;
        }

        m_isBroken = true;
        m_rotateSpeedMultiplier = 0.1f;

        foreach (SpriteRenderer renderer in m_spriteRenderers)
        {
            if (renderer != null)
            {
                renderer.color = Color.black;
            }
        }

        Debug.Log($"{m_partType} Broken");

        if (m_player != null)
        {
            BattleUIManager.Instance.BreakPart(
                m_player.IsPlayer1 ? 0 : 1,
                m_partType
            );
        }
    }

    /// <summary>
    /// 修理
    /// </summary>
    public void Repair()
    {
        m_isBroken = false;
        m_rotateSpeedMultiplier = 1.0f;

        foreach (SpriteRenderer renderer in m_spriteRenderers)
        {
            if (renderer != null)
            {
                renderer.color = Color.white;
            }
        }
    }
}