using System.Collections;
using TMPro;
using UnityEngine;

public class ModeSelectUI : MonoBehaviour
{
    [Header("選択項目")]
    [SerializeField]
    private RectTransform m_localButton;

    [SerializeField]
    private RectTransform m_aiButton;

    [SerializeField]
    private RectTransform m_backButton;


    [Header("サイズ")]
    [SerializeField]
    private float m_normalScale = 1.0f;

    [SerializeField]
    private float m_selectScale = 1.2f;

    [SerializeField]
    private float m_popupScale = 1.3f;

    [SerializeField]
    private float m_unselectScale = 0.9f;


    [Header("ポップアニメーション")]
    [SerializeField]
    private float m_scaleDuration = 0.15f;


    [Header("ふわふわアニメーション")]
    [SerializeField]
    private float m_floatHeight = 10.0f;

    [SerializeField]
    private float m_floatSpeed = 2.0f;


    [Header("背景")]
    [SerializeField]
    private RectTransform m_localBackground;

    [SerializeField]
    private RectTransform m_aiBackground;


    [Header("背景位置")]
    [SerializeField]
    private float m_slideDistance = 1920.0f;


    [Header("背景アニメーション")]
    [SerializeField]
    private float m_slideDuration = 0.4f;


    [Header("説明文・レート（無くても可）")]
    [SerializeField]
    private ModeDescriptionUI m_description;


    [Header("決定時の点滅")]
    [Tooltip("文字を消す／表示するの切り替え間隔（秒）")]
    [SerializeField]
    private float m_confirmBlinkInterval = 0.08f;

    [Tooltip("点滅する回数（消えて→表示されるで1回）")]
    [SerializeField]
    private int m_confirmBlinkCount = 5;


    private Coroutine m_backgroundCoroutine;

    private Coroutine m_localScaleCoroutine;
    private Coroutine m_aiScaleCoroutine;
    private Coroutine m_backScaleCoroutine;

    private Coroutine m_localFloatCoroutine;
    private Coroutine m_aiFloatCoroutine;
    private Coroutine m_backFloatCoroutine;


    private bool m_isLocalSelected;
    private bool m_isAISelected;
    private bool m_isBackSelected;


    // 各ボタンのふわふわ開始時のY座標
    private float m_localBaseY;
    private float m_aiBaseY;
    private float m_backBaseY;


    private void Awake()
    {
        // 説明文UIが未設定なら、同じオブジェクトかシーン内から探す
        if (m_description == null)
        {
            m_description = GetComponent<ModeDescriptionUI>();
        }

        if (m_description == null)
        {
            m_description = FindAnyObjectByType<ModeDescriptionUI>();
        }


        // 初期位置を保存
        if (m_localButton != null)
        {
            m_localBaseY =
                m_localButton.anchoredPosition.y;
        }

        if (m_aiButton != null)
        {
            m_aiBaseY =
                m_aiButton.anchoredPosition.y;
        }

        if (m_backButton != null)
        {
            m_backBaseY =
                m_backButton.anchoredPosition.y;
        }
    }


    public void UpdateMode(
        ModeSelectSceneManager.SelectMode mode,
        bool slideBackground = true)
    {
        // 説明文の切り替え
        if (m_description != null)
        {
            m_description.UpdateMode(mode);
        }


        bool isLocalSelected =
            mode == ModeSelectSceneManager.SelectMode.Local;

        bool isAISelected =
            mode == ModeSelectSceneManager.SelectMode.AI;

        bool isBackSelected =
            mode == ModeSelectSceneManager.SelectMode.BackToTitle;


        SetScaleAnimation(
            m_localButton,
            ref m_isLocalSelected,
            isLocalSelected,
            ref m_localScaleCoroutine,
            ref m_localFloatCoroutine,
            m_localBaseY);

        SetScaleAnimation(
            m_aiButton,
            ref m_isAISelected,
            isAISelected,
            ref m_aiScaleCoroutine,
            ref m_aiFloatCoroutine,
            m_aiBaseY);

        SetScaleAnimation(
            m_backButton,
            ref m_isBackSelected,
            isBackSelected,
            ref m_backScaleCoroutine,
            ref m_backFloatCoroutine,
            m_backBaseY);


        // 背景を動かさない場合はここで終了
        if (!slideBackground)
            return;


        switch (mode)
        {
            case ModeSelectSceneManager.SelectMode.Local:
                SlideToLocal();
                break;

            case ModeSelectSceneManager.SelectMode.AI:
                SlideToAI();
                break;
        }
    }


