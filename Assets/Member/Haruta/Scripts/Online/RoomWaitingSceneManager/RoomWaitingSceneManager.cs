using Fusion;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomWaitingSceneManager :
    SceneManagerBase
{
    private static RoomWaitingSceneManager m_instance;

    public static RoomWaitingSceneManager Instance =>
        m_instance;



    [Header("UI")]
    [SerializeField]
    private RoomWaitingUI m_ui;



    private bool m_isRoomDisbanded;



    protected override void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
        {
            Destroy(gameObject);
            return;
        }


        m_instance = this;


        base.Awake();
    }



    protected override void Start()
    {
        base.Start();


        FadeManager.Instance.FadeIn();


        m_ui.Initialize();


        PhotonManager.Instance
            .OnPlayerJoinedRoom +=
            PlayerJoined;


        PhotonManager.Instance
            .OnPlayerLeftRoom +=
            PlayerLeft;


        PhotonManager.Instance
            .OnRoomDisbanded +=
            RoomDisbanded;


        UpdatePlayerCount();


        // ホストかどうか
        if (PhotonManager.Instance.Runner != null)
        {
            bool isHost =
                PhotonManager.Instance
                .Runner
                .IsServer;


            m_ui.SetCanStart(
                isHost &&
                GetPlayerCount() >= 2);
        }
    }



    private void Update()
    {
        // ルーム解散後
        if (m_isRoomDisbanded)
        {
            UpdateDisbandedInput();
            return;
        }


        UpdateInput();
    }



    /// <summary>
    /// 通常操作
    /// </summary>
    private void UpdateInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            m_ui.MoveSelect(-1);
        }


        if (Input.GetKeyDown(KeyCode.S))
        {
            m_ui.MoveSelect(1);
        }


        if (Input.GetKeyDown(KeyCode.Space))
        {
            Confirm();
        }
    }



    /// <summary>
    /// ルーム解散後の操作
    /// </summary>
    private void UpdateDisbandedInput()
    {
        if (!Input.anyKeyDown)
            return;


        ReturnToRoomMatch();
    }



    /// <summary>
    /// 決定
    /// </summary>
    private void Confirm()
    {
        switch (m_ui.CurrentSelect)
        {
            case RoomWaitingUI.SelectMenu.Exit:

                LeaveRoom();

                break;


            case RoomWaitingUI.SelectMenu.Start:

                StartGame();

                break;
        }
    }



    /// <summary>
    /// ルーム退出
    /// </summary>
    private async void LeaveRoom()
    {
        await PhotonManager.Instance
            .LeaveRoom();


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "OnlineMenuScene");
        });
    }



    /// <summary>
    /// ゲーム開始
    /// </summary>
    private void StartGame()
    {
        NetworkRunner runner =
            PhotonManager.Instance.Runner;


        if (runner == null)
        {
            Debug.LogWarning(
                "NetworkRunnerが存在しません。");

            return;
        }


        // ホスト以外は開始できない
        if (!runner.IsServer)
        {
            Debug.LogWarning(
                "ゲーム開始はルーム主のみ可能です。");

            return;
        }


        // プレイヤー人数確認
        int playerCount =
            GetPlayerCount();


        if (playerCount < 2)
        {
            Debug.Log(
                "プレイヤーが2人揃っていません。");

            return;
        }


        Debug.Log(
            "ゲーム開始");


        Debug.Log(
            "CharacterSelectSceneへ移動します。");


        var result =
            runner.LoadScene(
                "CharacterSelectScene",
                LoadSceneMode.Single);

        Debug.Log(
            $"LoadScene実行 : {result}");
    }



    /// <summary>
    /// プレイヤー参加
    /// </summary>
    private void PlayerJoined(
        PlayerRef player)
    {
        Debug.Log(
            $"プレイヤー参加 : {player}");


        UpdatePlayerCount();
    }



    /// <summary>
    /// プレイヤー退出
    /// </summary>
    private void PlayerLeft(
        PlayerRef player)
    {
        Debug.Log(
            $"プレイヤー退出 : {player}");


        UpdatePlayerCount();
    }



    /// <summary>
    /// プレイヤー人数更新
    /// </summary>
    private void UpdatePlayerCount()
    {
        int count =
            GetPlayerCount();


        m_ui.UpdatePlayerCount(
            count);


        // ホストだけSTART可能
        NetworkRunner runner =
            PhotonManager.Instance.Runner;


        if (runner == null)
            return;


        bool isHost =
            runner.IsServer;


        m_ui.SetCanStart(
            isHost &&
            count >= 2);
    }



    /// <summary>
    /// プレイヤー人数取得
    /// </summary>
    private int GetPlayerCount()
    {
        NetworkRunner runner =
            PhotonManager.Instance.Runner;


        if (runner == null)
            return 0;


        return runner.ActivePlayers.Count();
    }



    /// <summary>
    /// ルーム解散
    /// </summary>
    private void RoomDisbanded()
    {
        if (m_isRoomDisbanded)
            return;


        Debug.Log(
            "ルームが解散されました");


        m_isRoomDisbanded = true;


        m_ui.ShowRoomDisbanded();
    }



    /// <summary>
    /// ルームマッチへ戻る
    /// </summary>
    private void ReturnToRoomMatch()
    {
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "RoomMatchScene");
        });
    }



    private void OnDestroy()
    {
        if (PhotonManager.Instance == null)
            return;


        PhotonManager.Instance
            .OnPlayerJoinedRoom -=
            PlayerJoined;


        PhotonManager.Instance
            .OnPlayerLeftRoom -=
            PlayerLeft;


        PhotonManager.Instance
            .OnRoomDisbanded -=
            RoomDisbanded;
    }
}