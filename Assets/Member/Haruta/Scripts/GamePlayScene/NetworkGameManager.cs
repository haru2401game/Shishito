using Fusion;
using UnityEngine;

public class NetworkGameManager : NetworkBehaviour
{
    private static NetworkGameManager m_instance;

    public static NetworkGameManager Instance =>
        m_instance;


    [Header("プレイヤープレハブ")]

    [SerializeField]
    private NetworkObject m_player1Prefab;

    [SerializeField]
    private NetworkObject m_player2Prefab;


    [Header("スポーン位置")]

    [SerializeField]
    private Transform m_player1SpawnPoint;

    [SerializeField]
    private Transform m_player2SpawnPoint;


    public override void Spawned()
    {
        m_instance = this;


        // =========================
        // ホストだけが生成
        // =========================

        if (!Runner.IsServer)
            return;


        SpawnPlayers();
    }


    private void SpawnPlayers()
    {
        OnlineGameData select =
    OnlineGameData.Instance;


        if (select == null)
        {
            Debug.LogError(
                "OnlineGameDataがありません。");

            return;
        }


        // =========================
        // キャラクター取得
        // =========================

        int player1Character =
            select.Player1Character;

        int player2Character =
            select.Player2Character;


        if (player1Character < 0 ||
            player2Character < 0)
        {
            Debug.LogError(
                $"キャラクター選択が不正です。" +
                $" 1P={player1Character}" +
                $" 2P={player2Character}");

            return;
        }


        // =========================
        // プレイヤー取得
        // =========================

        PlayerRef player1 =
            Runner.LocalPlayer;


        PlayerRef player2 =
            GetPlayer2();


        if (player2 == PlayerRef.None)
        {
            Debug.LogError(
                "2PのPlayerRefを取得できません。");

            return;
        }


        Debug.Log(
            $"オンラインプレイヤー生成。" +
            $" 1P={player1Character}" +
            $" 2P={player2Character}");


        // =========================
        // 1P生成
        // =========================

        if (m_player1Prefab == null)
        {
            Debug.LogError(
                "1Pプレイヤープレハブが設定されていません。");

            return;
        }


        Runner.Spawn(
            m_player1Prefab,
            m_player1SpawnPoint.position,
            m_player1SpawnPoint.rotation,
            player1,
            (runner, networkObject) =>
            {
                NetworkPlayerController controller =
                    networkObject.GetComponent<
                        NetworkPlayerController>();


                if (controller == null)
                {
                    Debug.LogError(
                        "1PプレハブにNetworkPlayerControllerがありません。");

                    return;
                }


                controller.PlayerIndex = 0;

                controller.CharacterIndex =
                    player1Character;
            });


        // =========================
        // 2P生成
        // =========================

        if (m_player2Prefab == null)
        {
            Debug.LogError(
                "2Pプレイヤープレハブが設定されていません。");

            return;
        }


        Runner.Spawn(
            m_player2Prefab,
            m_player2SpawnPoint.position,
            m_player2SpawnPoint.rotation,
            player2,
            (runner, networkObject) =>
            {
                NetworkPlayerController controller =
                    networkObject.GetComponent<
                        NetworkPlayerController>();


                if (controller == null)
                {
                    Debug.LogError(
                        "2PプレハブにNetworkPlayerControllerがありません。");

                    return;
                }


                controller.PlayerIndex = 1;

                controller.CharacterIndex =
                    player2Character;
            });
    }


    /// <summary>
    /// 2PのPlayerRef取得
    /// </summary>
    private PlayerRef GetPlayer2()
    {
        foreach (PlayerRef player
            in Runner.ActivePlayers)
        {
            if (player != Runner.LocalPlayer)
            {
                return player;
            }
        }


        return PlayerRef.None;
    }


    public override void Despawned(
        NetworkRunner runner,
        bool hasState)
    {
        if (m_instance == this)
        {
            m_instance = null;
        }
    }
}