    private void SetScaleAnimation(
        RectTransform target,
        ref bool wasSelected,
        bool isSelected,
        ref Coroutine scaleCoroutine,
        ref Coroutine floatCoroutine,
        float baseY)
    {
        if (target == null)
            return;


        // 選択状態に変化がない場合は何もしない
        if (wasSelected == isSelected)
            return;


        wasSelected = isSelected;


        // ふわふわアニメーションを停止
        if (floatCoroutine != null)
        {
            StopCoroutine(floatCoroutine);
            floatCoroutine = null;
        }


        // スケールアニメーションを停止
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
            scaleCoroutine = null;
        }


        // 選択解除
        if (!isSelected)
        {
            // ふわふわで動いた分を元の位置に戻す
            target.anchoredPosition =
                new Vector2(
                    target.anchoredPosition.x,
                    baseY);


            // 1.2 → 0.9 → 1.0
            scaleCoroutine =
                StartCoroutine(
                    UnselectScaleAnimation(target));

            return;
        }


        // 選択
        // 「タイトルに戻る」だけはふわふわさせない
        bool enableFloat =
            target != m_backButton;


        // 1.0 → 1.3 → 1.2
        scaleCoroutine =
            StartCoroutine(
                SelectScaleAnimation(
                    target,
                    baseY,
                    enableFloat));
    }


    private IEnumerator SelectScaleAnimation(
        RectTransform target,
        float baseY,
        bool enableFloat)
    {
        // 1.0 → 1.3
        yield return ScaleAnimation(
            target,
            target.localScale.x,
            m_popupScale);


        // 1.3 → 1.2
        yield return ScaleAnimation(
            target,
            m_popupScale,
            m_selectScale);


        // 「タイトルに戻る」はここで終了
        if (!enableFloat)
            yield break;


        // ポップ完了後にふわふわ開始
        Coroutine floatCoroutine =
            StartCoroutine(
                FloatAnimation(
                    target,
                    baseY));

        SetFloatCoroutine(
            target,
            floatCoroutine);
    }


    private IEnumerator UnselectScaleAnimation(
        RectTransform target)
    {
        // 1.2 → 0.9
        yield return ScaleAnimation(
            target,
            target.localScale.x,
            m_unselectScale);


        // 0.9 → 1.0
        yield return ScaleAnimation(
            target,
            m_unselectScale,
            m_normalScale);
    }


    private IEnumerator ScaleAnimation(
        RectTransform target,
        float startScale,
        float endScale)
    {
        float time = 0.0f;


        while (time < m_scaleDuration)
        {
            time +=
                Time.unscaledDeltaTime;


            float t =
                Mathf.Clamp01(
                    time / m_scaleDuration);


            // 滑らかに
            t = Mathf.SmoothStep(
                0.0f,
                1.0f,
                t);


            float scale =
                Mathf.Lerp(
                    startScale,
                    endScale,
                    t);


            target.localScale =
                Vector3.one * scale;


            yield return null;
        }


        target.localScale =
            Vector3.one * endScale;
    }


    private IEnumerator FloatAnimation(
        RectTransform target,
        float baseY)
    {
        float time = 0.0f;


        while (true)
        {
            time +=
                Time.unscaledDeltaTime *
                m_floatSpeed;


            float offset =
                Mathf.Sin(time) *
                m_floatHeight;


            target.anchoredPosition =
                new Vector2(
                    target.anchoredPosition.x,
                    baseY + offset);


            yield return null;
        }
    }


    private void SetFloatCoroutine(
        RectTransform target,
        Coroutine coroutine)
    {
        if (target == m_localButton)
        {
            m_localFloatCoroutine = coroutine;
        }
        else if (target == m_aiButton)
        {
            m_aiFloatCoroutine = coroutine;
        }
        else if (target == m_backButton)
        {
            m_backFloatCoroutine = coroutine;
        }
    }


    private void SlideToLocal()
    {
        StartBackgroundAnimation(
            m_localBackground,

            new Vector2(
                m_slideDistance,
                0.0f),

            new Vector2(
                0.0f,
                0.0f),

            m_aiBackground,

            new Vector2(
                -m_slideDistance,
                0.0f));
    }


    private void SlideToAI()
    {
        StartBackgroundAnimation(
            m_aiBackground,

            new Vector2(
                -m_slideDistance,
                0.0f),

            new Vector2(
                0.0f,
                0.0f),

            m_localBackground,

            new Vector2(
                m_slideDistance,
                0.0f));
    }


    private void StartBackgroundAnimation(
        RectTransform enterTarget,
        Vector2 enterStartPosition,
        Vector2 enterEndPosition,
        RectTransform exitTarget,
        Vector2 exitEndPosition)
    {
        if (m_backgroundCoroutine != null)
        {
            StopCoroutine(m_backgroundCoroutine);
        }


        m_backgroundCoroutine =
            StartCoroutine(
                BackgroundSlideCoroutine(
                    enterTarget,
                    enterStartPosition,
                    enterEndPosition,
                    exitTarget,
                    exitEndPosition));
    }


    private IEnumerator BackgroundSlideCoroutine(
        RectTransform enterTarget,
        Vector2 enterStartPosition,
        Vector2 enterEndPosition,
        RectTransform exitTarget,
        Vector2 exitEndPosition)
    {
        if (enterTarget == null ||
            exitTarget == null)
        {
            m_backgroundCoroutine = null;
            yield break;
        }


        // 入ってくる背景を画面外へ
        enterTarget.anchoredPosition =
            enterStartPosition;


        // 出ていく背景の現在位置
        Vector2 exitStartPosition =
            exitTarget.anchoredPosition;


        // 出ていく背景がすでに画面外にある場合（シーン開始直後など）は、
        // 画面を横切らないよう最初から終了位置に置く
        if (Mathf.Abs(exitStartPosition.x) >= m_slideDistance)
        {
            exitStartPosition =
                exitEndPosition;
        }


        float time = 0.0f;


        while (time < m_slideDuration)
        {
            time +=
                Time.unscaledDeltaTime;


            float t =
                Mathf.Clamp01(
                    time / m_slideDuration);


            // 滑らかに
            t = Mathf.SmoothStep(
                0.0f,
                1.0f,
                t);


            // スライドイン
            enterTarget.anchoredPosition =
                Vector2.Lerp(
                    enterStartPosition,
                    enterEndPosition,
                    t);


            // スライドアウト
            exitTarget.anchoredPosition =
                Vector2.Lerp(
                    exitStartPosition,
                    exitEndPosition,
                    t);


            yield return null;
        }


        // 最終位置を確実に設定
        enterTarget.anchoredPosition =
            enterEndPosition;

        exitTarget.anchoredPosition =
            exitEndPosition;


        m_backgroundCoroutine = null;
    }


    // =============================
    // Background
    // =============================

    /// <summary>
    /// 指定したモードの背景をスライドインさせる（ボタンの見た目は変えない）
    /// </summary>
    public void SlideBackgroundTo(
        ModeSelectSceneManager.SelectMode mode)
    {
        switch (mode)
        {
            case ModeSelectSceneManager.SelectMode.Local:
                SlideToLocal();
                break;

            case ModeSelectSceneManager.SelectMode.AI:
                SlideToAI();
                break;
        }
    }


    // =============================
    // Confirm Blink
    // =============================

    /// <summary>
    /// 決定したボタンの文字を点滅させる（最後は表示した状態で終わる）
    /// </summary>
    public void PlayConfirmBlink(
        ModeSelectSceneManager.SelectMode mode)
    {
        RectTransform target = GetButton(mode);

        if (target == null)
            return;

        TMP_Text label =
            target.GetComponentInChildren<TMP_Text>(true);

        if (label == null)
            return;

        StartCoroutine(BlinkLabel(label));
    }


    private IEnumerator BlinkLabel(TMP_Text label)
    {
        WaitForSecondsRealtime wait =
            new WaitForSecondsRealtime(m_confirmBlinkInterval);

        for (int i = 0; i < m_confirmBlinkCount; i++)
        {
            label.enabled = false;

            yield return wait;

            label.enabled = true;

            yield return wait;
        }
    }


    private RectTransform GetButton(
        ModeSelectSceneManager.SelectMode mode)
    {
        switch (mode)
        {
            case ModeSelectSceneManager.SelectMode.Local: return m_localButton;
            case ModeSelectSceneManager.SelectMode.AI: return m_aiButton;
            case ModeSelectSceneManager.SelectMode.BackToTitle: return m_backButton;
        }

        return null;
    }


    public bool IsBackgroundAnimating()
    {
        return m_backgroundCoroutine != null;
    }
}