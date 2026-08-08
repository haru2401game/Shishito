using Fusion;
using UnityEngine;

public class OnlineGameData : NetworkBehaviour
{
    private static OnlineGameData m_instance;

    public static OnlineGameData Instance =>
        m_instance;


    // =============================
    // キャラクター
    // =============================

    [Networked]
    public int Player1Character { get; set; } = -1;

    [Networked]
    public int Player2Character { get; set; } = -1;


    // =============================
    // Ready
    // =============================

    [Networked]
    public bool Player1Ready { get; set; }

    [Networked]
    public bool Player2Ready { get; set; }


    // =============================
    // ローカルプレイヤー
    // =============================

    /// <summary>
    /// 自分が1Pか
    /// ホスト = 1P
    /// </summary>
    public bool IsPlayer1
    {
        get
        {
            if (Runner == null)
                return false;

            return Runner.IsServer;
        }
    }


    /// <summary>
    /// 自分が2Pか
    /// クライアント = 2P
    /// </summary>
    public bool IsPlayer2
    {
        get
        {
            if (Runner == null)
                return false;

            return !Runner.IsServer;
        }
    }


    /// <summary>
    /// 自分のプレイヤー番号
    /// 1P = 0
    /// 2P = 1
    /// </summary>
    public int LocalPlayerIndex
    {
        get
        {
            if (Runner == null)
                return -1;

            return Runner.IsServer ? 0 : 1;
        }
    }


    // =============================
    // Spawned
    // =============================

    public override void Spawned()
    {
        // =============================
        // シーン切り替え後もGameObjectを保持
        // =============================

        DontDestroyOnLoad(gameObject);


        // =============================
        // Singleton
        // =============================

        if (m_instance != null &&
            m_instance != this)
        {
            Debug.LogWarning(
                "[OnlineGameData] " +
                "OnlineGameDataが重複しました。");

            // Fusion上のNetworkObjectなので
            // Destroy(gameObject)はここでは行わない
            return;
        }


        m_instance = this;


        // =============================
        // State Authorityのみ初期化
        // =============================

        if (Object.HasStateAuthority)
        {
            Player1Character = -1;
            Player2Character = -1;

            Player1Ready = false;
            Player2Ready = false;


            Debug.Log(
                "[OnlineGameData] " +
                "StateAuthorityとして初期化しました。");
        }


        // =============================
        // Debug
        // =============================

        Debug.Log(
            "[OnlineGameData] Spawned\n" +
            $"Runner = {Runner}\n" +
            $"IsServer = {Runner.IsServer}\n" +
            $"HasStateAuthority = {Object.HasStateAuthority}\n" +
            $"LocalPlayer = {Runner.LocalPlayer}\n" +
            $"Player1Character = {Player1Character}\n" +
            $"Player2Character = {Player2Character}\n" +
            $"Player1Ready = {Player1Ready}\n" +
            $"Player2Ready = {Player2Ready}");
    }


    // =============================
    // Character
    // =============================

    /// <summary>
    /// 自分のキャラクターを変更する
    /// </summary>
    public void ChangeCharacter(
        int characterIndex)
    {
        int playerIndex =
            LocalPlayerIndex;


        if (playerIndex < 0 ||
            playerIndex > 1)
        {
            Debug.LogError(
                "[OnlineGameData] " +
                $"プレイヤー番号不正 : {playerIndex}");

            return;
        }


        if (characterIndex < 0)
        {
            Debug.LogError(
                "[OnlineGameData] " +
                $"キャラクター番号不正 : {characterIndex}");

            return;
        }


        RPC_SetCharacter(
            playerIndex,
            characterIndex);
    }


    [Rpc(
        RpcSources.All,
        RpcTargets.StateAuthority)]
    private void RPC_SetCharacter(
        int playerIndex,
        int characterIndex)
    {
        if (playerIndex == 0)
        {
            Player1Character =
                characterIndex;
        }
        else if (playerIndex == 1)
        {
            Player2Character =
                characterIndex;
        }
        else
        {
            return;
        }


        Debug.Log(
            "[OnlineGameData] " +
            $"Character変更 " +
            $"P{playerIndex + 1} = {characterIndex}");
    }


    // =============================
    // Ready
    // =============================

    /// <summary>
    /// 自分のReady状態を変更する
    /// </summary>
    public void SetReady(
        bool ready)
    {
        int playerIndex =
            LocalPlayerIndex;


        if (playerIndex < 0 ||
            playerIndex > 1)
        {
            Debug.LogError(
                "[OnlineGameData] " +
                $"Ready変更時のプレイヤー番号不正 : {playerIndex}");

            return;
        }


        RPC_SetReady(
            playerIndex,
            ready);
    }


    [Rpc(
        RpcSources.All,
        RpcTargets.StateAuthority)]
    private void RPC_SetReady(
        int playerIndex,
        bool ready)
    {
        if (playerIndex == 0)
        {
            Player1Ready =
                ready;
        }
        else if (playerIndex == 1)
        {
            Player2Ready =
                ready;
        }
        else
        {
            return;
        }


        Debug.Log(
            "[OnlineGameData] " +
            $"Ready変更 " +
            $"P{playerIndex + 1} = {ready}");
    }


    // =============================
    // Character取得
    // =============================

    public int GetCharacter(
        int playerIndex)
    {
        if (playerIndex == 0)
            return Player1Character;


        if (playerIndex == 1)
            return Player2Character;


        return -1;
    }


    // =============================
    // Ready取得
    // =============================

    public bool GetReady(
        int playerIndex)
    {
        if (playerIndex == 0)
            return Player1Ready;


        if (playerIndex == 1)
            return Player2Ready;


        return false;
    }


    // =============================
    // Both Ready
    // =============================

    public bool IsBothReady()
    {
        return
            Player1Ready &&
            Player2Ready;
    }


    // =============================
    // Despawned
    // =============================

    public override void Despawned(
        NetworkRunner runner,
        bool hasState)
    {
        Debug.Log(
            "[OnlineGameData] Despawned");


        // 自分自身ならSingleton解除
        if (m_instance == this)
        {
            m_instance = null;
        }
    }
}
