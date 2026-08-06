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



    private List<Image> m_selectImages =
        new List<Image>();


    private List<RoomItemUI> m_items =
        new List<RoomItemUI>();


    private int m_selectIndex;



    public int RoomCount =>
        m_items.Count;



    public void Initialize()
    {
        m_selectImages.Clear();


        // 0番 戻る
        m_selectImages.Add(
            m_backImage);


        // 1番 作成
        m_selectImages.Add(
            m_createImage);


        m_selectIndex = 1;


        UpdateSelect();
    }



    /// <summary>
    /// 選択表示更新
    /// </summary>
    private void UpdateSelect()
    {
        for (int i = 0;
            i < m_selectImages.Count;
            i++)
        {
            m_selectImages[i].color =
                i == m_selectIndex
                ? m_selectedColor
                : m_normalColor;
        }


        UpdateRoomSelect();
    }



    /// <summary>
    /// ルーム一覧更新
    /// </summary>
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



    private void UpdateRoomList(
        List<SessionInfo> rooms)
    {
        foreach (var item in m_items)
        {
            m_selectImages.Remove(
                item.Image);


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


            // 選択対象に追加
            m_selectImages.Add(
                item.Image);
        }



        if (m_selectIndex >= m_selectImages.Count)
        {
            m_selectIndex =
                m_selectImages.Count - 1;
        }


        UpdateSelect();
    }



    /// <summary>
    /// W/S選択移動
    /// </summary>
    public void MoveSelect(int value)
    {
        if (m_selectImages.Count == 0)
            return;


        m_selectIndex += value;


        if (m_selectIndex < 0)
        {
            m_selectIndex =
                m_selectImages.Count - 1;
        }


        if (m_selectIndex >= m_selectImages.Count)
        {
            m_selectIndex = 0;
        }


        UpdateSelect();
    }



    /// <summary>
    /// 決定
    /// </summary>
    public void Confirm()
    {
        // 戻る
        if (m_selectIndex == 0)
        {
            RoomMatchSceneManager.Instance
                .Back();

            return;
        }



        // 作成
        if (m_selectIndex == 1)
        {
            RoomMatchSceneManager.Instance
                .OpenCreatePanel();

            return;
        }



        // ルーム参加
        int roomIndex =
            m_selectIndex - 2;


        if (roomIndex < 0 ||
           roomIndex >= m_items.Count)
            return;



        RoomMatchSceneManager.Instance
            .JoinRoom(
                m_items[roomIndex]
                .RoomName);
    }



    /// <summary>
    /// RoomItem選択表示
    /// </summary>
    private void UpdateRoomSelect()
    {
        for (int i = 0;
            i < m_items.Count;
            i++)
        {
            int index =
                i + 2;


            m_items[i]
                .SetSelect(
                    index == m_selectIndex);
        }


        ScrollToSelected();
    }



    private void ScrollToSelected()
    {
        int roomIndex =
            m_selectIndex - 2;


        if (roomIndex < 0)
            return;


        if (m_items.Count <= 1)
            return;



        float value =
            1f -
            (float)roomIndex /
            (m_items.Count - 1);



        m_scrollRect
            .verticalNormalizedPosition =
            value;
    }
}