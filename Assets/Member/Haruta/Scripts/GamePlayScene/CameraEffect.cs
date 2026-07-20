using System.Collections;
using UnityEngine;

public class CameraEffect : MonoBehaviour
{
    public static CameraEffect Instance { get; private set; }

    private Vector3 m_defaultPosition;
    private Coroutine m_shakeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        m_defaultPosition = transform.localPosition;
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

            transform.localPosition =
                m_defaultPosition +
                new Vector3(offset.x, offset.y, 0.0f);

            timer += Time.unscaledDeltaTime;

            yield return null;
        }

        transform.localPosition = m_defaultPosition;
        m_shakeCoroutine = null;
    }
}