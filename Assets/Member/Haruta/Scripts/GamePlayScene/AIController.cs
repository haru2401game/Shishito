using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour, IPlayerInput
{
    private PlayerController m_player;

    private bool m_enable;

    [SerializeField]
    private float m_inputInterval = 0.12f;

    private float m_timer;


    public void Initialize(PlayerController player)
    {
        m_player = player;
        m_enable = true;
        m_timer = 0.0f;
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

        m_timer += Time.fixedDeltaTime;

        if (m_timer < m_inputInterval)
            return;

        m_timer = 0.0f;

        List<BodyPart.InputType> inputs =
            new List<BodyPart.InputType>();

        foreach (BodyPart part in m_player.BodyParts)
        {
            if (part == null)
                continue;

            if (part.IsBroken)
                continue;

            if (part.AssignedInput == BodyPart.InputType.None)
                continue;

            if (!inputs.Contains(part.AssignedInput))
            {
                inputs.Add(part.AssignedInput);
            }
        }

        if (inputs.Count == 0)
            return;

        BodyPart.InputType input =
            inputs[Random.Range(0, inputs.Count)];

        m_player.RotatePart(input);
    }
}