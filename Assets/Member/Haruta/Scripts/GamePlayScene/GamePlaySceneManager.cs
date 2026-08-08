using Fusion;
using UnityEngine;

public class GamePlaySceneManager :
    SceneManagerBase
{
    public static GamePlaySceneManager Instance
    {
        get;
        private set;
    }


    [Header("プレイヤープレハブ")]
    [SerializeField]
    private GameObject m_player1Prefab;

    [SerializeField]
    private GameObject m_player2Prefab;


    [Header("キャラクターデータ")]
    [SerializeField]
    private CharacterData[] m_characterData;

    public int CharacterDataCount =>
        m_characterData != null
            ? m_characterData.Length
            : 0;

    public CharacterData GetCharacterData(int index)
    {
        if (m_characterData == null)
            return null;

        if (index < 0 ||
            index >= m_characterData.Length)
            return null;

        return m_characterData[index];
    }


    [Header("カーソルプレハブ")]
    [SerializeField]
    private GameObject m_1PCursorPrefab;

    [SerializeField]
    private GameObject m_2PCursorPrefab;

    [SerializeField]
    private GameObject m_cpuCursorPrefab;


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


    [SerializeField]
    private GameObject m_mobileCanvas;


    protected override void Awake()
    {
        base.Awake();

        Instance = this;
    }


    protected override void Start()
    {
        base.Start();


        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }


        if (m_koImage != null)
        {
            m_koImage.SetActive(false);
        }


        if (m_mobileCanvas != null)
        {
            m_mobileCanvas.SetActive(
                IsMobile());
        }


        // =========================
        // オンライン
        // =========================

        if (GameDataManager.Instance.CurrentGameMode == GameMode.Online)
        {
            StartOnlineGame();
        }
        else
        {
            // =========================
            // オフライン
            // =========================

            SpawnPlayers();
        }
    }




    /// <summary>
    /// オンラインゲーム開始
    /// </summary>
    private void StartOnlineGame()
    {
        PhotonManager photon =
            PhotonManager.Instance;


        if (photon == null ||
            photon.Runner == null)
        {
            Debug.LogError(
                "PhotonManager / Runnerがありません。");

            return;
        }


        NetworkRunner runner =
            photon.Runner;


        // NetworkGameManagerの生成は
        // ホスト側だけで行う
        if (!runner.IsServer)
            return;


        NetworkGameManager networkGameManager =
            FindFirstObjectByType<NetworkGameManager>();


        if (networkGameManager == null)
        {
            Debug.LogError(
                "NetworkGameManagerがGamePlaySceneに存在しません。");

            return;
        }


        Debug.Log(
            "オンラインゲーム開始");
    }


    /// <summary>
    /// オフラインプレイヤー生成
    /// </summary>
    private void SpawnPlayers()
    {
        //========================
        // 1P
        //========================

        GameObject player1 =
            Instantiate(
                m_player1Prefab,
                m_player1SpawnPoint.position,
                m_player1SpawnPoint.rotation);


        player1.AddComponent<
            HumanInputController>();


        PlayerController player1Controller =
            player1.GetComponent<
                PlayerController>();


        player1Controller.InitializeInput();


        player1Controller.SetPlayer1(true);


        player1Controller.SetCharacter(
            GameDataManager.Instance
                .Player1Character);


        player1Controller.SpawnCharacter();


        SpawnCursor(
            player1Controller,
            true);


        //========================
        // 2P
        //========================

        GameObject player2 =
            Instantiate(
                m_player2Prefab,
                m_player2SpawnPoint.position,
                m_player2SpawnPoint.rotation);


        if (GameDataManager.Instance
            .CurrentGameMode
            == GameMode.VSCPU)
        {
            player2.AddComponent<
                AIController>();
        }
        else
        {
            player2.AddComponent<
                HumanInputController>();
        }


        PlayerController player2Controller =
            player2.GetComponent<
                PlayerController>();


        player2Controller.InitializeInput();


        player2Controller.SetPlayer1(false);


        player2Controller.SetCharacter(
            GameDataManager.Instance
                .Player2Character);


        player2Controller.SpawnCharacter();


        SpawnCursor(
            player2Controller,
            false);


        //========================
        // UI
        //========================

        BattleUIManager.Instance
            .SetPlayerCharacter(
                0,
                GameDataManager.Instance
                    .Player1Character);


        BattleUIManager.Instance
            .SetPlayerCharacter(
                1,
                GameDataManager.Instance
                    .Player2Character);
    }


    /// <summary>
    /// カーソル生成
    /// </summary>
    private void SpawnCursor(
        PlayerController player,
        bool isPlayer1)
    {
        if (player == null)
            return;


        GameObject character =
            player.CurrentCharacter;


        if (character == null)
        {
            Debug.LogWarning(
                "生成されたキャラクターがありません");

            return;
        }


        GameObject prefab = null;


        if (isPlayer1)
        {
            prefab =
                m_1PCursorPrefab;
        }
        else
        {
            prefab =
                GameDataManager.Instance
                    .CurrentGameMode
                    == GameMode.VSCPU
                ? m_cpuCursorPrefab
                : m_2PCursorPrefab;
        }


        if (prefab == null)
            return;


        GameObject cursor =
            Instantiate(
                prefab,
                character.transform);


        cursor.transform.localPosition =
            Vector3.zero;

        cursor.transform.localRotation =
            Quaternion.identity;
    }


    public void PlayKOSound()
    {
        if (m_audioSource != null &&
            m_koSE != null)
        {
            m_audioSource.PlayOneShot(
                m_koSE);
        }
    }


    public void SetKOState(
        bool isKO)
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