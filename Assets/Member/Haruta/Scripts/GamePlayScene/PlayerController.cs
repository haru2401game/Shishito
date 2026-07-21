using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private bool m_isPlayer1 = true;

    [SerializeField]
    private Transform m_characterRoot;

    public bool IsPlayer1 => m_isPlayer1;

    [SerializeField]
    private float m_motorSpeed = 300.0f;

    [SerializeField]
    private float m_maxMotorTorque = 10000.0f;

    private CharacterData m_characterData;
    public CharacterData CharacterData => m_characterData;

    private BodyPart[] m_bodyParts;

    public void SetCharacter(CharacterData data)
    {
        m_characterData = data;
    }

    private void Start()
    {
        // キャラクター内のBodyPartを取得
        m_bodyParts = GetComponentsInChildren<BodyPart>();

        // 自分同士のColliderを無効化
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        for (int i = 0; i < colliders.Length; i++)
        {
            for (int j = i + 1; j < colliders.Length; j++)
            {
                Physics2D.IgnoreCollision(colliders[i], colliders[j]);
            }
        }
    }

    private void FixedUpdate()
    {
        if (BattleIntro.Instance.IsPlayingIntro)
            return;

        foreach (BodyPart part in m_bodyParts)
        {
            part.Rotate(
                m_isPlayer1,
                m_motorSpeed,
                m_maxMotorTorque);
        }
    }

    public void SpawnCharacter()
    {
        if (m_characterData == null)
            return;

        GameObject character =
            Instantiate(
                m_characterData.CharacterPrefab,
                m_characterRoot);

        character.transform.localPosition = Vector3.zero;
        character.transform.localRotation = Quaternion.identity;

        // BodyPartを取得
        m_bodyParts = character.GetComponentsInChildren<BodyPart>();
    }
}