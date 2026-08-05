using UnityEngine;
using UnityEngine.Windows;

public enum PlayerType
{
    Human,
    CPU
}

public class PlayerController : MonoBehaviour
{
    [Header("プレイヤー設定")]
    [SerializeField]
    private bool m_isPlayer1 = true;

    private GameObject m_currentCharacter;

    public GameObject CurrentCharacter =>
        m_currentCharacter;

    public bool IsPlayer1 => m_isPlayer1;

    [SerializeField]
    private PlayerType m_playerType;

    public PlayerType PlayerType =>
        m_playerType;


    [Header("キャラクター生成")]
    [SerializeField]
    private Transform m_characterRoot;

    private CharacterData m_characterData;

    public CharacterData CharacterData => m_characterData;


    private BodyPart[] m_bodyParts;

    public BodyPart[] BodyParts => m_bodyParts;

    private float m_powerMultiplier = 1.0f;

    public void SetPowerMultiplier(float multiplier)
    {
        m_powerMultiplier = multiplier;
    }

    private IPlayerInput m_input;


    public void InitializeInput()
    {
        m_input = GetComponent<IPlayerInput>();

        if (m_input != null)
        {
            m_input.Initialize(this);
        }
    }



    private void Start()
    {
        InitializeBodyParts();

        IgnoreSelfCollision();
    }


    private void FixedUpdate()
    {
        m_input?.InputUpdate();
    }

    /// <summary>
    /// 使用キャラクター設定
    /// </summary>
    public void SetCharacter(CharacterData data)
    {
        m_characterData = data;
    }


    /// <summary>
    /// キャラクター生成
    /// </summary>
    /// <summary>
    /// キャラクター生成
    /// </summary>
    public void SpawnCharacter()
    {
        if (m_characterData == null)
            return;


        m_currentCharacter =
            Instantiate(
                m_characterData.CharacterPrefab,
                m_characterRoot);


        m_currentCharacter.transform.localPosition =
            Vector3.zero;

        m_currentCharacter.transform.localRotation =
            Quaternion.identity;


        InitializeBodyParts();
    }


    /// <summary>
    /// BodyPart取得
    /// </summary>
    private void InitializeBodyParts()
    {
        m_bodyParts =
            GetComponentsInChildren<BodyPart>();
    }


    /// <summary>
    /// 指定入力のパーツを回転
    /// </summary>
    public void RotatePart(
        BodyPart.InputType input)
    {
        if (m_characterData == null)
            return;


        foreach (BodyPart part in m_bodyParts)
        {
            if (part.AssignedInput != input)
                continue;


            part.Rotate(
                m_characterData.Torque * m_powerMultiplier,
                !m_isPlayer1);
        }
    }


    /// <summary>
    /// 自分のパーツ同士の衝突を無効化
    /// </summary>
    private void IgnoreSelfCollision()
    {
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();


        for (int i = 0; i < colliders.Length; i++)
        {
            for (int j = i + 1; j < colliders.Length; j++)
            {
                Physics2D.IgnoreCollision(
                    colliders[i],
                    colliders[j]);
            }
        }
    }
}