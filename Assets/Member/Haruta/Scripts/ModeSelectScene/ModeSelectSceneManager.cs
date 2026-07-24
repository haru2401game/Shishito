using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ModeSelectSceneManager : SceneManagerBase
{
    public enum SelectMode
    {
        VSPlayer,
        VSCPU
    }


    [SerializeField]
    private Image m_vsPlayerImage;

    [SerializeField]
    private Image m_vsCPUImage;

    [SerializeField]
    private float m_selectScale = 1.2f;

    [SerializeField]
    private float m_normalScale = 1.0f;

    [SerializeField]
    private float m_floatHeight = 10.0f;   // 上下移動量

    [SerializeField]
    private float m_floatSpeed = 3.0f;     // 速度

    private Vector3 m_vsPlayerDefaultPos;
    private Vector3 m_vsCPUDefaultPos;

    private SelectMode m_currentMode =
        SelectMode.VSPlayer;

    protected override void Start()
    {
        base.Start();

        m_vsPlayerDefaultPos =
            m_vsPlayerImage.rectTransform.localPosition;

        m_vsCPUDefaultPos =
            m_vsCPUImage.rectTransform.localPosition;

        UpdateUI();
    }



    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            ChangeMode(-1);
        }


        if (Input.GetKeyDown(KeyCode.D))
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
    /// 選択中UIの上下ふわふわアニメーション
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
        int mode =
            (int)m_currentMode;

        mode += value;


        if (mode < 0)
        {
            mode = 1;
        }

        if (mode > 1)
        {
            mode = 0;
        }


        m_currentMode =
            (SelectMode)mode;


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
                "CharacterSelectScene"
            );
        });
    }



    /// <summary>
    /// UI更新
    /// </summary>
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
    }
}