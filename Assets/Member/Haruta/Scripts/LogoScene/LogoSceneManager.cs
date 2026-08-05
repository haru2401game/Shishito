using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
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
    private float m_frameTime = 0.1f;

    [Header("スキップ表示")]
    [SerializeField]
    private TMP_Text m_skipText;


    private bool m_isChangingScene = false;



    protected override void Start()
    {
        base.Start();

        if (Cursor.visible != false)
        {
            Cursor.visible = false;
        }

        UpdateSkipText();

        FadeManager.Instance.FadeIn();

        StartCoroutine(
            PlayLogoSequence());
    }



    private void Update()
    {
        if (m_isChangingScene)
            return;


        if (IsMobile())
        {
            if (IsTouch())
            {
                ChangeTitleScene();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ChangeTitleScene();
            }
        }
    }

    private void UpdateSkipText()
    {
        if (m_skipText == null)
            return;


        if (IsMobile())
        {
            m_skipText.text =
                "画面タップでスキップ";
        }
        else
        {
            m_skipText.text =
                "Spaceキーでスキップ";
        }
    }

    private IEnumerator PlayLogoSequence()
    {
        // 開始前待機
        yield return new WaitForSeconds(
            m_beforeWait);



        // アニメーション再生
        foreach (Sprite sprite in m_animationSprites)
        {
            if (m_isChangingScene)
                yield break;


            m_logoImage.sprite = sprite;


            yield return new WaitForSeconds(
                m_frameTime);
        }



        // アニメ終了後タイトルへ
        ChangeTitleScene();
    }



    private void ChangeTitleScene()
    {
        if (m_isChangingScene)
            return;


        m_isChangingScene = true;


        FadeManager.Instance.FadeOut(() =>
        {
            SceneChangeManager.Instance
                .ChangeScene("TitleScene");
        });
    }
}