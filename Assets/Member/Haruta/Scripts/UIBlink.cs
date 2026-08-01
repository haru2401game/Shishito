using UnityEngine;

public class UIBlink : MonoBehaviour
{
    [Header("設定")]
    [SerializeField]
    private float m_blinkSpeed = 2.0f;


    [SerializeField]
    private float m_minAlpha = 0.2f;


    [SerializeField]
    private float m_maxAlpha = 1.0f;


    private CanvasGroup m_canvasGroup;


    private void Awake()
    {
        m_canvasGroup =
            GetComponent<CanvasGroup>();


        if (m_canvasGroup == null)
        {
            m_canvasGroup =
                gameObject.AddComponent<CanvasGroup>();
        }
    }



    private void Update()
    {
        float alpha =
            Mathf.Lerp(
                m_minAlpha,
                m_maxAlpha,
                (Mathf.Sin(
                    Time.time * m_blinkSpeed)
                    + 1.0f)
                    * 0.5f);


        m_canvasGroup.alpha =
            alpha;
    }
}