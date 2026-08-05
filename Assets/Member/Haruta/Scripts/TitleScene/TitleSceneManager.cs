using UnityEngine;
using TMPro;
using System.Collections;

public class TitleSceneManager : SceneManagerBase
{
    private bool m_isChangingScene;

    private static TitleSceneManager m_instance;


    [Header("音")]
    [SerializeField]
    private AudioSource m_audioSource;

    [SerializeField]
    private AudioClip m_audioClip;


    [Header("UI")]
    [SerializeField]
    private TMP_Text m_startText;

    [SerializeField]
    private float m_blinkInterval = 0.1f;


    [Header("キャラクター")]
    [SerializeField]
    private CharacterData[] m_characterDatas;


    [Header("スポーン地点")]
    [SerializeField]
    private Transform[] m_spawnPoints;


    [Header("生成親")]
    [SerializeField]
    private Transform m_characterRoot;


    [Header("生成間隔")]
    [SerializeField]
    private float m_spawnInterval = 1.0f;



    public static TitleSceneManager Instance => m_instance;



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

        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }

        UpdateSkipText();

        FadeManager.Instance.FadeIn();

        StartCoroutine(SpawnLoop());
    }

    private void UpdateSkipText()
    {
        if (m_startText == null)
            return;


        if (IsMobile())
        {
            m_startText.text =
                "画面タップでスタート";
        }
        else
        {
            m_startText.text =
                "Spaceキーでスタート";
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnCharacter();

            yield return new WaitForSeconds(
                m_spawnInterval);
        }
    }



    private void SpawnCharacter()
    {
        if (m_characterDatas == null ||
            m_characterDatas.Length == 0)
            return;


        if (m_spawnPoints == null ||
            m_spawnPoints.Length == 0)
            return;



        CharacterData data =
            m_characterDatas[
                Random.Range(
                    0,
                    m_characterDatas.Length)];



        // タイトル用Prefab確認
        if (data.TitleCharacterPrefab == null)
            return;



        Transform spawn =
            m_spawnPoints[
                Random.Range(
                    0,
                    m_spawnPoints.Length)];



        GameObject character =
            Instantiate(
                data.TitleCharacterPrefab,
                spawn.position,
                Quaternion.identity,
                m_characterRoot);



        TitleCharacter titleCharacter =
            character.GetComponent<TitleCharacter>();


        if (titleCharacter != null)
        {
            titleCharacter.Initialize(
                spawn.position);
        }
    }



    private void Update()
    {
        if (IsMobile())
        {
            if (IsTouch()
            && !m_isChangingScene)
            {
                m_isChangingScene = true;

                StartCoroutine(
                    TitleTransition());
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space)
            && !m_isChangingScene)
            {
                m_isChangingScene = true;

                StartCoroutine(
                    TitleTransition());
            }
        }
        
    }

    private IEnumerator TitleTransition()
    {
        // 点滅開始
        StartCoroutine(
            BlinkStartText());


        // SE再生
        if (m_audioSource != null &&
            m_audioClip != null)
        {
            m_audioSource.PlayOneShot(
                m_audioClip);

            yield return new WaitForSeconds(
                m_audioClip.length);
        }


        // フェード
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene("ModeSelectScene");
        });
    }

    private IEnumerator BlinkStartText()
    {
        for (int i = 0; i < 3; i++)
        {
            m_startText.enabled = false;

            yield return new WaitForSeconds(
                m_blinkInterval);


            m_startText.enabled = true;

            yield return new WaitForSeconds(
                m_blinkInterval);
        }
    }
}