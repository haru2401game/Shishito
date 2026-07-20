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
        if (StockManager.Instance != null)
        {
            playerWins = StockManager.Instance.Player1Wins;
            enemyWins = StockManager.Instance.Player2Wins;
        }

        //ストックUIの更新関数
        UpdateStockUI();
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
        StockManager.Instance.ResetWins();
        isGameFinished = true;

        if (isPlayerWinner)
        {
            // 結果の引き渡し
            GameDataManager.Instance.SetResult(
                0,
                GameDataManager.Instance.Player1Character,
                1,
                GameDataManager.Instance.Player2Character);
        }
        else
        {
            // 結果の引き渡し
            GameDataManager.Instance.SetResult(
                1,
                GameDataManager.Instance.Player2Character,
                0,
                GameDataManager.Instance.Player1Character);
        }

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene("ResultScene");
        });
    }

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
    }

    private void SyncDataManager()
    {
        if (StockManager.Instance != null)
        {
            StockManager.Instance.Player1Wins = playerWins;
            StockManager.Instance.Player2Wins = enemyWins;
        }
    }
}
