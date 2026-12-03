using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// マウスカーソル（スマホではタッチ）が乗ったことを通知する。
/// TitleMenuController / TitleSettingsPanel が実行時に自動で追加するので、手動で付ける必要はない。
/// </summary>
public class TitleMenuPointerRelay :
    MonoBehaviour,
    IPointerEnterHandler
{
    private Action m_onPointerEnter;


    public void Initialize(Action onPointerEnter)
    {
        m_onPointerEnter = onPointerEnter;
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        m_onPointerEnter?.Invoke();
    }
}
