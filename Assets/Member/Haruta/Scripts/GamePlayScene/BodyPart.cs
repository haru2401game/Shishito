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

    public enum InputType
    {
        W,
        A,
        S,
        D,
        None
    }

    [SerializeField]
    private PartType m_partType;

    // この部位に含まれるSpriteRenderer
    [SerializeField]
    private SpriteRenderer[] m_spriteRenderers;

    [SerializeField]
    private float m_rotateSpeedMultiplier = 1.0f;

    [SerializeField]
    private InputType m_inputType;

    [SerializeField]
    private HingeJoint2D[] m_hingeJoints;

    public InputType AssignedInput => m_inputType;

    private bool m_isBroken = false;

    public PartType Type => m_partType;
    public bool IsBroken => m_isBroken;
    public float RotateSpeedMultiplier => m_rotateSpeedMultiplier;

    private PlayerController m_player;

    private AudioSource m_audioSource;

    private bool m_isKOStarted = false;


    private void Awake()
    {
        m_player = GetComponentInParent<PlayerController>();
    }

    public void Rotate(bool isPlayer1, float motorSpeed, float maxMotorTorque)
    {
        KeyCode key = GetKeyCode(isPlayer1);

        foreach (HingeJoint2D joint in m_hingeJoints)
        {
            if (joint == null)
                continue;

            JointMotor2D motor = joint.motor;
            motor.maxMotorTorque = maxMotorTorque;

            if (Input.GetKey(key))
            {
                motor.motorSpeed =
                    (isPlayer1 ? 1 : -1) *
                    motorSpeed *
                    m_rotateSpeedMultiplier;

                joint.motor = motor;
                joint.useMotor = true;
            }
            else
            {
                joint.useMotor = false;
            }
        }
    }

    private KeyCode GetKeyCode(bool isPlayer1)
    {
        if (isPlayer1)
        {
            switch (m_inputType)
            {
                case InputType.W: return KeyCode.W;
                case InputType.A: return KeyCode.A;
                case InputType.S: return KeyCode.S;
                case InputType.D: return KeyCode.D;
                case InputType.None: return KeyCode.None;
            }
        }
        else
        {
            switch (m_inputType)
            {
                case InputType.W: return KeyCode.UpArrow;
                case InputType.A: return KeyCode.LeftArrow;
                case InputType.S: return KeyCode.DownArrow;
                case InputType.D: return KeyCode.RightArrow;
                case InputType.None: return KeyCode.None;
            }
        }

        return KeyCode.None;
    }

    /// ダメージを受ける
    public void Damage()
    {
        if (m_isBroken || GamePlaySceneManager.Instance.IsKO())
            return;

        PlayDamageSE();

        //プレイヤーの頭に当たったらラウンドの終了・リスタート
        if (m_partType == PartType.Head)
        {
            if (m_isKOStarted)
                return;

            GamePlaySceneManager.Instance.SetKOState(true);
            m_isKOStarted = true;

            if (m_player != null)
            {
                CharacterData data = m_player.CharacterData;

                if (data != null &&
                    data.HeadBroken != null &&
                    m_spriteRenderers.Length > 0)
                {
                    m_spriteRenderers[0].sprite = data.HeadBroken;
                }
            }

            CameraEffect.Instance.Shake(1.0f, 0.2f);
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

    private void PlayDamageSE()
    {
        if (m_player == null)
            return;

        if (m_audioSource == null)
            m_audioSource = m_player.GetComponent<AudioSource>();

        if (m_audioSource == null)
            return;

        CharacterData data = m_player.CharacterData;

        if (data == null || data.DamageSE == null || data.DamageSE.Length == 0)
            return;

        AudioClip clip = data.DamageSE[
            Random.Range(0, data.DamageSE.Length)
        ];

        if (clip != null)
        {
            m_audioSource.PlayOneShot(clip);
        }
    }

    private IEnumerator KOSequence()
    {
        GamePlaySceneManager.Instance.PlayKOSound();
        GamePlaySceneManager.Instance.ShowKOImage();
        //ゲームの進みをスローにする
        Time.timeScale = 0.2f;

        yield return new WaitForSecondsRealtime(1.5f);

        //進みを通常に戻す
        Time.timeScale = 1.0f;

        if (m_player == null)
        {
            m_player = GetComponentInParent<PlayerController>();
        }

        m_isKOStarted = false;

        //勝者にストックを追加
        if (GameStock.Instance != null && m_player != null)
        {
            GameStock.Instance.AddStock(m_player);
        }

        if (StockManager.Instance.IsGameFinished())
        {
            if (StockManager.Instance.Player1Wins >= 3)
            {
                GameStock.Instance.ForceEndGame(true);
            }
            else
            {
                GameStock.Instance.ForceEndGame(false);
            } 
        }
        else
        {
            GamePlaySceneManager.Instance.HideKOImage();
            GamePlaySceneManager.Instance.SetKOState(false);
            //ステージをリスタート
            string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            SceneChangeManager.Instance.ChangeScene(currentSceneName);
        }

    }

    /// 修理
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