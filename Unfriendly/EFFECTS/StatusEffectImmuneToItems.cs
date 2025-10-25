public class StatusEffectImmuneToItems : StatusEffectData
{
    public override bool RunHitEvent(Hit hit)
    {
        if (hit != null && hit.target == target && hit.attacker != null && hit.attacker.data.IsItem)
        {
            hit.damage = 0;
            hit.countsAsHit = false;
        }

        return false;
    }

 
}

public class StatusEffectImmuneToItemsall : StatusEffectData
{
    public override bool RunHitEvent(Hit hit)
    {
        if (hit != null && hit.target == target && hit.attacker != null && hit.attacker.data.IsItem)
        {
            hit.damage = 0;
            hit.countsAsHit = false;
        }

        return false;
    }

    public override bool RunApplyStatusEvent(StatusEffectApply apply)
    {
        if (apply != null && apply.target == target && apply.applier != null && apply.applier.data.IsItem)
        {
            apply.count = 0;
        }

        return false;
    }
}

