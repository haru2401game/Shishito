using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private bool m_isPlayer1 = true;

    [SerializeField] private HingeJoint2D m_wJoint;
    [SerializeField] private HingeJoint2D m_aJoint;
    [SerializeField] private HingeJoint2D m_sJoint;
    [SerializeField] private HingeJoint2D m_dJoint;

    // 回転速度(deg/sec)
    [SerializeField]
    private float m_motorSpeed = 300.0f;

    // モーターの強さ
    [SerializeField]
    private float m_maxMotorTorque = 10000.0f;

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
        if (m_isPlayer1)
        {
            RotateWhilePressed(KeyCode.W, m_wJoint);
            RotateWhilePressed(KeyCode.A, m_aJoint);
            RotateWhilePressed(KeyCode.S, m_sJoint);
            RotateWhilePressed(KeyCode.D, m_dJoint);
        }
        else
        {
            RotateWhilePressed(KeyCode.UpArrow, m_wJoint);
            RotateWhilePressed(KeyCode.LeftArrow, m_aJoint);
            RotateWhilePressed(KeyCode.DownArrow, m_sJoint);
            RotateWhilePressed(KeyCode.RightArrow, m_dJoint);
        }
    }

    private void RotateWhilePressed(KeyCode key, HingeJoint2D joint)
    {
        if (joint == null)
            return;

        JointMotor2D motor = joint.motor;
        motor.maxMotorTorque = m_maxMotorTorque;

        if (Input.GetKey(key))
        {
            motor.motorSpeed = -m_motorSpeed;   // 時計回り
            joint.motor = motor;
            joint.useMotor = true;
        }
        else
        {
            joint.useMotor = false;
        }
    }
}