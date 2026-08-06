using UnityEngine;

public class OnlineMenuUI : MonoBehaviour
{
    [Header("オンラインモードUI")]
    [SerializeField]
    private RectTransform m_roomMatchUI;

    [SerializeField]
    private RectTransform m_rankMatchUI;


    [Header("拡大設定")]
    [SerializeField]
    private float m_selectedScale = 1.2f;

    [SerializeField]
    private float m_normalScale = 1.0f;



    public void UpdateMode(
        OnlineMenuSceneManager.OnlineMode mode)
    {
        m_roomMatchUI.localScale =
            mode == OnlineMenuSceneManager.OnlineMode.RoomMatch
            ? Vector3.one * m_selectedScale
            : Vector3.one * m_normalScale;


        m_rankMatchUI.localScale =
            mode == OnlineMenuSceneManager.OnlineMode.RankMatch
            ? Vector3.one * m_selectedScale
            : Vector3.one * m_normalScale;
    }
}