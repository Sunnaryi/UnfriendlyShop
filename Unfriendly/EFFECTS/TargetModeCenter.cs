using System.Collections.Generic;
using System.Linq;
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------


public class TargetModeCenter : TargetModeRow
{
    public override bool TargetRow => true;

    public override Entity[] GetPotentialTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        if ((bool)targetContainer)
        {
            TargetModeRow.AddEligible(entity, hashSet, targetContainer);
        }
        else if ((bool)target)
        {
            switch (target.containers.Length)
            {
                case 1:
                    {
                        CardContainer fromCollection = target.containers[0];
                        TargetModeRow.AddEligible(entity, hashSet, fromCollection);
                        break;
                    }
                case 2:
                    {
                        int[] rowIndices = References.Battle.GetRowIndices(entity);
                        int[] rowIndices2 = References.Battle.GetRowIndices(target);
                        foreach (int item in rowIndices.Intersect(rowIndices2))
                        {
                            List<Entity> enemiesInRow = entity.GetEnemiesInRow(item);
                            TargetModeRow.AddEligible(entity, hashSet, enemiesInRow);
                        }

                        break;
                    }
            }
        }
        else
        {
            int[] rowIndices3 = Battle.instance.GetRowIndices(entity);
            int[] array = rowIndices3;
            int[] array2 = array;
            foreach (int rowIndex in array2)
            {
                List<Entity> enemiesInRow2 = entity.GetEnemiesInRow(rowIndex);
                TargetModeRow.AddEligible(entity, hashSet, enemiesInRow2);
            }

            if (hashSet.Count == 0)
            {
                int rowCount = Battle.instance.rowCount;
                for (int j = 0; j < rowCount; j++)
                {
                    if (!rowIndices3.Contains(j))
                    {
                        List<Entity> enemiesInRow3 = entity.GetEnemiesInRow(j);
                        TargetModeRow.AddEligible(entity, hashSet, enemiesInRow3);
                    }
                }
            }
        }

        if (hashSet.Count <= 0)
        {
            return null;
        }

        Entity[] array3 = hashSet.ToArray();
        if (array3.FirstOrDefault((Entity item) => isRowIndex(item, 1)) != null)
        {
            return new Entity[1] { array3.FirstOrDefault((Entity item) => isRowIndex(item, 1)) };
        }

        if (array3.FirstOrDefault((Entity item) => isRowIndex(item, 2)) != null)
        {
            return new Entity[1] { array3.FirstOrDefault((Entity item) => isRowIndex(item, 2)) };
        }

        if (array3.FirstOrDefault((Entity item) => isRowIndex(item, 0)) != null)
        {
            return new Entity[1] { array3.FirstOrDefault((Entity item) => isRowIndex(item, 0)) };
        }

        return array3;
    }

    private bool isRowIndex(Entity target, int index)
    {
        if (target.InContainer((References.Battle.GetRows(target.owner)[0] as CardSlotLane).slots[index]) || target.InContainer((References.Battle.GetRows(target.owner)[1] as CardSlotLane).slots[index]))
        {
            return true;
        }

        return false;
    }

    public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }
}



