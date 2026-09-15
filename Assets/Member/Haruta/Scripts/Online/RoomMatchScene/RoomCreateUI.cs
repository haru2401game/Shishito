using System.Collections;
using TMPro;
using UnityEngine;

public class RoomCreateUI : MonoBehaviour
{
    public enum SelectArea
    {
        Back,
        Input,
        Create
    }


    [Header("UI")]
    [SerializeField]
    private TMP_InputField m_roomNameInput;


    [SerializeField]
    private RectTransform[] m_selectImages;


    [Header("選択カラー")]
    [SerializeField]
    private Color m_normalColor = Color.white;

    [SerializeField]
    private Color m_selectedColor = Color.yellow;



    [Header("アニメーション")]
    private RectTransform m_panel;


    [SerializeField]
    private float m_slideTime = 0.4f;


    private Vector2 m_hidePosition =
        new Vector2(0, 1080);

    private Vector2 m_showPosition =
        Vector2.zero;


    private Coroutine m_animation;


    private SelectArea m_currentSelect;



    public void Initialize()
    {
        m_panel =
            GetComponent<RectTransform>();


        m_panel.anchoredPosition =
            m_hidePosition;


        gameObject.SetActive(false);


        m_currentSelect =
            SelectArea.Input;


        UpdateSelect();
    }



    public void Show()
    {
        gameObject.SetActive(true);

        m_roomNameInput.text = "";


        m_roomNameInput.interactable = true;


        m_currentSelect =
            SelectArea.Input;


        UpdateSelect();


        StartSlide(
            m_showPosition);
    }



    public void Hide()
    {
        StartSlide(
            m_hidePosition,
            true);
    }



    public void MoveSelect(int value)
    {
        int index =
            (int)m_currentSelect;


        index += value;


        if (index < 0)
            index = 2;

        if (index > 2)
            index = 0;


        m_currentSelect =
            (SelectArea)index;


        UpdateSelect();
    }



    public void Confirm()
    {
        switch (m_currentSelect)
        {
            case SelectArea.Back:

                RoomMatchSceneManager.Instance
                    .CloseCreatePanel();

                break;


            case SelectArea.Input:

                m_roomNameInput.Select();

                m_roomNameInput.ActivateInputField();

                break;


            case SelectArea.Create:

                Debug.Log(
                    $"作成ボタン押下 : {GetRoomName()}");


                RoomMatchSceneManager.Instance
                    .CreateRoom(
                        GetRoomName());

                break;
        }
    }



    private void UpdateSelect()
    {
        for (int i = 0;
            i < m_selectImages.Length;
            i++)
        {
            m_selectImages[i]
                .GetComponent<UnityEngine.UI.Image>()
                .color =
                i == (int)m_currentSelect
                ? m_selectedColor
                : m_normalColor;
        }
    }



    private void StartSlide(
        Vector2 target,
        bool disable = false)
    {
        if (m_animation != null)
            StopCoroutine(m_animation);


        m_animation =
            StartCoroutine(
                SlideCoroutine(
                    target,
                    disable));
    }



    private IEnumerator SlideCoroutine(
        Vector2 target,
        bool disable)
    {
        Vector2 start =
            m_panel.anchoredPosition;


        float time = 0;


        while (time < m_slideTime)
        {
            time += Time.deltaTime;


            float t =
                time / m_slideTime;


            t =
                1 -
                Mathf.Pow(
                    1 - t,
                    3);


            m_panel.anchoredPosition =
                Vector2.Lerp(
                    start,
                    target,
                    t);


            yield return null;
        }


        m_panel.anchoredPosition =
            target;


        if (disable)
        {
            gameObject.SetActive(false);
        }
    }



    public string GetRoomName()
    {
        return m_roomNameInput.text;
    }

    public void ShowSuccess()
    {
        int index = m_selectImages.Length - 1;

        m_selectImages[index]
            .GetComponent<UnityEngine.UI.Image>()
            .color = Color.blue;
    }


}