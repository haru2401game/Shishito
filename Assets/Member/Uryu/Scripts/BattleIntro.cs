using UnityEngine;
using System.Collections;

public class BattleIntro : MonoBehaviour
{
    [SerializeField] private AudioSource m_audioSource;
    [SerializeField] private AudioClip m_readyClip;
    [SerializeField] private AudioClip m_fightClip;

    [SerializeField] private float m_delayTiming = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(PlayIntroSequence());
    }


    private IEnumerator PlayIntroSequence()
    {
        if (m_audioSource ==null)
        {
            Debug.Log("AudioSourcesÇ™ê›íËÇ≥ÇÍÇƒÇ¢Ç‹ÇπÇÒ");
            yield break;
        }

        if (m_readyClip != null)
        {
            m_audioSource.PlayOneShot(m_readyClip);
        }

        yield return new WaitForSeconds(m_delayTiming);

        if (m_fightClip != null)
        {
            m_audioSource.PlayOneShot(m_fightClip);

        }

        GameTimer timer = GetComponent<GameTimer>();

        if (timer != null)
        {
            //éûä‘åoâﬂÇäJén
            timer.StartTimer();
        }
       
    }
}
