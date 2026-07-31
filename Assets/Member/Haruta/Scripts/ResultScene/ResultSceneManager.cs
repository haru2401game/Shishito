using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ResultSceneManager : SceneManagerBase
{
    [Header("キャラ表示用Image")]
    [SerializeField]
    private Image m_winnerImage;

    [SerializeField]
    private Image m_loserImage;


    [Header("WIN表示")]
    [SerializeField]
    private Image m_winImage;

    [SerializeField]
    private Sprite m_player1WinSprite;

    [SerializeField]
    private Sprite m_player2WinSprite;


    [Header("登場演出")]
    [SerializeField]
    private float m_winPopTime = 0.2f;


    [Header("アニメ速度")]
    [SerializeField]
    private float m_frameTime = 0.1f;


    [Header("ボイス")]
    [SerializeField]
    private AudioSource m_audioSource;


    private bool m_isChangingScene = false;



    protected override void Start()
    {
        Time.timeScale = 1.0f;

        base.Start();

        FadeManager.Instance.FadeIn();

        m_winImage.gameObject.SetActive(false);

        CharacterData winner =
            GameDataManager.Instance.WinnerCharacter;

        CharacterData loser =
            GameDataManager.Instance.LoserCharacter;

        if (winner == null)
        {
            Debug.LogError("WinnerCharacter が nullです");
            return;
        }

        if (loser == null)
        {
            Debug.LogError("LoserCharacter が nullです");
            return;
        }

        // WIN画像設定
        if (GameDataManager.Instance.WinnerPlayer == 0)
        {
            m_winImage.sprite =
                m_player1WinSprite;
        }
        else
        {
            m_winImage.sprite =
                m_player2WinSprite;
        }

        // 初期状態
        m_winnerImage.gameObject.SetActive(false);
        m_loserImage.gameObject.SetActive(false);


        m_winnerImage.rectTransform.localScale = Vector3.one;
        m_loserImage.rectTransform.localScale = Vector3.one;

        m_winImage.rectTransform.localScale =
            Vector3.zero;

        StartCoroutine(
            ResultSequence(
                winner,
                loser));
    }



    private void Update()
    {
        if (m_isChangingScene)
            return;


        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            m_isChangingScene = true;


            FadeManager.Instance.FadeOut(() =>
            {
                SceneChangeManager.Instance.ChangeScene(
                    "CharacterSelectScene");
            });
        }
    }



    /// <summary>
    /// リザルト演出
    /// </summary>
    /// <summary>
    /// リザルト演出
    /// </summary>
    private IEnumerator ResultSequence(
        CharacterData winner,
        CharacterData loser)
    {
        // =========================
        // 勝者表示
        // =========================

        m_winnerImage.gameObject.SetActive(true);

        if (winner.WinAnimation1 != null &&
            winner.WinAnimation1.Length > 0)
        {
            m_winnerImage.sprite =
                winner.WinAnimation1[0];
        }

        // 即アニメーション開始
        StartCoroutine(
            PlayAnimation(
                m_winnerImage,
                winner.WinAnimation1,
                winner.WinAnimation2));



        yield return new WaitForSeconds(0.2f);



        // =========================
        // WIN表示
        // =========================

        m_winImage.gameObject.SetActive(true);

        yield return StartCoroutine(
            WinPopAnimation());



        yield return new WaitForSeconds(0.3f);



        // =========================
        // 敗者表示
        // =========================

        m_loserImage.gameObject.SetActive(true);

        if (loser.LoseAnimation1 != null &&
            loser.LoseAnimation1.Length > 0)
        {
            m_loserImage.sprite =
                loser.LoseAnimation1[0];
        }

        StartCoroutine(
            PlayAnimation(
                m_loserImage,
                loser.LoseAnimation1,
                loser.LoseAnimation2));



        // ボイス
        StartCoroutine(
            PlayResultVoices(
                winner,
                loser));
    }

    private IEnumerator WinPopAnimation()
    {
        float timer = 0f;


        Vector3 start =
            Vector3.one * 2.0f;


        Vector3 end =
            Vector3.one;



        m_winImage.rectTransform.localScale =
            start;



        while (timer < m_winPopTime)
        {
            timer += Time.deltaTime;


            float t =
                timer / m_winPopTime;



            m_winImage.rectTransform.localScale =
                Vector3.Lerp(
                    start,
                    end,
                    t);



            yield return null;
        }



        m_winImage.rectTransform.localScale =
            end;



        if (CameraEffect.Instance != null)
        {
            CameraEffect.Instance.Shake(
                0.5f,
                0.15f);
        }
    }



    /// <summary>
    /// 勝敗ボイス
    /// </summary>
    private IEnumerator PlayResultVoices(
        CharacterData winner,
        CharacterData loser)
    {
        if (m_audioSource == null)
            yield break;



        yield return new WaitForSeconds(0.5f);



        AudioClip winClip =
            GetRandomVoice(
                winner.WinVoices);



        if (winClip != null)
        {
            m_audioSource.PlayOneShot(winClip);


            yield return new WaitForSeconds(
                winClip.length);
        }



        yield return new WaitForSeconds(0.2f);



        AudioClip loseClip =
            GetRandomVoice(
                loser.LoseVoices);



        if (loseClip != null)
        {
            m_audioSource.PlayOneShot(
                loseClip);
        }
    }



    private AudioClip GetRandomVoice(
        AudioClip[] voices)
    {
        if (voices == null ||
            voices.Length == 0)
            return null;


        return voices[
            Random.Range(
                0,
                voices.Length)];
    }



    /// <summary>
    /// 1→2→ループアニメーション
    /// </summary>
    private IEnumerator PlayAnimation(
        Image image,
        Sprite[] firstAnimation,
        Sprite[] loopAnimation)
    {
        if (image == null)
            yield break;



        // 登場時に1枚目を使っているため2枚目から
        if (firstAnimation != null &&
            firstAnimation.Length > 1)
        {
            for (int i = 1;
                 i < firstAnimation.Length;
                 i++)
            {
                image.sprite =
                    firstAnimation[i];


                yield return new WaitForSeconds(
                    m_frameTime);
            }
        }



        if (loopAnimation == null ||
            loopAnimation.Length == 0)
            yield break;



        while (true)
        {
            foreach (Sprite sprite in loopAnimation)
            {
                if (sprite != null)
                {
                    image.sprite =
                        sprite;
                }


                yield return new WaitForSeconds(
                    m_frameTime);
            }
        }
    }
}