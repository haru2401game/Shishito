using UnityEngine;
using TMPro;
using System.Collections;

public class TitleSceneManager : SceneManagerBase
{
    private bool m_isChangingScene;

    private static TitleSceneManager m_instance;

    [SerializeField]
    private AudioSource m_audioSource;
    [SerializeField]
    private AudioClip m_audioClip;

    [SerializeField]
    private TMP_Text m_startText;

    [SerializeField]
    private float m_blinkInterval = 0.1f;

    public static TitleSceneManager Instance => m_instance;

    protected override void Awake()
    {
        if (m_instance != null && m_instance != this)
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
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !m_isChangingScene)
        {
            m_isChangingScene = true;

            StartCoroutine(BlinkStartText());
            StartCoroutine(ChangeSceneCoroutine());
        }
    }

    private IEnumerator ChangeSceneCoroutine()
    {
        if (m_audioSource != null && m_audioClip != null)
        {
            m_audioSource.PlayOneShot(m_audioClip);
            yield return new WaitForSeconds(m_audioClip.length);
        }

        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene("ModeSelectScene");
        });
    }

    private IEnumerator BlinkStartText()
    {
        for (int i = 0; i < 3; i++)
        {
            m_startText.enabled = false;
            yield return new WaitForSeconds(m_blinkInterval);

            m_startText.enabled = true;
            yield return new WaitForSeconds(m_blinkInterval);
        }
    }
}