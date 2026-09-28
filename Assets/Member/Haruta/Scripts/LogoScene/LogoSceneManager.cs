using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LogoSceneManager : SceneManagerBase
{
    // =============================
    // ロゴ画像
    // =============================

    [Header("ロゴ画像")]
    [SerializeField]
    private Image m_logoImage;


    // =============================
    // アニメーション
    // =============================

    [Header("アニメーション")]
    [SerializeField]
    private Sprite[] m_animationSprites;


    // =============================
    // 設定
    // =============================

    [Header("設定")]
    [SerializeField]
    private float m_beforeWait = 1.0f;

    [SerializeField]
    private float m_frameTime = 0.1f;


    // =============================
    // スキップ表示
    // =============================

    [Header("スキップ表示")]
    [SerializeField]
    private TMP_Text m_skipText;


    // =============================
    // Controller
    // =============================

    /// <summary>
    /// 前回のコントローラー接続状態
    /// </summary>
    private bool m_wasControllerConnected;


    // =============================
    // Scene Change
    // =============================

    private bool m_isChangingScene = false;



    // =============================
    // Start
    // =============================

    protected override void Start()
    {
        base.Start();


        // =============================
        // マウスカーソル非表示
        // =============================

        Cursor.visible = false;


        // =============================
        // コントローラー接続状態
        // =============================

        m_wasControllerConnected =
            IsControllerConnected();


        // =============================
        // スキップ表示
        // =============================

        UpdateSkipText();


        // =============================
        // Fade
        // =============================

        if (FadeManager.Instance != null)
        {
            FadeManager.Instance.FadeIn();
        }


        // =============================
        // ロゴアニメーション
        // =============================

        StartCoroutine(
            PlayLogoSequence());
    }



    // =============================
    // Update
    // =============================

    private void Update()
    {
        if (m_isChangingScene)
        {
            return;
        }


        // =============================
        // コントローラー接続状態更新
        // =============================

        UpdateControllerConnection();


        // =============================
        // Mobile
        // =============================

        if (IsMobile())
        {
            if (IsTouch())
            {
                ChangeTitleScene();
            }

            return;
        }


        // =============================
        // Spaceキー
        // =============================

        if (Input.GetKeyDown(
            KeyCode.Space))
        {
            ChangeTitleScene();

            return;
        }


        // =============================
        // Xbox 360 Controller
        // A Button
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton0))
        {
            ChangeTitleScene();

            return;
        }
    }



    // =============================
    // Controller Connection
    // =============================

    /// <summary>
    /// コントローラーの接続状態が
    /// 変化した場合に表示を更新する。
    /// </summary>
    private void UpdateControllerConnection()
    {
        bool isConnected =
            IsControllerConnected();


        if (isConnected ==
            m_wasControllerConnected)
        {
            return;
        }


        m_wasControllerConnected =
            isConnected;


        UpdateSkipText();
    }



    // =============================
    // Is Controller Connected
    // =============================

    private bool IsControllerConnected()
    {
        string[] joystickNames =
            Input.GetJoystickNames();


        if (joystickNames == null ||
            joystickNames.Length == 0)
        {
            return false;
        }


        for (int i = 0;
             i < joystickNames.Length;
             i++)
        {
            if (!string.IsNullOrEmpty(
                joystickNames[i]))
            {
                return true;
            }
        }


        return false;
    }



    // =============================
    // Skip Text
    // =============================

    private void UpdateSkipText()
    {
        if (m_skipText == null)
        {
            return;
        }


        // =============================
        // Mobile
        // =============================

        if (IsMobile())
        {
            m_skipText.text =
                "画面タップでスキップ";

            return;
        }


        // =============================
        // Controller
        // =============================

        if (IsControllerConnected())
        {
            m_skipText.text =
                "Aボタンでスキップ";

            return;
        }


        // =============================
        // Keyboard
        // =============================

        m_skipText.text =
            "Spaceキーでスキップ";
    }



    // =============================
    // Logo Sequence
    // =============================

    private IEnumerator PlayLogoSequence()
    {
        // =============================
        // 開始前待機
        // =============================

        yield return new WaitForSeconds(
            m_beforeWait);


        // =============================
        // アニメーション再生
        // =============================

        if (m_animationSprites != null)
        {
            foreach (
                Sprite sprite
                in m_animationSprites)
            {
                if (m_isChangingScene)
                {
                    yield break;
                }


                if (m_logoImage != null)
                {
                    m_logoImage.sprite =
                        sprite;
                }


                yield return new WaitForSeconds(
                    m_frameTime);
            }
        }


        // =============================
        // アニメ終了後タイトルへ
        // =============================

        ChangeTitleScene();
    }



    // =============================
    // Change Title Scene
    // =============================

    private void ChangeTitleScene()
    {
        if (m_isChangingScene)
        {
            return;
        }


        m_isChangingScene = true;


        // =============================
        // Fade
        // =============================

        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "TitleScene");

            return;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "TitleScene");
        });
    }
}