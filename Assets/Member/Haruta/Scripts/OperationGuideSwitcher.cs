using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 操作ガイドを「最後に使った入力機器」に合わせて切り替える。
///
/// ・キーボード／マウスを操作した → キーボード用ガイドを表示
/// ・コントローラーを操作した     → コントローラー用ガイドを表示
/// ・コントローラーが外れた       → キーボード用ガイドに戻す
/// ・スマホ                       → どちらも非表示（設定で変更可）
///
/// 最後に使った機器はシーンをまたいで引き継ぐので、
/// どのシーンに置いても同じガイドから始まる。
/// </summary>
public class OperationGuideSwitcher : MonoBehaviour
{
    [Header("ガイド")]
    [Tooltip("キーボード操作のガイド（例：A/D 選択　Space 決定　Esc もどる）")]
    [SerializeField]
    private GameObject m_keyboardGuide;

    [Tooltip("コントローラー操作のガイド（例：Lスティック 選択　A 決定　B もどる）")]
    [SerializeField]
    private GameObject m_controllerGuide;


    [Header("設定")]
    [Tooltip("スマホではガイドを表示しない")]
    [SerializeField]
    private bool m_hideOnMobile = true;

    [Tooltip("スティックを倒したと判定する量")]
    [SerializeField]
    private float m_stickThreshold = 0.5f;


    // 最後に使った入力機器（シーンをまたいで保持）
    private static bool s_isInitialized;
    private static bool s_useController;


    /// <summary>
    /// エディタで再生し直したときに前回の値が残らないようにする
    /// </summary>
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        s_isInitialized = false;
        s_useController = false;
    }


    private bool m_isMobile;


    // =============================
    // Unity
    // =============================

    private void Start()
    {
        m_isMobile =
            m_hideOnMobile &&
            SceneManagerBase.IsMobile();

        // 初回だけ、コントローラーがつながっていればコントローラー用から始める
        if (!s_isInitialized)
        {
            s_isInitialized = true;
            s_useController = Gamepad.all.Count > 0;
        }

        Apply();
    }


    private void Update()
    {
        if (m_isMobile)
            return;

        bool useController = s_useController;

        if (Gamepad.all.Count == 0)
        {
            useController = false;
        }
        else if (IsAnyGamepadUsed())
        {
            useController = true;
        }
        else if (IsKeyboardOrMouseUsed())
        {
            useController = false;
        }

        if (useController == s_useController)
            return;

        s_useController = useController;

        Apply();
    }


    // =============================
    // Display
    // =============================

    private void Apply()
    {
        bool showKeyboard = !m_isMobile && !s_useController;
        bool showController = !m_isMobile && s_useController;

        if (m_keyboardGuide != null &&
            m_keyboardGuide.activeSelf != showKeyboard)
        {
            m_keyboardGuide.SetActive(showKeyboard);
        }

        if (m_controllerGuide != null &&
            m_controllerGuide.activeSelf != showController)
        {
            m_controllerGuide.SetActive(showController);
        }
    }


    // =============================
    // Input Detection
    // =============================

    private bool IsAnyGamepadUsed()
    {
        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame ||
                gamepad.buttonEast.wasPressedThisFrame ||
                gamepad.buttonWest.wasPressedThisFrame ||
                gamepad.buttonNorth.wasPressedThisFrame ||
                gamepad.startButton.wasPressedThisFrame ||
                gamepad.selectButton.wasPressedThisFrame ||
                gamepad.leftShoulder.wasPressedThisFrame ||
                gamepad.rightShoulder.wasPressedThisFrame ||
                gamepad.dpad.up.wasPressedThisFrame ||
                gamepad.dpad.down.wasPressedThisFrame ||
                gamepad.dpad.left.wasPressedThisFrame ||
                gamepad.dpad.right.wasPressedThisFrame)
                return true;

            // スティックの小さなブレでは切り替えない
            if (gamepad.leftStick.ReadValue().magnitude > m_stickThreshold ||
                gamepad.rightStick.ReadValue().magnitude > m_stickThreshold)
                return true;
        }

        return false;
    }


    private static bool IsKeyboardOrMouseUsed()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null &&
            keyboard.anyKey.wasPressedThisFrame)
            return true;

        Mouse mouse = Mouse.current;

        if (mouse != null &&
            (mouse.leftButton.wasPressedThisFrame ||
             mouse.rightButton.wasPressedThisFrame ||
             mouse.delta.ReadValue().sqrMagnitude > 4.0f))
            return true;

        return false;
    }
}
