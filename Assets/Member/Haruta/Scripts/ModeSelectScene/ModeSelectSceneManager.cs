using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ModeSelectSceneManager : SceneManagerBase
{
    public enum SelectMode
    {
        VSPlayer,
        VSCPU
    }

    private const float HIDE_X = 1920f;
    private const float SHOW_X = 600f;

    [Header("背景")]
    [SerializeField]
    private RectTransform m_vsPlayerBackground;

    [SerializeField]
    private RectTransform m_vsCPUBackground;

    [SerializeField]
    private float m_slideDuration = 0.3f;

    private Coroutine m_slideCoroutine;

    [Header("モードUI")]
    [SerializeField]
    private Image m_vsPlayerImage;

    [SerializeField]
    private Image m_vsCPUImage;

    [SerializeField]
    private float m_selectScale = 1.2f;

    [SerializeField]
    private float m_normalScale = 1.0f;

    [SerializeField]
    private float m_floatHeight = 10.0f;

    [SerializeField]
    private float m_floatSpeed = 3.0f;

    private Vector3 m_vsPlayerDefaultPos;
    private Vector3 m_vsCPUDefaultPos;

    private SelectMode m_currentMode =
        SelectMode.VSPlayer;

    protected override void Start()
    {
        base.Start();

        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }

        FadeManager.Instance.FadeIn();

        m_vsPlayerDefaultPos =
            m_vsPlayerImage.rectTransform.localPosition;

        m_vsCPUDefaultPos =
            m_vsCPUImage.rectTransform.localPosition;

        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            ChangeMode(-1);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            ChangeMode(1);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ConfirmMode();
        }

        UpdateFloatAnimation();
    }

    /// <summary>
    /// 選択中UIの上下アニメーション
    /// </summary>
    private void UpdateFloatAnimation()
    {
        float offset =
            Mathf.Sin(Time.time * m_floatSpeed)
            * m_floatHeight;

        if (m_currentMode == SelectMode.VSPlayer)
        {
            m_vsPlayerImage.rectTransform.localPosition =
                m_vsPlayerDefaultPos +
                Vector3.up * offset;

            m_vsCPUImage.rectTransform.localPosition =
                m_vsCPUDefaultPos;
        }
        else
        {
            m_vsCPUImage.rectTransform.localPosition =
                m_vsCPUDefaultPos +
                Vector3.up * offset;

            m_vsPlayerImage.rectTransform.localPosition =
                m_vsPlayerDefaultPos;
        }
    }

    /// <summary>
    /// モード変更
    /// </summary>
    private void ChangeMode(int value)
    {
        int mode = (int)m_currentMode;
        mode += value;

        if (mode < 0)
            mode = 1;

        if (mode > 1)
            mode = 0;

        m_currentMode = (SelectMode)mode;

        UpdateUI();
    }

    /// <summary>
    /// 決定
    /// </summary>
    private void ConfirmMode()
    {
        switch (m_currentMode)
        {
            case SelectMode.VSPlayer:

                GameDataManager.Instance.CurrentGameMode =
                    GameMode.VSPlayer;

                break;

            case SelectMode.VSCPU:

                GameDataManager.Instance.CurrentGameMode =
                    GameMode.VSCPU;

                break;
        }

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "CharacterSelectScene");
        });
    }

    /// <summary>
    /// UI更新
    /// </summary>
    private void UpdateUI()
    {
        m_vsPlayerImage.rectTransform.localScale =
            m_currentMode == SelectMode.VSPlayer ?
            Vector3.one * m_selectScale :
            Vector3.one * m_normalScale;

        m_vsCPUImage.rectTransform.localScale =
            m_currentMode == SelectMode.VSCPU ?
            Vector3.one * m_selectScale :
            Vector3.one * m_normalScale;

        PlayBackgroundAnimation();
    }

    /// <summary>
    /// 背景スライド開始
    /// </summary>
    private void PlayBackgroundAnimation()
    {
        if (m_slideCoroutine != null)
        {
            StopCoroutine(m_slideCoroutine);
        }

        m_slideCoroutine =
            StartCoroutine(BackgroundAnimation());
    }

    /// <summary>
    /// 背景入れ替えアニメーション
    /// </summary>
    private IEnumerator BackgroundAnimation()
    {
        RectTransform showTarget;
        RectTransform hideTarget;

        if (m_currentMode == SelectMode.VSPlayer)
        {
            showTarget = m_vsPlayerBackground;
            hideTarget = m_vsCPUBackground;
        }
        else
        {
            showTarget = m_vsCPUBackground;
            hideTarget = m_vsPlayerBackground;
        }

        Vector2 showStart = showTarget.anchoredPosition;
        Vector2 hideStart = hideTarget.anchoredPosition;

        Vector2 showEnd =
            new Vector2(SHOW_X, showStart.y);

        Vector2 hideEnd =
            new Vector2(HIDE_X, hideStart.y);

        float timer = 0f;

        while (timer < m_slideDuration)
        {
            timer += Time.deltaTime;

            float t = timer / m_slideDuration;

            // EaseOutCubic
            t = 1f - Mathf.Pow(1f - t, 3);

            showTarget.anchoredPosition =
                Vector2.Lerp(
                    showStart,
                    showEnd,
                    t);

            hideTarget.anchoredPosition =
                Vector2.Lerp(
                    hideStart,
                    hideEnd,
                    t);

            yield return null;
        }

        showTarget.anchoredPosition = showEnd;
        hideTarget.anchoredPosition = hideEnd;

        m_slideCoroutine = null;
    }
}