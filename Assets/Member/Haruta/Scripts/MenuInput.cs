using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// メニュー操作用の入力をまとめたクラス（キーボード＋全コントローラー）。
/// ポーズメニューなどで使う。
/// </summary>
public static class MenuInput
{
    /// <summary>
    /// 上=-1 / 下=+1（押している間）
    /// </summary>
    public static int ReadVertical(float stickThreshold)
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            return -1;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            return 1;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.dpad.up.isPressed ||
                gamepad.leftStick.ReadValue().y > stickThreshold)
                return -1;

            if (gamepad.dpad.down.isPressed ||
                gamepad.leftStick.ReadValue().y < -stickThreshold)
                return 1;
        }

        return 0;
    }


    /// <summary>
    /// 左=-1 / 右=+1（押している間）
    /// </summary>
    public static int ReadHorizontal(float stickThreshold)
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            return -1;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            return 1;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.dpad.left.isPressed ||
                gamepad.leftStick.ReadValue().x < -stickThreshold)
                return -1;

            if (gamepad.dpad.right.isPressed ||
                gamepad.leftStick.ReadValue().x > stickThreshold)
                return 1;
        }

        return 0;
    }


    /// <summary>
    /// 決定：Space・Enter・Aボタン
    /// </summary>
    public static bool IsDecidePressed()
    {
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
            return true;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame)
                return true;
        }

        return false;
    }


    /// <summary>
    /// 戻る：Esc・Backspace・Bボタン
    /// </summary>
    public static bool IsCancelPressed()
    {
        if (Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetKeyDown(KeyCode.Backspace))
            return true;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.buttonEast.wasPressedThisFrame)
                return true;
        }

        return false;
    }


    /// <summary>
    /// ポーズ：Esc・Startボタン
    /// </summary>
    public static bool IsPausePressed()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.startButton.wasPressedThisFrame)
                return true;
        }

        return false;
    }


    /// <summary>
    /// UI標準の選択状態を外す。
    /// （残っているとEnter/Spaceや矢印キーでUI側も反応し、二重に動くため）
    /// </summary>
    public static void ClearUISelection()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem != null &&
            eventSystem.currentSelectedGameObject != null)
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }
}


/// <summary>
/// 押した瞬間に1回、押しっぱなしなら一定間隔でリピートする方向入力
/// </summary>
public class MenuRepeatInput
{
    private int m_lastDirection;
    private float m_timer;

    public int Update(
        int direction,
        float deltaTime,
        float repeatDelay,
        float repeatInterval)
    {
        if (direction == 0)
        {
            m_lastDirection = 0;
            return 0;
        }

        if (direction != m_lastDirection)
        {
            m_lastDirection = direction;
            m_timer = repeatDelay;
            return direction;
        }

        m_timer -= deltaTime;

        if (m_timer > 0.0f)
            return 0;

        m_timer = repeatInterval;
        return direction;
    }

    /// <summary>
    /// 押しっぱなし中の入力を「すでに処理済み」扱いにする
    /// </summary>
    public void Reset()
    {
        m_timer = float.MaxValue;
    }
}
