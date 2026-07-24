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
            if (Input.GetKey(KeyCode.W))
                m_player.RotatePart(BodyPart.InputType.W);

            if (Input.GetKey(KeyCode.A))
                m_player.RotatePart(BodyPart.InputType.A);

            if (Input.GetKey(KeyCode.S))
                m_player.RotatePart(BodyPart.InputType.S);

            if (Input.GetKey(KeyCode.D))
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