using System.Collections;

public class StatusEffectInstantAddRandomCharmToInventory : StatusEffectInstant
{
    public bool canCreateMultiple;
    public CardUpgradeData[] customList;

    public override IEnumerator Process()
    {
        var inventory = References.PlayerData.inventory;

        var i = canCreateMultiple ? GetAmount() : 1;

        while (i-- > 0)
        {
            var charm = GetCharm();
            inventory.upgrades.Add(charm);
        }

        yield return base.Process();
    }

    private CardUpgradeData GetCharm()
    {
        if (customList is { Length: > 0 })
            return customList.RandomItem();

        var component = References.Player.GetComponent<CharacterRewards>();
        return component.Pull<CardUpgradeData>(target, "Charms", 1)[0];
    }
}


