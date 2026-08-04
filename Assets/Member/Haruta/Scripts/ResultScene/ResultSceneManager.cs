using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using unityroom.Api;
using TMPro;

public class ResultSceneManager : SceneManagerBase
{
    private const string RatingKey = "Rating";

    private const int DefaultRating = 1500;
    private const int CPURating = 1500;

    private const float RatingK = 32.0f;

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

    [Header("レート表示")]
    [SerializeField]
    private GameObject m_ratingPanel;

    [SerializeField]
    private TMP_Text m_ratingText;

    [SerializeField]
    private TMP_Text m_ratingChangeText;

    private int m_currentBeforeRating;
    private int m_currentAfterRating;

    [SerializeField]
    private float m_ratingSlideTime = 0.4f;

    private const float RatingStartX = -1920f;
    private const float RatingEndX = -510f;


    [SerializeField]
    private float m_ratingAnimTime = 1.0f;

    private bool m_isChangingScene = false;



    protected override void Start()
    {
        Time.timeScale = 1.0f;

        base.Start();

        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }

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

        // レート更新
        int beforeRating =
            PlayerPrefs.GetInt(
                RatingKey,
                DefaultRating);


        int afterRating =
            UpdateRating();


        m_currentBeforeRating = beforeRating;
        m_currentAfterRating = afterRating;


if (GameDataManager.Instance.CurrentGameMode == GameMode.VSCPU)
{
    m_ratingPanel.SetActive(true);

    // 初期表示だけ設定
    m_ratingText.text = beforeRating.ToString();
    m_ratingChangeText.text = "";
}
else
{
    m_ratingPanel.SetActive(false);
}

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


        // レート表示
        if (GameDataManager.Instance.CurrentGameMode == GameMode.VSCPU)
        {
            yield return new WaitForSeconds(0.5f);

            yield return StartCoroutine(SlideInRatingPanel());

            yield return StartCoroutine(
                RatingAnimation(
                    m_currentBeforeRating,
                    m_currentAfterRating));
        }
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

    /// <summary>
    /// AI対戦時のレート更新
    /// </summary>
    /// <summary>
    /// AI対戦時のレート更新
    /// </summary>
    private int UpdateRating()
    {
        if (GameDataManager.Instance.CurrentGameMode != GameMode.VSCPU)
            return PlayerPrefs.GetInt(
                RatingKey,
                DefaultRating);


        int playerRating =
            PlayerPrefs.GetInt(
                RatingKey,
                DefaultRating);


        int cpuRating = CPURating;


        // 勝敗
        float result;

        if (GameDataManager.Instance.WinnerPlayer == 0)
        {
            // 勝利
            result = 1.0f;
        }
        else
        {
            // 敗北
            result = 0.0f;
        }


        // 期待勝率
        float expected =
            1.0f /
            (
                1.0f +
                Mathf.Pow(
                    10,
                    (cpuRating - playerRating) / 400.0f)
            );


        // レート変動
        int change =
            Mathf.RoundToInt(
                RatingK *
                (result - expected));


        playerRating += change;


        // 下限
        playerRating =
            Mathf.Max(
                0,
                playerRating);


        PlayerPrefs.SetInt(
            RatingKey,
            playerRating);


        PlayerPrefs.Save();

        // Unityroomランキング送信
        SendRatingScore(playerRating);

        Debug.Log(
    $"レート変動:{change} 現在レート:{playerRating}");

        return playerRating;
    }

    private IEnumerator RatingAnimation(
    int before,
    int after)
    {
        float timer = 0;


        m_ratingChangeText.text =
            after - before >= 0 ?
            $"+{after - before}" :
            $"{after - before}";


        while (timer < m_ratingAnimTime)
        {
            timer += Time.deltaTime;


            float t =
                timer / m_ratingAnimTime;


            int value =
                Mathf.RoundToInt(
                    Mathf.Lerp(
                        before,
                        after,
                        t));


            m_ratingText.text =
                value.ToString();


            yield return null;
        }


        m_ratingText.text =
            after.ToString();
    }

    private IEnumerator SlideInRatingPanel()
    {
        RectTransform rect =
            m_ratingPanel.GetComponent<RectTransform>();

        Vector2 endPos =
            rect.anchoredPosition;

        Vector2 startPos =
            new Vector2(
                RatingStartX,
                endPos.y);

        endPos.x = RatingEndX;

        rect.anchoredPosition =
            startPos;

        float timer = 0f;

        while (timer < m_ratingSlideTime)
        {
            timer += Time.deltaTime;

            float t =
                timer / m_ratingSlideTime;

            // EaseOutCubic
            t = 1f - Mathf.Pow(1f - t, 3f);

            rect.anchoredPosition =
                Vector2.Lerp(
                    startPos,
                    endPos,
                    t);

            yield return null;
        }

        rect.anchoredPosition =
            endPos;
    }

    /// <summary>
    /// Unityroomランキングへレート送信
    /// </summary>
    private void SendRatingScore(int rating)
    {
        // Unityroomで作成したランキングID
        const int RatingScoreId = 2;


        UnityroomApiClient.Instance.SendScore(
            RatingScoreId,
            rating,
            ScoreboardWriteMode.HighScoreDesc
        );
    }

    public static int GetRating()
    {
        return PlayerPrefs.GetInt(
            "Rating",
            1500);
    }
}