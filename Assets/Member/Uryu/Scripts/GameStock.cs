using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameStock : MonoBehaviour
{
    //インスタンス化
    public static GameStock Instance { get; private set; }

    [Tooltip("ストック")]
    [SerializeField] private int targetWin = 3;

    [Tooltip("プレイヤーのストック")]
    [SerializeField] private Image[] playerStockImages;
    
    [Tooltip("敵のストック")]
    [SerializeField] private Image[] enemyStockImages;

    //現在のプレイヤーとエネミーのストックの数
    private int playerWins;
    private int enemyWins;

    //ゲームが終了しているかどうか
    private bool isGameFinished = false;
    private bool isSuddenDeath = false;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;

        }
    }

    void Start()
    {
        //シーンをリスタートしたときに勝敗をロード
        if (GameDataManager.Instance != null)
        {
            playerWins = GameDataManager.Instance.Player1Wins;
            enemyWins = GameDataManager.Instance.Player2Wins;
        }

        //ストックUIの更新関数
        UpdateStockUI();

        //ロードしたときどちらが勝利数に達しているかチェック
        CheckWinner();
    }

    //プレイヤーの勝利を取得
    public int GetPlayerWins() { return playerWins; }

    //敵の勝利の取得
    public int GetEnemyWins() { return enemyWins; }

    public void EnableSuddenDeath()
    {
        isSuddenDeath = true;
        Debug.Log("サドンデス");
    }

    public void ForceEndGame(bool isPlayerWinner)
    {
        isGameFinished = true;
        if (isPlayerWinner) Debug.Log("プレイヤーの勝利!");
        else Debug.Log("タイムアップ");

        Time.timeScale = 0;
    }

    //void Update()
    //{
    //    if (isGameFinished) return;
    //
    //    //プレイヤーのストックの増減
    //    if (Keyboard.current.xKey.wasPressedThisFrame)
    //    {
    //        playerWins++;
    //        Debug.Log("プレイヤーのストックを追加{playerWins} / {targetWin}");
    //        UpdateStockUI();
    //        CheckWinner();
    //    }
    //    else if(Keyboard.current.zKey.wasPressedThisFrame)
    //    {
    //        if (playerWins > 0)
    //        {
    //            playerWins--;
    //            Debug.Log("プレイヤーのストックを減らす{playerWins} / {targetWin}");
    //            UpdateStockUI();
    //        }
    //    }
    //
    //    //敵のストック
    //    if (Keyboard.current.vKey.wasPressedThisFrame)
    //    {
    //        enemyWins++;
    //        Debug.Log("敵のストックを追加{enemyWins} / {targetWins}");
    //        UpdateStockUI();
    //        CheckWinner();
    //    }
    //    else if (Keyboard.current.cKey.wasPressedThisFrame)
    //    {
    //        if (enemyWins > 0)
    //        {
    //            enemyWins--;
    //            Debug.Log("敵のストックを減らす{enemyWins} / {targetWins}");
    //            UpdateStockUI();
    //        }
    //    }
    //}

    //ストックUIの更新関数
    private void UpdateStockUI()
    {
        //プレイヤーのストックの画像を更新する
        for (int i = 0; i < playerStockImages.Length; i++)
        {
            if (playerStockImages[i] != null)
            {
                playerStockImages[i].enabled = (i<playerWins);
            }
        }

        //敵のストックの画像を更新する
        for (int i = 0; i < enemyStockImages.Length; i++)
        {
            if (enemyStockImages[i] != null)
            {
                enemyStockImages[i].enabled = (i < enemyWins);

            }

        }
    }

    //勝者を確認する関数
    private void CheckWinner()
    {
        //相手よりもストックが多いなら
        if (playerWins >= targetWin)
        {
            //プレイヤーの勝利を通知
            isGameFinished = true;
            Debug.Log("ゲーム終了、プレイヤーの勝利");
            Time.timeScale = 0;
        }

        //敵の勝利なら
        else if (enemyWins >= targetWin)
        {
            //敵の勝利を通知
            isGameFinished = true;
            Debug.Log("ゲーム終了、敵の勝利");
            Time.timeScale = 0;
        }
    }

    public void AddStock(PlayerController loser)
    {
        if (loser == null || isGameFinished) return;

        if (loser.IsPlayer1)
        {
            enemyWins++;
            Debug.Log("敵のストック追加");
        }
        else
        {
            playerWins++;
            Debug.Log("プレイヤーのストック追加");
        }

        //勝敗をGameDataManagerへすぐ保存
        SyncDataManager();

        //UIの更新
        UpdateStockUI();
        CheckWinner();
    }

    private void SyncDataManager()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.Player1Wins = playerWins;
            GameDataManager.Instance.Player2Wins = enemyWins;
        }
    }
}
