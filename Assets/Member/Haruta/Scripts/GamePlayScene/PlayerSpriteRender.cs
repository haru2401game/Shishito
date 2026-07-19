using UnityEngine;

public class PlayerSpriteRender : MonoBehaviour
{
    [Header("各部位")]
    [SerializeField] private SpriteRenderer m_body;
    [SerializeField] private SpriteRenderer m_head;
    [SerializeField] private SpriteRenderer m_leftArmUp;
    [SerializeField] private SpriteRenderer m_leftArmDown;
    [SerializeField] private SpriteRenderer m_rightArmUp;
    [SerializeField] private SpriteRenderer m_rightArmDown;
    [SerializeField] private SpriteRenderer m_leftLeg;
    [SerializeField] private SpriteRenderer m_rightLeg;

    /// <summary>
    /// キャラクターデータからスプライトを設定
    /// </summary>
    public void SetCharacter(CharacterData data)
    {
        if (data == null)
            return;

        m_body.sprite = data.BodySprite;
        m_head.sprite = data.HeadSprite;
        m_leftArmUp.sprite = data.LeftArmUpSprite;
        m_leftArmDown.sprite = data.LeftArmDownSprite;
        m_rightArmUp.sprite = data.RightArmUpSprite;
        m_rightArmDown.sprite = data.RightArmDownSprite;
        m_leftLeg.sprite = data.LeftLegSprite;
        m_rightLeg.sprite = data.RightLegSprite;
    }
}