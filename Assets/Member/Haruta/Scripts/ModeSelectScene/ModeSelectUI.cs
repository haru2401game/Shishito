using UnityEngine;
using UnityEngine.UI;

public class ModeSelectUI : MonoBehaviour
{
    [Header("ボタン")]
    [SerializeField]
    private RectTransform m_localButton;

    [SerializeField]
    private RectTransform m_onlineButton;

    [SerializeField]
    private RectTransform m_aiButton;

    [Header("サイズ")]
    [SerializeField]
    private float m_normalScale = 1.0f;

    [SerializeField]
    private float m_selectScale = 1.2f;

    public void UpdateMode(
        ModeSelectSceneManager.SelectMode mode)
    {
        SetScale(
            m_localButton,
            mode == ModeSelectSceneManager.SelectMode.Local);

        SetScale(
            m_onlineButton,
            mode == ModeSelectSceneManager.SelectMode.Online);

        SetScale(
            m_aiButton,
            mode == ModeSelectSceneManager.SelectMode.AI);
    }

    private void SetScale(
        RectTransform target,
        bool selected)
    {
        target.localScale =
            Vector3.one *
            (selected ? m_selectScale : m_normalScale);
    }
}