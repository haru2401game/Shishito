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

    public Sprite BodySprite;
    public Sprite HeadSprite;
    public Sprite LeftArmUpSprite;
    public Sprite LeftArmDownSprite;
    public Sprite RightArmUpSprite;
    public Sprite RightArmDownSprite;
    public Sprite LeftLegSprite;
    public Sprite RightLegSprite;

    public AudioClip CharacterVoice;

    public Sprite Head;
    public Sprite LeftArm;
    public Sprite RightArm;
    public Sprite LeftLeg;
    public Sprite RightLeg;
}