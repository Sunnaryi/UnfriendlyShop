using System.Linq;

internal class TargetConstraintLeftmostAnythingInHand : TargetConstraint
{
    public override bool Check(Entity target)
    {
        var hand = References.Player.handContainer.ToList();
        if (!hand.Any())
            return not;

        var result = hand.Last() == target;
        return not ? !result : result;
    }

}


