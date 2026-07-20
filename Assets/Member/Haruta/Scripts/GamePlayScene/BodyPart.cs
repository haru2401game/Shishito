using System.Collections.Generic;
using UnityEngine;
using System.Collections;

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

        //プレイヤーの頭に当たったらラウンドの終了・リスタート
        if (m_partType == PartType.Head)
        {
            Debug.Log("Head Hit!");

            // TODO : GameOver処理

            StartCoroutine(KOSequence());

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

    private IEnumerator KOSequence()
    {
        //ゲームの進みをスローにする
        Time.timeScale = 0.2f;

        yield return new WaitForSecondsRealtime(1.5f);

        //進みを通常に戻す
        Time.timeScale = 1.0f;

        if (m_player == null)
        {
            m_player = GetComponentInParent<PlayerController>();
        }

        //勝者にストックを追加
        if (GameStock.Instance != null && m_player != null)
        {
            GameStock.Instance.AddStock(m_player);
        }

        //ステージをリスタート
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        SceneChangeManager.Instance.ChangeScene(currentSceneName);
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