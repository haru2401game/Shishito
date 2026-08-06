using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class RoomWaitingUI : MonoBehaviour
{
    public enum SelectMenu
    {
        Exit,
        Start
    }


    [Header("UI")]
    [SerializeField]
    private Image m_exitImage;

    [SerializeField]
    private Image m_startImage;
    private bool m_canStart;

    [SerializeField]
    private TMP_Text m_playerText;



    [Header("Color")]
    [SerializeField]
    private Color m_normalColor = Color.white;

    [SerializeField]
    private Color m_selectedColor = Color.yellow;



    private SelectMenu m_currentSelect;



    public void Initialize()
    {
        m_currentSelect =
            SelectMenu.Exit;


        UpdateSelect();
    }



    public void UpdatePlayerCount(
        int count)
    {
        m_playerText.text =
            $"Player {count}/2";
    }



    public void MoveSelect(
        int value)
    {
        int index =
            (int)m_currentSelect;


        index += value;


        if (index < 0)
            index = 1;


        if (index > 1)
            index = 0;


        m_currentSelect =
            (SelectMenu)index;


        UpdateSelect();
    }



    private void UpdateSelect()
    {
        m_exitImage.color =
            m_currentSelect == SelectMenu.Exit
            ? m_selectedColor
            : m_normalColor;


        if (!m_canStart)
        {
            m_startImage.color =
                Color.gray;


            // 開始不可なら退出固定
            if (m_currentSelect == SelectMenu.Start)
            {
                m_currentSelect =
                    SelectMenu.Exit;
            }
        }
        else
        {
            m_startImage.color =
                m_currentSelect == SelectMenu.Start
                ? m_selectedColor
                : m_normalColor;
        }
    }

    public void SetCanStart(bool canStart)
    {
        m_canStart = canStart;

        UpdateSelect();
    }

    public SelectMenu CurrentSelect =>
        m_currentSelect;
}