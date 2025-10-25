using System.Collections;
using UnityEngine;

public class StatusEffectJolted : StatusEffectData
{
      public override void Init()
    {
        base.PreCardPlayed += Check;
    }

    public override bool RunPreCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (entity == target)
        {
            return true;
        }

        return false;
    }

    public IEnumerator Check(Entity entity, Entity[] targets)
    {

        Hit hit2 = new Hit(entity, entity, count)
        {
            canRetaliate = false,
            damageType = "jolted"
        };

       
     
        yield return hit2.Process();
    }
}


