using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeImage : MonoBehaviour
{
    private Image m_image;

    [SerializeField]
    private float m_fadeTime = 1.0f;


    private void Awake()
    {
        m_image = GetComponent<Image>();
    }


    /// <summary>
    /// 黒から透明へ
    /// </summary>
    public void FadeIn()
    {
        StopAllCoroutines();

        // 開始時は黒
        Color color = m_image.color;
        color.a = 1.0f;
        m_image.color = color;

        StartCoroutine(FadeCoroutine(1.0f, 0.0f));
    }


    /// <summary>
    /// 透明から黒へ
    /// </summary>
    public void FadeOut()
    {
        StopAllCoroutines();

        // 開始時は透明
        Color color = m_image.color;
        color.a = 0.0f;
        m_image.color = color;

        StartCoroutine(FadeCoroutine(0.0f, 1.0f));
    }


    /// <summary>
    /// フェード処理
    /// </summary>
    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha)
    {
        float timer = 0.0f;

        Color color = m_image.color;

        while (timer < m_fadeTime)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                timer / m_fadeTime
            );

            color.a = alpha;
            m_image.color = color;

            yield return null;
        }

        // 最終値を設定
        color.a = endAlpha;
        m_image.color = color;


        // 完全透明になったら削除
        if (endAlpha == 0.0f)
        {
            Destroy(gameObject);
        }
    }
}