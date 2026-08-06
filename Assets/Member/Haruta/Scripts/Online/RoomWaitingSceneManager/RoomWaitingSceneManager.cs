using Fusion;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;


public class RoomWaitingSceneManager : SceneManagerBase
{
    private static RoomWaitingSceneManager m_instance;

    public static RoomWaitingSceneManager Instance =>
        m_instance;


    [SerializeField]
    private RoomWaitingUI m_ui;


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


        UpdatePlayerCount();

        bool isHost =
            PhotonManager.Instance.Runner.IsServer;

        m_ui.SetCanStart(isHost);
    }

    private void Update()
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

    private void Confirm()
    {
        switch (m_ui.CurrentSelect)
        {
            case RoomWaitingUI.SelectMenu.Exit:

                LeaveRoom();

                break;


            case RoomWaitingUI.SelectMenu.Start:

                if (!PhotonManager.Instance.Runner.IsServer)
                    return;


                StartGame();

                break;
        }
    }

    private async void LeaveRoom()
    {
        await PhotonManager.Instance.LeaveRoom();


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene("OnlineMenuScene");
        });
    }

    private void StartGame()
    {
        if (PhotonManager.Instance.Runner == null)
            return;

        int count =
        PhotonManager.Instance.Runner
        .ActivePlayers
        .Count();

        if (count < 2)
        {
            Debug.Log("プレイヤー待機中");
            return;
        }

        PhotonManager.Instance.Runner.LoadScene(
            "CharacterSelectScene",
            LoadSceneMode.Single);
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
    }



    private void PlayerJoined(
        PlayerRef player)
    {
        UpdatePlayerCount();
    }



    private void PlayerLeft(
        PlayerRef player)
    {
        UpdatePlayerCount();
    }



    private void UpdatePlayerCount()
    {
        if (PhotonManager.Instance.Runner == null)
            return;


        int count =
            PhotonManager.Instance.Runner
            .ActivePlayers
            .Count();


        m_ui.UpdatePlayerCount(count);
    }
}