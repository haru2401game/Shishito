using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// モード選択のボタン（マウス・タッチ用）。
///
/// ・PC     ：カーソルが重なったら選択、左クリックで決定
/// ・スマホ ：タップでそのモードに決定
/// </summary>
public class ModeSelectButton :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerClickHandler
{
    [SerializeField]
    private ModeSelectSceneManager.SelectMode m_mode;


    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (IsMobileDevice())
            return;

        ModeSelectSceneManager.Instance.SelectModeByPointer(m_mode);
    }


    public void OnPointerClick(
        PointerEventData eventData)
    {
        if (IsMobileDevice())
        {
            ModeSelectSceneManager.Instance.ChangeMode(m_mode);
            ModeSelectSceneManager.Instance.ConfirmMode();
            return;
        }

        // 右クリック・中クリックでは決定しない
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        ModeSelectSceneManager.Instance.ConfirmModeByPointer(m_mode);
    }


    private static bool IsMobileDevice()
    {
        return Application.isMobilePlatform ||
               SceneManagerBase.IsMobile();
    }
}
