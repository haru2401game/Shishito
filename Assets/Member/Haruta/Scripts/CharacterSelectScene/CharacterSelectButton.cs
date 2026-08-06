using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class CharacterSelectButton :
    MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerClickHandler
{
    [SerializeField]
    private CharacterSelectSceneManager.MobileInput
        m_input;

    private Image m_image;

    [SerializeField]
    private Color m_normalColor = Color.white;

    [SerializeField]
    private Color m_pressedColor = Color.black;

    private void Awake()
    {
        m_image = GetComponent<Image>();
        m_image.color = m_normalColor;
    }

    public void OnPointerDown(
        PointerEventData eventData)
    {
        m_image.color = m_pressedColor;
    }

    public void OnPointerUp(
        PointerEventData eventData)
    {
        m_image.color = m_normalColor;
    }

    public void OnPointerClick(
        PointerEventData eventData)
    {
        if (!Application.isMobilePlatform)
            return;

        CharacterSelectSceneManager.Instance
            .OnMobileInput(m_input);
    }
}