using UnityEngine;

[CreateAssetMenu(fileName = "SpellArchetype", menuName = "Game Data/SpellArchetype")]
public class SpellArchetype : ScriptableObject
{
    [SerializeField]
    private string spellName;
    public string SpellName {  get { return spellName; } }

    [SerializeField]
    private SpellType type;
    public SpellType Type { get { return type; } }

    [SerializeField]
    private SourceType sourceType;

    public SourceType SourceType { get { return sourceType; } }       

    [SerializeField]
    [Range(0, 3)]
    private int spellLevel;
    public int SpellLevel { get { return spellLevel; } }

    [SerializeField]
    private MagicSchool school;
    public MagicSchool School { get { return school; } }

    [SerializeField]
    private bool isPassiveEffect = false;
    public bool IsPassiveEffect { get { return isPassiveEffect; } }

    [SerializeField]
    private bool isAttackSpell;
    public bool IsAttackSpell { get { return isAttackSpell; } }

    [SerializeField]
    private bool unlockedOnGameStart;
    public bool UnlockedOnGameStart { get {  return unlockedOnGameStart; } }

    [SerializeField]
    [Range(0, 500)]
    private int effectValue;
    public int EffectValue { get {  return effectValue; } }

    [SerializeField]
    [Range(0, 500)]
    private int sourceCost;
    public int SourceCost { get { return sourceCost; } }

    [SerializeField]
    [Range(-1f, 500f)]
    private float duration;
    public float Duration { get { return duration; } }

    [SerializeField]
    [Range(0f, 500f)]
    private float castInterval;
    public float CastInterval { get { return castInterval; } }

    [SerializeField]
    [Range(0f, 500f)]
    private float areaOfEffect;
    public float AreaOfEffect { get { return areaOfEffect; } }

    [SerializeField]
    private Sprite icon;
    public Sprite Icon { get { return icon; } }

    [SerializeField]
    private Material associatedMaterial;
    public Material AssociatedMaterial { get { return associatedMaterial; } }

    [SerializeField]
    private Sound spellSound;
    public Sound SpellSound { get { return spellSound; } }
}
