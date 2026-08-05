using UnityEngine;

public enum GameMode
{
    VSPlayer,
    VSCPU,
    Online
}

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
    /// 現在のゲームモード
    /// </summary>
    public GameMode CurrentGameMode { get; set; }


    /// <summary>
    /// CPU戦かどうか
    /// </summary>
    public bool IsCPUMode =>
        CurrentGameMode == GameMode.VSCPU;

    /// <summary>
    /// 1Pが選択したキャラクター
    /// </summary>
    public CharacterData Player1Character { get; set; }

    /// <summary>
    /// 2Pが選択したキャラクター
    /// </summary>
    public CharacterData Player2Character { get; set; }

    /// <summary>
    /// 勝者プレイヤー番号（0 or 1）
    /// </summary>
    public int WinnerPlayer { get; private set; }

    /// <summary>
    /// 勝者キャラクター
    /// </summary>
    public CharacterData WinnerCharacter { get; private set; }

    /// <summary>
    /// 敗者プレイヤー番号（0 or 1）
    /// </summary>
    public int LoserPlayer { get; private set; }

    /// <summary>
    /// 敗者キャラクター
    /// </summary>
    public CharacterData LoserCharacter { get; private set; }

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
    /// 勝敗情報を保存
    /// </summary>
    public void SetResult(
        int winnerPlayer,
        CharacterData winnerCharacter,
        int loserPlayer,
        CharacterData loserCharacter)
    {
        WinnerPlayer = winnerPlayer;
        WinnerCharacter = winnerCharacter;

        LoserPlayer = loserPlayer;
        LoserCharacter = loserCharacter;
    }
}