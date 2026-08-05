using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class MobileButton :
    MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler
{
    [SerializeField]
    private MobileInputManager.InputType m_input;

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
        MobileInputManager.Instance
            .SetInput(m_input, true);

        m_image.color = m_pressedColor;
    }

    public void OnPointerUp(
        PointerEventData eventData)
    {
        MobileInputManager.Instance
            .SetInput(m_input, false);

        m_image.color = m_normalColor;
    }
}