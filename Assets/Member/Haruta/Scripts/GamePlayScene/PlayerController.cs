using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private bool m_isPlayer1 = true;

    public bool IsPlayer1 => m_isPlayer1;

    [SerializeField] private HingeJoint2D m_wJoint;
    [SerializeField] private BodyPart m_wPart;

    [SerializeField] private HingeJoint2D m_aJoint;
    [SerializeField] private BodyPart m_aPart;

    [SerializeField] private HingeJoint2D m_sJoint;
    [SerializeField] private BodyPart m_sPart;

    [SerializeField] private HingeJoint2D m_dJoint;
    [SerializeField] private BodyPart m_dPart;

    // 回転速度(deg/sec)
    [SerializeField]
    private float m_motorSpeed = 300.0f;

    // モーターの強さ
    [SerializeField]
    private float m_maxMotorTorque = 10000.0f;

    private CharacterData m_characterData;

    public CharacterData CharacterData => m_characterData;

    public void SetCharacter(CharacterData data)
    {
        m_characterData = data;
    }

    private void Start()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        for (int i = 0; i < colliders.Length; i++)
        {
            for (int j = i + 1; j < colliders.Length; j++)
            {
                Physics2D.IgnoreCollision(colliders[i], colliders[j]);
            }
        }
    }

    private void FixedUpdate()
    {
        if (!(BattleIntro.Instance.IsPlayingIntro))
        {
            if (m_isPlayer1)
            {
                RotateWhilePressed(KeyCode.W, m_wJoint, m_wPart);
                RotateWhilePressed(KeyCode.A, m_aJoint, m_aPart);
                RotateWhilePressed(KeyCode.S, m_sJoint, m_sPart);
                RotateWhilePressed(KeyCode.D, m_dJoint, m_dPart);
            }
            else
            {
                RotateWhilePressed(KeyCode.UpArrow, m_wJoint, m_wPart);
                RotateWhilePressed(KeyCode.LeftArrow, m_aJoint, m_aPart);
                RotateWhilePressed(KeyCode.DownArrow, m_sJoint, m_sPart);
                RotateWhilePressed(KeyCode.RightArrow, m_dJoint, m_dPart);
            }
        }
    }

    private void RotateWhilePressed(
        KeyCode key,
        HingeJoint2D joint,
        BodyPart part)
    {
        if (joint == null || part == null)
            return;

        JointMotor2D motor = joint.motor;
        motor.maxMotorTorque = m_maxMotorTorque;

        if (Input.GetKey(key))
        {
            if (m_isPlayer1)
            {
                motor.motorSpeed =
                    m_motorSpeed * part.RotateSpeedMultiplier;
            }
            else
            {
                motor.motorSpeed =
                    -m_motorSpeed * part.RotateSpeedMultiplier;
            }

            joint.motor = motor;
            joint.useMotor = true;
        }
        else
        {
            joint.useMotor = false;
        }
    }
}