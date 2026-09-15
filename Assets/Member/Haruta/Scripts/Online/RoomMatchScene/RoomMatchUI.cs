using TMPro;
using UnityEngine;
using System.Collections.Generic;
using Fusion;
using UnityEngine.UI;


public class RoomMatchUI : MonoBehaviour
{
    [Header("固定選択UI")]
    [SerializeField]
    private Image m_backImage;


    [SerializeField]
    private Image m_createImage;



    [Header("公開ルーム一覧")]
    [SerializeField]
    private Transform m_roomListRoot;


    [SerializeField]
    private RoomItemUI m_roomItemPrefab;


    [SerializeField]
    private ScrollRect m_scrollRect;



    [Header("選択色")]
    [SerializeField]
    private Color m_normalColor = Color.white;


    [SerializeField]
    private Color m_selectedColor = Color.yellow;



    private List<RoomItemUI> m_items =
        new List<RoomItemUI>();


    private enum SelectArea
    {
        Back,
        Create,
        Room
    }


    private SelectArea m_area;


    private int m_roomIndex;



    public int RoomCount =>
        m_items.Count;



    public void Initialize()
    {
        m_area =
            SelectArea.Create;


        m_roomIndex = 0;


        UpdateSelect();
    }



    /// <summary>
    /// 選択更新
    /// </summary>
    private void UpdateSelect()
    {
        // 固定UI
        m_backImage.color =
            m_area == SelectArea.Back
            ? m_selectedColor
            : m_normalColor;


        m_createImage.color =
            m_area == SelectArea.Create
            ? m_selectedColor
            : m_normalColor;



        UpdateRoomSelect();
    }



    /// <summary>
    /// 入力移動
    /// </summary>
    public void MoveSelect(int value)
    {
        // 下
        if (value > 0)
        {
            if (m_area != SelectArea.Room)
            {
                if (m_items.Count > 0)
                {
                    m_area = SelectArea.Room;
                    m_roomIndex = 0;
                }
            }
            else
            {
                m_roomIndex++;

                if (m_roomIndex >= m_items.Count)
                    m_roomIndex = 0;
            }
        }


        // 上
        else
        {
            if (m_area == SelectArea.Room)
            {
                if (m_roomIndex == 0)
                {
                    m_area = SelectArea.Create;
                }
                else
                {
                    m_roomIndex--;
                }
            }
        }


        UpdateSelect();
    }



    /// <summary>
    /// Aキー
    /// </summary>
    public void SelectBack()
    {
        m_area =
            SelectArea.Back;

        UpdateSelect();
    }



    /// <summary>
    /// Dキー
    /// </summary>
    public void SelectCreate()
    {
        m_area =
            SelectArea.Create;

        UpdateSelect();
    }



    /// <summary>
    /// 決定
    /// </summary>
    public void Confirm()
    {
        Debug.Log(
            $"決定 : {m_area}");

        switch (m_area)
        {
            case SelectArea.Back:

                RoomMatchSceneManager.Instance
                    .Back();

                break;


            case SelectArea.Create:

                RoomMatchSceneManager.Instance
                    .OpenCreatePanel();

                break;


            case SelectArea.Room:

                Debug.Log(
                    $"選択ルーム番号 : {m_roomIndex}");

                Debug.Log(
                    $"ルーム数 : {m_items.Count}");


                if (m_roomIndex < 0 ||
                   m_roomIndex >= m_items.Count)
                    return;


                Debug.Log(
                    $"参加ルーム : {m_items[m_roomIndex].RoomName}");


                RoomMatchSceneManager.Instance
                    .JoinRoom(
                        m_items[m_roomIndex]
                        .RoomName);

                break;
        }
    }



    private void OnEnable()
    {
        PhotonManager.Instance
            .OnRoomListUpdated += UpdateRoomList;
    }



    private void OnDisable()
    {
        if (PhotonManager.Instance == null)
            return;


        PhotonManager.Instance
            .OnRoomListUpdated -= UpdateRoomList;
    }



    /// <summary>
    /// ルーム一覧更新
    /// </summary>
    private void UpdateRoomList(
        List<SessionInfo> rooms)
    {
        foreach (var item in m_items)
        {
            Destroy(item.gameObject);
        }


        m_items.Clear();



        foreach (var room in rooms)
        {
            RoomItemUI item =
                Instantiate(
                    m_roomItemPrefab,
                    m_roomListRoot);


            item.Initialize(room);


            m_items.Add(item);
        }



        if (m_roomIndex >= m_items.Count)
        {
            m_roomIndex =
                Mathf.Max(
                    0,
                    m_items.Count - 1);
        }


        if (m_items.Count > 0 &&
    m_area == SelectArea.Room)
        {
            m_roomIndex = 0;
        }
    }



    /// <summary>
    /// ルーム選択色更新
    /// </summary>
    private void UpdateRoomSelect()
    {
        for (int i = 0;
            i < m_items.Count;
            i++)
        {
            m_items[i]
                .SetSelect(
                    m_area == SelectArea.Room &&
                    i == m_roomIndex);
        }


        ScrollToSelected();
    }



    private void ScrollToSelected()
    {
        if (m_area != SelectArea.Room)
            return;


        if (m_items.Count <= 1)
            return;



        float value =
            1f -
            (float)m_roomIndex /
            (m_items.Count - 1);



        m_scrollRect
            .verticalNormalizedPosition =
            value;
    }
}