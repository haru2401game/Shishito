using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    private static GameDataManager m_instance;

    public static GameDataManager Instance
    {
        get
        {
            if (m_instance == null)
            {
                GameObject obj = new GameObject("GameDataManager");
                m_instance = obj.AddComponent<GameDataManager>();

                DontDestroyOnLoad(obj);
            }

            return m_instance;
        }
    }

    /// <summary>
    /// 1Pが選択したキャラクター
    /// </summary>
    public CharacterData Player1Character { get; set; }

    /// <summary>
    /// 2Pが選択したキャラクター
    /// </summary>
    public CharacterData Player2Character { get; set; }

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

    /// <summary>
    /// ゲーム完全終了時にリセットする関数
    /// </summary>
    public void ResetWins()
    {
        Player1Wins = 0;
        Player2Wins = 0;
    }

}