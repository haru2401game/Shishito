using UnityEngine;
using UnityEngine.UI;

public class BattleUIManager : MonoBehaviour
{
    public static BattleUIManager Instance { get; private set; }

    [Header("1P")]
    [SerializeField] private Image m_player1Head;
    [SerializeField] private Image m_player1LeftArm;
    [SerializeField] private Image m_player1RightArm;
    [SerializeField] private Image m_player1LeftLeg;
    [SerializeField] private Image m_player1RightLeg;

    [Header("2P")]
    [SerializeField] private Image m_player2Head;
    [SerializeField] private Image m_player2LeftArm;
    [SerializeField] private Image m_player2RightArm;
    [SerializeField] private Image m_player2LeftLeg;
    [SerializeField] private Image m_player2RightLeg;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// キャラクター画像を設定
    /// </summary>
    public void SetPlayerCharacter(int playerIndex, CharacterData data)
    {
        Debug.Log($"UI Player{playerIndex + 1} : {data.CharacterName}");
        if (playerIndex == 0)
        {
            m_player1Head.sprite = data.Head;
            m_player1LeftArm.sprite = data.LeftArm;
            m_player1RightArm.sprite = data.RightArm;
            m_player1LeftLeg.sprite = data.LeftLeg;
            m_player1RightLeg.sprite = data.RightLeg;
        }
        else
        {
            m_player2Head.sprite = data.Head;
            m_player2LeftArm.sprite = data.LeftArm;
            m_player2RightArm.sprite = data.RightArm;
            m_player2LeftLeg.sprite = data.LeftLeg;
            m_player2RightLeg.sprite = data.RightLeg;
        }
    }

    /// <summary>
    /// 部位を壊れ状態にする
    /// </summary>
    public void BreakPart(int playerIndex, BodyPart.PartType part)
    {
        Image target = null;

        if (playerIndex == 0)
        {
            switch (part)
            {
                case BodyPart.PartType.Head: target = m_player1Head; break;
                case BodyPart.PartType.LeftArm: target = m_player1LeftArm; break;
                case BodyPart.PartType.RightArm: target = m_player1RightArm; break;
                case BodyPart.PartType.LeftLeg: target = m_player1LeftLeg; break;
                case BodyPart.PartType.RightLeg: target = m_player1RightLeg; break;
            }
        }
        else
        {
            switch (part)
            {
                case BodyPart.PartType.Head: target = m_player2Head; break;
                case BodyPart.PartType.LeftArm: target = m_player2LeftArm; break;
                case BodyPart.PartType.RightArm: target = m_player2RightArm; break;
                case BodyPart.PartType.LeftLeg: target = m_player2LeftLeg; break;
                case BodyPart.PartType.RightLeg: target = m_player2RightLeg; break;
            }
        }

        if (target != null)
            target.color = Color.black;
    }
}