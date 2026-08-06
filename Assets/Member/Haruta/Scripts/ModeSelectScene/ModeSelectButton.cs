using UnityEngine;
using UnityEngine.EventSystems;

public class ModeSelectButton :
    MonoBehaviour,
    IPointerClickHandler
{
    [SerializeField]
    private ModeSelectSceneManager.SelectMode m_mode;

    public void OnPointerClick(
        PointerEventData eventData)
    {
        if (!Application.isMobilePlatform)
            return;

        ModeSelectSceneManager.Instance.ChangeMode(m_mode);
        ModeSelectSceneManager.Instance.ConfirmMode();
    }
}