using UnityEngine;

public class StockManager : MonoBehaviour
{

    private static StockManager m_instance;

     public static StockManager Instance
    {
        get
        {
            if (m_instance == null)
            {
                GameObject obj = new GameObject("StockManager");
                m_instance = obj.AddComponent<StockManager>();
                DontDestroyOnLoad(obj);
            }
            return m_instance;
        }
    }

    //勝利数を保持するデータプロパティ
    public int Player1Wins { get; set; }
    public int Player2Wins { get; set; }

    private void Awake()
    {
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool IsGameFinished()
    {
        return Player1Wins >= 3 || Player2Wins >= 3;
    }

    /// <summary>
    /// 全体のリセット
    /// </summary>
    public void ResetWins()
    {
        Player1Wins = 0;
        Player2Wins = 0;
    }
}
