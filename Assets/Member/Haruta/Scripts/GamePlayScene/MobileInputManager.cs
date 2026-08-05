using UnityEngine;

public class MobileInputManager : MonoBehaviour
{
    public static MobileInputManager Instance;

    public enum InputType
    {
        Up,
        Down,
        Left,
        Right
    }

    private bool[] m_inputs =
        new bool[4];

    private void Awake()
    {
        Instance = this;
    }

    public void SetInput(
        InputType input,
        bool pressed)
    {
        m_inputs[(int)input] = pressed;
    }

    public bool GetInput(
        InputType input)
    {
        return m_inputs[(int)input];
    }
}