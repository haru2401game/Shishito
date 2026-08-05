using UnityEngine;

public class HumanInputController : MonoBehaviour, IPlayerInput
{
    private PlayerController m_player;

    private bool m_enable;

    public void Initialize(PlayerController player)
    {
        m_player = player;
        m_enable = true;
    }

    public void SetActive(bool active)
    {
        m_enable = active;
    }

    public void InputUpdate()
    {
        if (!m_enable)
            return;

        if (BattleIntro.Instance.IsPlayingIntro)
            return;

        if (m_player.IsPlayer1)
        {
            bool up =
                Input.GetKey(KeyCode.W);

            bool left =
                Input.GetKey(KeyCode.A);

            bool down =
                Input.GetKey(KeyCode.S);

            bool right =
                Input.GetKey(KeyCode.D);

            if (SceneManagerBase.IsMobile())
            {
                up |= MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Up);

                left |= MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Left);

                down |= MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Down);

                right |= MobileInputManager.Instance.GetInput(
                    MobileInputManager.InputType.Right);
            }

            if (up)
                m_player.RotatePart(BodyPart.InputType.W);

            if (left)
                m_player.RotatePart(BodyPart.InputType.A);

            if (down)
                m_player.RotatePart(BodyPart.InputType.S);

            if (right)
                m_player.RotatePart(BodyPart.InputType.D);
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
                m_player.RotatePart(BodyPart.InputType.W);

            if (Input.GetKey(KeyCode.LeftArrow))
                m_player.RotatePart(BodyPart.InputType.A);

            if (Input.GetKey(KeyCode.DownArrow))
                m_player.RotatePart(BodyPart.InputType.S);

            if (Input.GetKey(KeyCode.RightArrow))
                m_player.RotatePart(BodyPart.InputType.D);
        }
    }
}