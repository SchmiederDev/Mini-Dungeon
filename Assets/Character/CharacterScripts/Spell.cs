using UnityEngine;

public class Spell
{
    public string SpellName { get; private set; }
    public SpellType Type { get; private set; }
    public int EffectValue { get; private set; }
    public int SourceCost { get; private set; }
    public float Duration { get; private set; }
    public bool Unlocked { get; private set; } = false;

    public Spell(string spellName, SpellType type, int effectValue, int sourceCost, float duration)
    {
        SpellName = spellName;
        Type = type;
        EffectValue = effectValue;
        SourceCost = sourceCost;
        Duration = duration;
    }

    public void UnlockSpell()
    {
        Unlocked = true;
    }
}
