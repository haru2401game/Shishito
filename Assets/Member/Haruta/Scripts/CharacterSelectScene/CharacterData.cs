using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterData",
    menuName = "Character/Character Data"
)]
public class CharacterData : ScriptableObject
{
    // キャラクター名
    public string CharacterName;

    // キャラクター画像
    public Sprite CharacterImage;

    public Sprite CharacterFullImage;

    // キャラクター説明
    [TextArea]
    public string Description;
}