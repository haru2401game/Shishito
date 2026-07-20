using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class BattleIntro : MonoBehaviour
{
    [SerializeField] private AudioSource m_audioSource;
    [SerializeField] private AudioClip m_readyClip;
    [SerializeField] private AudioClip m_fightClip;

    [SerializeField] private Image m_readyUI;
    
    [SerializeField] private Image m_fightUI;

    [SerializeField] private float m_delayTiming = 1.0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (m_readyUI != null) m_readyUI.enabled = false;
        if (m_fightUI != null) m_fightUI.enabled = false;

        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        if (m_audioSource ==null)
        {
            Debug.Log("AudioSourcesが設定されていません");
            yield break;
        }

        if (m_readyUI != null)
        {
            m_readyUI.enabled = true;

        }

        if (m_readyClip != null)
        {
            m_audioSource.PlayOneShot(m_readyClip);
        }

        yield return new WaitForSeconds(m_delayTiming);

        //レディUIを非表示にする
        if (m_readyUI != null){ m_readyUI.enabled = false; }

        //ファイトUIを表示させる
        if (m_fightUI != null) { m_fightUI.enabled = true; }

        //ファイトの音声を流す
        if (m_fightClip != null) { m_audioSource.PlayOneShot(m_fightClip); }

        GameTimer timer = GetComponent<GameTimer>();

        if (timer != null)
        {
            //時間経過を開始
            timer.StartTimer();
        }

        if (m_fightClip != null)
        {
            yield return new WaitForSeconds(1.0f);
            //yield return new WaitForSeconds(m_fightClip.length);
        }
       
            
        

        //非表示にする
        if (m_fightUI != null)
        {
            m_fightUI.enabled = false;
        }
    }
}
