using UnityEngine;
using TMPro;
using System.Collections;

public class TitleSceneManager : SceneManagerBase
{
    private bool m_isChangingScene;

    private static TitleSceneManager m_instance;


    // =============================
    // 音
    // =============================

    [Header("音")]
    [SerializeField]
    private AudioSource m_audioSource;

    [Tooltip("タイトルスタート時に同時再生するSE")]
    [SerializeField]
    private AudioClip[] m_audioClips;


    // =============================
    // UI
    // =============================

    [Header("UI")]
    [SerializeField]
    private TMP_Text m_startText;

    [SerializeField]
    private float m_blinkInterval = 0.1f;


    // =============================
    // キャラクター
    // =============================

    [Header("キャラクター")]
    [SerializeField]
    private CharacterData[] m_characterDatas;


    // =============================
    // スポーン地点
    // =============================

    [Header("スポーン地点")]
    [SerializeField]
    private Transform[] m_spawnPoints;


    // =============================
    // 生成親
    // =============================

    [Header("生成親")]
    [SerializeField]
    private Transform m_characterRoot;


    // =============================
    // 生成間隔
    // =============================

    [Header("生成間隔")]
    [SerializeField]
    private float m_spawnInterval = 1.0f;


    // =============================
    // Controller
    // =============================

    /// <summary>
    /// 前回のコントローラー接続状態
    /// </summary>
    private bool m_wasControllerConnected;


    // =============================
    // Instance
    // =============================

    public static TitleSceneManager Instance =>
        m_instance;


    // =============================
    // Awake
    // =============================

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
        // コントローラー状態
        // =============================

        m_wasControllerConnected =
            IsControllerConnected();


        // =============================
        // スタート文字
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
        // キャラクター生成
        // =============================

        StartCoroutine(
            SpawnLoop());
    }


    // =============================
    // Update
    // =============================

    private void Update()
    {
        // =============================
        // すでにシーン遷移中
        // =============================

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
                StartTitleTransition();
            }

            return;
        }


        // =============================
        // Keyboard
        // =============================

        if (Input.GetKeyDown(
            KeyCode.Space))
        {
            StartTitleTransition();

            return;
        }


        // =============================
        // Xbox 360 Controller
        // A Button
        // =============================

        if (Input.GetKeyDown(
            KeyCode.JoystickButton0))
        {
            StartTitleTransition();

            return;
        }
    }


    // =============================
    // Controller Connection
    // =============================

    /// <summary>
    /// コントローラーの接続状態が変化した場合、
    /// スタート文字を更新する。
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
    // Start Text
    // =============================

    private void UpdateSkipText()
    {
        if (m_startText == null)
        {
            return;
        }


        // =============================
        // Mobile
        // =============================

        if (IsMobile())
        {
            m_startText.text =
                "画面タップでスタート";

            return;
        }


        // =============================
        // Controller
        // =============================

        if (IsControllerConnected())
        {
            m_startText.text =
                "Aボタンでスタート";

            return;
        }


        // =============================
        // Keyboard
        // =============================

        m_startText.text =
            "Spaceキーでスタート";
    }


    // =============================
    // Spawn Loop
    // =============================

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnCharacter();


            yield return new WaitForSeconds(
                m_spawnInterval);
        }
    }


    // =============================
    // Spawn Character
    // =============================

    private void SpawnCharacter()
    {
        if (m_characterDatas == null ||
            m_characterDatas.Length == 0)
        {
            return;
        }


        if (m_spawnPoints == null ||
            m_spawnPoints.Length == 0)
        {
            return;
        }


        // =============================
        // キャラクターランダム選択
        // =============================

        CharacterData data =
            m_characterDatas[
                Random.Range(
                    0,
                    m_characterDatas.Length)];


        // =============================
        // タイトル用Prefab確認
        // =============================

        if (data.TitleCharacterPrefab == null)
        {
            return;
        }


        // =============================
        // スポーン地点ランダム選択
        // =============================

        Transform spawn =
            m_spawnPoints[
                Random.Range(
                    0,
                    m_spawnPoints.Length)];


        // =============================
        // 生成
        // =============================

        GameObject character =
            Instantiate(
                data.TitleCharacterPrefab,
                spawn.position,
                Quaternion.identity,
                m_characterRoot);


        // =============================
        // TitleCharacter
        // =============================

        TitleCharacter titleCharacter =
            character.GetComponent<TitleCharacter>();


        if (titleCharacter != null)
        {
            titleCharacter.Initialize(
                spawn.position);
        }
    }


    // =============================
    // Start Transition
    // =============================

    private void StartTitleTransition()
    {
        if (m_isChangingScene)
        {
            return;
        }


        m_isChangingScene = true;


        StartCoroutine(
            TitleTransition());
    }


    // =============================
    // Title Transition
    // =============================

    private IEnumerator TitleTransition()
    {
        // =============================
        // 点滅開始
        // =============================

        StartCoroutine(
            BlinkStartText());


        // =============================
        // SE再生
        // =============================

        float longestClipLength = 0f;


        if (m_audioSource != null &&
            m_audioClips != null)
        {
            for (int i = 0;
                 i < m_audioClips.Length;
                 i++)
            {
                AudioClip clip =
                    m_audioClips[i];


                // =============================
                // nullチェック
                // =============================

                if (clip == null)
                {
                    continue;
                }


                // =============================
                // SE再生
                // =============================

                m_audioSource.PlayOneShot(
                    clip);


                // =============================
                // 一番長いSEを取得
                // =============================

                if (clip.length >
                    longestClipLength)
                {
                    longestClipLength =
                        clip.length;
                }
            }
        }


        // =============================
        // SE再生終了待機
        // =============================

        if (longestClipLength > 0f)
        {
            yield return new WaitForSeconds(
                longestClipLength);
        }


        // =============================
        // Fade
        // =============================

        if (FadeManager.Instance == null)
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "ModeSelectScene");

            yield break;
        }


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene(
                    "ModeSelectScene");
        });
    }


    // =============================
    // Blink Start Text
    // =============================

    private IEnumerator BlinkStartText()
    {
        if (m_startText == null)
        {
            yield break;
        }


        for (int i = 0; i < 3; i++)
        {
            m_startText.enabled =
                false;


            yield return new WaitForSeconds(
                m_blinkInterval);


            m_startText.enabled =
                true;


            yield return new WaitForSeconds(
                m_blinkInterval);
        }
    }
}