using UnityEngine;
using UnityEngine.InputSystem;

public class HumanInputController : MonoBehaviour, IPlayerInput
{
    private PlayerController m_player;

    private bool m_enable;


    // =============================
    // Controller
    // =============================

    [Header("コントローラー")]
    [SerializeField]
    private float m_stickDeadZone = 0.3f;


    // =============================
    // Initialize
    // =============================

    public void Initialize(
        PlayerController player)
    {
        m_player = player;

        m_enable = true;
    }


    // =============================
    // Active
    // =============================

    public void SetActive(
        bool active)
    {
        m_enable = active;
    }


    // =============================
    // Input Update
    // =============================

    public void InputUpdate()
    {
        if (!m_enable)
            return;


        if (m_player == null)
            return;


        if (BattleIntro.Instance != null &&
            BattleIntro.Instance.IsPlayingIntro)
        {
            return;
        }


        // =============================
        // Player 1
        // =============================

        if (m_player.IsPlayer1)
        {
            UpdatePlayer1Input();

            return;
        }


        // =============================
        // Player 2
        // =============================

        UpdatePlayer2Input();
    }


    // =============================
    // Player 1
    // =============================

    private void UpdatePlayer1Input()
    {
        // =============================
        // Keyboard
        // =============================

        bool up =
            Input.GetKey(KeyCode.W);

        bool left =
            Input.GetKey(KeyCode.A);

        bool down =
            Input.GetKey(KeyCode.S);

        bool right =
            Input.GetKey(KeyCode.D);


        // =============================
        // Mobile
        // =============================

        if (SceneManagerBase.IsMobile() &&
            MobileInputManager.Instance != null)
        {
            up |=
                MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Up);

            left |=
                MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Left);

            down |=
                MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Down);

            right |=
                MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Right);
        }


        // =============================
        // Controller
        // =============================

        Vector2 leftStick =
            GetControllerStick(
                0,
                false);


        Vector2 rightStick =
            GetControllerStick(
                0,
                true);


        ApplyControllerInput(
            leftStick,
            rightStick,
            ref up,
            ref left,
            ref down,
            ref right);


        // =============================
        // Execute
        // =============================

        ExecuteInput(
            up,
            left,
            down,
            right);
    }


    // =============================
    // Player 2
    // =============================

    private void UpdatePlayer2Input()
    {
        // =============================
        // Keyboard
        // =============================

        bool up =
            Input.GetKey(KeyCode.UpArrow);

        bool left =
            Input.GetKey(KeyCode.LeftArrow);

        bool down =
            Input.GetKey(KeyCode.DownArrow);

        bool right =
            Input.GetKey(KeyCode.RightArrow);


        // =============================
        // Controller
        // =============================

        Vector2 leftStick =
            GetControllerStick(
                1,
                false);


        Vector2 rightStick =
            GetControllerStick(
                1,
                true);


        ApplyControllerInput(
            leftStick,
            rightStick,
            ref up,
            ref left,
            ref down,
            ref right);


        // =============================
        // Execute
        // =============================

        ExecuteInput(
            up,
            left,
            down,
            right);
    }


    // =============================
    // Controller Stick
    // =============================

    private Vector2 GetControllerStick(
        int playerIndex,
        bool useRightStick)
    {
        // コントローラー未接続
        if (Gamepad.all.Count <= playerIndex)
        {
            return Vector2.zero;
        }


        Gamepad gamepad =
            Gamepad.all[playerIndex];


        if (gamepad == null)
        {
            return Vector2.zero;
        }


        // =============================
        // 左スティック
        // =============================

        if (!useRightStick)
        {
            return gamepad.leftStick.ReadValue();
        }


        // =============================
        // 右スティック
        // =============================

        return gamepad.rightStick.ReadValue();
    }


    // =============================
    // Controller Input
    // =============================

    private void ApplyControllerInput(
        Vector2 leftStick,
        Vector2 rightStick,
        ref bool up,
        ref bool left,
        ref bool down,
        ref bool right)
    {
        // =============================
        // 左スティック
        // =============================

        bool leftUp =
            leftStick.y >
            m_stickDeadZone;

        bool leftDown =
            leftStick.y <
            -m_stickDeadZone;

        bool leftLeft =
            leftStick.x <
            -m_stickDeadZone;

        bool leftRight =
            leftStick.x >
            m_stickDeadZone;


        // =============================
        // 右スティック
        // =============================

        bool rightUp =
            rightStick.y >
            m_stickDeadZone;

        bool rightDown =
            rightStick.y <
            -m_stickDeadZone;

        bool rightLeft =
            rightStick.x <
            -m_stickDeadZone;

        bool rightRight =
            rightStick.x >
            m_stickDeadZone;


        // =============================
        // 同一方向の競合を除外
        // =============================

        // 上
        if (leftUp && !rightUp)
        {
            up = true;
        }
        else if (!leftUp && rightUp)
        {
            up = true;
        }


        // 下
        if (leftDown && !rightDown)
        {
            down = true;
        }
        else if (!leftDown && rightDown)
        {
            down = true;
        }


        // 左
        if (leftLeft && !rightLeft)
        {
            left = true;
        }
        else if (!leftLeft && rightLeft)
        {
            left = true;
        }


        // 右
        if (leftRight && !rightRight)
        {
            right = true;
        }
        else if (!leftRight && rightRight)
        {
            right = true;
        }


        // =============================
        // 同じ方向を両方入力した場合
        // =============================
        //
        // 例：
        // 左スティック ↑
        // 右スティック ↑
        //
        // → 上入力は追加しない
        //
        // ただし、キーボード側ですでに
        // 入力されている場合はその入力を維持する。
        //
    }


    // =============================
    // Execute Input
    // =============================

    private void ExecuteInput(
        bool up,
        bool left,
        bool down,
        bool right)
    {
        if (up)
        {
            m_player.RotatePart(
                BodyPart.InputType.W);
        }


        if (left)
        {
            m_player.RotatePart(
                BodyPart.InputType.A);
        }


        if (down)
        {
            m_player.RotatePart(
                BodyPart.InputType.S);
        }


        if (right)
        {
            m_player.RotatePart(
                BodyPart.InputType.D);
        }
    }
}