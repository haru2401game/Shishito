using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 1Pならtrue、2Pならfalse
    [SerializeField]
    private bool m_isPlayer1 = true;

    // 各キーに対応するオブジェクト
    [SerializeField] private GameObject m_wObject;
    [SerializeField] private GameObject m_aObject;
    [SerializeField] private GameObject m_sObject;
    [SerializeField] private GameObject m_dObject;

    // 回転速度（度/秒）
    [SerializeField]
    private float m_rotateSpeed = 180.0f;

    private void Update()
    {
        if (m_isPlayer1)
        {
            // WASD
            RotateWhilePressed(KeyCode.W, m_wObject);
            RotateWhilePressed(KeyCode.A, m_aObject);
            RotateWhilePressed(KeyCode.S, m_sObject);
            RotateWhilePressed(KeyCode.D, m_dObject);
        }
        else
        {
            // 矢印キー
            RotateWhilePressed(KeyCode.UpArrow, m_wObject);
            RotateWhilePressed(KeyCode.LeftArrow, m_aObject);
            RotateWhilePressed(KeyCode.DownArrow, m_sObject);
            RotateWhilePressed(KeyCode.RightArrow, m_dObject);
        }
    }

    /// <summary>
    /// キーが押されている間、オブジェクトを時計回りに回転させる
    /// </summary>
    private void RotateWhilePressed(KeyCode key, GameObject target)
    {
        if (target == null)
            return;

        if (Input.GetKey(key))
        {
            target.transform.Rotate(
                0.0f,
                0.0f,
                -m_rotateSpeed * Time.deltaTime
            );
        }
    }
}