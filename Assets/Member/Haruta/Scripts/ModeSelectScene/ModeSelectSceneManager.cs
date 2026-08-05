using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ModeSelectSceneManager : SceneManagerBase
{
    private static ModeSelectSceneManager m_instance;

    public static ModeSelectSceneManager Instance
    {
        get { return m_instance; }
    }


    public enum SelectMode
    {
        VSPlayer,
        VSCPU,

        // 将来追加
        // Online
    }


    private SelectMode[] m_availableModes;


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


    private SelectMode m_currentMode;



    protected override void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
        {
            Destroy(gameObject);
            return;
        }


        m_instance = this;

        base.Awake();
    }



    protected override void Start()
    {
        base.Start();


        Cursor.visible = false;


        InitializeModes();


        m_currentMode =
            m_availableModes[0];


        // モバイル表示制御
        UpdateModeVisibility();


        // 座標取得
        m_vsPlayerDefaultPos =
            m_vsPlayerImage.rectTransform.localPosition;

        m_vsCPUDefaultPos =
            m_vsCPUImage.rectTransform.localPosition;


        UpdateUI();


        FadeManager.Instance.FadeIn();
    }



    private void InitializeModes()
    {
        if (IsMobile())
        {
            m_availableModes =
            new SelectMode[]
            {
                SelectMode.VSCPU
            };
        }
        else
        {
            m_availableModes =
            new SelectMode[]
            {
                SelectMode.VSPlayer,
                SelectMode.VSCPU
            };
        }
    }



    private void Update()
    {
        if (IsMobile())
        {
            UpdateFloatAnimation();

            return;
        }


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
    /// モバイル用タップ
    /// </summary>
    public void OnMobileTap()
    {
        if (!IsMobile())
            return;


        ConfirmMode();
    }



    private void ChangeMode(int value)
    {
        int index =
            System.Array.IndexOf(
                m_availableModes,
                m_currentMode);


        index += value;


        if (index < 0)
        {
            index =
                m_availableModes.Length - 1;
        }


        if (index >= m_availableModes.Length)
        {
            index = 0;
        }


        m_currentMode =
            m_availableModes[index];


        UpdateUI();
    }



    private void ConfirmMode()
    {
        GameDataManager.Instance.CurrentGameMode =
            ConvertGameMode(m_currentMode);



        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene(
                "CharacterSelectScene");
        });
    }



    private GameMode ConvertGameMode(
        SelectMode mode)
    {
        return mode switch
        {
            SelectMode.VSPlayer =>
                GameMode.VSPlayer,

            SelectMode.VSCPU =>
                GameMode.VSCPU,

            _ =>
                GameMode.VSCPU
        };
    }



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



    private void PlayBackgroundAnimation()
    {
        if (m_slideCoroutine != null)
        {
            StopCoroutine(m_slideCoroutine);
        }


        m_slideCoroutine =
            StartCoroutine(
                BackgroundAnimation());
    }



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


        Vector2 showStart =
            showTarget.anchoredPosition;

        Vector2 hideStart =
            hideTarget.anchoredPosition;


        Vector2 showEnd =
            new Vector2(
                SHOW_X,
                showStart.y);


        Vector2 hideEnd =
            new Vector2(
                HIDE_X,
                hideStart.y);



        float timer = 0f;


        while (timer < m_slideDuration)
        {
            timer += Time.deltaTime;


            float t =
                timer / m_slideDuration;


            t =
                1f -
                Mathf.Pow(1f - t, 3);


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



    private void UpdateModeVisibility()
    {
        bool pc =
            !IsMobile();


        m_vsPlayerImage.gameObject.SetActive(pc);

        m_vsPlayerBackground.gameObject.SetActive(pc);
    }

    public void SelectMobileMode(
        SelectMode mode)
    {
        m_currentMode = mode;


        UpdateUI();


        // モバイルはタップで決定
        if (IsMobile())
        {
            ConfirmMode();
        }
    }
}