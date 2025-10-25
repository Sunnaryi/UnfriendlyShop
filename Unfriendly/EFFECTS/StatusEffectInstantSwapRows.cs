using System.Collections;
using System.Linq;

public class StatusEffectInstantSwapRows : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        int[] rowIndices = Battle.instance.GetRowIndices(target);
        if (rowIndices.Length == 1)
        {
            CardContainer row = Battle.instance.GetRow(target.owner, rowIndices[0]);
            CardContainer otherRow = Battle.instance.GetRows(target.owner).First((CardContainer r) => r != row);
            int num = row.IndexOf(target);
            row.RemoveAt(num);
            if (otherRow is CardSlotLane && !(otherRow[num] == null) && !otherRow.PushBackwards(num) && !otherRow.PushForwards(num))
            {
                Entity other = otherRow[num];
                otherRow.RemoveAt(num);
                row.Insert(num, other);
            }

            otherRow.Insert(num, target);
            foreach (CardContainer bRow in References.Battle.GetRows(target.owner))
            {
                bRow.TweenChildPositions();
            }
        }

        yield return base.Process();
    }
}


