using UnityEngine;

public class TitleCharacter : MonoBehaviour
{
    [Header("移動")]
    [SerializeField]
    private float m_moveSpeed = 8.0f;


    [Header("回転")]
    [SerializeField]
    private float m_rotateSpeed = 720.0f;


    [Header("飛ぶ方向のランダム幅")]
    [SerializeField]
    private float m_randomAngle = 20.0f;


    [Header("削除距離")]
    [SerializeField]
    private float m_destroyDistance = 25.0f;


    private Vector3 m_direction;


    /// <summary>
    /// 生成時初期化
    /// </summary>
    public void Initialize(Vector3 spawnPosition)
    {
        Vector3 target =
            Vector3.zero;


        // 中央方向
        m_direction =
            (target - spawnPosition)
            .normalized;



        // 少しランダムに角度をずらす
        float angle =
            Random.Range(
                -m_randomAngle,
                m_randomAngle);


        m_direction =
            Quaternion.Euler(
                0,
                0,
                angle)
            *
            m_direction;



        // 回転方向ランダム
        m_rotateSpeed *=
            Random.Range(
                0,
                2) == 0
            ? -1.0f
            : 1.0f;



        // 少し速度差をつける
        m_moveSpeed *=
            Random.Range(
                0.8f,
                1.2f);



        // 初期角度もランダム
        transform.rotation =
            Quaternion.Euler(
                0,
                0,
                Random.Range(
                    0,
                    360));
    }



    private void Update()
    {
        // 移動
        transform.position +=
            m_direction *
            m_moveSpeed *
            Time.deltaTime;



        // 回転
        transform.Rotate(
            0,
            0,
            m_rotateSpeed *
            Time.deltaTime);



        // 画面外へ十分離れたら削除
        if (Vector3.Distance(
            transform.position,
            Vector3.zero)
            > m_destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}