using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

public class StatusEffectInstantFullChargeRedrawBellCounter : StatusEffectInstant
{
    public RedrawBellSystem _redrawBellSystem;

    public RedrawBellSystem redrawBellSystem => _redrawBellSystem ?? (_redrawBellSystem = Object.FindObjectOfType<RedrawBellSystem>());

    public override IEnumerator Process()
    {
        int counter = Mathf.Max(0, redrawBellSystem.counter.current - redrawBellSystem.counter.current);
        redrawBellSystem.SetCounter(counter);
        return base.Process();
    }
}


