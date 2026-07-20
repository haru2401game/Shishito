using UnityEngine;

public class GamePlaySceneManager : SceneManagerBase
{
    public static GamePlaySceneManager Instance { get; private set; }

    [Header("プレイヤープレハブ")]
    [SerializeField]
    private GameObject m_player1Prefab;

    [SerializeField]
    private GameObject m_player2Prefab;

    [Header("スポーン位置")]
    [SerializeField]
    private Transform m_player1SpawnPoint;

    [SerializeField]
    private Transform m_player2SpawnPoint;

    [Header("SE")]
    [SerializeField]
    private AudioSource m_audioSource;
    [SerializeField]
    private AudioClip m_koSE;

    [Header("KO演出")]
    [SerializeField]
    private GameObject m_koImage;
    private bool m_isKO;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }

    protected override void Start()
    {
        base.Start();

        if (m_koImage != null)
        {
            m_koImage.SetActive(false);
        }

        SpawnPlayers();
    }

    /// <summary>
    /// プレイヤー生成
    /// </summary>
    private void SpawnPlayers()
    {
        // 1P生成
        GameObject player1 = Instantiate(
            m_player1Prefab,
            m_player1SpawnPoint.position,
            m_player1SpawnPoint.rotation
        );

        PlayerController player1Control =
            player1.GetComponent<PlayerController>();

        player1Control.SetCharacter(GameDataManager.Instance.Player1Character);

        PlayerSpriteRender player1Render =
            player1.GetComponent<PlayerSpriteRender>();

        player1Render.SetCharacter(
            GameDataManager.Instance.Player1Character
        );

        // 2P生成
        GameObject player2 = Instantiate(
            m_player2Prefab,
            m_player2SpawnPoint.position,
            m_player2SpawnPoint.rotation
        );

        PlayerController player2Control =
            player2.GetComponent<PlayerController>();

        player2Control.SetCharacter(GameDataManager.Instance.Player2Character);

        PlayerSpriteRender player2Render =
            player2.GetComponent<PlayerSpriteRender>();

        player2Render.SetCharacter(
            GameDataManager.Instance.Player2Character
        );

        BattleUIManager.Instance.SetPlayerCharacter(
            0,
            GameDataManager.Instance.Player1Character
        );

        BattleUIManager.Instance.SetPlayerCharacter(
            1,
            GameDataManager.Instance.Player2Character
        );
    }

    public void PlayKOSound()
    {
        m_audioSource.PlayOneShot(m_koSE);
    }

    public void SetKOState(bool isKO)
    {
        m_isKO = isKO;
    }

    public bool IsKO()
    {
        return m_isKO;
    }

    public void ShowKOImage()
    {
        if (m_koImage != null)
        {
            m_koImage.SetActive(true);
        }
    }

    public void HideKOImage()
    {
        if (m_koImage != null)
        {
            m_koImage.SetActive(false);
        }
    }
}