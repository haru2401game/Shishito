using System.Collections;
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

    [SerializeField]
    private SpriteRenderer[] m_spriteRenderers;
    

    [SerializeField]
    private float m_torqueMultiplier = 1.0f;

    [SerializeField]
    private float m_normalAngularDamping = 0.05f;

    [SerializeField]
    private float m_brokenAngularDamping = 8.0f;


    [SerializeField]
    private InputType m_inputType;


    [Header("エフェクト")]
    [SerializeField]
    private GameObject m_headBreakEffectPrefab;

    [SerializeField]
    private GameObject m_bodyBreakEffectPrefab;

    private Joint2D[] m_joints;

    public InputType AssignedInput => m_inputType;


    private bool m_isBroken = false;

    public PartType Type => m_partType;

    public bool IsBroken => m_isBroken;


    private PlayerController m_player;

    private AudioSource m_audioSource;

    private bool m_isKOStarted = false;


    private Rigidbody2D[] m_rigidbodies;



    private void Awake()
    {
        m_player =
            GetComponentInParent<PlayerController>();


        m_rigidbodies =
            GetComponentsInChildren<Rigidbody2D>();

        m_joints = GetComponentsInChildren<Joint2D>();

        SetAngularDamping(
            m_normalAngularDamping);
    }



    public void Rotate(
        float torque,
        bool reverse)
    {
        float finalTorque =
            (reverse ? 1 : -1)
            * torque
            * m_torqueMultiplier;


        foreach (Rigidbody2D rb in m_rigidbodies)
        {
            if (rb == null)
                continue;


            rb.AddTorque(
                finalTorque,
                ForceMode2D.Force);
        }
    }



    private void SetAngularDamping(
        float value)
    {
        foreach (Rigidbody2D rb in m_rigidbodies)
        {
            if (rb == null)
                continue;


            rb.angularDamping = value;
        }
    }



    public void Damage()
    {
        GamePlaySceneManager gamePlaySceneManager =
            GamePlaySceneManager.Instance;

        if (m_isBroken ||
            gamePlaySceneManager == null ||
            !gamePlaySceneManager.IsBattleStarted ||
            gamePlaySceneManager.IsKO())
            return;



        PlayDamageSE();


        SpawnBreakEffect(
            m_partType == PartType.Head);



        // ==========================
        // 頭部破壊 = KO
        // ==========================

        if (m_partType == PartType.Head)
        {
            if (m_isKOStarted)
                return;


            GamePlaySceneManager.Instance.SetKOState(true);

            m_isKOStarted = true;


            if (m_player != null)
            {
                CharacterData data =
                    m_player.CharacterData;


                if (data != null &&
                    data.HeadBroken != null &&
                    m_spriteRenderers.Length > 0)
                {
                    m_spriteRenderers[0].sprite =
                        data.HeadBroken;
                }
            }

            // ジョイントを外す
            foreach (Joint2D joint in m_joints)
            {
                if (joint != null)
                {
                    Destroy(joint);
                }
            }


            if (CameraEffect.Instance != null)
            {
                CameraEffect.Instance.Shake(
                    1.0f,
                    0.2f);


                CameraEffect.Instance.KOEffect(
                    transform,
                    0.5f,
                    3.5f);
            }


            StartCoroutine(
                KOSequence());


            return;
        }



        // ==========================
        // ヒットストップ（手足に当たったとき）
        // ==========================
        // 部位破壊できないキャラ（コウテイ）にも手ごたえを出すため、
        // CanBreakParts の判定より前で呼ぶ

        HitStopManager.Instance.Play();


        // ==========================
        // 体の部位破壊
        // ==========================

        if (m_player != null &&
            m_player.CharacterData != null &&
            !m_player.CharacterData.CanBreakParts)
        {
            return;
        }


        m_isBroken = true;


        m_torqueMultiplier = 0.1f;


        SetAngularDamping(
            m_brokenAngularDamping);


        foreach (SpriteRenderer renderer in m_spriteRenderers)
        {
            if (renderer != null)
            {
                renderer.color =
                    Color.black;
            }
        }



        if (m_player != null)
        {
            BattleUIManager.Instance.BreakPart(
                m_player.IsPlayer1 ? 0 : 1,
                m_partType);
        }
    }



    private void PlayDamageSE()
    {
        if (m_player == null)
            return;


        if (m_audioSource == null)
        {
            m_audioSource =
                m_player.GetComponent<AudioSource>();
        }


        if (m_audioSource == null)
            return;


        CharacterData data =
            m_player.CharacterData;


        if (data == null ||
            data.DamageSE == null ||
            data.DamageSE.Length == 0)
            return;



        AudioClip clip =
            data.DamageSE[
                Random.Range(
                    0,
                    data.DamageSE.Length)];



        if (clip != null)
        {
            m_audioSource.PlayOneShot(
                clip);
        }
    }



    private IEnumerator KOSequence()
    {
        GamePlaySceneManager.Instance.PlayKOSound();

        GamePlaySceneManager.Instance.ShowKOImage();


        Time.timeScale = 0.1f;


        yield return new WaitForSecondsRealtime(1.5f);


        Time.timeScale = 1.0f;



        if (m_player == null)
        {
            m_player =
                GetComponentInParent<PlayerController>();
        }



        m_isKOStarted = false;



        if (GameStock.Instance != null &&
            m_player != null)
        {
            GameStock.Instance.AddStock(
                m_player);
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


            string currentSceneName =
                UnityEngine.SceneManagement.SceneManager
                .GetActiveScene()
                .name;


            SceneChangeManager.Instance.ChangeScene(
                currentSceneName);
        }
    }



    private void SpawnBreakEffect(
        bool isHead)
    {
        GameObject prefab =
            isHead
            ? m_headBreakEffectPrefab
            : m_bodyBreakEffectPrefab;


        if (prefab == null)
            return;



        Instantiate(
            prefab,
            transform.position,
            Quaternion.identity);
    }



    public void Repair()
    {
        m_isBroken = false;


        m_torqueMultiplier = 1.0f;


        SetAngularDamping(
            m_normalAngularDamping);



        foreach (SpriteRenderer renderer in m_spriteRenderers)
        {
            if (renderer != null)
            {
                renderer.color =
                    Color.white;
            }
        }
    }
}
