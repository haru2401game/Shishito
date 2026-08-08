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


    [SerializeField]
    private TMP_Text m_playerText;


    [Header("ルーム解散")]
    [SerializeField]
    private GameObject m_roomDisbandedImage;



    [Header("Color")]
    [SerializeField]
    private Color m_normalColor = Color.white;


    [SerializeField]
    private Color m_selectedColor = Color.yellow;



    private bool m_canStart;

    private bool m_isRoomDisbanded;



    private SelectMenu m_currentSelect;



    public void Initialize()
    {
        m_isRoomDisbanded = false;


        m_currentSelect =
            SelectMenu.Exit;


        if (m_roomDisbandedImage != null)
        {
            m_roomDisbandedImage
                .SetActive(false);
        }


        UpdateSelect();
    }



    /// <summary>
    /// プレイヤー人数更新
    /// </summary>
    public void UpdatePlayerCount(
        int count)
    {
        m_playerText.text =
            $"Player {count}/2";
    }



    /// <summary>
    /// 選択移動
    /// </summary>
    public void MoveSelect(
        int value)
    {
        // ルーム解散中は操作しない
        if (m_isRoomDisbanded)
            return;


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



    /// <summary>
    /// 選択表示更新
    /// </summary>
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
            if (m_currentSelect ==
                SelectMenu.Start)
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



    /// <summary>
    /// ゲーム開始可能状態設定
    /// </summary>
    public void SetCanStart(
        bool canStart)
    {
        m_canStart =
            canStart;


        UpdateSelect();
    }



    /// <summary>
    /// ルーム解散表示
    /// </summary>
    public void ShowRoomDisbanded()
    {
        m_isRoomDisbanded = true;


        if (m_roomDisbandedImage != null)
        {
            m_roomDisbandedImage
                .SetActive(true);
        }
    }



    public bool IsRoomDisbanded =>
        m_isRoomDisbanded;



    public SelectMenu CurrentSelect =>
        m_currentSelect;
}