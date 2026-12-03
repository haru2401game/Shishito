using UnityEngine;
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
        // マウスカーソル
        // =============================
        // 表示・非表示は TitleMenuController で制御する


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
    // Request Start
    // =============================

    /// <summary>
    /// タイトルからモード選択へ進む（SE・フェード演出あり）。
    /// TitleMenuController から呼ばれる。
    /// </summary>
    public void RequestStart()
    {
        StartTitleTransition();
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


}