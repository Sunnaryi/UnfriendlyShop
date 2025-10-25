using System.Collections;

internal class StatusEffectApplyXAfterTurn : StatusEffectApplyX
{
    private bool primed;

    public override void Init()
    {
        OnActionPerformed += ActionPerformed;
    }

    public override bool RunActionPerformedEvent(PlayAction action)
    {
        if (action is ActionTrigger triggerAction && triggerAction.entity == target && !target.silenced) primed = true;
        return primed && ActionQueue.Empty;
    }

    private IEnumerator ActionPerformed(PlayAction action)
    {
        primed = false;
        yield return Run(GetTargets());
    }
}


