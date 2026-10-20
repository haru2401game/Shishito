using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour, IPlayerInput
{
    private PlayerController m_player;

    private bool m_enable;

    [SerializeField]
    private float m_inputInterval = 0.04f;

    private float m_timer;

    private float m_powerMultiplier = 1.0f;

    public void Initialize(PlayerController player)
    {
        m_player = player;
        m_enable = true;
        m_timer = 0.0f;

        int rating =
            PlayerPrefs.GetInt(
                "Rating",
                1500);

        // 1500～3000で1.0～2.0倍
        m_powerMultiplier =
            Mathf.Clamp(
                1.0f + (rating - 1500) / 1500.0f,
                1.0f,
                2.0f);

        // PlayerControllerへ渡す
        m_player.SetPowerMultiplier(
            m_powerMultiplier);

        // 1500～3000で0.04～0.02秒間隔（25～50回/秒）
        m_inputInterval =
            Mathf.Lerp(
                0.04f,
                0.02f,
                Mathf.InverseLerp(
                    1500,
                    3000,
                    rating));
    }


    public void SetActive(bool active)
    {
        m_enable = active;
    }


    public void InputUpdate()
    {
        if (!m_enable)
            return;

        if (BattleIntro.Instance != null &&
            BattleIntro.Instance.IsPlayingIntro)
            return;

        m_timer += Time.fixedDeltaTime;

        if (m_timer < m_inputInterval)
            return;

        m_timer -= m_inputInterval;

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
