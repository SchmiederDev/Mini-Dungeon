using UnityEngine;

public class SourceTypeDestructible : SpellDestructible
{
    [SerializeField]
    private SourceType sourceType;

    public override void TakeDamage(int damage, float interval)
    {
        if (triggeringSpell != null && triggeringSpell.SourceType == sourceType) 
        {
            SufferDamage(damage, interval);
        }

        else 
        {
            Debug.Log("Attack doesnt match source type");
        }
    }

    public void TakeDamage(int damage, float interval, SourceType sourceType)
    {
        if (sourceType == this.sourceType) 
        {
            SufferDamage(damage, interval);
        }
    }
}
