using UnityEngine;
using UnityEngine.UI;
using System;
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
    /// <param name="onComplete">終了時コールバック</param>
    public void FadeIn(Action onComplete = null)
    {
        StopAllCoroutines();

        // 開始時は黒
        Color color = m_image.color;
        color.a = 1.0f;
        m_image.color = color;

        StartCoroutine(FadeCoroutine(1.0f, 0.0f, onComplete));
    }


    /// <summary>
    /// 透明から黒へ
    /// </summary>
    /// <param name="onComplete">終了時コールバック</param>
    public void FadeOut(Action onComplete = null)
    {
        StopAllCoroutines();

        // 開始時は透明
        Color color = m_image.color;
        color.a = 0.0f;
        m_image.color = color;

        StartCoroutine(FadeCoroutine(0.0f, 1.0f, onComplete));
    }


    /// <summary>
    /// フェード処理
    /// </summary>
    private IEnumerator FadeCoroutine(
        float startAlpha,
        float endAlpha,
        Action onComplete)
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


        // 終了通知
        onComplete?.Invoke();


        // 完全透明になったら削除
        if (endAlpha == 0.0f)
        {
            Destroy(transform.root.gameObject);
        }
    }
}