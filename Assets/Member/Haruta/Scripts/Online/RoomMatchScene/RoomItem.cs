using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomItemUI : MonoBehaviour
{
    [SerializeField]
    private Image m_image;


    [SerializeField]
    private TMP_Text m_text;


    private string m_roomName;


    public Image Image =>
        m_image;



    public void Initialize(SessionInfo info)
    {
        m_roomName = info.Name;


        m_text.text =
            $"{info.Name}  {info.PlayerCount}/{info.MaxPlayers}";
    }



    public void SetSelect(bool selected)
    {
        m_image.color =
            selected
            ? Color.yellow
            : Color.white;
    }



    public string RoomName =>
        m_roomName;
}