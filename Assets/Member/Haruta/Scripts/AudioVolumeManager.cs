using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>
/// 音量（マスター・BGM・SE）を管理する。
///
/// ・マスター：AudioListener.volume で全体に適用
///   （AudioSourceのOutput設定し忘れがあっても、マスターだけは必ず効く）
/// ・BGM / SE：AudioMixer の公開パラメーター（BGMVolume / SEVolume）で適用
///   AudioSource の Output に BGM / SE グループを設定しておくこと
///
/// ミキサーは Resources/Audio/MainMixer から自動で読み込む。
/// ゲーム起動時に自動生成されるため、シーンへの配置は不要。
/// </summary>
public class AudioVolumeManager : MonoBehaviour
{
    public enum Category
    {
        Master,
        BGM,
        SE
    }


    // =============================
    // Mixer
    // =============================

    // Resources フォルダからのパス（拡張子なし）
    private const string MixerResourcePath = "Audio/MainMixer";

    // AudioMixer で Expose したパラメーター名
    private const string BGMParameter = "BGMVolume";
    private const string SEParameter = "SEVolume";

    // 音量0のときのdB（AudioMixerの最小値）
    private const float MinDecibel = -80.0f;


    // =============================
    // PlayerPrefs Key
    // =============================

    private const string MasterKey = "Volume_Master";
    private const string BGMKey = "Volume_BGM";
    private const string SEKey = "Volume_SE";

    private const float DefaultVolume = 1.0f;


    // =============================
    // Singleton
    // =============================

    private static AudioVolumeManager m_instance;

    public static AudioVolumeManager Instance
    {
        get
        {
            if (m_instance == null)
            {
                GameObject obj =
                    new GameObject("AudioVolumeManager");

                m_instance =
                    obj.AddComponent<AudioVolumeManager>();

                DontDestroyOnLoad(obj);
            }

            return m_instance;
        }
    }


    /// <summary>
    /// 最初のシーンが読み込まれる前に自動生成する
    /// </summary>
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        _ = Instance;
    }


    // =============================
    // Field
    // =============================

    private AudioMixer m_mixer;

    private float m_masterVolume = DefaultVolume;
    private float m_bgmVolume = DefaultVolume;
    private float m_seVolume = DefaultVolume;


    /// <summary>
    /// 使用中のAudioMixer（見つからない場合はnull）
    /// </summary>
    public AudioMixer Mixer => m_mixer;


    // =============================
    // Unity
    // =============================

    private void Awake()
    {
        if (m_instance != null &&
            m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
        DontDestroyOnLoad(gameObject);

        m_mixer =
            Resources.Load<AudioMixer>(MixerResourcePath);

        if (m_mixer == null)
        {
            Debug.LogWarning(
                $"[AudioVolumeManager] Resources/{MixerResourcePath} のAudioMixerが見つかりません。" +
                "BGM・SEの音量は変更されません。");
        }

        Load();

        AudioListener.volume = m_masterVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void Start()
    {
        // AudioMixer.SetFloat は Awake 中だと反映されないことがあるため Start で適用する
        ApplyAll();
    }


    private void OnDestroy()
    {
        if (m_instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }


    private void OnApplicationQuit()
    {
        Save();
    }


    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        ApplyAll();

#if UNITY_EDITOR
        StartCoroutine(WarnUnassignedSources());
#endif
    }


    // =============================
    // Public
    // =============================

    public float GetVolume(Category category)
    {
        switch (category)
        {
            case Category.Master: return m_masterVolume;
            case Category.BGM: return m_bgmVolume;
            case Category.SE: return m_seVolume;
        }

        return DefaultVolume;
    }


    /// <summary>
    /// 音量（0～1）を変更して即反映する（保存は Save() で行う）
    /// </summary>
    public void SetVolume(
        Category category,
        float volume)
    {
        volume = Mathf.Clamp01(volume);

        switch (category)
        {
            case Category.Master:
                m_masterVolume = volume;
                PlayerPrefs.SetFloat(MasterKey, volume);
                break;

            case Category.BGM:
                m_bgmVolume = volume;
                PlayerPrefs.SetFloat(BGMKey, volume);
                break;

            case Category.SE:
                m_seVolume = volume;
                PlayerPrefs.SetFloat(SEKey, volume);
                break;
        }

        ApplyAll();
    }


    /// <summary>
    /// 音量設定を保存する
    /// （WebGLでは保存処理が重いので、スライダー操作中ではなく閉じたときに呼ぶ）
    /// </summary>
    public void Save()
    {
        PlayerPrefs.Save();
    }


    // =============================
    // Private
    // =============================

    private void Load()
    {
        m_masterVolume =
            Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, DefaultVolume));

        m_bgmVolume =
            Mathf.Clamp01(PlayerPrefs.GetFloat(BGMKey, DefaultVolume));

        m_seVolume =
            Mathf.Clamp01(PlayerPrefs.GetFloat(SEKey, DefaultVolume));
    }


    private void ApplyAll()
    {
        AudioListener.volume = m_masterVolume;

        if (m_mixer == null)
            return;

        SetMixerVolume(BGMParameter, m_bgmVolume);
        SetMixerVolume(SEParameter, m_seVolume);
    }


    private void SetMixerVolume(
        string parameter,
        float volume)
    {
        if (!m_mixer.SetFloat(parameter, ToDecibel(volume)))
        {
            Debug.LogWarning(
                $"[AudioVolumeManager] AudioMixerに公開パラメーター「{parameter}」がありません。");
        }
    }


    /// <summary>
    /// 0～1 の音量をdBに変換する（1 → 0dB、0.5 → 約-6dB、0 → -80dB）
    /// </summary>
    private static float ToDecibel(float volume)
    {
        if (volume <= 0.0001f)
            return MinDecibel;

        return Mathf.Max(MinDecibel, Mathf.Log10(volume) * 20.0f);
    }


#if UNITY_EDITOR
    /// <summary>
    /// エディタ実行時のみ：Outputが未設定のAudioSourceを警告する
    /// （シーンのStart()で生成されるものも拾えるよう1フレーム待つ）
    /// </summary>
    private IEnumerator WarnUnassignedSources()
    {
        yield return null;

        if (m_mixer == null)
            yield break;

        AudioSource[] sources =
            FindObjectsByType<AudioSource>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (AudioSource source in sources)
        {
            if (source != null &&
                source.outputAudioMixerGroup == null)
            {
                Debug.LogWarning(
                    $"[AudioVolumeManager] AudioSource「{source.gameObject.name}」のOutputが未設定です" +
                    "（BGM・SE音量が効きません）。",
                    source);
            }
        }
    }
#endif
}
