using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ResultSceneManager : SceneManagerBase
{
    [Header("キャラ表示用Image")]
    [SerializeField] private Image m_winnerImage;
    [SerializeField] private Image m_loserImage;

    [Header("WIN表示")]
    [SerializeField] private Image m_winImage;

    [SerializeField] private Sprite m_player1WinSprite;
    [SerializeField] private Sprite m_player2WinSprite;

    [Header("アニメ速度")]
    [SerializeField] private float m_frameTime = 0.1f;

    [Header("ボイス")]
    [SerializeField]
    private AudioSource m_audioSource;

    // シーン遷移中か
    private bool m_isChangingScene = false;

    protected override void Start()
    {
        Time.timeScale = 1.0f;

        base.Start();

        FadeManager.Instance.FadeIn();

        // WIN表示
        if (GameDataManager.Instance.WinnerPlayer == 0)
        {
            m_winImage.sprite = m_player1WinSprite;
        }
        else
        {
            m_winImage.sprite = m_player2WinSprite;
        }

        CharacterData winner = GameDataManager.Instance.WinnerCharacter;
        CharacterData loser = GameDataManager.Instance.LoserCharacter;

        StartCoroutine(PlayResultVoices(winner, loser));

        StartCoroutine(PlayAnimation(
            m_winnerImage,
            winner.WinAnimation1,
            winner.WinAnimation2));

        StartCoroutine(PlayAnimation(
            m_loserImage,
            loser.LoseAnimation1,
            loser.LoseAnimation2));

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
                SceneChangeManager.Instance.ChangeScene("CharacterSelectScene");
            });
        }
    }

    private IEnumerator PlayResultVoices(
    CharacterData winner,
    CharacterData loser)
    {
        if (m_audioSource == null)
            yield break;

        // 少し待ってから勝利ボイス
        yield return new WaitForSeconds(0.5f);

        AudioClip winClip = GetRandomVoice(winner.WinVoices);

        if (winClip != null)
        {
            m_audioSource.PlayOneShot(winClip);
            yield return new WaitForSeconds(winClip.length);
        }

        // 少し間を空ける
        yield return new WaitForSeconds(0.2f);

        AudioClip loseClip = GetRandomVoice(loser.LoseVoices);

        if (loseClip != null)
        {
            m_audioSource.PlayOneShot(loseClip);
        }
    }

    private AudioClip GetRandomVoice(AudioClip[] voices)
    {
        if (voices == null || voices.Length == 0)
            return null;

        return voices[Random.Range(0, voices.Length)];
    }

    /// <summary>
    /// アニメーション1→2をループ
    /// </summary>
    private IEnumerator PlayAnimation(
        Image image,
        Sprite[] firstAnimation,
        Sprite[] loopAnimation)
    {
        // 最初のアニメーション
        foreach (Sprite sprite in firstAnimation)
        {
            image.sprite = sprite;
            yield return new WaitForSeconds(m_frameTime);
        }

        // ループアニメーション
        while (true)
        {
            foreach (Sprite sprite in loopAnimation)
            {
                image.sprite = sprite;
                yield return new WaitForSeconds(m_frameTime);
            }
        }
    }
}