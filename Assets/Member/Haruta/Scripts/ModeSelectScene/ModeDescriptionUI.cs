using TMPro;
using UnityEngine;

/// <summary>
/// モード選択画面の説明文とCPU戦レートの表示。
///
/// ・選択中のモードに合わせて説明文を切り替える
/// ・CPU戦の現在のレートを表示する（AI対戦ボタンの近くに置く想定）
///
/// ModeSelectUI.UpdateMode() から呼ばれる。
/// 文章はInspectorで変更できる（改行は Shift+Enter）。
/// </summary>
public class ModeDescriptionUI : MonoBehaviour
{
    [Header("説明文")]
    [Tooltip("説明文を表示するテキスト")]
    [SerializeField]
    private TMP_Text m_descriptionText;

    [TextArea(2, 4)]
    [SerializeField]
    private string m_localDescription =
        "1台のPCで2人対戦！\n1P：WASD　2P：矢印キー";

    [TextArea(2, 4)]
    [SerializeField]
    private string m_aiDescription =
        "CPUと対戦！\n勝つとレートが上がり、CPUも強くなる";

    [TextArea(2, 4)]
    [SerializeField]
    private string m_backDescription =
        "タイトル画面にもどります";


    [Header("レート表示")]
    [Tooltip("CPU対戦の現在のレートを表示するテキスト。無くても可")]
    [SerializeField]
    private TMP_Text m_ratingText;

    [Tooltip("{0} がレートの数値に置き換わる")]
    [SerializeField]
    private string m_ratingFormat = "現在のレート {0}";


    private void Start()
    {
        UpdateRating();
    }


    /// <summary>
    /// 選択中のモードに合わせて説明文を切り替える
    /// </summary>
    public void UpdateMode(ModeSelectSceneManager.SelectMode mode)
    {
        if (m_descriptionText == null)
            return;

        switch (mode)
        {
            case ModeSelectSceneManager.SelectMode.Local:
                m_descriptionText.text = m_localDescription;
                break;

            case ModeSelectSceneManager.SelectMode.AI:
                m_descriptionText.text = m_aiDescription;
                break;

            case ModeSelectSceneManager.SelectMode.BackToTitle:
                m_descriptionText.text = m_backDescription;
                break;
        }
    }


    /// <summary>
    /// CPU戦の現在のレートを表示する
    /// </summary>
    public void UpdateRating()
    {
        if (m_ratingText == null)
            return;

        m_ratingText.text =
            string.Format(m_ratingFormat, AIRatingManager.Rating);
    }
}
