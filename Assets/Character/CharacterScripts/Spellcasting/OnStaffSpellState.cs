using UnityEngine;

public class OnStaffSpellState : SpellBaseState
{
    [SerializeField]
    private SpellStaff staff;

    public override bool Cast()
    {
        if (staff != null && !staff.IsSpellActiveOnStaff)
        {
            if (base.Cast()) 
            {
                staff.ActivateSpellOnStaff(Spell);
                return true;
            }

            return false;
        }

        return false;
    }
}
