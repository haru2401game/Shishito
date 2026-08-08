using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PhotonManager :
    MonoBehaviour,
    INetworkRunnerCallbacks
{
    private static PhotonManager m_instance;

    public static PhotonManager Instance =>
        m_instance;


    // =============================
    // Runner
    // =============================

    private NetworkRunner m_runner;

    public NetworkRunner Runner =>
        m_runner;


    // =============================
    // Network Prefab
    // =============================

    [Header("Network Prefab")]
    [SerializeField]
    private NetworkObject m_onlineGameDataPrefab;

    private NetworkObject m_onlineGameData;


    // =============================
    // Room Event
    // =============================

    public Action<List<SessionInfo>>
        OnRoomListUpdated;

    public Action<PlayerRef>
        OnPlayerJoinedRoom;

    public Action<PlayerRef>
        OnPlayerLeftRoom;


    public Action
        OnRoomDisbanded;


    private bool m_isLeavingRoom;


    // =============================
    // Awake
    // =============================

    private void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
        {
            Destroy(gameObject);
            return;
        }


        m_instance = this;


        DontDestroyOnLoad(gameObject);
    }


    // =============================
    // Runner生成
    // =============================

    private NetworkRunner CreateRunner()
    {
        if (m_runner != null)
            return m_runner;


        m_runner =
            gameObject.AddComponent<NetworkRunner>();


        m_runner.AddCallbacks(this);


        Debug.Log(
            "[Photon] NetworkRunner生成");


        return m_runner;
    }


    // =============================
    // Scene Manager
    // =============================

    private NetworkSceneManagerDefault CreateSceneManager()
    {
        NetworkSceneManagerDefault sceneManager =
            GetComponent<NetworkSceneManagerDefault>();


        if (sceneManager == null)
        {
            sceneManager =
                gameObject.AddComponent<
                    NetworkSceneManagerDefault>();
        }


        return sceneManager;
    }


    // =============================
    // Lobby
    // =============================

    public async Task<bool> JoinLobby()
    {
        m_isLeavingRoom = false;


        m_runner =
            CreateRunner();


        StartGameResult result =
            await m_runner.JoinSessionLobby(
                SessionLobby.Shared);


        Debug.Log(
            result.Ok
                ? "[Photon] ロビー接続成功"
                : $"[Photon] ロビー接続失敗 : " +
                  $"{result.ShutdownReason}");


        return result.Ok;
    }


    // =============================
    // Create Room
    // =============================

    public async Task<bool> CreateRoom(
        string roomName)
    {
        if (string.IsNullOrEmpty(roomName))
            return false;


        m_isLeavingRoom = false;


        m_runner =
            CreateRunner();


        NetworkSceneManagerDefault sceneManager =
            CreateSceneManager();


        StartGameResult result =
            await m_runner.StartGame(
                new StartGameArgs()
                {
                    GameMode =
                        Fusion.GameMode.Host,

                    SessionName =
                        roomName,

                    SceneManager =
                        sceneManager
                });


        if (!result.Ok)
        {
            Debug.LogError(
                "[Photon] ルーム作成失敗 : " +
                result.ShutdownReason);

            return false;
        }


        Debug.Log(
            "[Photon] ルーム作成成功 : " +
            roomName);


        Debug.Log(
            "[Photon] Host起動完了\n" +
            $"Players = {m_runner.ActivePlayers.Count()}\n" +
            $"LocalPlayer = {m_runner.LocalPlayer}\n" +
            $"IsServer = {m_runner.IsServer}");


        // =============================
        // すでに2人いる場合
        // =============================

        TrySpawnOnlineGameData();


        return true;
    }


    // =============================
    // Join Room
    // =============================

    public async Task<bool> JoinRoom(
        string roomName)
    {
        if (string.IsNullOrEmpty(roomName))
            return false;


        m_isLeavingRoom = false;


        m_runner =
            CreateRunner();


        NetworkSceneManagerDefault sceneManager =
            CreateSceneManager();


        StartGameResult result =
            await m_runner.StartGame(
                new StartGameArgs()
                {
                    GameMode =
                        Fusion.GameMode.Client,

                    SessionName =
                        roomName,

                    SceneManager =
                        sceneManager
                });


        if (!result.Ok)
        {
            Debug.LogError(
                "[Photon] 参加失敗 : " +
                result.ShutdownReason);

            return false;
        }


        Debug.Log(
            "[Photon] 参加成功 : " +
            roomName);


        Debug.Log(
            "[Photon] Client起動完了\n" +
            $"LocalPlayer = {m_runner.LocalPlayer}\n" +
            $"IsServer = {m_runner.IsServer}");


        return true;
    }


    // =============================
    // Leave
    // =============================

    public async Task LeaveRoom()
    {
        m_isLeavingRoom = true;


        await ShutdownRunner();


        Debug.Log(
            "[Photon] Photon退出");
    }


    private async Task ShutdownRunner()
    {
        if (m_runner == null)
            return;


        NetworkRunner runner =
            m_runner;


        m_runner = null;


        m_onlineGameData = null;


        await runner.Shutdown();


        Destroy(runner.gameObject);


        await Task.Yield();
    }


    public bool IsConnected =>
        m_runner != null &&
        m_runner.IsRunning;


    // =============================
    // Session List
    // =============================

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList)
    {
        Debug.Log(
            $"[Photon] 公開ルーム数 : " +
            $"{sessionList.Count}");


        OnRoomListUpdated?.Invoke(
            sessionList);
    }


    // =============================
    // Player Joined
    // =============================

    public void OnPlayerJoined(
        NetworkRunner runner,
        PlayerRef player)
    {
        Debug.Log(
            "[Photon] プレイヤー参加 : " +
            $"{player}");


        OnPlayerJoinedRoom?.Invoke(
            player);


        if (!runner.IsServer)
            return;


        Debug.Log(
            "[Photon] Host側 Player数 : " +
            $"{runner.ActivePlayers.Count()}");


        // 2人以上なら生成
        TrySpawnOnlineGameData();
    }


    // =============================
    // Player Left
    // =============================

    public void OnPlayerLeft(
        NetworkRunner runner,
        PlayerRef player)
    {
        Debug.Log(
            "[Photon] プレイヤー退出 : " +
            $"{player}");


        OnPlayerLeftRoom?.Invoke(
            player);


        if (!runner.IsServer)
            return;


        // 2人未満になったらReadyをリセット
        if (m_onlineGameData != null &&
            runner.ActivePlayers.Count() < 2)
        {
            OnlineGameData data =
                m_onlineGameData.GetComponent<
                    OnlineGameData>();


            if (data != null)
            {
                data.Player1Ready = false;
                data.Player2Ready = false;


                Debug.Log(
                    "[Photon] プレイヤー退出によりReadyをリセット");
            }
        }
    }


    // =============================
    // OnlineGameData
    // =============================

    private void TrySpawnOnlineGameData()
    {
        if (m_runner == null)
            return;


        if (!m_runner.IsRunning)
            return;


        if (!m_runner.IsServer)
            return;


        int playerCount =
            m_runner.ActivePlayers.Count();


        if (playerCount < 2)
        {
            Debug.Log(
                "[Photon] " +
                $"OnlineGameData待機中 : " +
                $"PlayerCount={playerCount}");

            return;
        }


        SpawnOnlineGameData(
            m_runner);
    }


    private void SpawnOnlineGameData(
        NetworkRunner runner)
    {
        if (!runner.IsServer)
            return;


        if (m_onlineGameData != null)
        {
            Debug.Log(
                "[Photon] " +
                "OnlineGameDataは既に存在します。");

            return;
        }


        if (m_onlineGameDataPrefab == null)
        {
            Debug.LogError(
                "[Photon] " +
                "OnlineGameDataPrefabが設定されていません。");

            return;
        }


        Debug.Log(
            "[Photon] OnlineGameData Spawn開始");


        m_onlineGameData =
            runner.Spawn(
                m_onlineGameDataPrefab,
                Vector3.zero,
                Quaternion.identity);


        if (m_onlineGameData == null)
        {
            Debug.LogError(
                "[Photon] " +
                "OnlineGameData Spawn失敗");

            return;
        }


        Debug.Log(
            "[Photon] OnlineGameData Spawn成功\n" +
            $"NetworkObject = {m_onlineGameData}\n" +
            $"NetworkId = {m_onlineGameData.Id}");
    }


    // =============================
    // Shutdown
    // =============================

    public void OnShutdown(
        NetworkRunner runner,
        ShutdownReason shutdownReason)
    {
        Debug.Log(
            "[Photon] Shutdown : " +
            shutdownReason);


        if (!m_isLeavingRoom &&
            !runner.IsServer)
        {
            Debug.Log(
                "[Photon] " +
                "ホストが退出したためルーム解散");


            OnRoomDisbanded?.Invoke();
        }


        m_onlineGameData = null;


        m_isLeavingRoom = false;
    }


    // =============================
    // Network Input
    // =============================

    public void OnInput(
        NetworkRunner runner,
        NetworkInput input)
    {
        NetworkInputData data =
            new NetworkInputData();

        NetworkButtons buttons =
            default;

        // =========================
        // 1P / 2P入力
        // =========================

        if (runner.IsServer)
        {
            // Host = 1P

            if (Input.GetKey(KeyCode.W))
            {
                buttons.Set(
                    NetworkInputButton.Up,
                    true);
            }

            if (Input.GetKey(KeyCode.A))
            {
                buttons.Set(
                    NetworkInputButton.Left,
                    true);
            }

            if (Input.GetKey(KeyCode.S))
            {
                buttons.Set(
                    NetworkInputButton.Down,
                    true);
            }

            if (Input.GetKey(KeyCode.D))
            {
                buttons.Set(
                    NetworkInputButton.Right,
                    true);
            }
        }
        else
        {
            // Client = 2P

            if (Input.GetKey(KeyCode.UpArrow))
            {
                buttons.Set(
                    NetworkInputButton.Up,
                    true);
            }

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                buttons.Set(
                    NetworkInputButton.Left,
                    true);
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {
                buttons.Set(
                    NetworkInputButton.Down,
                    true);
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {
                buttons.Set(
                    NetworkInputButton.Right,
                    true);
            }
        }

        data.Buttons = buttons;

        input.Set(data);
    }


    public void OnInputMissing(
        NetworkRunner runner,
        PlayerRef player,
        NetworkInput input)
    {
    }


    // =============================
    // Connection
    // =============================

    void INetworkRunnerCallbacks.OnConnectedToServer(
        NetworkRunner runner)
    {
        Debug.Log(
            "[Photon] Server接続");
    }


    void INetworkRunnerCallbacks.OnDisconnectedFromServer(
        NetworkRunner runner,
        NetDisconnectReason reason)
    {
        Debug.Log(
            "[Photon] Server切断 : " +
            reason);
    }


    public void OnConnectRequest(
        NetworkRunner runner,
        NetworkRunnerCallbackArgs.ConnectRequest request,
        byte[] token)
    {
    }


    public void OnConnectFailed(
        NetworkRunner runner,
        NetAddress remoteAddress,
        NetConnectFailedReason reason)
    {
        Debug.LogError(
            "[Photon] 接続失敗 : " +
            reason);
    }


    // =============================
    // Simulation
    // =============================

    public void OnUserSimulationMessage(
        NetworkRunner runner,
        SimulationMessagePtr message)
    {
    }


    public void OnReliableDataReceived(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        ArraySegment<byte> data)
    {
    }


    public void OnReliableDataProgress(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        float progress)
    {
    }


    // =============================
    // Scene
    // =============================

    public void OnSceneLoadStart(
        NetworkRunner runner)
    {
        Debug.Log(
            "[Photon] シーンロード開始 : " +
            $"{runner.SimulationUnityScene.name}");
    }


    public void OnSceneLoadDone(
        NetworkRunner runner)
    {
        Debug.Log(
            "[Photon] シーンロード完了 : " +
            $"{SceneManager.GetActiveScene().name}");


        // HostならOnlineGameDataを再確認
        if (runner.IsServer)
        {
            TrySpawnOnlineGameData();
        }
    }


    // =============================
    // AOI
    // =============================

    public void OnObjectEnterAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }


    public void OnObjectExitAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }


    // =============================
    // Host Migration
    // =============================

    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken token)
    {
    }


    // =============================
    // Authentication
    // =============================

    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data)
    {
    }
}