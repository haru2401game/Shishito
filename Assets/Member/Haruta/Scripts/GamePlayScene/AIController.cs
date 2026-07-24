using UnityEngine;

public class AIController : MonoBehaviour, IPlayerInput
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

        if (Random.value < 0.05f)
        {
            BodyPart.InputType input =
                (BodyPart.InputType)Random.Range(0, 4);


            m_player.RotatePart(input);
        }
    }
}