using UnityEngine;

public class GamePlaySceneManager : MonoBehaviour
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

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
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

}