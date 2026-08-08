using UnityEngine;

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

    public bool IsPlayer1 =>
        m_isPlayer1;


    [SerializeField]
    private PlayerType m_playerType;

    public PlayerType PlayerType =>
        m_playerType;


    [Header("キャラクター生成")]
    [SerializeField]
    private Transform m_characterRoot;


    private CharacterData m_characterData;

    public CharacterData CharacterData =>
        m_characterData;


    private BodyPart[] m_bodyParts;

    public BodyPart[] BodyParts =>
        m_bodyParts;


    private float m_powerMultiplier = 1.0f;


    private IPlayerInput m_input;


    public void SetPowerMultiplier(float multiplier)
    {
        m_powerMultiplier = multiplier;
    }


    public void InitializeInput()
    {
        m_input =
            GetComponent<IPlayerInput>();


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


    public void SetPlayer1(bool isPlayer1)
    {
        m_isPlayer1 = isPlayer1;
    }


    public void SetCharacter(CharacterData data)
    {
        m_characterData = data;
    }


    public void SpawnCharacter()
    {
        if (m_characterData == null)
        {
            Debug.LogWarning(
                "CharacterDataが設定されていません。");

            return;
        }


        if (m_characterData.CharacterPrefab == null)
        {
            Debug.LogError(
                "CharacterPrefabが設定されていません。");

            return;
        }


        if (m_characterRoot == null)
        {
            Debug.LogError(
                "CharacterRootが設定されていません。");

            return;
        }


        // 既に生成されている場合は生成しない
        if (m_currentCharacter != null)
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


        IgnoreSelfCollision();
    }


    private void InitializeBodyParts()
    {
        m_bodyParts =
            GetComponentsInChildren<BodyPart>();
    }


    public void RotatePart(
        BodyPart.InputType input)
    {
        if (m_characterData == null)
            return;


        if (m_bodyParts == null)
            return;


        foreach (BodyPart part in m_bodyParts)
        {
            if (part == null)
                continue;


            if (part.AssignedInput != input)
                continue;


            part.Rotate(
                m_characterData.Torque *
                m_powerMultiplier,
                !m_isPlayer1);
        }
    }


    private void IgnoreSelfCollision()
    {
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();


        for (int i = 0;
             i < colliders.Length;
             i++)
        {
            for (int j = i + 1;
                 j < colliders.Length;
                 j++)
            {
                Physics2D.IgnoreCollision(
                    colliders[i],
                    colliders[j]);
            }
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        if (m_input is HumanInputController humanInput)
        {
            humanInput.SetActive(enabled);
        }
    }
}