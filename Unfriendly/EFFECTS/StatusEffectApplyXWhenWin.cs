using System;
using System.Collections;
using System.Collections.Generic;

public class StatusEffectApplyXWhenWin : StatusEffectApplyX
{
    public string[] rewardPoolNames;
    public Func<CardData, bool> constraint;
    public int cap = 10;
    public string text = "{0} Found A Card";
    public string cappedText = "{0} Found A Fortune!";

    public static List<ulong> BlockingQueue = new List<ulong>();


    public override void Init()
    {
        Events.OnBattleEnd += CheckPickup;
        base.Init();
    }

    public void OnDestroy()
    {
        Events.OnBattleEnd -= CheckPickup;
    }

    public virtual void CheckPickup()
    {



        if (target.IsAliveAndExists())
        {
        }
        if (References.Battle.winner == References.Player)
        {
            ActionQueue.Stack(new ActionSequence(Run(GetTargets())) { note = "Add card to deck" });
        }
    }

    public virtual IEnumerator Run()
    {

        yield break;

    }


}


public class StatusEffectApplyXWhenWinOnlyBosses : StatusEffectApplyX
{
    public string[] rewardPoolNames;
    public Func<CardData, bool> constraint;
    public int cap = 10;
    public string text = "{0} Found A Card";
    public string cappedText = "{0} Found A Fortune!";

    public static List<ulong> BlockingQueue = new List<ulong>();


    public override void Init()
    {
        Events.OnBattleEnd += CheckPickup;
        base.Init();
    }

    public void OnDestroy()
    {
        Events.OnBattleEnd -= CheckPickup;
    }

    public virtual void CheckPickup()
    {

        if (target.IsAliveAndExists())
        {
        }
       if (Campaign.instance && Campaign.FindCharacterNode(References.Player)?.type is CampaignNodeTypeBoss)
            if (References.Battle.winner == References.Player)
        {
            ActionQueue.Stack(new ActionSequence(Run(GetTargets())) { note = "Add card to deck" });

        }
        
    }

    public virtual IEnumerator Run()
    {

        yield break;

    }


}
