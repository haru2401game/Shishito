using UnityEngine;
using System.Threading.Tasks;

public class RoomMatchSceneManager : SceneManagerBase
{
    private static RoomMatchSceneManager m_instance;
    public static RoomMatchSceneManager Instance => m_instance;



    [Header("UI")]
    [SerializeField]
    private RoomMatchUI m_ui;


    [Header("ルーム作成")]
    [SerializeField]
    private RoomCreateUI m_createUI;



    private bool m_isCreatePanelOpen;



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



    protected override async void Start()
    {
        base.Start();


        FadeManager.Instance.FadeIn();


        m_ui.Initialize();

        m_createUI.Initialize();



        bool result =
            await PhotonManager.Instance.JoinLobby();


        if (result)
        {
            Debug.Log(
                "ルーム検索開始");
        }
    }



    private void Update()
    {
        if (m_isCreatePanelOpen)
        {
            UpdateCreateInput();
            return;
        }


        UpdateInput();
    }



    private void UpdateInput()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            m_ui.SelectBack();
        }


        if (Input.GetKeyDown(KeyCode.D))
        {
            m_ui.SelectCreate();
        }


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
            m_ui.Confirm();
        }
    }



    private void UpdateCreateInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            m_createUI.MoveSelect(-1);
        }


        if (Input.GetKeyDown(KeyCode.S))
        {
            m_createUI.MoveSelect(1);
        }


        if (Input.GetKeyDown(KeyCode.Space))
        {
            m_createUI.Confirm();
        }
    }



    public void OpenCreatePanel()
    {
        m_isCreatePanelOpen = true;

        m_createUI.Show();
    }



    public void CloseCreatePanel()
    {
        m_isCreatePanelOpen = false;

        m_createUI.Hide();
    }



    /// <summary>
    /// ルーム作成
    /// </summary>
    public async void CreateRoom(
    string roomName)
    {
        Debug.Log($"作成開始 : {roomName}");


        bool result =
            await PhotonManager.Instance
            .CreateRoom(roomName);


        Debug.Log($"作成結果 : {result}");


        if (result)
        {
            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance
                    .ChangeScene(
                        "RoomWaitingScene");
            });
        }
    }



    /// <summary>
    /// ルーム参加
    /// </summary>
    public async void JoinRoom(
        string roomName)
    {
        bool result =
            await PhotonManager.Instance
            .JoinRoom(roomName);


        if (result)
        {
            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance
                    .ChangeScene(
                        "RoomWaitingScene");
            });
        }
    }



    /// <summary>
    /// 戻る
    /// </summary>
    public void Back()
    {
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "OnlineMenuScene");
        });
    }
}