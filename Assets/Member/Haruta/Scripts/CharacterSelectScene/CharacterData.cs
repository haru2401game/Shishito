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
    public Sprite HeadBroken;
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

    [SerializeField] private Sprite[] m_winAnimation1;
    [SerializeField] private Sprite[] m_winAnimation2;

    [SerializeField] private Sprite[] m_loseAnimation1;
    [SerializeField] private Sprite[] m_loseAnimation2;

    public Sprite[] WinAnimation1 => m_winAnimation1;
    public Sprite[] WinAnimation2 => m_winAnimation2;
    public Sprite[] LoseAnimation1 => m_loseAnimation1;
    public Sprite[] LoseAnimation2 => m_loseAnimation2;

    [SerializeField]
    private AudioClip[] m_damageSE;

    public AudioClip[] DamageSE => m_damageSE;

    [SerializeField]
    private AudioClip[] m_winVoices;

    [SerializeField]
    private AudioClip[] m_loseVoices;

    public AudioClip[] WinVoices => m_winVoices;
    public AudioClip[] LoseVoices => m_loseVoices;
}