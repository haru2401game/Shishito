using System.Collections;
using UnityEngine;

public class CameraEffect : MonoBehaviour
{
    public static CameraEffect Instance { get; private set; }

    [SerializeField]
    private Camera m_camera;

    private Coroutine m_zoomCoroutine;

    private float m_defaultSize;
    private Quaternion m_defaultRotation;

    private Vector3 m_basePosition;
    private Vector3 m_shakeOffset;
    private Coroutine m_shakeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        m_basePosition = transform.localPosition;
        m_defaultRotation = transform.rotation;

        if (m_camera == null)
        {
            m_camera = Camera.main;
        }

        if (m_camera != null)
        {
            m_defaultSize = m_camera.orthographicSize;
        }
    }

    /// <summary>
    /// カメラシェイク
    /// </summary>
    /// <param name="duration">揺れる時間</param>
    /// <param name="power">揺れの強さ</param>
    public void Shake(float duration, float power)
    {
        if (m_shakeCoroutine != null)
        {
            StopCoroutine(m_shakeCoroutine);
        }

        m_shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, power));
    }

    private IEnumerator ShakeCoroutine(float duration, float power)
    {
        float timer = 0.0f;

        while (timer < duration)
        {
            Vector2 offset = Random.insideUnitCircle * power;

            m_shakeOffset = new Vector3(offset.x, offset.y, 0.0f);
            ApplyCameraPosition();

            timer += Time.unscaledDeltaTime;

            yield return null;
        }

        m_shakeOffset = Vector3.zero;
        ApplyCameraPosition();
        m_shakeCoroutine = null;
    }

    private void ApplyCameraPosition()
    {
        // 揺れの終了時も、ズームで移動した位置を維持する。
        transform.localPosition = m_basePosition + m_shakeOffset;
    }

    /// <summary>
    /// KO演出
    /// </summary>
    public void KOEffect(
        Transform target,
        float duration,
        float zoomSize)
    {
        if (m_zoomCoroutine != null)
        {
            StopCoroutine(m_zoomCoroutine);
        }

        m_zoomCoroutine =
            StartCoroutine(
                KOEffectCoroutine(
                    target,
                    duration,
                    zoomSize));
    }

    private IEnumerator KOEffectCoroutine(
    Transform target,
    float duration,
    float zoomSize)
    {
        // 揺れのオフセットを除いた位置からズームを開始する。
        transform.localPosition = m_basePosition;
        Vector3 startPos =
            transform.position;

        Quaternion startRot =
            transform.rotation;

        float startSize =
            m_camera.orthographicSize;

        float randomAngle =
            Random.value < 0.5f
            ? -20.0f
            : 20.0f;

        Quaternion targetRotation =
            Quaternion.Euler(
                0,
                0,
                randomAngle);

        Vector3 targetPos =
            new Vector3(
                target.position.x,
                target.position.y,
                startPos.z);

        float timer = 0.0f;

        while (timer < duration)
        {
            // KO中のスローにかかわらず、指定した実時間でズームを完了する。
            timer += Time.unscaledDeltaTime;

            float t = timer / duration;

            // 少しイージング
            t = Mathf.SmoothStep(0, 1, t);

            transform.position =
                Vector3.Lerp(
                    startPos,
                    targetPos,
                    t);

            m_basePosition = transform.localPosition;
            ApplyCameraPosition();

            transform.rotation =
                Quaternion.Lerp(
                    startRot,
                    targetRotation,
                    t);

            m_camera.orthographicSize =
                Mathf.Lerp(
                    startSize,
                    zoomSize,
                    t);

            yield return null;
        }

        m_zoomCoroutine = null;
    }
}
