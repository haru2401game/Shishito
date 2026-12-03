using System.Collections;
using UnityEngine;

/// <summary>
/// ヒットストップ（攻撃が当たった瞬間に時間を一瞬止める演出）。
///
/// ・BodyPart.Damage() から手足に当たったときに呼ばれる
/// ・KO演出（timeScale 0.1 のスロー）中は何もしない
/// ・連続ヒットでカクカクしないよう、終了直後は一定時間受け付けない
///
/// シーンに置かなくても初回呼び出し時に自動生成される。
/// 数値を調整したい場合は GamePlayScene に空のGameObjectを作ってこのスクリプトを付ける。
/// </summary>
public class HitStopManager : MonoBehaviour
{
    private static HitStopManager m_instance;

    public static HitStopManager Instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = FindAnyObjectByType<HitStopManager>();
            }

            if (m_instance == null)
            {
                // シーン内に生成（シーンが切り替わったら一緒に消える）
                GameObject obj = new GameObject("HitStopManager");
                m_instance = obj.AddComponent<HitStopManager>();
            }

            return m_instance;
        }
    }


    [Header("ヒットストップ")]
    [Tooltip("止める時間（実時間・秒）")]
    [SerializeField]
    private float m_duration = 0.06f;

    [Tooltip("止めている間の時間の速さ（0で完全停止）")]
    [SerializeField]
    private float m_timeScale = 0.0f;

    [Tooltip("ヒットストップ終了後、次を受け付けるまでの時間（実時間・秒）")]
    [SerializeField]
    private float m_cooldown = 0.08f;


    [Header("カメラ揺れ（0で無効）")]
    [Tooltip("揺れる時間（秒）")]
    [SerializeField]
    private float m_shakeDuration = 0.08f;

    [Tooltip("揺れの強さ")]
    [SerializeField]
    private float m_shakePower = 0.05f;


    private float m_nextAvailableTime;

    private bool m_isStopping;


    private void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
    }


    private void OnDestroy()
    {
        // ヒットストップ中にシーンが切り替わっても止まったままにならないようにする
        if (m_isStopping)
        {
            Time.timeScale = 1.0f;
        }

        if (m_instance == this)
        {
            m_instance = null;
        }
    }


    /// <summary>
    /// ヒットストップを再生する
    /// </summary>
    public void Play()
    {
        if (m_isStopping)
            return;

        if (Time.unscaledTime < m_nextAvailableTime)
            return;

        // KO演出中（スロー中）は邪魔しない
        if (GamePlaySceneManager.Instance != null &&
            GamePlaySceneManager.Instance.IsKO())
            return;

        // 他の演出で時間が変わっている場合も邪魔しない
        if (!Mathf.Approximately(Time.timeScale, 1.0f))
            return;

        if (m_shakeDuration > 0.0f &&
            m_shakePower > 0.0f &&
            CameraEffect.Instance != null)
        {
            CameraEffect.Instance.Shake(
                m_shakeDuration,
                m_shakePower);
        }

        StartCoroutine(HitStopCoroutine());
    }


    private IEnumerator HitStopCoroutine()
    {
        m_isStopping = true;

        Time.timeScale = m_timeScale;

        yield return new WaitForSecondsRealtime(m_duration);

        // 途中でKO演出などが時間を変えていたら、そちらを優先して戻さない
        if (Mathf.Approximately(Time.timeScale, m_timeScale))
        {
            Time.timeScale = 1.0f;
        }

        m_isStopping = false;

        m_nextAvailableTime =
            Time.unscaledTime + m_cooldown;
    }
}
