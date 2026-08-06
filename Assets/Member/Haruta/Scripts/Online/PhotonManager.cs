using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


public class PhotonManager :
    MonoBehaviour,
    INetworkRunnerCallbacks
{
    private static PhotonManager m_instance;

    public static PhotonManager Instance =>
        m_instance;



    private NetworkRunner m_runner;

    public NetworkRunner Runner =>
        m_runner;



    public Action<List<SessionInfo>>
        OnRoomListUpdated;
    public Action<PlayerRef> OnPlayerJoinedRoom;
    public Action<PlayerRef> OnPlayerLeftRoom;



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



    /// <summary>
    /// Runner生成
    /// </summary>
    private NetworkRunner CreateRunner()
    {
        if (m_runner != null)
            return m_runner;


        NetworkRunner existing =
            GetComponent<NetworkRunner>();

        if (existing != null)
        {
            m_runner = existing;

            return m_runner;
        }


        m_runner =
            gameObject.AddComponent<NetworkRunner>();


        m_runner.AddCallbacks(this);


        return m_runner;
    }



    /// <summary>
    /// ロビー参加
    /// </summary>
    /// <summary>
    /// ロビー参加
    /// </summary>
    public async Task<bool> JoinLobby()
    {
        m_runner =
            CreateRunner();


        StartGameResult result =
            await m_runner.JoinSessionLobby(
                SessionLobby.Shared);

        Debug.Log(
            result.Ok
            ? "ロビー接続成功"
            : $"ロビー接続失敗 : {result.ShutdownReason}");

        return result.Ok;
    }



    /// <summary>
    /// ルーム作成
    /// </summary>
    public async Task<bool> CreateRoom(
        string roomName)
    {
        if (string.IsNullOrEmpty(roomName))
            return false;

        m_runner =
            CreateRunner();

        StartGameResult result =
            await m_runner.StartGame(
                new StartGameArgs()
                {
                    GameMode =
                        Fusion.GameMode.Host,

                    SessionName =
                        roomName,

                    SceneManager =
                        new NetworkSceneManagerDefault()
                });

        Debug.Log(
            result.Ok
            ? $"ルーム作成成功 : {roomName}"
            : $"作成失敗 : {result.ShutdownReason}");

        return result.Ok;
    }



    /// <summary>
    /// ルーム参加
    /// </summary>
    public async Task<bool> JoinRoom(
        string roomName)
    {
        if (string.IsNullOrEmpty(roomName))
            return false;


        await ShutdownRunner();


        m_runner =
            CreateRunner();



        StartGameResult result =
            await m_runner.StartGame(
                new StartGameArgs()
                {
                    GameMode =
                        Fusion.GameMode.Client,


                    SessionName =
                        roomName,


                    SceneManager =
                        new NetworkSceneManagerDefault()
                });



        Debug.Log(
            result.Ok
            ? $"参加成功 : {roomName}"
            : $"参加失敗 : {result.ShutdownReason}");


        return result.Ok;
    }



    /// <summary>
    /// 退出
    /// </summary>
    public async Task LeaveRoom()
    {
        await ShutdownRunner();

        Debug.Log(
            "Photon退出");
    }



    private async Task ShutdownRunner()
    {
        if (m_runner == null)
            return;


        await m_runner.Shutdown();


        Destroy(m_runner);


        m_runner = null;


        await Task.Yield();
    }



    public bool IsConnected =>
        m_runner != null &&
        m_runner.IsRunning;



    //=============================
    // Session List
    //=============================

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList)
    {
        Debug.Log(
            $"公開ルーム数 : {sessionList.Count}");


        OnRoomListUpdated?.Invoke(
            sessionList);
    }



    //=============================
    // Callbacks
    //=============================

    public void OnPlayerJoined(
    NetworkRunner runner,
    PlayerRef player)
    {
        Debug.Log(
            $"プレイヤー参加 : {player}");

        OnPlayerJoinedRoom?.Invoke(player);
    }


    public void OnPlayerLeft(
    NetworkRunner runner,
    PlayerRef player)
    {
        Debug.Log(
            $"プレイヤー退出 : {player}");

        OnPlayerLeftRoom?.Invoke(player);
    }


    public void OnInput(
        NetworkRunner runner,
        NetworkInput input)
    {
    }


    public void OnInputMissing(
        NetworkRunner runner,
        PlayerRef player,
        NetworkInput input)
    {
    }


    public void OnShutdown(
        NetworkRunner runner,
        ShutdownReason shutdownReason)
    {
        Debug.Log(
            shutdownReason);
    }


    void INetworkRunnerCallbacks.OnConnectedToServer(
    NetworkRunner runner)
    {
        Debug.Log(
            "Server接続");
    }


    void INetworkRunnerCallbacks.OnDisconnectedFromServer(
        NetworkRunner runner,
        NetDisconnectReason reason)
    {
        Debug.Log(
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
    }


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


    public void OnSceneLoadDone(
        NetworkRunner runner)
    {
    }


    public void OnSceneLoadStart(
        NetworkRunner runner)
    {
    }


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


    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken token)
    {
    }


    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data)
    {
    }
}