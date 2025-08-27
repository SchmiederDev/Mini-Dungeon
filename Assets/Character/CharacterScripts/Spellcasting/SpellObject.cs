using UnityEngine;

public class SpellObject : MonoBehaviour
{
    [SerializeField]
    private SpellArchetype spell;
    public SpellArchetype Spell => spell;
}
