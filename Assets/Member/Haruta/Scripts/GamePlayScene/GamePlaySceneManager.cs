using Fusion;
using System.Collections;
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

    [Header("操作説明UI")]
    [SerializeField]
    private CanvasGroup m_player1OperationUI;

    [SerializeField]
    private CanvasGroup m_player2OperationUI;

    [SerializeField]
    private float m_operationUIDisplayTime = 3.0f;

    [SerializeField]
    private float m_operationUIFadeTime = 0.5f;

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

            StartCoroutine(ShowOperationUI());
        }
    }

    /// <summary>
    /// 操作説明UIを表示
    /// </summary>
    private IEnumerator ShowOperationUI()
    {
        //========================
        // モバイル版
        //========================

        if (IsMobile())
        {
            HideOperationUI();

            yield break;
        }


        //========================
        // ゲームモード
        //========================

        bool isCPU =
            GameDataManager.Instance.CurrentGameMode
            == GameMode.VSCPU;


        //========================
        // 1P操作説明
        //========================

        if (m_player1OperationUI != null)
        {
            m_player1OperationUI.gameObject.SetActive(true);
            m_player1OperationUI.alpha = 1.0f;
        }


        //========================
        // 2P操作説明
        //========================

        if (m_player2OperationUI != null)
        {
            // CPU戦では2P操作説明を表示しない
            if (isCPU)
            {
                m_player2OperationUI.gameObject.SetActive(false);
            }
            else
            {
                m_player2OperationUI.gameObject.SetActive(true);
                m_player2OperationUI.alpha = 1.0f;
            }
        }


        //========================
        // 3秒待機
        //========================

        yield return new WaitForSeconds(
            m_operationUIDisplayTime);


        //========================
        // フェードアウト
        //========================

        float time = 0.0f;

        while (time < m_operationUIFadeTime)
        {
            time += Time.deltaTime;

            float alpha =
                1.0f -
                time / m_operationUIFadeTime;


            // 1P
            if (m_player1OperationUI != null)
            {
                m_player1OperationUI.alpha =
                    alpha;
            }


            // 2P
            if (m_player2OperationUI != null &&
                !isCPU)
            {
                m_player2OperationUI.alpha =
                    alpha;
            }


            yield return null;
        }


        //========================
        // 完全に消す
        //========================

        HideOperationUI();
    }


    /// <summary>
    /// 操作説明UIを非表示
    /// </summary>
    private void HideOperationUI()
    {
        if (m_player1OperationUI != null)
        {
            m_player1OperationUI.alpha = 0.0f;
            m_player1OperationUI.gameObject.SetActive(false);
        }


        if (m_player2OperationUI != null)
        {
            m_player2OperationUI.alpha = 0.0f;
            m_player2OperationUI.gameObject.SetActive(false);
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


        //========================
        // キャラクター取得
        //========================

        GameObject character =
            player.CurrentCharacter;

        if (character == null)
        {
            Debug.LogWarning(
                "生成されたキャラクターがありません");

            return;
        }


        //========================
        // BodyPart取得
        //========================

        Transform bodyPart =
            FindChildRecursive(
                character.transform,
                "1PBody");

        if (bodyPart == null)
        {
            Debug.LogWarning(
                "キャラクター内にBodyPartが見つかりません。");

            return;
        }


        //========================
        // カーソル選択
        //========================

        GameObject prefab;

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
        {
            Debug.LogWarning(
                "カーソルプレハブが設定されていません。");

            return;
        }


        //========================
        // カーソル生成
        //========================

        GameObject cursor =
            Instantiate(prefab);


        // BodyPartの子にする
        cursor.transform.SetParent(
            bodyPart,
            false);


        cursor.transform.localPosition =
            Vector3.zero;

        cursor.transform.localRotation =
            Quaternion.identity;

        cursor.transform.localScale =
            Vector3.one;
    }


    /// <summary>
    /// 子オブジェクトを再帰的に検索
    /// </summary>
    private Transform FindChildRecursive(
        Transform parent,
        string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
            {
                return child;
            }


            Transform result =
                FindChildRecursive(
                    child,
                    childName);

            if (result != null)
            {
                return result;
            }
        }


        return null;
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