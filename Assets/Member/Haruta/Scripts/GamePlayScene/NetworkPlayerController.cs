using Fusion;
using UnityEngine;

/// <summary>
/// 1つのRigidbody2Dのネットワーク同期データ
/// </summary>
public struct NetworkBodyPartState : INetworkStruct
{
    public Vector2 Position;
    public float Rotation;
}


/// <summary>
/// オンライン対戦用プレイヤー
/// </summary>
public class NetworkPlayerController : NetworkBehaviour
{
    // =============================
    // Player
    // =============================

    [Networked]
    public int PlayerIndex { get; set; }

    [Networked]
    public int CharacterIndex { get; set; }


    // =============================
    // 物理状態
    // =============================

    [Networked, Capacity(6)]
    private NetworkArray<NetworkBodyPartState> BodyPartStates
    {
        get;
    }


    // =============================
    // Components
    // =============================

    private PlayerController m_playerController;

    private Rigidbody2D[] m_rigidbodies;


    // =============================
    // State
    // =============================

    private bool m_isInitialized;


    // =============================
    // Spawn
    // =============================

    public override void Spawned()
    {
        m_playerController =
            GetComponent<PlayerController>();


        if (m_playerController == null)
        {
            Debug.LogError(
                "PlayerControllerがありません。");

            return;
        }


        TryInitialize();
    }


    // =============================
    // Network Simulation
    // =============================

    public override void FixedUpdateNetwork()
    {
        TryInitialize();


        if (!m_isInitialized)
            return;


        // ====================================
        // Host
        // ====================================

        if (Object.HasStateAuthority)
        {
            SimulatePhysics();

            CapturePhysicsState();

            return;
        }


        // ====================================
        // Client
        // ====================================

        ApplyPhysicsState();
    }


    // =============================
    // Host側物理演算
    // =============================

    private void SimulatePhysics()
    {
        if (!GetInput(
            out NetworkInputData input))
        {
            return;
        }


        // W
        if (input.Buttons.IsSet(
            NetworkInputButton.Up))
        {
            m_playerController.RotatePart(
                BodyPart.InputType.W);
        }


        // A
        if (input.Buttons.IsSet(
            NetworkInputButton.Left))
        {
            m_playerController.RotatePart(
                BodyPart.InputType.A);
        }


        // S
        if (input.Buttons.IsSet(
            NetworkInputButton.Down))
        {
            m_playerController.RotatePart(
                BodyPart.InputType.S);
        }


        // D
        if (input.Buttons.IsSet(
            NetworkInputButton.Right))
        {
            m_playerController.RotatePart(
                BodyPart.InputType.D);
        }
    }


    // =============================
    // Rigidbody2D状態保存
    // =============================

    private void CapturePhysicsState()
    {
        if (m_rigidbodies == null)
            return;


        int count =
            Mathf.Min(
                m_rigidbodies.Length,
                6);


        for (int i = 0; i < count; i++)
        {
            Rigidbody2D rb =
                m_rigidbodies[i];


            if (rb == null)
                continue;


            NetworkBodyPartState state =
                new NetworkBodyPartState
                {
                    Position = rb.position,
                    Rotation = rb.rotation
                };


            // ★ ここが重要
            BodyPartStates.Set(
                i,
                state);
        }
    }


    // =============================
    // Client側へ物理状態適用
    // =============================

    private void ApplyPhysicsState()
    {
        if (m_rigidbodies == null)
            return;


        int count =
            Mathf.Min(
                m_rigidbodies.Length,
                6);


        for (int i = 0; i < count; i++)
        {
            Rigidbody2D rb =
                m_rigidbodies[i];


            if (rb == null)
                continue;


            NetworkBodyPartState state =
                BodyPartStates[i];


            rb.position =
                state.Position;


            rb.rotation =
                state.Rotation;
        }
    }


    // =============================
    // 初期化
    // =============================

    private void TryInitialize()
    {
        if (m_isInitialized)
            return;


        if (CharacterIndex < 0)
            return;


        if (GamePlaySceneManager.Instance == null)
            return;


        CharacterData characterData =
            GamePlaySceneManager.Instance
                .GetCharacterData(
                    CharacterIndex);


        if (characterData == null)
            return;


        // =============================
        // プレイヤー設定
        // =============================

        m_playerController.SetPlayer1(
            PlayerIndex == 0);


        // =============================
        // キャラクター設定
        // =============================

        m_playerController.SetCharacter(
            characterData);


        m_playerController.SetInputEnabled(
            false);


        m_playerController.SpawnCharacter();


        // =============================
        // Rigidbody取得
        // =============================

        m_rigidbodies =
            m_playerController
                .GetComponentsInChildren<
                    Rigidbody2D>();


        if (m_rigidbodies == null ||
            m_rigidbodies.Length == 0)
        {
            Debug.LogError(
                "キャラクターのRigidbody2Dが取得できません。");

            return;
        }


        if (m_rigidbodies.Length > 6)
        {
            Debug.LogWarning(
                "Rigidbody2Dが6個を超えています。" +
                $" Count={m_rigidbodies.Length}");
        }


        // =============================
        // Client側の物理演算停止
        // =============================

        if (!Object.HasStateAuthority)
        {
            foreach (Rigidbody2D rb in m_rigidbodies)
            {
                if (rb != null)
                {
                    rb.simulated = false;
                }
            }
        }


        m_isInitialized = true;


        Debug.Log(
            "NetworkPlayerController 初期化完了 : " +
            $"{(PlayerIndex == 0 ? "1P" : "2P")} / " +
            $"CharacterIndex={CharacterIndex} / " +
            $"RigidbodyCount={m_rigidbodies.Length}");
    }
}