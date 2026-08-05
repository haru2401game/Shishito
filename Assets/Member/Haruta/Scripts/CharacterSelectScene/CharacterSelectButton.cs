using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterSelectButton :
    MonoBehaviour,
    IPointerClickHandler
{
    [SerializeField]
    private CharacterSelectSceneManager.MobileInput
        m_input;

    public void OnPointerClick(
        PointerEventData eventData)
    {
        if (!Application.isMobilePlatform)
            return;

        CharacterSelectSceneManager.Instance
            .OnMobileInput(m_input);
    }
}