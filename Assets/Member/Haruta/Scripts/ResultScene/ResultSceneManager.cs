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

    // シーン遷移中か
    private bool m_isChangingScene = false;

    protected override void Start()
    {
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