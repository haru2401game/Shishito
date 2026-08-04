using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterData",
    menuName = "Character/Character Data"
)]
public class CharacterData : ScriptableObject
{
    [Header("キャラクター名")]
    public string CharacterName;

    [Header("キャラクター画像")]
    public Sprite CharacterImage;
    public Sprite CharacterFullImage;

    [Header("キャラクター説明文")]
    [TextArea]
    public string Description;

    [Header("被弾したときの頭")]
    public Sprite HeadBroken;

    [Header("選択完了ボイス")]
    public AudioClip CharacterVoice;

    [Header("ゲーム中HUD")]
    public Sprite Head;
    public Sprite LeftArm;
    public Sprite RightArm;
    public Sprite LeftLeg;
    public Sprite RightLeg;

    [Header("リザルトアニメーション")]
    [SerializeField]
    private Sprite[] m_winAnimation1;

    [SerializeField]
    private Sprite[] m_winAnimation2;

    [SerializeField]
    private Sprite[] m_loseAnimation1;

    [SerializeField]
    private Sprite[] m_loseAnimation2;

    public Sprite[] WinAnimation1 => m_winAnimation1;
    public Sprite[] WinAnimation2 => m_winAnimation2;
    public Sprite[] LoseAnimation1 => m_loseAnimation1;
    public Sprite[] LoseAnimation2 => m_loseAnimation2;

    [Header("被弾ボイス")]
    [SerializeField]
    private AudioClip[] m_damageSE;

    public AudioClip[] DamageSE => m_damageSE;

    [Header("リザルトボイス")]
    [SerializeField]
    private AudioClip[] m_winVoices;

    [SerializeField]
    private AudioClip[] m_loseVoices;

    public AudioClip[] WinVoices => m_winVoices;
    public AudioClip[] LoseVoices => m_loseVoices;

    [Header("ゲーム用")]
    [SerializeField]
    private GameObject m_characterPrefab;

    [Header("タイトル用")]
    [SerializeField]
    private GameObject m_titleCharacterPrefab;

    public GameObject TitleCharacterPrefab =>
        m_titleCharacterPrefab;
    public GameObject CharacterPrefab => m_characterPrefab;

    [Header("回す速度")]
    [SerializeField]
    private float m_torque = 300.0f;

    public float Torque => m_torque;

    [Header("部位破壊設定")]
    [SerializeField]
    private bool m_canBreakParts = true;

    public bool CanBreakParts => m_canBreakParts;
}