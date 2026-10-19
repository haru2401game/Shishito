using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BattleIntro : MonoBehaviour
{
    public static BattleIntro Instance { get; private set; }

    [SerializeField] private AudioSource m_audioSource;
    [SerializeField] private AudioClip m_readyClip;
    [SerializeField] private AudioClip m_fightClip;

    [SerializeField] private Image m_readyUI;
    [SerializeField] private Image m_fightUI;

    [SerializeField] private float m_delayTiming = 1.0f;

    // イントロ再生中か
    private bool m_isPlayingIntro = false;

    /// <summary>
    /// イントロ再生中か
    /// </summary>
    public bool IsPlayingIntro => m_isPlayingIntro;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if (m_readyUI != null) m_readyUI.gameObject.SetActive(false);
        if (m_fightUI != null) m_fightUI.gameObject.SetActive(false);

        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        m_isPlayingIntro = true;

        if (m_audioSource == null)
        {
            Debug.Log("AudioSourceが設定されていません");
            CompleteIntro();
            yield break;
        }

        yield return new WaitForSeconds(m_delayTiming);

        m_readyUI.gameObject.SetActive(true);

        if (m_readyClip != null)
            m_audioSource.PlayOneShot(m_readyClip);

        yield return new WaitForSeconds(m_delayTiming);

        m_readyUI.gameObject.SetActive(false);
        m_fightUI.gameObject.SetActive(true);
        CameraEffect.Instance.Shake(0.2f, 0.05f);

        if (m_fightClip != null)
            m_audioSource.PlayOneShot(m_fightClip);

        yield return new WaitForSeconds(1.0f);

        m_fightUI.gameObject.SetActive(false);

        // イントロ終了
        CompleteIntro();
    }

    private void CompleteIntro()
    {
        m_isPlayingIntro = false;

        if (GamePlaySceneManager.Instance != null)
        {
            GamePlaySceneManager.Instance.StartBattle();
        }

        GameTimer timer = GetComponent<GameTimer>();

        if (timer != null)
            timer.StartTimer();
    }
}