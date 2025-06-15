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
    private float duration;
    public float Duration { get { return duration; } }
}
