using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LogoSceneManager : SceneManagerBase
{
    [Header("ロゴ画像")]
    [SerializeField]
    private Image m_logoImage;

    [Header("アニメーション")]
    [SerializeField]
    private Sprite[] m_animationSprites;

    [Header("設定")]
    [SerializeField]
    private float m_beforeWait = 1.0f;

    [SerializeField]
    private float m_afterWait = 1.0f;

    [SerializeField]
    private float m_frameTime = 0.1f;

    protected override void Start()
    {
        base.Start();

        FadeManager.Instance.FadeIn();

        StartCoroutine(PlayLogoSequence());
    }

    private IEnumerator PlayLogoSequence()
    {
        // 開始前待機
        yield return new WaitForSeconds(m_beforeWait);

        // アニメーション再生
        foreach (Sprite sprite in m_animationSprites)
        {
            m_logoImage.sprite = sprite;
            yield return new WaitForSeconds(m_frameTime);
        }

        // 終了後待機
        //yield return new WaitForSeconds(m_afterWait);

        // タイトルへ
        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance.ChangeScene("TitleScene");
        });
    }
}