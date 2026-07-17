using UnityEngine;
using UnityEngine.UI;

public class FadeImage : MonoBehaviour
{
    private Image m_image;


    private void Awake()
    {
        m_image = GetComponent<Image>();
    }


    public void FadeIn()
    {
        // 黒 → 透明
    }


    public void FadeOut()
    {
        // 透明 → 黒
    }
}