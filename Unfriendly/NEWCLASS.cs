using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Tutorial6_StatusIcons;
using Unity.Burst.CompilerServices;
using Unity.Services.Analytics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Assertions;
using UnityEngine.Localization.Tables;
using UnityEngine.Networking.Types;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using Extensions = Deadpan.Enums.Engine.Components.Modding.Extensions;
using WildfrostHopeMod.Utils;
using static StatusEffectApplyX;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using static StatusEffectBonusDamageEqualToX;
using Newtonsoft.Json.Utilities;
using Rewired;
using static DynamicTutorialSystem;
using static Names;
using UnityEngine.Assertions.Must;
using UnityEngine.Events;
using System.Threading;
using UnityEngine.Localization.Components;
using NaughtyAttributes;
using BattleEditor;
using System.Security.Policy;
using UnityEngine.UIElements;
using WildfrostHopeMod.SFX;
using WildfrostHopeMod.VFX;
using UnityEngine.Localization;
using Dead;
using static UnityEngine.ParticleSystem;
using FMOD.Studio;
using StructureMap.Query;
using Steamworks;
using System.Text.RegularExpressions;
using UnityEngine.SocialPlatforms;
using static Rewired.Controller;
using StructureMap.Pipeline;
using static System.Net.Mime.MediaTypeNames;
using Snowfall2.Classes.TargetConstraints;
using UnityEngine.Rendering.LookDev;
using Snowfall2.Classes.ScriptableAmounts;
using Snowfall2.Classes.TargetModes;
using HadesFrost.Mechanics;
using Snowfall2.Classes.StatusEffects;
using System.Threading.Tasks;
using StructureMap.Building;
using CustomyCards;
using Random = Dead.Random;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;
using System.IO;
using static UnGooberShop;



public partial class UnGooberShop : WildfrostMod
{

    

    public static List<string> referenced = new List<string>();
    public static int timePassed = 0;
    public static int timeout = 40;
    public UnGooberShop(string modDirectory) : base(modDirectory)
    {
        Instance = this;
        while (Bootstrap.Mods.Count == 0 && timePassed < timeout)
        {
            Thread.Sleep(250);
            timePassed++;



        }

        /*if (timePassed > 0)
        {
            string s = (timePassed == timeout) ? " (Timed Out)" : "";
            AppendFile($"{DateTime.Now} | {timePassed*250} ms {s}");
        }*/

        foreach (WildfrostMod mod in Bootstrap.Mods)
        {
            referenced.Add(mod.GUID);
        }
    }


    public static UnGooberShop Instance;


    public static List<object> assets = new List<object>();


    public override string GUID => "ugoobershop"; //[creator name].[game name].[mod name] is standard convention. LOWERCASE!

    public override string[] Depends => new string[0]; //The GUID of other mods that your mod requires. This tutorial has none of that.

    public override string Title => "A Guild of Silly Sillies - Random Encounter!"; //See the 1st in-game image

    public override string Description => "VOLUME ! WOWIE"; //See the 1st in-game image

    public static string TribeTitleKey => "ugoobershop" + ".TribeTitle";
    public static string TribeDescKey => "ugoobershop" + ".TribeDesc";


    private List<CardDataBuilder> cards;
    private List<CardUpgradeDataBuilder> cardUpgrades;   //The list of custom CardData(Builder)
    private List<StatusEffectDataBuilder> statusEffects; //The list of custom StatusEffectData(Builder)
    private List<ChallengeDataBuilder> challenges;
    private List<TraitDataBuilder> traitEffects;
    private List<ClassDataBuilder> tribes;
    private List<KeywordDataBuilder> keywords;
    private List<BattleDataBuilder> enemyBattle;

    public TMP_SpriteAsset assetSprites;
    public override TMP_SpriteAsset SpriteAsset => assetSprites;


    private bool preLoaded = false;
    //Used to prevent redundantly reconstructing our data. Not truly necessary.
    private void CreateModAssets()
    {
        


        assetSprites = HopeUtils.CreateSpriteAsset("assetSprites", directoryWithPNGs: this.ImagePath("Sprites"), textures: new Texture2D[] { }, sprites: new Sprite[] { });

        VFXHelper.VFX = new GIFLoader(ImagePath("Anim"));
        VFXHelper.VFX.RegisterAllAsApplyEffect();

        VFXHelper.SFX = new SFXLoader(ImagePath("Sounds"));
        VFXHelper.SFX.RegisterAllSoundsToGlobal();


        statusEffects = new List<StatusEffectDataBuilder>();





        this.CreateIconKeyword("use", "Uses", "When <keyword=use> run out, destroy this card.", "useicon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("useicon", ImagePath("useicon.png").ToSprite(), "use", "frost", Color.white, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("use") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;



        this.CreateIconKeyword("decaying", "Decaying", "Lose <keyword=decaying> every turn, when this card loses all <keyword=decaying>, destroy this card.", "WITHER"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("WITHER", ImagePath("WITHER.png").ToSprite(), "decaying", "frost", Color.white, new Color(0f, 0f, 0f), new KeywordData[] { Get<KeywordData>("decaying") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("use", "Uses", "When <keyword=use> run out, destroy this card.", "useicon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("useicon", ImagePath("useicon.png").ToSprite(), "use", "frost", Color.black, shadowColor: new Color(0, 0.7f, 0.5f), new KeywordData[] { Get<KeywordData>("use") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("energy", "Energy", "Boost effects temporarly.| Clears after triggering.", "Energyicon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("Energyicon", ImagePath("Energyicon.png").ToSprite(), "energy", "frost", Color.green, shadowColor: new Color(0, 0.4f, 0.4f), new KeywordData[] { Get<KeywordData>("energy") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("jolt", "Jolt", "Before attacking, take damage.", "Jolticon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("Jolticon", ImagePath("Jolticon.png").ToSprite(), "jolt", "frost", Color.black, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("jolt") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("elu", "Elusive", "Cannot be hit.", "eluicon"
, new Color(1f, 1f, 1f), new Color(5f, 5f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("eluicon", ImagePath("eluicon.png").ToSprite(), "elu", "frost", Color.black, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("elu") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("ex", "Expresso", "Temporarily gain <keyword=frenzy>.|Clears after triggering.", "expresso"
           , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("expresso", ImagePath("expresso.png").ToSprite(), "ex", "frost", Color.black, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("ex") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;



        this.CreateIconKeyword("spice2", "Extra Spice", "Increase attack temporarily.| This is just spice again :3", "EXSPICE"
       , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("EXSPICE", ImagePath("EXSPICE.png").ToSprite(), "spice2", "frost", Color.white, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("spice2") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;


        this.CreateIconKeyword("cold", "Cold", "Exclusive status for Cea's Items", "Cold"
   , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("Cold", ImagePath("Cold.png").ToSprite(), "cold", "frost", Color.white, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("cold") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("warm", "Warm", "Exclusive status for Cea's Items", "Warm"
 , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("Warm", ImagePath("Warm.png").ToSprite(), "warm", "frost", Color.white, shadowColor: new Color(0, 0, 0), new KeywordData[] { Get<KeywordData>("warm") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("inkfull", "Ink Full immunity", "Cannot be <keyword=null>'d.", "imink"
, new Color(1f, 1f, 1f), new Color(5f, 5f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("imink", ImagePath("imink.png").ToSprite(), "inkfull", "frost", Color.black, new KeywordData[] { Get<KeywordData>("inkfull") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("burnage", "Burnage", "When hit, deal <Inferno> damage to allies in the row. Take 1 <Fire> damage every turn. | Clears when hit, counts down by 2 every turn.", "burnage"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("burnage", ImagePath("burnage.png").ToSprite(), "burnage", "frost", Color.white, shadowColor: new Color(0.4f, 0f, 0f), new KeywordData[] { Get<KeywordData>("burnage") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("snowfull", "Snow Full immunity", "Cannot be <keyword=snow>'d.", "imsnow"
, new Color(1f, 1f, 1f), new Color(5f, 5f, 1f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("imsnow", ImagePath("imsnow.png").ToSprite(), "snowfull", "frost", Color.black, new KeywordData[] { Get<KeywordData>("snowfull") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("mikusupport", "Hand in Hand", "On Trigger, gain 1 <keyword=attack>| Counts down when triggered", "supportmikuicon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("supportmikuicon", ImagePath("supportmikuicon.png").ToSprite(), "mikusupport", "frost", Color.white, shadowColor: new Color(0f, 0.4f, 0.6f), new KeywordData[] { Get<KeywordData>("mikusupport") })
             .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("guide", "Counter Stasis", "<keyword=counter> will not count down on it own", "counterstasis"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("counterstasis", ImagePath("counterstasis.png").ToSprite(), "guide", "frost", Color.white, shadowColor: new Color(0f, 0.4f, 0.6f), new KeywordData[] { Get<KeywordData>("guide") })
             .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;


        this.CreateIconKeyword("nulli", "Graffiti", "Nullifies effects, only counts down in hand. | Basically just ink again, this version is for items specifically.", "Nullicon"
, new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("Nullicon", ImagePath("Nullicon.png").ToSprite(), "nulli", "frost", Color.white, shadowColor: new Color(0f, 0.4f, 0.6f), new KeywordData[] { Get<KeywordData>("nulli") })
             .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("hidew", "Elusive", "Temporarily cannot be hit, still vulnerable to allies that are <keyword=haze>'d or <keyword=overload> damage| Counts down after triggering, cannot be applied to units without a counter or with the trait Taunt.", "eluicon"
     , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("eluicon", ImagePath("eluicon.png").ToSprite(), "hidew", "frost", Color.black, shadowColor: new Color(0, 0.7f, 0.8f), new KeywordData[] { Get<KeywordData>("hidew") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("bone", "Bones", "Deals damage to attackers, lose equal to damage taken from hits|Does teeth damage", "boneicon"
   , new Color(1f, 1f, 1f), new Color(1f, 1f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("boneicon", ImagePath("boneicon.png").ToSprite(), "bone", "frost", Color.black, shadowColor: new Color(0.5f, 0.4f, 0f), new KeywordData[] { Get<KeywordData>("bone") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("superblock", "Holy Block", "Blocks all damage, does not count down when hit", "holymantel"
   , new Color(1f, 1f, 1f), new Color(0.5f, 0.4f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("holymantel", ImagePath("holymantel.png").ToSprite(), "superblock", "frost", Color.black, shadowColor: new Color(0.5f, 0.4f, 0f), new KeywordData[] { Get<KeywordData>("superblock") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = false;

        this.CreateIconKeyword("fracture", "Fracture", "Take additional damage from all sources| Counts down every turn.", "frac"
, new Color(1f, 1f, 1f), new Color(1f, 0f, 0f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("frac", ImagePath("frac.png").ToSprite(), "fracture", "frost", Color.white, shadowColor: new Color(0.4f, 0f, 0f), new KeywordData[] { Get<KeywordData>("fracture") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;


        this.CreateIconKeyword("toxic", "Toxic", "Take damage at the end of the turn, then hops to the unit behind.|This does not count down.", "tox"
, new Color(1f, 1f, 1f), new Color(1f, 0f, 0.8f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("tox", ImagePath("tox.png").ToSprite(), "toxic", "frost", Color.white, shadowColor: new Color(0.4f, 0f, 0.4f), new KeywordData[] { Get<KeywordData>("toxic") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("ejam", "Energy Jam", "When hit, count down the enemy's <keyword=counter> with the highest <keyword=counter>.", "ejamy"
, new Color(1f, 1f, 1f), new Color(1f, 0f, 0.3f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("ejamy", ImagePath("ejamy.png").ToSprite(), "ejam", "frost", Color.white, shadowColor: new Color(0.9f, 0f, 0.4f), new KeywordData[] { Get<KeywordData>("ejam") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("rage", "Rage", "Temporaly increase <keyword=attack>, counts down every turn. When hit increase by 2.", "rage"
, new Color(1f, 1f, 1f), new Color(1f, 0f, 0.3f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("rage", ImagePath("rage.png").ToSprite(), "rage", "frost", Color.white, shadowColor: new Color(0.9f, 0f, 0.4f), new KeywordData[] { Get<KeywordData>("rage") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        this.CreateIconKeyword("shop", "Shop", "Points for shopkeepers.", "shop"
, new Color(1f, 1f, 1f), new Color(1f, 0f, 0.3f), new Color(0f, 0f, 0f));

        //make sure you icon is in both the images folder and the sprites subfolder
        this.CreateIcon("shop", ImagePath("shop.png").ToSprite(), "rage", "frost", Color.white, shadowColor: new Color(0.9f, 0f, 0.4f), new KeywordData[] { Get<KeywordData>("shop") })
            .GetComponentInChildren<TextMeshProUGUI>(true).enabled = true;

        //new statuses

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectRage>("Rage")
.WithIconGroupName("damage")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("rage")
.WithType("rage")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
 var realData = data as StatusEffectRage;
 data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

 realData.targetConstraints = new TargetConstraint[]
                   {

              new TargetConstraintHasAttackStat()



};

}


));

        //OLD STUFF DO NOT ADD

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectEnergyJam>("Ejam")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("ejam")
.WithType("ejam")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
var realData = data as StatusEffectEnergyJam;
data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

realData.targetConstraints = new TargetConstraint[]
               {

              new TargetConstraintIsUnit()



};

}


));

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectToxic>("Toxic")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(true)
.WithTextInsert("{a}")
.WithKeyword("toxic")
.WithType("toxic")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
  var realData = data as StatusEffectToxic;
  data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

  realData.targetConstraints = new TargetConstraint[]
             {

              new TargetConstraintIsUnit()



 };

}


));
        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectFracture>("Fracture")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("fracture")
.WithType("fracture")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
    var realData = data as StatusEffectFracture;
    data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

    realData.targetConstraints = new TargetConstraint[]
               {

              new TargetConstraintIsUnit()



   };

}


));
        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectHolyMantle>("Holyblock")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("superblock")
.WithType("superblock")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
var realData = data as StatusEffectHolyMantle;
data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

    realData.targetConstraints = new TargetConstraint[]
               {

              new TargetConstraintIsUnit()



   };

}


));
        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectBone>("Bone")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("bone")
.WithType("bone")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
var realData = data as StatusEffectBone;
data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;
    realData.targetConstraints = new TargetConstraint[]
                {

              new TargetConstraintCanBeHit()



    };

}


));

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectStealthy>("Hidden")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("hidew")
.WithType("hidew")
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)          //Changes the summoned card to Shade Snake, but not immediately. Once Shade Snake is properly loaded, the delegate is called.
{
var realData = data as StatusEffectStealthy;
data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

realData.targetConstraints = new TargetConstraint[]
                {

       new TargetConstraintMaxCounterMoreThan(){moreThan=0},  new TargetConstraintHasTrait()
                        {
                            not= true, trait = Get<TraitData>("Taunt")


                        },


    };


}


  ));

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectBurnage>("Burnage")
.WithIconGroupName("health")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(true)
.WithTextInsert("{a}")
.WithKeyword("burnage")
.WithType("burnage")
  .SubscribeToAfterAllBuildEvent(data =>
  {
      data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;
      data.targetConstraints = new TargetConstraint[]
               {

              new TargetConstraintIsUnit()



   };
  })

     );

        statusEffects.Add(StatusCopy("When Spice Or Shell Applied To Self Shroom To RandomEnemy", "Owntempo")

.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
var se = data as StatusEffectApplyXWhenYAppliedTo;
se.whenAppliedTypes = new string[] { "frenzy" };
se.whenAppliedToFlags = StatusEffectApplyX.ApplyToFlags.Self;
se.effectToApply = null;
se.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
se.instead = true;
se.targetMustBeAlive = false;
se.textKey = null;
}));
        statusEffects.Add(StatusCopy("When Spice Or Shell Applied To Self Shroom To RandomEnemy", "Owntempo2")

.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
    var se = data as StatusEffectApplyXWhenYAppliedTo;
    se.whenAppliedTypes = new string[] { "ex" };
    se.whenAppliedToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    se.effectToApply = null;
    se.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    se.instead = true;
    se.targetMustBeAlive = false;
    se.textKey = null;
}));

        statusEffects.Add(
new StatusEffectDataBuilder(this)
   .Create<StatusEffectApplyXOnCardPlayed>("Remove it")
   .WithText("Reduce Max <keyword=health> by <{a}>.")
   .WithCanBeBoosted(false)
    .SubscribeToAfterAllBuildEvent(data =>
    {
        var realData = data as StatusEffectApplyXOnCardPlayed;

        realData.effectToApply = TryGet<StatusEffectData>("Reduce Max Health");
        realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Target;

    })
    );

        statusEffects.Add(new StatusEffectDataBuilder(this)

         .Create<StatusEffectStealth>("ELU")
         .WithIconGroupName("health")
         .WithVisible(true)
         .WithIsStatus(true)
         .WithStackable(true)
         .WithOffensive(false)
         .WithTextInsert("{a}")
         .WithType("elu")
         .WithKeyword("elu")


         );



        statusEffects.Add(
            StatusCopy("Hit All Enemies", "Hit All Taunt2")
            .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
            {
                var se = data as StatusEffectChangeTargetMode;

                var onlyTaunt = (new TargetConstraintHasTrait());
                onlyTaunt.trait = TryGet<TraitData>("Taunt");
                var targetMode = new TargetModeAll();
                se.targetMode = targetMode;
                targetMode.constraints = [onlyTaunt];
                data.textKey = null;

            })
            );







        statusEffects.Add(new StatusEffectDataBuilder(this)

       .Create<StatusEffectEthereal>("Decay")
       .WithIconGroupName("damage")
       .WithText("Apply <{a}> <keyword=decaying>")
       .WithVisible(true)
       .WithIsStatus(true)
       .WithStackable(true)
       .WithOffensive(false)
       .WithTextInsert("{a}")
       .WithKeyword("decaying")
       .WithType("decaying")
         .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
         {

             data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;


         })


       );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectMultiConsume>("Uses")
.WithStackable(true)
.WithCanBeBoosted(false)
.WithIconGroupName("damage")
    .WithVisible(true)
    .WithIsStatus(true)
    .WithOffensive(false)
    .WithTextInsert("{a}")
    .WithKeyword("use")
    .WithType("use")
      .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
      {

          data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;
         

      })

);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectNullForItems>("NullI")
.WithStackable(true)
.WithCanBeBoosted(true)
.WithIconGroupName("damage")
 .WithVisible(true)
 .WithIsStatus(true)
 .WithOffensive(true)
 .WithTextInsert("{a}")
 .WithKeyword("nulli")
 .WithType("nulli")
   .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
   {

       data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;

       data.targetConstraints = new TargetConstraint[]
     {
        new TargetConstraintIsCardType()
        {
          allowedTypes= new[] { TryGet<CardType>("Item")}
        }
     };
   })

);


        statusEffects.Add(new StatusEffectDataBuilder(this)

         .Create<StatusEffectMania>("Expresso")
         .WithIconGroupName("damage")
         .WithVisible(true)
         .WithIsStatus(true)
         .WithStackable(true)
         .WithOffensive(false)
         .WithTextInsert("{a}")
         .WithKeyword("ex")
         .WithType("ex")
            .FreeModify<StatusEffectWhileActiveX>(
                 delegate (StatusEffectWhileActiveX data)
                 {
                     data.TargetSilenced();
                     data.applyEqualAmount = true;
                     data.effectToApply = Get<StatusEffectData>("MultiHit");
                     data.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
                     data.targetMustBeAlive = false;
                     var script = ScriptableObject.CreateInstance<ScriptableCurrentStatus>();
                     script.statusType = "ex";
                     ((StatusEffectWhileActiveX)data).scriptableAmount = script;




                     data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;




                 }

        ));





        //OTHERS


        statusEffects.Add(
    StatusCopy("Hit All Enemies", "Hit All Passive2")
    .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
    {
        var se = data as StatusEffectChangeTargetMode;

        var onlyTaunt = (new TargetConstraintHasTrait());
        onlyTaunt.trait = TryGet<TraitData>("Passive2");
        var targetMode = new TargetModeAll();
        se.targetMode = targetMode;
        targetMode.constraints = [onlyTaunt];
        se.textKey = null;

    })
    );

        statusEffects.Add(
     StatusCopy("Hit All Enemies", "Hit All Jolt")
     .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
     {
         var se = data as StatusEffectChangeTargetMode;

         var onlyJolt = (new TargetConstraintHasStatus());
         onlyJolt.status = TryGet<StatusEffectData>("Jolt");
         var targetMode = new TargetModeAll();
         se.targetMode = targetMode;
         targetMode.constraints = [onlyJolt];

     })
     );


        statusEffects.Add  // Status Effect for Jolted
            (new StatusEffectDataBuilder(this)
            .Create<StatusEffectJolted>("Jolt")
             .WithIconGroupName("health")
             .WithVisible(true)
             .WithIsStatus(true)
            .WithDoesDamage(true)
            .WithStackable(true)
            .WithOffensive(true)
            .WithTextInsert("{a}")
            .WithKeyword("jolt")
         .WithType("jolt")
            .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
            {
                data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;
                data.targetConstraints = new TargetConstraint[] { ScriptableObject.CreateInstance<TargetConstraintIsUnit>() };
                data.removeOnDiscard = true;
                data.applierOwner = default;
            })
            );


        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectSpicune>("Energy")
.WithIconGroupName("damage")
.WithText("Apply <{a}> <keyword=energy>")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("energy")
.WithType("energy")
     .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
     {

         data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;
         {
             data.targetConstraints = new TargetConstraint[]
                        {
        new TargetConstraintCanBeBoosted()

                        };

         };
     })

        

);

    

        statusEffects.Add(new StatusEffectDataBuilder(this)

.Create<StatusEffectSpice>("Spice2")
.WithIconGroupName("damage")
.WithVisible(true)
.WithIsStatus(true)
.WithStackable(true)
.WithOffensive(false)
.WithTextInsert("{a}")
.WithKeyword("spice2")
.WithType("spice2")
         .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
         {

             data.applyFormatKey = TryGet<StatusEffectData>("Shroom").applyFormatKey;


         })


       );




        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectWhileActiveXWithBoostableScriptableAmount>("Grand Maid")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
   var se = data as StatusEffectWhileActiveXWithBoostableScriptableAmount;
   se.scriptableAmount = new ScriptableAlliesWithTrait() { allies = true, trait = Get<TraitData>("Maid") };
   se.effectToApply = Get<StatusEffectData>("Ongoing Increase Attack");
   se.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
   se.eventPriority = 100;

}));













        //Unrelated StatusEFFECTS-------------------------------------
        //Unrelated StatusEFFECTS-------------------------------------
        //Unrelated StatusEFFECTS-------------------------------------
        //Unrelated StatusEFFECTS-------------------------------------



        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenCardMoves>("When Enemy Moves Apply Spice To Them")
.WithText("When an enemy moves, apply <{a}><keyword=spice> to them")
.SubscribeToAfterAllBuildEvent(d =>
{
    var data = (StatusEffectApplyXWhenCardMoves)d;
    data.effectToApply = TryGet<StatusEffectData>("Spice");
    data.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    data.whenEnemyMoves = true;
}

));


        statusEffects.Add(
StatusCopy("Heal & Cleanse (No Ping)", "Heal & Cleanse TEXT")
.WithText("Restore <{a}> <keyword=health>, and cleanse.")                                       //Since this effect is on Shade Serpent, we modify the description shown.
                                                                                    //Makes a copy of the Summon Fallow effect
                                                                                    //If that fails, then it uses no GUID-prefixing.
);


        statusEffects.Add(
StatusCopy("Cleanse", "Cleanse TEXT")
.WithText("Cleanse the target")                                       //Since this effect is on Shade Serpent, we modify the description shown.
                                                                                                //Makes a copy of the Summon Fallow effect
                                                                                                //If that fails, then it uses no GUID-prefixing.
);


        statusEffects.Add(
 new StatusEffectDataBuilder(this)
 .Create<StatusEffectInstantChangeStatsPermanent>("Perma counter-")
 .WithStackable(true)
 .WithCanBeBoosted(true)
   .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
   {
       ((StatusEffectInstantChangeStatsPermanent)data).counter = true;
       ((StatusEffectInstantChangeStatsPermanent)data).decrease = true;

   })
 );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantChangeStatsPermanent>("Perma damage+")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
    ((StatusEffectInstantChangeStatsPermanent)data).damage = true;
    ((StatusEffectInstantChangeStatsPermanent)data).increase = true;

})
);

        statusEffects.Add(
    new StatusEffectDataBuilder(this)
    .Create<StatusEffectInstantSetCounter>("Set Counter")
    .WithStackable(true)
    .WithCanBeBoosted(true)

        );

        statusEffects.Add(
StatusCopy("Reduce Attack", "Reduce AttackN")
.WithText("Reduce <keyword=attack> by <{a}>")                                       //Since this effect is on Shade Serpent, we modify the description shown.
                                                                                    //Makes a copy of the Summon Fallow effect
                                                                                    //If that fails, then it uses no GUID-prefixing.
);

        statusEffects.Add(
            new StatusEffectDataBuilder(this)
            .Create<StatusEffectTriggerWhenDamageType>("Charged Trigger")
            .WithIsReaction(true)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
            {
                ((StatusEffectTriggerWhenDamageType)data).triggerdamagetype = ("jolted");
                ((StatusEffectTriggerWhenDamageType)data).descColorHex = "F99C61";
                ((StatusEffectTriggerWhenDamageType)data).affectedBySnow = true;
            })
        );

        statusEffects.Add(
      new StatusEffectDataBuilder(this)
      .Create<StatusEffectTriggerWhenDamageType>("Charged Trigger Wtext")
      .WithIsReaction(true)
      .WithCanBeBoosted(false)
      .WithText("<keyword=ugoobershop.charged> Trigger")
      .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
      {
          ((StatusEffectTriggerWhenDamageType)data).triggerdamagetype = ("jolt");
          ((StatusEffectTriggerWhenDamageType)data).descColorHex = "F99C61";
          ((StatusEffectTriggerWhenDamageType)data).affectedBySnow = true;
      })
  );

        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantFullChargeRedrawBellCounter>("Full bell Charge")
.WithIsStatus(true)
.WithCanBeBoosted(true)
);

        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantSetCounter>("Set Full Counter")
.WithIsStatus(true)
.WithCanBeBoosted(true)
);

        statusEffects.Add(new StatusEffectDataBuilder(this)
  .Create<StatusEffectInstantIncreaseCounter>("Count Up Counter")
  .WithText("Count up <keyword=counter> by <{a}>")
.WithStackable(true)
.WithCanBeBoosted(true)
);


        statusEffects.Add(new StatusEffectDataBuilder(this)
       .Create<StatusEffectEXP>("Boosthelp")
.WithIsStatus(true)
.WithStackable(true)
.WithCanBeBoosted(true)
.WithOffensive(false)
);
        statusEffects.Add(new StatusEffectDataBuilder(this)
     .Create<StatusEffectEXP>("Unbalanced")
.WithIsStatus(true)
.WithStackable(true)
.WithCanBeBoosted(true)
.WithOffensive(false)
    .WithType("unbalanced")
);


        statusEffects.Add(new StatusEffectDataBuilder(this)
   .Create<StatusEffectEXP>("DurianAllergic")
.WithIsStatus(true)
.WithStackable(false)
.WithCanBeBoosted(false)
.WithOffensive(false)
.WithType("allergics")
);

        statusEffects.Add(new StatusEffectDataBuilder(this)
   .Create<StatusEffectEXP>("SELFISH")
.WithIsStatus(true)
.WithStackable(false)
.WithCanBeBoosted(false)
.WithOffensive(false)
.WithType("selfish")
);


        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectChangeTargetMode>("Mid Range")
.SubscribeToAfterAllBuildEvent(data =>
{
   var se = data as StatusEffectChangeTargetMode;
   se.targetMode = new TargetModeCenter();
}));

        statusEffects.Add(new StatusEffectDataBuilder(this)
            .Create<SpeedEffect2Data>("speed")
            .WithText("<keyword=ugoobershop.speed>")


            );



        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantSwapRows>("Column Push")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectInstantSwapRows;

    realData.eventPriority = 1;
}

)

);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantSwapToOtherRow>("Column Swap")
.WithText("<keyword=ugoobershop.swap>")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectInstantSwapToOtherRow;

    realData.eventPriority = 1;
}

)

);

        statusEffects.Add(new StatusEffectDataBuilder(this)

     .Create<StatusEffectEXP>("ack")
     .WithType("paint")
     );
        statusEffects.Add(new StatusEffectDataBuilder(this)

      .Create<StatusEffectEXP>("Notvisible")
      .WithIconGroupName("counter")
      .WithVisible(false)
      .WithIsStatus(true)
      .WithStackable(true)
      .WithOffensive(false)
      .WithType("inkfull")
      );
     




        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectChangeTargetMode>("Piercer")
.WithCanBeBoosted(false)
.WithType("pierce")
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectChangeTargetMode;


    realData.targetMode = ScriptableObject.CreateInstance<TargetModePierce>();

}));

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectChangeTargetMode>("Wideshot")
.WithCanBeBoosted(false)
.WithType("wideshot")
.SubscribeToAfterAllBuildEvent(data =>
{
  var realData = data as StatusEffectChangeTargetMode;


  realData.targetMode = ScriptableObject.CreateInstance<TargetModeSlash2>();

}));


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectAlternateTrait>("Slash and Poke")
.WithText("Switch between <keyword=ugoobershop.wideshot> and <keyword=ugoobershop.pierce>")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
 var realData = data as StatusEffectAlternateTrait;

    realData.trait = TryGet<TraitData>("Wideshot");
    realData.traits = new TraitData[] {TryGet<TraitData>("Wideshot"), TryGet<TraitData>("Pierce") };
  
}));



 


     

        statusEffects.Add(new StatusEffectDataBuilder(this)

  .Create<StatusEffectEXP>("owntempoing")
  .WithText("Cannot gain <keyword=frenzy>")
  .WithStackable(true)
  .WithIsStatus(true)
  .WithOffensive(false)
  .WithType("unfrenzy")

          );

        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectAppearOnTopNoMatterWhat>("Super Ace")
.WithStackable(false)
.WithCanBeBoosted(false)

);

      
        statusEffects.Add(new StatusEffectDataBuilder(this)
.Create<StatusEffectChangeTargetMode>("Hit Everything")
.WithType("nuke")
.SubscribeToAfterAllBuildEvent(data =>
{
var se = data as StatusEffectChangeTargetMode;
se.targetMode = new TargetModeTrueAll();
}));


        statusEffects.Add(new StatusEffectDataBuilder(this)

    .Create<StatusEffectEXP>("Shop Points")
    .WithIconGroupName("counter")
    .WithVisible(false)
    .WithIsStatus(true)
    .WithStackable(true)
    .WithOffensive(false)
    .WithType("shop")
    );

      


        //ITEM MERCHANT STUFF----------------------------------------------------------

        statusEffects.Add(
new StatusEffectDataBuilder(this)
  .Create<StatusEffectInstantItemShop>("Item Shop Appear")

   .SubscribeToAfterAllBuildEvent(data =>
   {
       var realData = data as StatusEffectInstantItemShop;

     
   })
   );
        statusEffects.Add(StatusCopy("When Spice Or Shell Applied To Self Shroom To RandomEnemy", "Shop Acti")

.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
var se = data as StatusEffectApplyXWhenYAppliedTo;
se.whenAppliedTypes = new string[] { "shop" };
se.whenAppliedToFlags = StatusEffectApplyX.ApplyToFlags.Self;
se.effectToApply = TryGet<StatusEffectData>("Sacrifice Ally");
    se.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    se.mustReachAmount = true;
se.targetMustBeAlive = false;
se.textKey = null;
    se.eventPriority = 1000;
}));

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenDeployed>("Dep Shop Points")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenDeployed;

realData.effectToApply = TryGet<StatusEffectData>("Shop Points");
realData.eventPriority = 100;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
realData.whenSelfDeployed = true;
})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenDeployed>("Item Shop When Dep")
.WithText("Hehe, why hello traveller, the roaches call to you... (Tap to challenge).")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXWhenDeployed;

    realData.effectToApply = TryGet<StatusEffectData>("Item Shop Appear");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    realData.whenSelfDeployed = true;
    realData.targetMustBeAlive = true;
    realData.queue = true;
})
);
        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenDeployed>("Block Injector")
.WithText("When an ally is deployed, apply <{a}><keyword=attack> and <keyword=block> to them.")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
   var realData = data as StatusEffectApplyXWhenDeployed;

   realData.effectToApply = TryGet<StatusEffectData>("Block and Attack");
   realData.eventPriority = 5;
   realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Target;
   realData.whenAllyDeployed = true;
   realData.whenSelfDeployed = true;
})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
  .Create<StatusEffectInstantMultiple>("Block and Attack")

   .SubscribeToAfterAllBuildEvent(data =>
   {
       var realData = data as StatusEffectInstantMultiple;

       realData.effects = new StatusEffectInstant[]
   {
     TryGet<StatusEffectInstant>("Blockinsta"),
     TryGet<StatusEffectInstant>("Increase Attack")
   };
   })
   );


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantApplyEffect>("Blockinsta")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
   var realData = data as StatusEffectInstantApplyEffect;

   realData.eventPriority = 1;
   realData.effectToApply = TryGet<StatusEffectData>("Block");
}));


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenDeployed>("Deploy extra health")
.WithText("When an ally is deployed, apply <{a}><keyword=health> to them.")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenDeployed;

realData.effectToApply = TryGet<StatusEffectData>("Increase Max Health");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Target;
realData.whenAllyDeployed = true;
realData.whenSelfDeployed = true;
})
);


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenAllyIsHit>("Spice when hit equal")
.WithText("When an ally is hit, apply <{a}><keyword=spice> to them.")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
 var realData = data as StatusEffectApplyXWhenAllyIsHit;

 realData.effectToApply = TryGet<StatusEffectData>("Spice");
 realData.eventPriority = 5;
 realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Target;
   realData.targetMustBeAlive = true;
})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenRedrawHit>("Count down all allies bell")
.WithText("When <Redraw Bell> is hit, count down allies by <{a}>")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenRedrawHit;

realData.effectToApply = TryGet<StatusEffectData>("Reduce Counter");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Allies;

})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK1")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXInstant;

realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
script.amount = 1;
((StatusEffectApplyX)data).scriptableAmount = script;

})
);
        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK2")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 2;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK3")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 3;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);

        statusEffects.Add(
      new StatusEffectDataBuilder(this)
      .Create<StatusEffectApplyXInstant>("ATK4")
      .WithStackable(true)
      .WithCanBeBoosted(false)
      .SubscribeToAfterAllBuildEvent(data =>
      {
          var realData = data as StatusEffectApplyXInstant;

          realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
          realData.eventPriority = 5;
          realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
          var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
          script.amount = 4;
          ((StatusEffectApplyX)data).scriptableAmount = script;

      })
      );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK5")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 5;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK6")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 6;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);
        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK7")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 7;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXInstant>("ATK8")
.WithStackable(true)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
    var realData = data as StatusEffectApplyXInstant;

    realData.effectToApply = TryGet<StatusEffectData>("Set Attack");
    realData.eventPriority = 5;
    realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
    var script = ScriptableObject.CreateInstance<ScriptableFixedAmount>();
    script.amount = 8;
    ((StatusEffectApplyX)data).scriptableAmount = script;

})
);



        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectInstantApplyRandom>("Board Randomer2")
.WithText("Every turn, change <keyword=attack> randomly from 1-8 for everything on the board")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
{
    ((StatusEffectInstantApplyRandom)data).possibleEffects =
      [
                   Get<StatusEffectData>("ATK1"),
                    Get<StatusEffectData>("ATK2"),
                     Get<StatusEffectData>("ATK3"),
                      Get<StatusEffectData>("ATK4"),
                       Get<StatusEffectData>("ATK5"),
                        Get<StatusEffectData>("ATK6"),
                         Get<StatusEffectData>("ATK7"),
                         Get<StatusEffectData>("ATK8")



    ];
}
));

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXEveryTurn>("Board Randomer")
.WithText("Every turn, change <keyword=attack> randomly from 1-8 for everything on the board")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXEveryTurn;

realData.effectToApply = TryGet<StatusEffectData>("Board Randomer2");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Allies| ApplyToFlags.Enemies;
    realData.queue = true;

})
);



        statusEffects.Add(
new StatusEffectDataBuilder(this)
    .Create<StatusEffectApplyXWhenWin>("Add Block InjectionI")
    .WithText("<keyword=ugoobershop.reward> <card=ugoobershop.Block Injection>")
    .WithCanBeBoosted(false)
    .WithTextInsert("")
     .SubscribeToAfterAllBuildEvent(data =>
     {
         var realData = data as StatusEffectApplyXWhenWin;

         realData.effectToApply = TryGet<StatusEffectData>("Add Block Injection");
         realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
         realData.eventPriority = 1;

     }
         ));

        statusEffects.Add(
          new StatusEffectDataBuilder(this)
          .Create<StatusEffectInstantAddDeck>("Add Block Injection")
          .WithStackable(false)
          .WithCanBeBoosted(false)
          .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
          {
              ((StatusEffectInstantAddDeck)data).card = Get<CardData>("Block Injection");
              CardDiscoverSystem.instance.DiscoverCard("ugoobershop.Block Injection");
            

          })
          );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXOnCardPlayed>("Bell Redraw")
.WithText("Recharge the <Redraw Bell>")
.WithStackable(true)
.WithCanBeBoosted(true)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXOnCardPlayed;

realData.effectToApply = TryGet<StatusEffectData>("Full bell Charge");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
realData.targetMustBeAlive = true;
realData.queue = true;
})
);

        statusEffects.Add(
     StatusCopy("Reduce Attack", "Reduce Attacktxt")
     .WithText("Reduce <keyword=attack> by <{a}>.")

     );


        statusEffects.Add(
new StatusEffectDataBuilder(this)
  .Create<StatusEffectApplyXWhenWin>("Add Energy BellI")
  .WithText("<keyword=ugoobershop.reward> <card=ugoobershop.Energy Bell>")
  .WithCanBeBoosted(false)
   .SubscribeToAfterAllBuildEvent(data =>
   {
       var realData = data as StatusEffectApplyXWhenWin;

       realData.effectToApply = TryGet<StatusEffectData>("Add Energy Bell");
       realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
       realData.eventPriority = 1;

   }
       ));

        statusEffects.Add(
          new StatusEffectDataBuilder(this)
          .Create<StatusEffectInstantAddDeck>("Add Energy Bell")
          .WithStackable(false)
          .WithCanBeBoosted(false)
          .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
          {
              ((StatusEffectInstantAddDeck)data).card = Get<CardData>("Energy Bell");
              CardDiscoverSystem.instance.DiscoverCard("ugoobershop.Energy Bell");


          })
          );


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenWin>("Add Spicy BottleI")
.WithText("<keyword=ugoobershop.reward> <card=ugoobershop.Spicy Bottle>")
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
  var realData = data as StatusEffectApplyXWhenWin;

  realData.effectToApply = TryGet<StatusEffectData>("Add Spicy Bottle");
  realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
  realData.eventPriority = 1;

}
  ));

        statusEffects.Add(
          new StatusEffectDataBuilder(this)
          .Create<StatusEffectInstantAddDeck>("Add Spicy Bottle")
          .WithStackable(false)
          .WithCanBeBoosted(false)
          .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
          {
              ((StatusEffectInstantAddDeck)data).card = Get<CardData>("Spicy Bottle");
              CardDiscoverSystem.instance.DiscoverCard("ugoobershop.Spicy Bottle");


          })
          );

        statusEffects.Add(
         new StatusEffectDataBuilder(this)
         .Create<StatusEffectApplyXWhenAlliesAttack>("Increase when ally atk")
         .WithText("When an ally attacks, increase own effects by 1")
         .WithStackable(false)
         .WithCanBeBoosted(false)
         .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
         {

             var realData = data as StatusEffectApplyXWhenAlliesAttack;

               realData.effectToApply = TryGet<StatusEffectData>("Increase Effects");
                realData.eventPriority = 5;
                realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
            

         })
         );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenWin>("Add Strawberry LunchboxI")
.WithText("<keyword=ugoobershop.reward> <card=ugoobershop.Strawberry Lunchbox>")
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenWin;

realData.effectToApply = TryGet<StatusEffectData>("Add Strawberry Lunchbox");
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
realData.eventPriority = 1;

}
));

        statusEffects.Add(
          new StatusEffectDataBuilder(this)
          .Create<StatusEffectInstantAddDeck>("Add Strawberry Lunchbox")
          .WithStackable(false)
          .WithCanBeBoosted(false)
          .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
          {
              ((StatusEffectInstantAddDeck)data).card = Get<CardData>("Strawberry Lunchboxe");
              CardDiscoverSystem.instance.DiscoverCard("ugoobershop.Strawberry Lunchbox");


          })
          );

        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenDrawn>("Ally Randomer")
.WithText("When drawn, change <keyword=attack> randomly from 1-8 for all allies.")
.WithStackable(false)
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenDrawn;

realData.effectToApply = TryGet<StatusEffectData>("Board Randomer2");
realData.eventPriority = 5;
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Allies;
realData.queue = true;

})
);


        statusEffects.Add(
new StatusEffectDataBuilder(this)
.Create<StatusEffectApplyXWhenWin>("Add Chaos TomeI")
.WithText("<keyword=ugoobershop.reward> <card=ugoobershop.Chaos Tome>")
.WithCanBeBoosted(false)
.SubscribeToAfterAllBuildEvent(data =>
{
var realData = data as StatusEffectApplyXWhenWin;

realData.effectToApply = TryGet<StatusEffectData>("Add Chaos Tome");
realData.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
realData.eventPriority = 1;

}
));

        statusEffects.Add(
          new StatusEffectDataBuilder(this)
          .Create<StatusEffectInstantAddDeck>("Add Chaos Tome")
          .WithStackable(false)
          .WithCanBeBoosted(false)
          .SubscribeToAfterAllBuildEvent(delegate (StatusEffectData data)
          {
              ((StatusEffectInstantAddDeck)data).card = Get<CardData>("Chaos Tome");
              CardDiscoverSystem.instance.DiscoverCard("ugoobershop.Chaos Tome");


          })
          );

        cards = new List<CardDataBuilder>();


        //SASHA END----------------------------------------------------

        //FRIENDS!!!-----------------------------------------------------

    


        //Item Merchant-----------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Item Merchant", "Raui")
.SetSprites("REUI.png", "REUIBG.png")
.SetStats(10000, null, 0)
.WithCardType("Miniboss")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

  data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                          {


};
  data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                          {
                              SStack("Item Shop When Dep",1),SStack("Shop Acti",10),SStack("Dep Shop Points",5)
};
  data.traits = new List<CardData.TraitStacks>

  {
       CreateTraitStack("Backline", 1)
  };

})
);
        //------------------------------------------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Block InjectionC", "Block Injection")
.SetSprites("BLOCKEJI.png", "BLOCKEJI BG.png")
.SetStats(10000, null, 0)
.WithCardType("Clunker")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                            {


};
data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                            {
                                SStack("ELU",1000), SStack("Scrap",1000),SStack("Block Injector",1),SStack("Add Block InjectionI",1)
};
data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Backline", 1)
};
  
})
);

        cards.Add(
new CardDataBuilder(this).CreateItem("Block Injection", "Block Injection")
.SetSprites("BLOCKEJI.png", "BLOCKEJI BG.png")
.SetStats(null, null)
.WithCardType("Item")
.WithFlavour("Button smells like durian")
.NeedsTarget(true)
.CanPlayOnHand(true)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

 data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                {
SStack("Block",3), SStack("Increase Max Counter",1),SStack("Reduce Attacktxt",1)

};
 data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                {
                             
};
 data.traits = new List<CardData.TraitStacks>

{
   CreateTraitStack("Consume", 1)
};

})
);
        //------------------------------------------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Energy BellC", "Energy Bell")
.SetSprites("BELLYENE.png", "BELLYENE BG.png")
.SetStats(10000, null, 0)
.WithCardType("Clunker")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                {


};
data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                {
                                SStack("ELU",1000), SStack("Scrap",1000),SStack("Count down all allies bell",2),SStack("Add Energy BellI",1)
};
data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Backline", 1)
};

})
);

        cards.Add(
new CardDataBuilder(this).CreateItem("Energy Bell", "Energy Bell")
.SetSprites("BELLYENE.png", "BELLYENE BG.png")
.SetStats(null,null)
.WithCardType("Item")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                    {


};
data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                    {
             SStack("Bell Redraw",1), SStack("Uses",2)          
};
data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Noomlin", 1),  CreateTraitStack("Reliable", 1)
};

})
);
        //------------------------------------------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Spicy BottleC", "Spicy Bottle")
.SetSprites("SPICYBOTTLE.png", "SPICYBOTTLE BG.png")
.SetStats(10000, null, 0)
.WithCardType("Clunker")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

    data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                    {


    };
    data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                    {
                                SStack("ELU",1000), SStack("Scrap",1000),SStack("Spice when hit equal",2),SStack("Add Spicy BottleI",1)
    };
    data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Backline", 1)
};

})
);


        cards.Add(
new CardDataBuilder(this).CreateItem("Spicy Bottle", "Spicy Bottle")
.SetSprites("SPICYBOTTLE.png", "SPICYBOTTLE BG.png")
.SetStats(null,null)
.WithCardType("Item")
.WithFlavour("Button smells like durian")

.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                               {
SStack("Spice",6)

};
data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                               {
                               
};
data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Consume", 1), CreateTraitStack("Barrage", 1)
};

})
);
        //------------------------------------------------------------------------------------

        cards.Add(
new CardDataBuilder(this).CreateUnit("Strawberry LunchboxC", "Strawberry Lunchbox")
.SetSprites("STRAWBERRYLUNCH.png", "STRAWBERRYLUNCH BG.png")
.SetStats(10000, null, 0)
.WithCardType("Clunker")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

  data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                  {


  };
  data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                  {
                                SStack("ELU",1000), SStack("Scrap",1000),SStack("Deploy extra health",3),SStack("Add Strawberry LunchboxI",1)
  };
  data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Backline", 1)
};

})
);


        cards.Add(
new CardDataBuilder(this).CreateItem("Strawberry Lunchbox", "Strawberry Lunchbox")
.SetSprites("STRAWBERRYLUNCH.png", "STRAWBERRYLUNCH BG.png")
.SetStats(null,0)
.WithCardType("Item")
.WithFlavour("Button smells like durian")
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

 data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                    {
SStack("Increase Max Health",1)

};
 data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                    {
               SStack("MultiHit",2),SStack("Increase when ally atk",1)
};
 data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Consume", 1), CreateTraitStack("Aimless", 1)
};

})
);
        //------------------------------------------------------------------------------------

        cards.Add(
new CardDataBuilder(this).CreateUnit("Chaos TomeC", "Chaos Tome")
.SetSprites("CHAOS TOME.png", "CHAOS TOME BG.png")
.SetStats(10000, null, 0)
.WithCardType("Clunker")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                    {


};
data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                    {
                                SStack("ELU",1000), SStack("Scrap",1000),SStack("Board Randomer",1),SStack("speed",1),SStack("Add Chaos TomeI",1)
};
data.traits = new List<CardData.TraitStacks>

{
     CreateTraitStack("Backline", 1)
};

})
);

        cards.Add(
new CardDataBuilder(this).CreateItem("Chaos Tome", "Chaos Tome")
.SetSprites("CHAOS TOME.png", "CHAOS TOME BG.png")
.SetStats(null, null)
.WithCardType("Item")
.WithText("<keyword=ugoobershop.unplayable>")
.WithFlavour("Button smells like durian")
.NeedsTarget(true)
.CanPlayOnFriendly(false)
.CanPlayOnBoard(false)
.CanPlayOnEnemy(false)
.CanPlayOnHand(false)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

 data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                                        {


};
 data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                        {
           SStack("Ally Randomer",1)                   
};
 data.traits = new List<CardData.TraitStacks>

{
  
};

})
);

        //Clunker Merchant-----------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Clunker Merchant", "Clo-Co")
.SetSprites(".png", " BG.png")
.SetStats(10000, null, 0)
.WithCardType("Miniboss")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.WithValue(87)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

    data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                            {


  };
    data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                            {
  };
    data.traits = new List<CardData.TraitStacks>

    {
        CreateTraitStack("Backline", 1)
    };

})
);


        //Money Merchant-----------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Money Merchant", "Wellingtea")
.SetSprites(".png", " BG.png")
.SetStats(10000, null, 0)
.WithCardType("Miniboss")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.WithValue(87)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

    data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                            {


  };
    data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                            {
  };
    data.traits = new List<CardData.TraitStacks>

    {
         CreateTraitStack("Backline", 1)
    };

})
);

        //Crown Merchant-----------------------------------------------------
        cards.Add(
new CardDataBuilder(this).CreateUnit("Crown Merchant", "Charlotte")
.SetSprites(".png", " BG.png")
.SetStats(10000, null, 0)
.WithCardType("Miniboss")
.WithFlavour("Button smells like durian")
.NeedsTarget(false)
.WithValue(87)
.SubscribeToAfterAllBuildEvent(delegate (CardData data)

{

    data.attackEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                                                            {


  };
    data.startWithEffects = new CardData.StatusEffectStacks[] //Manually set Shade Serpent's effects to the desired effect... when the time is right.
                            {
  };
    data.traits = new List<CardData.TraitStacks>

    {
         CreateTraitStack("Backline", 1)
    };

})
);

      

        cardUpgrades = new List<CardUpgradeDataBuilder>();










        traitEffects = new List<TraitDataBuilder>();



        traitEffects.Add(new TraitDataBuilder(this)
.Create("Blindshot")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("bshot");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Hit Truly Random Target") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Midrange")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("mid");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Mid Range") };
    trait.overrides = new TraitData[] { Get<TraitData>("Aimless"), Get<TraitData>("Longshot"), Get<TraitData>("Barrage")};
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Speed")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("speed");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("speed") };
}));


        traitEffects.Add(new TraitDataBuilder(this)
.Create("Enhanceself")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("enhance");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("E1"), Get<StatusEffectData>("E2")};
}));


        traitEffects.Add(new TraitDataBuilder(this)
.Create("Attackefffect")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("attack");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("A1"), Get<StatusEffectData>("A2") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Stallefffect")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("stall");
trait.effects = new StatusEffectData[] {  Get<StatusEffectData>("S2"), Get<StatusEffectData>("S3") };
}));
        traitEffects.Add(new TraitDataBuilder(this)
.Create("Passive")

.SubscribeToAfterAllBuildEvent(
(trait) =>
{
  trait.keyword = Get<KeywordData>("passifive");
  trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Hit All Passive2") };
    trait.overrides= new TraitData[] { Get<TraitData>("Aimless"), Get<TraitData>("Longshot"), Get<TraitData>("Barrage"), Get<TraitData>("Midrange") };
}));


        traitEffects.Add(new TraitDataBuilder(this)
.Create("Passive2")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("passifive");

}));
        traitEffects.Add(new TraitDataBuilder(this)
.Create("Shellyc")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("shellyc");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Shell to attacker now") };
}));

        //OLD STUFF---------------------------------------------------------------------------------------------------------------



        traitEffects.Add(new TraitDataBuilder(this)
.Create("Notbothered")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("unbothered");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Owntempo"), Get<StatusEffectData>("Owntempo2") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Taunted")
.SubscribeToAfterAllBuildEvent(
 (trait) =>
 {
     trait.keyword = Get<KeywordData>("taunted");
     trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Hit All Taunt2")};
     trait.overrides = new TraitData[] { Get<TraitData>("Aimless"), Get<TraitData>("Longshot"), Get<TraitData>("Barrage"), Get<TraitData>("Midrange"), Get<TraitData>("Bombard 1"), Get<TraitData>("Bombard 2") };
 }));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Retain")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("retain");

}));

        traitEffects.Add(new TraitDataBuilder(this)
 .Create("Taunt")
 .SubscribeToAfterAllBuildEvent(
  (trait) =>
  {
      trait.keyword = Get<KeywordData>("taunt");
      trait.effects = new StatusEffectData[] { Get<StatusEffectData>("While Active Taunted To Enemies") };
  }));
        traitEffects.Add(new TraitDataBuilder(this)
.Create("Tauntn")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("taunt");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("While Active Taunted To Enemies") };
}));

        //NEW TRAITS 2--------------------------------------------



        traitEffects.Add(new TraitDataBuilder(this)
.Create("Eberryblade")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("berryblade");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("On Hit Equal Heal To FrontAllyNtext") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Exspice")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("extraspice");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("double spice when spiced") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Shover")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("shove");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("On hit shove") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Swapper")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("swap");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("On hit shove") };
}));


        traitEffects.Add(new TraitDataBuilder(this)
.Create("Energyorganics")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("energyconvert");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Convert energy to Spice")};
}));
        traitEffects.Add(new TraitDataBuilder(this)
.Create("Energyshellic")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
 trait.keyword = Get<KeywordData>("energyshellic");
 trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Convert energy to Shell") };
}));

        

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Pierce")
   .WithOverrides(
                    TryGet<TraitData>("Barrage"),
                    TryGet<TraitData>("Longshot"),
                    TryGet<TraitData>("Aimless")
                )
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("pierce");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Piercer") };
    trait.overrides = new TraitData[] { TryGet<TraitData>("Wideshot") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Wideshot")
   .WithOverrides(
                   TryGet<TraitData>("Barrage"),
                    TryGet<TraitData>("Longshot"),
                    TryGet<TraitData>("Aimless")
                )
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("wideshot");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Wideshot") };
    trait.overrides = new TraitData[] { TryGet<TraitData>("Pierce") };
}));

        traitEffects.Add(new TraitDataBuilder(this)
.Create("Reliable")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("reliable");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Super Ace") };
}));


        

                    traitEffects.Add(new TraitDataBuilder(this)
.Create("Nuke")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
    trait.keyword = Get<KeywordData>("nuke");
    trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Hit Everything") };
}));






  



        traitEffects.Add(new TraitDataBuilder(this)
.Create("Unbalanced")
.SubscribeToAfterAllBuildEvent(
(trait) =>
{
trait.keyword = Get<KeywordData>("thinkmiku");
trait.effects = new StatusEffectData[] { Get<StatusEffectData>("Unbalanced") };
}));

     





        //Code is part of the CreateModAssets() or similar. This code must run before base.Load() in Load().
        keywords = new List<KeywordDataBuilder>();

        keywords.Add(
new KeywordDataBuilder(this)
.Create("friendlyexplodei")                               //The internal name for the upgrade.
.WithTitle("Friendly Explosion")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(0.90f, 0.7f, 0f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("When destroyed, deal damage to all allies.") //Format is body|note.
.WithNoteColour(new Color(0.85f, 0f, 0f))  //Somewhat teal
.WithBodyColour(new Color(0.2f, 0.5f, 0.5f))       //Cyan-ish
.WithCanStack(true)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("teamup")
.WithTitle("Team Up!")
.WithShowName(true)
.WithDescription("Has <keyword=frenzy> equal to amount of allies with the trait <Team Up!>")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("boneb")
.WithTitle("Bone's Blessing")
.WithShowName(true)
.WithDescription("When an <Item> is played, apply 1 <keyword=bone> to self")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("boneyc")
.WithTitle("Boney Curse")
.WithShowName(true)
.WithDescription("When hit, apply <keyword=bone> to the attacker")
.WithCanStack(true)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("thinkmiku")
.WithTitle("Thinking Miku")
.WithShowName(true)
.WithDescription("Cannot equip <Balance Charm> or <Jimbo Charm>")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("overlll")
.WithTitle("Withering Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, instead apply <keyword=overload> to ally in ahead/behind and a random enemy in the row.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("insp")
.WithTitle("Inspiration")
.WithShowName(true)
.WithDescription("If applied with any status debuffs, apply <keyword=null> to allies")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("ppaint")
.WithTitle("Pink Paint")
.WithShowName(true)
.WithDescription("If applied with <keyword=null>, increase own <keyword=health> instead.")
.WithCanStack(false)
);





        keywords.Add(
new KeywordDataBuilder(this)
.Create("mixymoe")
.WithTitle("Mixyminimo's Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, instead apply either <keyword=spice>,<keyword=shell>,+<keyword=attack>,restore <keyword=health> or <keyword=weakness> to allies in the row| Status obtained for each card is random.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("extremefragile")
.WithTitle("SUPER Fragile")
.WithShowName(true)
.WithDescription("Dies in one hit, no matter the <keyword=health> or <keyword=scrap>")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("plain")
.WithTitle("Plain")
.WithShowName(true)
.WithDescription("Cant gain <Paint> traits.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("triggerpain")
.WithTitle("Trigger Paint")
.WithShowName(true)
.WithDescription("If applied with <keyword=null>, trigger instead.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("reliable")
.WithTitle("Reliable")
.WithShowName(true)
.WithDescription("When drawing a new hand, this card will always appear.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("selfish")
.WithTitle("Selfish")
.WithShowName(true)
.WithDescription("<Skullmist Tea> and <Forging Stove> cannot be played on this card")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("itemcurse")
.WithTitleColour(new Color(0.50f, 0f, 0.85f))
.WithTitle("Cursed Body")
.WithShowName(true)
.WithDescription("<Items> with <keyword=attack> cannot damage this card| Items also don't count as hits.")
.WithCanStack(false)
);



        keywords.Add(
new KeywordDataBuilder(this)
.Create("teethed")
.WithTitleColour(new Color(0.50f, 0.50f, 0.85f))
.WithTitle("Teethed")
.WithShowName(true)
.WithDescription("When destroyed, deploy <card=ugoobershop.Funny Teeth> with <keyword=attack> equal to the amount of <keyword=bone> this unit has")
.WithCanStack(false)
);






        keywords.Add(
new KeywordDataBuilder(this)
.Create("bshot")
.WithTitleColour(new Color(0.50f, 0.50f, 0.85f))
.WithTitle("Blindshot")
.WithShowName(true)
.WithDescription("Hits a random enemy in any row.")
.WithCanStack(false)
);

        keywords.Add(
     new KeywordDataBuilder(this)
     .Create("shellyc")
     .WithTitle("Shelly Curse")
     .WithShowName(true)
     .WithDescription("When hit, apply <keyword=shell> to the attacker")
     .WithCanStack(true)
     );



        keywords.Add(
new KeywordDataBuilder(this)
.Create("allergic")
.WithTitle("Durian and Mime Hater")
.WithShowName(true)
.WithDescription("Cannot equip <Durian Charm>, and <Mime Charm>")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("cstate")
.WithTitle("Cold State")
.WithShowName(true)
.WithDescription("While active, apply <keyword=cold> to cards in your hand.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("wstate")
.WithTitle("Warm State")
.WithShowName(true)
.WithDescription("While active, apply <keyword=warm> to cards in your hand.")
.WithCanStack(false)
);

        keywords.Add(
 new KeywordDataBuilder(this)
 .Create("nuke")
 .WithTitle("Nuke")
 .WithShowName(true)
 .WithDescription("Hits everything on the board.")
 .WithCanStack(false)
 );

        keywords.Add(
new KeywordDataBuilder(this)
.Create("reliable")
.WithTitle("Reliable")
.WithShowName(true)
.WithDescription("When drawing a new hand, this card will always appear.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("wideshot")
.WithTitle("Wideshot")
.WithShowName(true)
.WithDescription("Also hits the unit on the opposite row of the target.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("pierce")
.WithTitle("Pierce")
.WithShowName(true)
.WithDescription("Also hits the unit behind the target.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("green")
.WithTitle("Green Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, apply <keyword=shroom> to a random enemy instead.")
.WithCanStack(false)
);



        keywords.Add(
new KeywordDataBuilder(this)
.Create("blue")
.WithTitle("Blue Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, apply <keyword=snow> to a random enemy in the row instead.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("brown")
.WithTitle("Brown Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, gain <keyword=shell> instead.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("red")
.WithTitle("Red Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, gain <keyword=spice> instead.")
.WithCanStack(false)
);



        keywords.Add(
new KeywordDataBuilder(this)
.Create("yellow")
.WithTitle("Yellow Paint")
.WithShowName(true)
.WithDescription("When applied with <keyword=null>, count down <keyword=counter> instead.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("energyshellic")
.WithTitle("Eneshellic")
.WithShowName(true)
.WithDescription("When applied with <keyword=energy>'d gain <keyword=shell> instead. | If unit already has Eneganic, Eneganic takes priority")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("energyconvert")
.WithTitle("Eneganic")
.WithShowName(true)
.WithDescription("When applied with <keyword=energy>'d gain <keyword=spice> instead.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("swap")
.WithTitle("Swap")
.WithShowName(true)
.WithDescription("Swap positions with the card within the other row.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("extraspice")
.WithTitle("Spice Infusion")
.WithShowName(true)
.WithDescription("When <keyword=spice>'d gain equal <keyword=spice2>.")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("berryblade")
.WithTitle("Berry Enchanted")
.WithShowName(true)
.WithDescription("Restore <keyword=health> to front ally equal to damage dealt")
.WithCanStack(false)
);

        keywords.Add(
 new KeywordDataBuilder(this)
 .Create("bind")
 .WithTitle("Binded")
 .WithShowName(true)
 .WithDescription("Does not leave your hand when played | This effect cannot be removed.")
 .WithCanStack(false)
 );

        keywords.Add(
       new KeywordDataBuilder(this)
       .Create("shellyc")
       .WithTitle("Shelly Curse")
       .WithShowName(true)
       .WithDescription("When hit, apply <keyword=shell> to the attacker")
       .WithCanStack(true)
       );

        keywords.Add(
            new KeywordDataBuilder(this)
            .Create("charged")
            .WithTitle("Trigger Box")
            .WithShowName(true)
            .WithDescription("Trigger when an enemy takes <keyword=jolt> damage")
            );

        keywords.Add(
new KeywordDataBuilder(this)
.Create("passifive")
.WithTitle("Passive")
.WithShowName(true)
.WithDescription("Unable to attack anything")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("shove")
.WithTitle("Shove")
.WithShowName(true)
.WithDescription("Pushes target to other row | if the neighbouring row is full, it will perform a Swap instead")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("mid")
.WithTitle("Mid Range")
.WithShowName(true)
.WithDescription("Hits the middle enemy in the row. | Will hit normally if there are no enemies in middle of the row.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("swaptech")
.WithTitle("Tip: Swap")
.WithShowName(true)
.WithDescription("When swapping with an ally, the ally that was swapped keeps the gem until selected or moved by the player, but cannot gain a new gem unless placed or moved within the same row.")
.WithCanStack(false)
);


        keywords.Add(
new KeywordDataBuilder(this)
.Create("speed")
.WithTitle("Speed")
.WithShowName(true)
.WithDescription("Always triggers before any unit.")
.WithCanStack(false)
);

        keywords.Add(
  new KeywordDataBuilder(this)
  .Create("enhance")
  .WithTitle("Sapphire Active")
  .WithShowName(true)
  .WithDescription("Insert name's effect is active")
  .WithCanStack(false)
  );

        keywords.Add(
new KeywordDataBuilder(this)
.Create("stall")
.WithTitle("Jade Active")
.WithShowName(true)
.WithDescription("Insert name's effect is active")
.WithCanStack(false)
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("attack")
.WithTitle("Ruby Active")
.WithShowName(true)
.WithDescription("Insert name's effect is active")
.WithCanStack(false)
);


        //OLD KEYWORDS----------------------------------------------------------------------------------


        keywords.Add(
new KeywordDataBuilder(this)
.Create("unbothered")                               //The internal name for the upgrade.
.WithTitle("Own Tempo")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(0.7f, 7f, 0.1f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("Cannot gain <keyword=frenzy> or <keyword=ex> in battle") //Format is body|note.
.WithNoteColour(new Color(0.5f, 0.4f, 0f))  //Somewhat teal
.WithBodyColour(new Color(0.5f, 0.4f, 0f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);

        keywords.Add(
          new KeywordDataBuilder(this)
          .Create("taunted")
          .WithTitle("Taunted")
          .WithShowName(true)
          .WithDescription("Target only enemies with <keyword=ugoobershop.taunt>|Hits them all!")
          .WithCanStack(false)
          );

        keywords.Add(
         new KeywordDataBuilder(this)
         .Create("taunt")
         .WithTitle("Taunt")
         .WithShowName(true)
         .WithDescription("All enemies are <keyword=ugoobershop.taunted>")
         .WithCanStack(false)
         );



        keywords.Add(
new KeywordDataBuilder(this)
.Create("retain")                               //The internal name for the upgrade.
.WithTitle("Retain")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(0.50f, 0.50f, 0.85f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("Cannot be discarded.") //Format is body|note.
.WithNoteColour(new Color(0.85f, 0.44f, 0.85f))  //Somewhat teal
.WithBodyColour(new Color(0.2f, 0.5f, 0.5f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);
        keywords.Add(
    new KeywordDataBuilder(this)
    .Create("special")                               //The internal name for the upgrade.
    .WithTitle("Special Trigger")                            //The in-game name for the upgrade.
    .WithTitleColour(new Color(0.85f, 0.44f, 0.85f)) //Light purple on the title of the keyword pop-up
    .WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
    .WithDescription("This card has a hidden effect with a hidden trigger to activate") //Format is body|note.
    .WithNoteColour(new Color(0.85f, 0.44f, 0.85f))  //Somewhat teal
    .WithBodyColour(new Color(0.2f, 0.5f, 0.5f))       //Cyan-ish
    .WithCanStack(false)                             //The keyword does not show its stack number.
    );

        keywords.Add(
 new KeywordDataBuilder(this)
 .Create("unplayable")                               //The internal name for the upgrade.
 .WithTitle("Unplayable")                            //The in-game name for the upgrade.
 .WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
 .WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
 .WithDescription("Cannot be played") //Format is body|note.
 .WithNoteColour(new Color(1f, 1f, 1f))  //Somewhat teal
 .WithBodyColour(new Color(0.2f, 0.5f, 0.5f))       //Cyan-ish
 .WithCanStack(false)                             //The keyword does not show its stack number.
 );


        keywords.Add(
new KeywordDataBuilder(this)
.Create("nope")                               //The internal name for the upgrade.
.WithTitle("Cannot be Hit")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("Cannot be hit by enemies. But still vulnerable to allies inflicted with <keyword=haze>") //Format is body|note.
.WithNoteColour(new Color(1f, 1f, 1f))  //Somewhat teal
.WithBodyColour(new Color(0.8f, 0.5f, 0.6f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("nuh")                               //The internal name for the upgrade.
.WithTitle("No")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("Will not equip charms.") //Format is body|note.
.WithNoteColour(new Color(1f, 1f, 1f))  //Somewhat teal
.WithBodyColour(new Color(0.8f, 0.5f, 0.6f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);

        keywords.Add(
       new KeywordDataBuilder(this)
       .Create("splash")                               //The internal name for the upgrade.
       .WithTitle("Splash Damage")                            //The in-game name for the upgrade.
       .WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
       .WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
       .WithDescription("Deal damage to nearby enemies.") //Format is body|note.
       .WithNoteColour(new Color(1f, 1f, 0f))  //Somewhat teal
       .WithBodyColour(new Color(0.9f, 0.7f, 0.2f))       //Cyan-ish
       .WithCanStack(false)                             //The keyword does not show its stack number.
       );



        keywords.Add(
new KeywordDataBuilder(this)
.Create("oneshot")                               //The internal name for the upgrade.
.WithTitle("One Shot")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("After use, remove this card from your deck.") //Format is body|note.
.WithNoteColour(new Color(1f, 1f, 0f))  //Somewhat teal
.WithBodyColour(new Color(0.9f, 0.7f, 0.2f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);

        keywords.Add(
new KeywordDataBuilder(this)
.Create("reward")                               //The internal name for the upgrade.
.WithTitle("REWARD:")                            //The in-game name for the upgrade.
.WithTitleColour(new Color(1f, 1f, 1f)) //Light purple on the title of the keyword pop-up
.WithShowName(true)                              //Shows name in Keyword box (as opposed to a nonexistant icon).
.WithDescription("After winning the battle, gain the reward card to your deck.") //Format is body|note.
.WithNoteColour(new Color(1f, 1f, 0f))  //Somewhat teal
.WithBodyColour(new Color(0.9f, 0.7f, 0.2f))       //Cyan-ish
.WithCanStack(false)                             //The keyword does not show its stack number.
);



        tribes = new List<ClassDataBuilder>();

        preLoaded = true;

    }

    private TargetConstraint[] TryGet<T>()
    {
        throw new NotImplementedException();
    }
    private void FinalFightEffectSwap()
    {
        BattleData finalBoss = TryGet<BattleData>("Final Boss");
        BattleGenerationScriptFinalBoss scriptFinalBoss = finalBoss.generationScript as BattleGenerationScriptFinalBoss;
        FinalBossGenerationSettings finalBossGenerationSettings = scriptFinalBoss.settings;
        finalBossGenerationSettings.cardModifiers = finalBossGenerationSettings.cardModifiers.AddRangeToArray(new FinalBossCardModifier[]
        {
          
                
            
        });

    }

    //NOT BUILDERS--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


    private void Tanoshimode(Scene scene)
    {
        if (scene.name != "Campaign")
            return;
        CombineCardSystem.Combo combo = new CombineCardSystem.Combo
        {
            cardNames = new string[1] { "goobers.Horrid Log"},
            resultingCardName = "goobers.Tano Shi"
        };

        CombineCardSystem combineCardSystem = GameObject.FindObjectOfType<CombineCardSystem>(true);
        combineCardSystem.enabled = true;
        combineCardSystem.combos = combineCardSystem.combos.AddItem(combo).ToArray();
    }

    private void CreateLocalizedStrings()
    {
        StringTable uiText = LocalizationHelper.GetCollection("UI Text", SystemLanguage.English);
        uiText.SetString(TribeTitleKey, "The Silly Adventurer's Guild");                                       //Create the title
        uiText.SetString(TribeDescKey, "A guild of unique individuals who seek to venture through the snow, " +
            "and gain more experience to further themselves in their career." +
            "\n\n" +
            "A tribe with unique folk that brought their own tools and weapons along. " +
            "Instead of sharing cause everyone here wants to use their own stuff :3.");


        uiText.SetString("Zips goes draw", "AIGHT! Hehe you fools I pull out...");
        uiText.SetString("Vending Machine Noises", "*Vending Machine Noises* Beep Boop Please select your flavor!");
    }



    public IEnumerator CampaignInit()
    {
        // Only applies if the selected tribe is from this mod
        if (References.PlayerData?.classData.ModAdded != this)
            yield break;

      
    }

    public void PreCampaignPopulate()
    {
        // Only applies if the selected tribe is from this mod
        if (References.PlayerData?.classData.ModAdded != this)
            return;
       

    }



    public Task AddEnemyToBattle()
    {
        foreach (CampaignNode node in References.Campaign.nodes.InRandomOrder())
        {

            string[] cards = ["ugoobershop.Item Merchant", "ugoobershop.Clunker Merchant", "ugoobershop.Money Merchant", "ugoobershop.Crown Merchant"]; 



            if (node.type.isBattle && !node.type.isBoss && TryAddCard(cards.RandomItem(), node))
            {
                break;
            }
        }
        return Task.CompletedTask;
    }


    public string[] possibleSprites = new string[] { "Frame", "NameTag", "Mask", "FrameOutline", "DescriptionBox" };
    public string[] possibleSpriteChisel = new string[] { "Frame1", "NameTag1", "Mask1", "FrameOutline1", "DescriptionBox1" };
    public string[] possibleSpriteGold = new string[] { "Frame2", "NameTag2", "Mask2", "FrameOutline2", "DescriptionBox2" };

    public static SpriteAtlas Cards;
    public static SpriteAtlas UI;

    public override void Load()
    {


        HarmonyInstance.PatchAll(typeof(Sillies.AddressablesHandler));
        if (!Addressables.ResourceLocators.Any(r => r is ResourceLocationMap map && map.LocatorId == Sillies.AddressablesHandler.CatalogPath))
            Addressables.LoadContentCatalogAsync(Sillies.AddressablesHandler.CatalogPath).WaitForCompletion();
        Cards = (SpriteAtlas)Addressables.LoadAssetAsync<UnityEngine.Object>($"Assets/UNFRIENDLY/SPRITES.spriteatlas").WaitForCompletion();
        UI = Addressables.LoadAssetAsync<SpriteAtlas>($"Assets/hope.wildfrost.mymod/UI.spriteatlas").WaitForCompletion();



       


        TargetConstraintHasStatusType noUnfrenzy = ScriptableObject.CreateInstance<TargetConstraintHasStatusType>();
        noUnfrenzy.name = "No Unfrenzy";
        noUnfrenzy.statusType = "unfrenzy";

        

        TryGet<StatusEffectData>("MultiHit").targetConstraints = new TargetConstraint[]
                    {

       new TargetConstraintHasStatusType(){not = true,statusType="unfrenzy"},

        };

        this.Get<CardUpgradeData>("CardUpgradeAttackRemoveEffects").targetConstraints = new TargetConstraint[]
                    {

       new TargetConstraintHasStatusType(){not = true,statusType="allergics"},  new TargetConstraintDoesDamage()

        };
        this.Get<CardUpgradeData>("CardUpgradeMime").targetConstraints = new TargetConstraint[]
                 {

       new TargetConstraintHasStatusType(){not = true,statusType="allergics"},     new TargetConstraintIsCardType()
        {
          allowedTypes= new[] { TryGet<CardType>("Friendly"), TryGet<CardType>("Leader")}
        }

     };

        TryGet<StatusEffectData>("Instant Apply Current Attack To Allies").targetConstraints = new TargetConstraint[]
                    {

       new TargetConstraintHasStatusType(){not = true,statusType="selfish"},new TargetConstraintDoesDamage() ,new TargetConstraintIsAlive()

        };

        TryGet<StatusEffectData>("Instant Apply Current Attack To Random Ally").targetConstraints = new TargetConstraint[]
                    {

       new TargetConstraintHasStatusType(){not = true,statusType="selfish"},new TargetConstraintDoesDamage()

        };

        this.Get<CardUpgradeData>("CardUpgradeBarrage").targetConstraints = new TargetConstraint[]
                {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"},
        new TargetConstraintAttackMoreThan(){value=1},
        new TargetConstraintNeedsTarget(),new TargetConstraintDoesAttack()



    };
        this.Get<CardUpgradeData>("CardUpgradeAimless").targetConstraints = new TargetConstraint[]
            {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"},
         new TargetConstraintNeedsTarget(),new TargetConstraintDoesAttack()



};
        this.Get<CardUpgradeData>("CardUpgradeWildcard").targetConstraints = new TargetConstraint[]
           {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"},
         new TargetConstraintNeedsTarget(), new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Instant Summon Copy") },
         new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Instant Summon Copy On Other Side With X Health") },
             new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Sacrifice Ally") },
         new TargetConstraintPlayOnSlot(){board=true}, new TargetConstraintPlayOnSlot(){not=true,slot=true},
         new TargetConstraintDoesAttack(), new TargetConstraintIsUnit(),  new TargetConstraintHasStatus(){ not = true, status  = TryGet<StatusEffectData>("Hit All Enemies") },



};
        this.Get<CardUpgradeData>("CardUpgradeBalanced").targetConstraints = new TargetConstraint[]
    {
        new TargetConstraintHasStatusType(){not = true,statusType="unbalanced"}



};
        this.Get<CardUpgradeData>("CardUpgradeBootleg").targetConstraints = new TargetConstraint[]
   {
        new TargetConstraintHasStatusType(){not = true,statusType="unbalanced"},
        new TargetConstraintDoesDamage(),new TargetConstraintHasHealth(),new TargetConstraintMaxCounterMoreThan{moreThan=0}



};

        





        if (!preLoaded) {
            
            CreateModAssets();

            //Somewhere else, possibleSprites is defined like this:
            //public string[] possibleSprites = new string[] { "Frame", "NameTag", "Mask", "FrameOutline", "Description" };
            // These all are the elements that are supported (easy to add more).  
            Dictionary<string, Sprite> dictionary = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary[sprite] = ImagePath($"{sprite} Bonelead.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.BoneLeader", "Leader", dictionary);

            Dictionary<string, Sprite> dictionary2 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary2[sprite] = ImagePath($"{sprite} Boneunit.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.BoneUnits", "Friendly", dictionary2);

            Dictionary<string, Sprite> dictionary3 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary3[sprite] = ImagePath($"{sprite} Inklead.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.InkLeader", "Leader", dictionary3);

            Dictionary<string, Sprite> dictionary4 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary4[sprite] = ImagePath($"{sprite} Inkunit.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.InkUnits", "Friendly", dictionary4);

            Dictionary<string, Sprite> dictionary5 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary5[sprite] = ImagePath($"{sprite} Inkitem.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.InkItems", "Item", dictionary5);

            Dictionary<string, Sprite> dictionary6 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary6[sprite] = ImagePath($"{sprite} Boneitem.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.BoneItems", "Item", dictionary6);

            Dictionary<string, Sprite> dictionary7 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary7[sprite] = ImagePath($"{sprite} Eyestorm.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.Eyestorm", "Item", dictionary7);

            Dictionary<string, Sprite> dictionary8 = new Dictionary<string, Sprite>();
            foreach (var sprite in possibleSprites)
            {
                //Using a very specific naming convention here. You don't have to, but the code will look slightly longer.
                dictionary8[sprite] = ImagePath($"{sprite} Cherrylead.png").ToSprite();


            }
            CustomCardFrameSystem.AddCustomFrame("ugoobershop.CherryLead", "Leader", dictionary8);
        }

        base.Load();

      


        FinalFightEffectSwap();

        CreateLocalizedStrings();

        ItemShopEncounter.DefineStrings();
        Events.OnCampaignInit += CampaignInit;
        Events.OnPreCampaignPopulate += PreCampaignPopulate;
        Events.OnCampaignGenerated += AddEnemyToBattle;

        enemyBattle = new List<BattleDataBuilder>();



        GameMode gameMode = Get<GameMode>("GameModeNormal"); //GameModeNormal is the standard game mode. 



        Events.OnEntityCreated += FixImage;

        FloatingText ftext = GameObject.FindObjectOfType<FloatingText>(true);
        ftext.textAsset.spriteAsset.fallbackSpriteAssets.Add(assetSprites);
    }


    public override void Unload()
    {
        base.Unload();

        TryGet<StatusEffectData>("MultiHit").targetConstraints = new TargetConstraint[]
                  {

       new TargetConstraintHasStatusType(){not = true,statusType="unfrenzy"},

      };

        this.Get<CardUpgradeData>("CardUpgradeAttackRemoveEffects").targetConstraints = new TargetConstraint[]
                 {

       new TargetConstraintHasStatusType(){not = true,statusType="allergics"},  new TargetConstraintDoesDamage()

     };
        this.Get<CardUpgradeData>("CardUpgradeMime").targetConstraints = new TargetConstraint[]
              {

       new TargetConstraintHasStatusType(){not = true,statusType="allergics"},     new TargetConstraintIsCardType()
        {
          allowedTypes= new[] { TryGet<CardType>("Friendly"), TryGet<CardType>("Leader")}
        }

  };

        TryGet<StatusEffectData>("Instant Apply Current Attack To Allies").targetConstraints = new TargetConstraint[]
            {

       new TargetConstraintHasStatusType(){not = true,statusType="selfish"},new TargetConstraintDoesDamage() ,new TargetConstraintIsAlive()

};

        TryGet<StatusEffectData>("Instant Apply Current Attack To Random Ally").targetConstraints = new TargetConstraint[]
                    {

       new TargetConstraintHasStatusType(){not = true,statusType="selfish"},new TargetConstraintDoesDamage()

        };


        this.Get<CardUpgradeData>("CardUpgradeBarrage").targetConstraints = new TargetConstraint[]
               {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"}



   };


        this.Get<CardUpgradeData>("CardUpgradeWildcard").targetConstraints = new TargetConstraint[]
   {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"},
         new TargetConstraintNeedsTarget(), new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Instant Summon Copy") },
         new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Instant Summon Copy On Other Side With X Health") },
             new TargetConstraintHasAttackEffect(){ not = true, effect  = TryGet<StatusEffectData>("Sacrifice Ally") },
         new TargetConstraintPlayOnSlot(){board=true}, new TargetConstraintPlayOnSlot(){not=true,slot=true},
         new TargetConstraintDoesAttack(), new TargetConstraintIsUnit(),  new TargetConstraintHasStatus(){ not = true, status  = TryGet<StatusEffectData>("Hit All Enemies") },



};
        this.Get<CardUpgradeData>("CardUpgradeAimless").targetConstraints = new TargetConstraint[]
            {
        new TargetConstraintHasTrait() {not = true,trait = Get<TraitData>("Aimless"),
        },  new TargetConstraintHasTrait(){not = true,trait = Get<TraitData>("Longshot")}
        ,  new TargetConstraintHasTrait() { not = true, trait = Get<TraitData>("Barrage")},
        new TargetConstraintHasStatusType(){not = true,statusType="wideshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="pierce"},
        new TargetConstraintHasStatusType(){not = true,statusType="blindshot"},
        new TargetConstraintHasStatusType(){not = true,statusType="nuke"},
         new TargetConstraintNeedsTarget()



};
        this.Get<CardUpgradeData>("CardUpgradeBalanced").targetConstraints = new TargetConstraint[]
{
        new TargetConstraintHasStatusType(){not = true,statusType="unbalanced"}



};
        this.Get<CardUpgradeData>("CardUpgradeBootleg").targetConstraints = new TargetConstraint[]
{
        new TargetConstraintHasStatusType(){not = true,statusType="unbalanced"},
        new TargetConstraintDoesDamage(),new TargetConstraintHasHealth(),new TargetConstraintMaxCounterMoreThan{moreThan=0}



};


        Events.OnCampaignInit -= CampaignInit;
        Events.OnPreCampaignPopulate -= PreCampaignPopulate;
        Events.OnCampaignGenerated -= AddEnemyToBattle;


        GameMode gameMode = Get<GameMode>("GameModeNormal");
        gameMode.classes = RemoveNulls(gameMode.classes); //Without this, a non-restarted game would crash on tribe selection


    }


    public override List<T> AddAssets<T, Y>()           //This method is called 6-7 times in base.Load() for each Builder. Can you name them all?
    {

        var typeName = typeof(Y).Name;
        switch (typeName)                                //Checks what the current builder is
        {
            case nameof(CardData):
                return cards.Cast<T>().ToList();
            case nameof(CardUpgradeData):
                return cardUpgrades.Cast<T>().ToList();
            case nameof(KeywordData):
                return keywords.Cast<T>().ToList();
            case nameof(StatusEffectData):
                return statusEffects.Cast<T>().ToList();
            case nameof(ClassData):                       //To avoid confusion with C# classes, the word "tribe" will be used to talk about an instance of ClassData.
                return tribes.Cast<T>().ToList(); //Loads our status effects
            case nameof(BattleDataEditor):                       //To avoid confusion with C# classes, the word "tribe" will be used to talk about an instance of ClassData.
                return enemyBattle.Cast<T>().ToList();
            case nameof(TraitData):                       //To avoid confusion with C# classes, the word "tribe" will be used to talk about an instance of ClassData.
                return traitEffects.Cast<T>().ToList();

            default:
                return null;
        }

    }

    public class Scriptable<T> where T : ScriptableObject, new()
    {
        const string credit = "Credit to Hopeful";
        readonly Action<T> modifier;
        public Scriptable() { }
        public Scriptable(Action<T> modifier) { this.modifier = modifier; }
        public static implicit operator T(Scriptable<T> scriptable)
        {
            T result = ScriptableObject.CreateInstance<T>();
            scriptable.modifier?.Invoke(result);
            return result;
        }
    }

    private bool TryAddCard(string name, CampaignNode node)
    {
        if (node.data.TryGetValue("waves", out object value))
        {
            BattleWaveManager.WaveData[] waves = ((SaveCollection<BattleWaveManager.WaveData>)value).collection;
            for (int j = 0; j < waves.Length; j++)
            {
                if (waves[j].Count < 6)
                {
                    waves[j].AddCard(UnGooberShop.Instance.TryGet<CardData>(name));
                    return true;
                }
            }
            if (waves.Length > 0)
            {
                waves[0].AddCard(UnGooberShop.Instance.TryGet<CardData>(name));
                return true;
            }
        }
        return false;
    }

    public T TryGet<T>(string name) where T : DataFile
    {
        T data;
        if (typeof(StatusEffectData).IsAssignableFrom(typeof(T)))
            data = base.Get<StatusEffectData>(name) as T;
        else
            data = base.Get<T>(name);

        if (data == null)
            throw new Exception($"TryGet Error: Could not find a [{typeof(T).Name}] with the name [{name}] or [{Extensions.PrefixGUID(name, this)}]");

        return data;
    }


    private CardData.StatusEffectStacks SStack(string name, int amount) => new CardData.StatusEffectStacks(TryGet<StatusEffectData>(name), amount);
    private CardData.TraitStacks TStack(string name, int amount) => new CardData.TraitStacks(TryGet<TraitData>(name), amount);
    //See above

    //Note: you need to add the reference DeadExtensions.dll in order to use InstantiateKeepName(). 
    private StatusEffectDataBuilder StatusCopy(string oldName, string newName)
    {
        StatusEffectData data = TryGet<StatusEffectData>(oldName).InstantiateKeepName();
        data.name = GUID + "." + newName;
        StatusEffectDataBuilder builder = data.Edit<StatusEffectData, StatusEffectDataBuilder>();
        builder.Mod = this;
        return builder;
    }
    public class StatusEffectBurnage : StatusEffectData
    {
        public CardAnimation buildupAnimation;

        public bool burning;

        public bool subbed;

        public bool primed;
        public override void Init()
        {
            Events.OnEntityHit += EntityHit;
            base.OnTurnEnd += DealDamage2;
            Events.OnPostProcessUnits += Prime;
            subbed = true;
        }



        public void Unsub()
        {
            if (subbed)
            {
                Events.OnPostProcessUnits -= Prime;
                subbed = false;
            }
        }

        public void Prime(Character character)
        {
            primed = true;
            Unsub();
        }

        public override bool RunTurnEndEvent(Entity entity)
        {
            if (primed && target.enabled)
            {
                return entity == target;
            }

            return false;
        }

        public void OnDestroy()
        {
            Events.OnEntityHit -= EntityHit;
            Unsub();
        }

        public void EntityHit(Hit hit)
        {
            if (hit.target == target && hit.BasicHit && hit.Offensive && hit.canRetaliate)
            {
                Check();
            }
        }

        public void Check()
        {
            if (count > 0 && !burning)
            {
                ActionQueue.Stack(new ActionSequence(DealDamage())
                {
                    fixedPosition = true,
                    priority = eventPriority,
                    note = "Burned"
                });
                ActionQueue.Stack(new ActionSequence(Clear())
                {
                    fixedPosition = true,
                    priority = eventPriority,
                    note = "Clear Burns"
                });
                burning = true;
            }
        }

        public IEnumerator DealDamage()
        {
            if (!this || !target || !target.alive)
            {
                yield break;
            }

            HashSet<Entity> targets = new HashSet<Entity>();
            CardContainer[] containers = target.containers;
            foreach (CardContainer collection in containers)
            {
                targets.AddRange(collection);
            }

            if ((bool)buildupAnimation)
            {
                yield return buildupAnimation.Routine(target);
            }

            Entity damager = GetDamager();
            Routine.Clump clump = new Routine.Clump();
            foreach (Entity item in targets)
            {
                Hit hit = new Hit(damager, item, count)
                {
                    screenShake = 0.5f,
                    damageType = "inferno"
                };
                clump.Add(hit.Process());
            }

            VFXHelper.VFX.TryPlayEffect("burninga", target.transform.position, 1f * target.transform.lossyScale);
            VFXHelper.SFX.TryPlaySound("burnagedmg");
            target.curveAnimator.Ping();
            yield return new WaitForSeconds(0f);
            yield return Sequences.Wait(0.2f);

            clump.Add(Sequences.Wait(0.5f));
            yield return clump.WaitForEnd();
        }

        public IEnumerator DealDamage2(Entity entity)
        {
            Hit hit = new Hit(GetDamager(), target, 1)
            {
                screenShake = 0.25f,
                damageType = "fire"
                ,
                countsAsHit = true,
                canRetaliate = false
            };
            VFXHelper.VFX.TryPlayEffect("bdmg", target.transform.position, 1f * target.transform.lossyScale);
            VFXHelper.SFX.TryPlaySound("burningdmg");
            yield return hit.Process();
            yield return Sequences.Wait(0.2f);
            int amount = 2;
            Events.InvokeStatusEffectCountDown(this, ref amount);
            if (amount != 0)
            {
                yield return CountDown(entity, amount);
            }
        }

        public IEnumerator Clear()
        {
            if ((bool)this && (bool)target && target.alive)
            {
                yield return Remove();
                burning = false;
            }
        }
    }


    private class StatusEffectTriggerWhenCertainAllyAttacks : StatusEffectTriggerWhenAllyAttacks
    {
        //Cannot change allyInRow or againstTarget without some publicizing. Shade Snake is sad :(
        //If you have done the assembly stripping part, feel free to change those variables so that ShadeSnake can rise to its true potential.

        public CardData ally;                    //Declared when we make the instance of the class.

        public override bool RunHitEvent(Hit hit)
        {

            if (hit.attacker?.name == ally.name) //Checks if the ally attacker is Shade Serpent.
            {
                return base.RunHitEvent(hit);    //Most of the actual logic is done through the StatusEffectTriggerWhenAllyAttacks class, which is called here.
            }
            return false;                        //Otherwise, don't attack.
        }
    }


    private CardDataBuilder CardCopy(string oldName, string newName)
    {
        CardData data = TryGet<CardData>(oldName).InstantiateKeepName();
        data.name = GUID + "." + newName;
        CardDataBuilder builder = data.Edit<CardData, CardDataBuilder>();
        builder.Mod = this;
        return builder;
    }

    private ClassDataBuilder TribeCopy(string oldName, string newName)
    {
        ClassData data = TryGet<ClassData>(oldName).InstantiateKeepName();
        data.name = GUID + "." + newName;
        ClassDataBuilder builder = data.Edit<ClassData, ClassDataBuilder>();
        builder.Mod = this;
        return builder;
    }


    internal T[] RemoveNulls<T>(T[] data) where T : DataFile
    {
        List<T> list = data.ToList();
        list.RemoveAll(x => x == null || x.ModAdded == this);
        return list.ToArray();
    }
    private T[] DataList<T>(params string[] names) where T : DataFile => names.Select((s) => TryGet<T>(s)).ToArray();

    private RewardPool CreateRewardPool(string name, string type, DataFile[] list)
    {
        RewardPool pool = new RewardPool();
        pool.name = name;
        pool.type = type;            //The usual types are Units, Items, Charms, and Modifiers.
        pool.list = list.ToList();
        return pool;
    }

    static class FixClassesGetter
    {
        static void Postfix(ref ClassData[] __result) => __result = AddressableLoader.GetGroup<ClassData>("ClassData").ToArray();
    }

    private CardScript GiveUpgrade(string name = "Crown") //Give a crown
    {
        CardScriptGiveUpgrade script = ScriptableObject.CreateInstance<CardScriptGiveUpgrade>(); //This is the standard way of creating a ScriptableObject
        script.name = $"Give {name}";                               //Name only appears in the Unity Inspector. It has no other relevance beyond that.
        script.upgradeData = Get<CardUpgradeData>(name);
        return script;
    }

    private void FixImage(Entity entity)
    {
        if (entity.display is Card card && !card.hasScriptableImage) //These cards should use the static image

            card.mainImage.gameObject.SetActive(true);               //And this line turns them on
    }

    //NEW STUFFF




    public class StatusEffectApplyXWhenHit : StatusEffectApplyX
    {
        [SerializeField]
        public TargetConstraint[] attackerConstraints;

        public override void Init()
        {
            base.PostHit += CheckHit;
        }

        public override bool RunPostHitEvent(Hit hit)
        {
            if (target.enabled && hit.target == target && hit.canRetaliate && (!targetMustBeAlive || (target.alive && Battle.IsOnBoard(target))) && hit.Offensive && hit.BasicHit)
            {
                return CheckAttackerConstraints(hit.attacker);
            }

            return false;
        }

        public IEnumerator CheckHit(Hit hit)
        {
            return Run(GetTargets(hit, GetTargetContainers(), GetTargetActualContainers()), hit.damage + hit.damageBlocked);
        }

        public bool CheckAttackerConstraints(Entity attacker)
        {
            if (attackerConstraints != null)
            {
                TargetConstraint[] array = attackerConstraints;
                for (int i = 0; i < array.Length; i++)
                {
                    if (!array[i].Check(attacker))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
    public class StatusEffectMeldXandY : StatusEffectData
    {
        public string statusType1; //Probably snow.

        public string statusType2; //Probably frost.

        public StatusEffectData effectToApply; //Probably Snow.

        public StatusEffectData effectToApply2; //Probably Frost.



        private IEnumerator Run(StatusEffectApply apply)
        {
            if (apply.effectData.type == statusType1)
            {
                return StatusEffectSystem.Apply(apply.target, target, effectToApply2, apply.count); //Apply equal frost
            }
            if (apply.effectData.type == statusType2)
            {
                return StatusEffectSystem.Apply(apply.target, target, effectToApply, apply.count); //Apply equal snow
            }
           
            return null;
        }

        public override bool RunApplyStatusEvent(StatusEffectApply apply) //StatusEffectSystem calls this every time a status is about to be applied.
        {
            if ((target?.enabled != null && apply.applier == target)                                //(1)
                && (apply.effectData?.type == statusType1 || apply.effectData?.type == statusType2)  //(2)
                && !(apply.effectData == effectToApply || apply.effectData == effectToApply2))      //(3)
            {
                return (apply.count > 0);                                 //Call the Run method (if relevant).
            }
            return false;                                                 //Don't call the Run method.
        }
    }
    internal class StatusEffectApplyRandomWhenDrawn : StatusEffectApplyXWhenDrawn
    {
        public StatusEffectData[] effectsToapply = new StatusEffectData[0];

        public override void Init()
        {
            base.Init();
            Events.OnActionQueued += DetermineEffect;
        }

        private void DetermineEffect(PlayAction arg)
        {
            int r = UnityEngine.Random.Range(0, effectsToapply.Length);
            effectToApply = effectsToapply[r];
        }
    }

    internal class StatusEffectApplyRandomEveryTurn : StatusEffectApplyXEveryTurn
    {
        public StatusEffectData[] effectsToapply = new StatusEffectData[0];

        public override void Init()
        {
            base.Init();
            Events.OnActionQueued += DetermineEffect;
        }

        private void DetermineEffect(PlayAction arg)
        {
            int r = UnityEngine.Random.Range(0, effectsToapply.Length);
            effectToApply = effectsToapply[r];
        }
    }

    internal class StatusEffectApplyRandomOnCardPlayed : StatusEffectApplyXOnCardPlayed
    {
        public StatusEffectData[] effectsToapply = new StatusEffectData[0];

        public override void Init()
        {
            base.Init();
            Events.OnActionQueued += DetermineEffect;
        }

        private void DetermineEffect(PlayAction arg)
        {
            int r = UnityEngine.Random.Range(0, effectsToapply.Length);
            effectToApply = effectsToapply[r];
        }
    }
    internal class StatusEffectApplyRandomWhenHit : StatusEffectApplyXWhenHit
    {
        public StatusEffectData[] effectsToapply = new StatusEffectData[0];

        public override void Init()
        {
            base.Init();
            Events.OnActionQueued += DetermineEffect;
        }

        private void DetermineEffect(PlayAction arg)
        {
            int r = UnityEngine.Random.Range(0, effectsToapply.Length);
            effectToApply = effectsToapply[r];
        }

    }
    public void UnloadFromClasses()
    {
        List<ClassData> tribes = AddressableLoader.GetGroup<ClassData>("ClassData");
        foreach (ClassData tribe in tribes)
        {
            if (tribe == null || tribe.rewardPools == null) { continue; } //This isn't even a tribe; skip it.

            foreach (RewardPool pool in tribe.rewardPools)
            {
                if (pool == null) { continue; }; //This isn't even a reward pool; skip it.

                pool.list.RemoveAllWhere((item) => item == null || item.ModAdded == this); //Find and remove everything that needs to be removed.
            }
        }

    }
    public class StatusEffectInstantSummonWithCharms : StatusEffectInstantSummon
    {
        public CardData trueData;


        public override IEnumerator Process()
        {
            targetSummon.summonCard = trueData.Clone();

            for (int i = 0; i < target.data.upgrades.Count; i++) //Iterate through charms
            {
                CardUpgradeData upgrade = target.data.upgrades[i].Clone();
                if (upgrade.CanAssign(targetSummon.summonCard)) //Check if each upgrade is valid
                {
                    upgrade.Assign(targetSummon.summonCard); //Assign the charm. Suprisingly simple, huh?
                }

            }
            for (int i = ActionQueue.instance.queue.Count - 1; i >= 1; i--)
            {
                if (ActionQueue.instance.queue[i] is ActionTrigger trigger && trigger.entity == target)
                {
                    ActionQueue.Remove(ActionQueue.instance.queue[i]);
                }
            }
            yield return base.Process(); //Do everything InstantSummon does.
        }
    }
}

namespace Tutorial6_StatusIcons
{

    public static class Ext
    {
        public static StringTable Collection => LocalizationHelper.GetCollection("Card Text", SystemLanguage.English);
        public static StringTable KeyCollection => LocalizationHelper.GetCollection("Tooltips", SystemLanguage.English);

        public static GameObject CreateIcon(this WildfrostMod mod, string name, Sprite sprite, string type, string copyTextFrom, Color textColor, KeywordData[] keys)
        {
            return CreateIcon(mod, name, sprite, type, copyTextFrom, textColor, shadowColor: new Color(0, 0, 0), keys);
        }

        /// <param name="type">has to equal the image filename</param>
        public static GameObject CreateIcon(this WildfrostMod mod, string name, Sprite sprite, string type, string copyTextFrom, Color textColor, Color shadowColor, KeywordData[] keys)
        {
            GameObject gameObject = new GameObject(name);
            UnityEngine.Object.DontDestroyOnLoad(gameObject);
            gameObject.SetActive(false);
            StatusIcon icon = gameObject.AddComponent<StatusIconExt>();
            Dictionary<string, GameObject> cardIcons = CardManager.cardIcons;
            if (!copyTextFrom.IsNullOrEmpty())
            {
                GameObject text = cardIcons[copyTextFrom].GetComponentInChildren<TextMeshProUGUI>().gameObject.InstantiateKeepName();
                text.transform.SetParent(gameObject.transform);
                icon.textElement = text.GetComponent<TextMeshProUGUI>();
                icon.textColour = textColor;
                icon.textColourAboveMax = textColor;
                icon.textColourBelowMax = textColor;
                icon.textElement.fontMaterial.SetColor("_UnderlayColor", shadowColor);

                Material material = icon.textElement.materialForRendering;
                material = new Material(material); // credit to Hopeful :3
                material.SetColor("_UnderlayColor", shadowColor);
            }
            icon.onCreate = new UnityEngine.Events.UnityEvent();
            icon.onDestroy = new UnityEngine.Events.UnityEvent();
            icon.onValueDown = new UnityEventStatStat();
            icon.onValueUp = new UnityEventStatStat();
            icon.afterUpdate = new UnityEngine.Events.UnityEvent();

            UnityEngine.UI.Image image = gameObject.AddComponent<UnityEngine.UI.Image>();
            image.sprite = sprite;

            CardHover cardHover = gameObject.AddComponent<CardHover>();
            cardHover.enabled = false;
            cardHover.IsMaster = false;

            CardPopUpTarget cardPopUp = gameObject.AddComponent<CardPopUpTarget>();
            cardPopUp.keywords = keys;
            cardHover.pop = cardPopUp;
            cardPopUp.posX = -1; // Display keyword to the left of the card

            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.zero;
            rectTransform.sizeDelta *= 0.01f;

            gameObject.SetActive(true);
            icon.type = type;
            cardIcons[type] = gameObject;

            return gameObject;
        }
        //This creates the keyword
        public static KeywordData CreateIconKeyword(this WildfrostMod mod, string name, string title, string desc, string icon, Color body, Color titleC, Color panel)
        {
            KeywordData data = ScriptableObject.CreateInstance<KeywordData>();
            data.name = name;
            KeyCollection.SetString(data.name + "_text", title);
            data.titleKey = KeyCollection.GetString(data.name + "_text");
            KeyCollection.SetString(data.name + "_desc", desc);
            data.descKey = KeyCollection.GetString(data.name + "_desc");
            data.showIcon = true;
            data.showName = false;
            data.iconName = icon;
            data.ModAdded = mod;
            data.bodyColour = body;
            data.titleColour = titleC;
            data.panelColor = panel;
            AddressableLoader.AddToGroup<KeywordData>("KeywordData", data);
            return data;
        }


        //This custom class extends the StatusIcon class to automatically add listeners so that the number on the icon will update automatically
        public class StatusIconExt : StatusIcon
        {
            public override void Assign(Entity entity)
            {
                base.Assign(entity);
                SetText();
                onValueDown.AddListener(delegate { Ping(); });
                onValueUp.AddListener(delegate { Ping(); });
                afterUpdate.AddListener(SetText);
                onValueDown.AddListener(CheckDestroy);
            }
        }

    }








}





    public class StatusEffectEXP : StatusEffectData
    {


        public override bool RunHitEvent(Hit hit)
        {
            if (hit.Offensive && count > 0)
            {
                return hit.target == target;
            }

            return false;
        }


    }

    public class StatusEffectExpress0 : StatusEffectWhileActiveX
    {
        private bool prime = false;

        public override void Init()
        {
            OnCardPlayed += Check;
            base.Init();
        }
        private IEnumerator Check(Entity entity, Entity[] targets)
        { yield return Deactivate(); yield return Remove(); }


        public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
        {
            if (entity != target)
                return false;

            if (!prime && targets.Length == 0)
                return false;
            prime = true;
            if (ActionQueue.GetActions().Any(a => a is ActionTrigger at && at.entity == target))

                return false;
            return true;
        }


    }
    public class StatusEffectInstantReplaceInDeck : StatusEffectInstant
    {

        public CardData replaceWith;
        public override IEnumerator Process()
        {

            Transform();
            yield return base.Process();
        }
        public void Transform()
        {

            Inventory inventory = References.PlayerData.inventory;
            CardData current = target.data;
            CardData transformInto = replaceWith.Clone();

            foreach (CardUpgradeData upgrade in current.upgrades)
            {
                if (upgrade.CanAssign(transformInto))
                {
                    upgrade.Assign(transformInto);
                }
                else
                {
                    inventory.upgrades.Add(UnGooberShop.Instance.TryGet<CardUpgradeData>(upgrade.name).Clone());
                }
            }

            if (current.cardType.name == "Leader")
            {
                transformInto.cardType = current.cardType;
                transformInto.SetCustomData("OverrideCardType", "Leader");
            }

            Card card = CardManager.Get(transformInto, null, References.Player, false, true);
            //Checks for renames
            CardData baseCard = UnGooberShop.Instance.TryGet<CardData>(current.name);
            if (baseCard.title != current.title)
            {
                transformInto.forceTitle = current.title;
                if (card != null)
                {
                    card.SetName(current.title);
                    UnityEngine.Debug.Log("[Pokefrost] renamed evolution to " + current.title);
                }
                Events.InvokeRename(card.entity, current.title);
            }

            if (current.cardType.name == "Leader")
            {
                inventory.deck.Insert(0, card.entity.data);
            }
            else
            {
                inventory.deck.Add(card.entity.data);
            }
            inventory.deck.RemoveWhere(c => c.id == current.id);

        }
    }
    public class StatusEffectInstantSplashDamage : StatusEffectInstant
    {
        public override IEnumerator Process()
        {
            // set this up for later
            Routine.Clump clump = new();
            List<Entity> targets = new();

            if (TryGetVertical(this.target, out List<Entity> otherEntities))
                targets.AddRange(otherEntities);

            if (TryGetHorizontal(this.target, out otherEntities))
                targets.AddRange(otherEntities);

            foreach (Entity entity in targets)
            {
                // this.applier is needed to attribute the kill properly
                Hit hit = new Hit(this.applier, entity, count)
                {
                    canRetaliate = false,       // is an indirect hit
                    countsAsHit = true,         // is a damaging hit
                };
                clump.Add(hit.Process());       // process all the hits at once
            }

            yield return clump.WaitForEnd();

            yield return base.Process();        // calls this.Remove()
        }
        public List<int> GetColIndices(Entity entity)
        {
            List<int> indices = [-1];
            if (entity.owner)
            {
                foreach (CardContainer row in References.Battle.GetRows(entity.owner))
                {
                    if (row is not CardSlotLane lane)
                        continue;
                    // the row is a proper lane of cards

                    foreach (var slot in lane.slots)
                    {
                        // if the entity is alive, check where it is
                        if (entity.actualContainers.Contains(slot))
                            indices.Add(lane.slots.IndexOf(slot));

                        // if the entity died, check where it was
                        else if (entity.preActualContainers?.Contains(slot) ?? false)
                            indices.Add(lane.slots.IndexOf(slot));
                    }
                }
            }
            indices = indices.Distinct().Where(index => index >= 0).ToList();

            return indices;
        }

        public bool TryGetVertical(Entity entity, out List<Entity> otherEntities)
        {
            otherEntities = [];

            List<int> indices = GetColIndices(entity);
            if (entity.owner)
            {
                foreach (CardContainer row in References.Battle.GetRows(entity.owner))
                {
                    if (row is not CardSlotLane lane)
                        continue;
                    // the row is a proper lane of cards

                    foreach (int index in indices)
                    {
                        if (lane.ChildCount < index)
                            break;
                        // the lane has at least (index) many slots (variable due to mods)

                        otherEntities.Add(lane[index]);
                        // lane[index] = the entity in the indexed slot, null if empty
                    }
                }
            }
            otherEntities = otherEntities.Distinct().Where(e => e != null && e != entity).ToList();

            return otherEntities.Any();
        }
        public bool TryGetHorizontal(Entity entity, out List<Entity> otherEntities)
        {
            otherEntities = [];
            if (entity.owner)
            {
                foreach (CardContainer row in References.Battle.GetRows(entity.owner))
                {
                    if (!row.Contains(entity))
                        continue;
                    // the entity is in this row

                    if (row is not CardSlotLane lane)
                        continue;
                    // the row is a proper lane of cards

                    int index = lane.IndexOf(entity);
                    if (index - 1 >= 0)
                        otherEntities.Add(lane[index - 1]);

                    if (index + 1 < lane.ChildCount)
                        otherEntities.Add(lane[index + 1]);
                    // lane[index] = the entity in the indexed slot, null if empty
                }
            }
            otherEntities = otherEntities.Distinct().Where(e => e != null && e != entity).ToList();

            return otherEntities.Any();
        }
    }


public class TargetModeTaunt : TargetMode
{
    public override Entity[] GetPotentialTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        hashSet.AddRange(from e in entity.GetAllEnemies()
                         where (bool)e && e.enabled && e.alive && e.canBeHit && HasTaunt(e)
                         select e);
        if (hashSet.Count <= 0)
        {
            TargetModeBasic targetModeBasic = new TargetModeBasic();
            return targetModeBasic.GetPotentialTargets(entity, target, targetContainer);
        }

        return hashSet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }

    public bool HasTaunt(Entity entity)
    {
        foreach (CardData.TraitStacks t in entity.data.traits)
        {
            if (t.data.name == "ugoobershop.Taunt")
            {
                return true;
            }
        }
        return false;
    }

}

internal class StatusEffectInstantSummonRandomFromPool : StatusEffectInstantSummon
    {
        public CardData[] pool;

        public override IEnumerator Process()
        {
            Routine.Clump clump = new();
            var amount = GetAmount();
            for (var i = 0; i < amount; i++)
            {
                if (pool.Length > 0)
                    targetSummon.summonCard = pool.RandomItem();
                clump.Add(TrySummon());
                yield return clump.WaitForEnd();
            }

            yield return Remove();
        }
    }
    public class TargetModeTrulyRandom : TargetModeAll
    {
        public override bool Random => true;
        public override Entity[] GetTargets(Entity entity, Entity target, CardContainer targetContainer)
        {
            Entity random = base.GetTargets(entity, target, targetContainer)?.RandomItem();
            return random ? new Entity[] { random } : null;
        }
        public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
        {
            Entity random = base.GetSubsequentTargets(entity, target, targetContainer)?.RandomItem();
            return random ? new Entity[] { random } : null;
        }
    }
    public class StatusEffectApplyXWhenRedrawHitForItems : StatusEffectApplyX
    {
        public override void Init()
        {
            Events.OnRedrawBellHit += RedrawBellHit;
        }

        public void OnDestroy()
        {
            Events.OnRedrawBellHit -= RedrawBellHit;
        }

        public void RedrawBellHit(RedrawBellSystem redrawBellSystem)
        {
            ActionQueue.Stack(new ActionSequence(Run(GetTargets())), fixedPosition: true);
        }
    }
    internal class StatusEffectInstantAddDeck : StatusEffectInstant
    {
        public CardData card;
        public override IEnumerator Process()
        {
            References.Player.data.inventory.deck.Add(card.Clone());

            yield return base.Process();
        }
    }
    public class StatusEffectInstantRemoveFromDeck : StatusEffectInstant
    {

        public override IEnumerator Process()
        {
        
            Inventory inventory = References.PlayerData.inventory;
            CardData current = target.data;

            foreach (CardUpgradeData upgrade in current.upgrades)
                inventory.upgrades.Add(UnGooberShop.Instance.TryGet<CardUpgradeData>(upgrade.name).Clone());

            inventory.deck.RemoveWhere(c => c.id == current.id);


            yield return base.Process();
        }

        [HarmonyPatch(typeof(CheckAchievements), "Start")]
        class PatchAchievements { static bool Prefix() => false; }

    }

internal class StatusEffectInstantCombineCard : StatusEffectInstant
{

    [Serializable]
    public struct Combo
    {
        public string[] cardNames;

        public string resultingCardName;

        public bool AllCardsInDeck(List<Entity> deck)
        {
            bool result = true;
            string[] array = cardNames;
            foreach (string cardName in array)
            {
                if (!HasCard(cardName, deck))
                {
                    result = false;
                    break;
                }
            }

            return result;
        }

        public List<Entity> FindCards(List<Entity> deck)
        {
            List<Entity> tooFuse = new List<Entity>();
            string[] array = cardNames;
            foreach (string cardName in array)
            {
                foreach (Entity item in deck)
                {
                    if (item.data.name == cardName)
                    {
                        tooFuse.Add(item);
                        break;
                    }
                }
            }

            return tooFuse;
        }

        public bool HasCard(string cardName, List<Entity> deck)
        {
            foreach (Entity item in deck)
            {
                if (item.data.name == cardName)
                {
                    return true;
                }
            }

            return false;
        }
    }

    [SerializeField]
    public string combineSceneName = "CardCombine";

    public string[] cardNames;

    public string resultingCardName;

    public bool checkHand = true;
    public bool checkDeck = true;
    public bool checkBoard = true;

    public bool keepUpgrades = true;
    public List<CardUpgradeData> extraUpgrades;

    public bool keepHealth = false;

    public bool keepCounter = false;

    public bool spawnOnBoard = false;

    public bool changeDeck = false;

    public override IEnumerator Process()
    {
        Combo combo = new Combo()
        {
            cardNames = cardNames,
            resultingCardName = resultingCardName
        };

        List<Entity> fulldeck = new List<Entity>();
        if (checkHand)
        {
            fulldeck.AddRange(References.Player.handContainer.ToList());
        }
        if (checkDeck)
        {
            fulldeck.AddRange(References.Player.drawContainer.ToList());
            fulldeck.AddRange(References.Player.discardContainer.ToList());
        }
        if (checkBoard)
        {
            fulldeck.AddRange(Battle.GetCardsOnBoard(References.Player).ToList());
        }


        if (combo.AllCardsInDeck(fulldeck))
        {
            CombineAction action = new CombineAction(keepUpgrades, extraUpgrades, keepHealth, keepCounter, spawnOnBoard, target.containers[0]);
            action.combineSceneName = combineSceneName;
            action.tooFuse = combo.FindCards(fulldeck);
            action.combo = combo;

            if (changeDeck)
            {
                EditDeck(combo.cardNames, combo.resultingCardName);
            }

            bool queueAction = true;
            foreach (PlayAction playAction in ActionQueue.instance.queue)
            {
                if (playAction.GetType() == action.GetType())
                {
                    queueAction = false;
                    break;
                }
            }

            if (queueAction)
            {
                ActionQueue.Add(action);
            }

        }

        yield return base.Process();
    }

    public void EditDeck(string[] cardsToRemove, string cardToAdd)
    {
        List<CardData> oldCards = new List<CardData>();

        foreach (string name in cardsToRemove)
        {
            foreach (CardData card in References.Player.data.inventory.deck)
            {
                if (card.name == name && !oldCards.Contains(card))
                {
                    oldCards.Add(card);
                    break;
                }
            }
        }

        if (oldCards.Count == cardsToRemove.Length)
        {
            List<CardUpgradeData> upgrades = new List<CardUpgradeData> { };

            foreach (CardData card in oldCards)
            {
                if (keepUpgrades)
                {
                    upgrades.AddRange(card.upgrades.Select(u => u.Clone()));
                }

                References.Player.data.inventory.deck.Remove(card);
            }

            CardData cardDataClone = AddressableLoader.GetCardDataClone(cardToAdd);

            upgrades.AddRange(extraUpgrades.Select(u => u.Clone()));

            foreach (CardUpgradeData upgrade in upgrades)
            {
                upgrade.Assign(cardDataClone);
            }


            if (cardDataClone.cardType.miniboss)
            {
                References.Player.data.inventory.deck.Insert(0, cardDataClone);
            }

            else
            {
                References.Player.data.inventory.deck.Add(cardDataClone);
            }


        }


    }

    public class CombineAction : PlayAction
    {

        [SerializeField]
        public string combineSceneName;

        public Combo combo;

        public List<Entity> tooFuse;

        public bool keepUpgrades;

        public List<CardUpgradeData> extraUpgrades;

        public bool keepHealth;

        public bool keepCounter;

        public bool spawnOnBoard;

        public CardContainer row;

        public CombineAction(bool keepUpgrades, List<CardUpgradeData> extraUpgrades, bool keepHealth,bool keepCounter, bool spawnOnBoard, CardContainer row)
        {
            this.keepUpgrades = keepUpgrades;
            this.extraUpgrades = extraUpgrades;
            this.keepHealth = keepHealth;
            this.spawnOnBoard = spawnOnBoard;
            this.row = row;
            this.keepCounter = keepCounter;


        }

        public override IEnumerator Run()
        {
            return CombineSequence(combo, tooFuse);
        }

        public IEnumerator CombineSequence(Combo combo, List<Entity> tooFuse)
        {
            CombineCardSequence combineSequence = null;
            yield return SceneManager.Load(combineSceneName, SceneType.Temporary, delegate (Scene scene)
            {
                combineSequence = scene.FindObjectOfType<CombineCardSequence>();
            });
            if ((bool)combineSequence)
            {
                yield return combineSequence.Run2(tooFuse, combo.resultingCardName, keepUpgrades, extraUpgrades, keepHealth, keepCounter, spawnOnBoard, row);
            }

            yield return SceneManager.Unload(combineSceneName);
        }

    }

}

public static class CombineCardSequenceExtension
{
    public static IEnumerator Run2(this CombineCardSequence seq, List<Entity> cardsToCombine, string resultingCard, bool keepUpgrades, List<CardUpgradeData> extraUpgrades, bool keepHealth, bool keepCounter, bool spawnOnBoard, CardContainer row)
    {
        CardData cardDataClone = AddressableLoader.GetCardDataClone(resultingCard);

        List<CardUpgradeData> upgrades = new List<CardUpgradeData> { };
        if (keepUpgrades)
        {
            foreach (Entity ent in cardsToCombine)
            {
                upgrades.AddRange(ent.data.upgrades.Select(u => u.Clone()));
            }
        }
        upgrades.AddRange(extraUpgrades.Select(u => u.Clone()));

        foreach (CardUpgradeData upgrade in upgrades)
        {
            upgrade.Assign(cardDataClone);
        }


        yield return Run2(seq, cardsToCombine.ToArray(), cardDataClone, spawnOnBoard, row, keepHealth, keepCounter);
    }

    public static IEnumerator Run2(this CombineCardSequence seq, Entity[] entities, CardData finalCard, bool spawnOnBoard, CardContainer row, bool keepHealth, bool keepCounter)
    {

        PauseMenu.Block();
        Card card = CardManager.Get(finalCard, Battle.instance.playerCardController, References.Player, inPlay: false, isPlayerCard: true);
        card.transform.localScale = Vector3.one * 1f;
        card.transform.SetParent(seq.finalEntityParent);
        Entity finalEntity = card.entity;
        Routine.Clump clump = new Routine.Clump();


        Entity[] array = entities;
        foreach (Entity entity in array)
        {
            //clump.Add(entity.display.UpdateData());
            foreach (StatusEffectData effect in entity.statusEffects)
            {
                if (effect is StatusEffectWhileActiveX activeEffect)
                {
                    if (activeEffect.active)
                    {
                        yield return activeEffect.Deactivate();
                    }
                }
            }


        }

        clump.Add(finalEntity.display.UpdateData());

        clump.Add(Sequences.Wait(0.5f));
        yield return clump.WaitForEnd(); 

        if (keepHealth)
        {
            foreach (Entity ent in entities)
            {
                if (ent.hp.current > 0)
                {
                    finalEntity.hp = ent.hp;
                    break;
                }


            }

            clump.Add(finalEntity.display.UpdateDisplay());

        }
        if (keepCounter)
        {
            foreach (Entity ent in entities)
            {
                if (ent.counter.current > 0)
                {
                    finalEntity.counter = ent.counter;
                    break;
                }


            }

            clump.Add(finalEntity.display.UpdateDisplay());

        }

        array = entities;
        foreach (Entity entity2 in array)
        {
            entity2.RemoveFromContainers();
        }

        array = entities;
        for (int i = 0; i < array.Length; i++)
        {
            array[i].transform.localScale = Vector3.one * 0.8f;
        }

        seq.fader.In();
        Vector3 zero = Vector3.zero;
        array = entities;
        foreach (Entity entity3 in array)
        {
            zero += entity3.transform.position;
        }

        zero /= (float)entities.Length;

        seq.group.position = zero;
        array = entities;
        foreach (Entity entity4 in array)
        {
            Transform transform = UnityEngine.Object.Instantiate(seq.pointPrefab, entity4.transform.position, Quaternion.identity, seq.group);
            transform.gameObject.SetActive(value: true);
            entity4.transform.SetParent(transform);
            entity4.flipper.FlipUp();
            seq.points.Add(transform);
            LeanTween.alphaCanvas(((Card)entity4.display).canvasGroup, 1f, 0.4f).setEaseInQuad();
        }

        foreach (Transform point in seq.points)
        {
            LeanTween.moveLocal(to: point.localPosition.normalized, gameObject: point.gameObject, time: 0.4f).setEaseInQuart();
        }

        yield return new WaitForSeconds(0.4f);

        Events.InvokeScreenShake(1f, 0f);
        array = entities;
        for (int i = 0; i < array.Length; i++)
        {
            array[i].wobbler.WobbleRandom();
        }

        foreach (Transform point2 in seq.points)
        {
            LeanTween.moveLocal(to: point2.localPosition.normalized * 3f, gameObject: point2.gameObject, time: 1f).setEase(seq.bounceCurve);
        }

        LeanTween.moveLocal(seq.group.gameObject, new Vector3(0f, 0f, -2f), 1f).setEaseInOutQuad();
        LeanTween.rotateZ(seq.group.gameObject, Dead.PettyRandom.Range(160f, 180f), 1f).setOnUpdateVector3(delegate
        {
            foreach (Transform point3 in seq.points)
            {
                point3.transform.eulerAngles = Vector3.zero;
            }
        }).setEaseInOutQuad();
        yield return new WaitForSeconds(1f);

        Events.InvokeScreenShake(1f, 0f);
        if ((bool)seq.ps)
        {
            seq.ps.Play();
        }

        seq.combinedFx.SetActive(value: true);

        finalEntity.transform.position = Vector3.zero;
        array = entities;
        for (int i = 0; i < array.Length; i++)
        {
            CardManager.ReturnToPool(array[i]);
        }

        seq.group.transform.localRotation = Quaternion.identity;
        finalEntity.curveAnimator.Ping();
        finalEntity.wobbler.WobbleRandom();

        yield return new WaitForSeconds(1f);

        seq.fader.gameObject.Destroy();
        PauseMenu.Unblock();

        //
        bool flag = true;
        if (spawnOnBoard)
        {

            if (row.owner == References.Player && row.Count != row.max)
            {
                yield return Sequences.CardMove(finalEntity, new CardContainer[1] { row });
                finalEntity.inPlay = true;
                flag = false;

                foreach (StatusEffectData effect in finalEntity.statusEffects)
                {

                    if (effect is StatusEffectWhileActiveX activeEffect)
                    {
                        if (!activeEffect.active)
                        {
                            yield return activeEffect.Activate();
                        }
                    }
                }
            }

            if (flag)
            {
                for (int i = 0; i < 2; i++)
                {
                    row = Battle.instance.GetRow(References.Player, i);
                    if (row.Count != row.max)
                    {

                        yield return Sequences.CardMove(finalEntity, new CardContainer[1] { row });
                        finalEntity.inPlay = true;
                        flag = false;


                        foreach (StatusEffectData effect in finalEntity.statusEffects)
                        {

                            if (effect is StatusEffectWhileActiveX activeEffect)
                            {
                                if (!activeEffect.active)
                                {
                                    yield return activeEffect.Activate();
                                }
                            }
                        }

                        break;
                    }
                }
            }



        }

        //
        if (flag)
        {
            yield return Sequences.CardMove(finalEntity, new CardContainer[1] { References.Player.handContainer });
            finalEntity.inPlay = true;
        }

        References.Player.handContainer.TweenChildPositions();
        ActionQueue.Stack(new ActionReveal(finalEntity));

    }

}


[HarmonyPatch(typeof(Battle),
          nameof(Battle.ProcessUnits), typeof(Character))]
internal static class SpeedPriority
{
    [HarmonyPostfix]
    internal static IEnumerator TestPatch(IEnumerator original, Battle __instance, Character character)
    {
        // Store list of processed entities, in case the order changes *during* processing
        var processed = new List<Entity>();

        // Run pre process units event
        Events.InvokePreProcessUnits(character);

        // Loop here so that the process can be restarted if dirtied (if positions have changed)
        bool dirty;
        do
        {
            dirty = false;

            // Get a list of entities to process
            var entities = Battle.GetAllUnits(character).ToList();
            if (character == __instance.enemy)
            {
                var allUnits = Battle.GetAllUnits(__instance.player);
                foreach (var uni in allUnits)
                {
                    if (uni.data.startWithEffects.ToList()
                            .FindAll(a => a.data is SpeedEffect2Data).Count > 0)
                        entities.Add(uni);
                }

                var orderedEnumerable = entities.OrderBy(delegate (Entity entity)
                {
                    return -entity.data.startWithEffects.ToList()
                        .FindAll(a => a.data is SpeedEffect2Data).Count;
                });
                entities = orderedEnumerable.ToList();
            }
            else if (character == __instance.player)
            {
                entities.RemoveAll(delegate (Entity entity)
                {
                    return entity.data.startWithEffects.ToList()
                        .FindAll(a => a.data is SpeedEffect2Data).Count > 0;
                });
            }

            // Remove already processed entities
            entities.RemoveMany(processed);

            // Store positions
            var positions = entities.ToDictionary(e => e, e => e.actualContainers.ToArray());

            // Process all entities!
            foreach (var entity in entities)
            {
                // Make sure entity still exists
                if (!entity.IsAliveAndExists())
                {
                    dirty = true;
              
                    break;
                }

                // Check for dirtying list, if this entity is in the wrong position
                var currentContainers = entity.actualContainers.ToArray();
                if (!positions.ContainsKey(entity) || !positions[entity].ContainsAll(currentContainers))
                {
                    dirty = true;
      
                    break;
                }

                // Check if this entity's leader has been killed
                var leaderCount = __instance.minibosses.Count(a => a.owner.team == entity.owner.team);
                if (leaderCount <= 0)
                {
 
                    continue;
                }

                // Otherwise, process the entity
                yield return __instance.ProcessUnit(entity);
                processed.Add(entity);
                if (__instance.cancelTurn) break;
            }
        } while (dirty && !__instance.cancelTurn);

        // Run post process units event
        Events.InvokePostProcessUnits(character);
    }

    
}

public class StatusEffectInstantSetMxCounter : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        target.counter.max = GetAmount();
        target.PromptUpdate();
        yield return base.Process();
    }


}
public class SpeedEffect2Data : StatusEffectData
{
}



public class StatusEffectApplyXWhenCardMoves : StatusEffectApplyX
{
    public bool whenSelfMoves;
    public bool whenAllyMoves;
    public bool whenEnemyMoves = true;

    private Hit hackyHit;

    public override void Init()
    {
        Events.OnEntityMove += CheckMove;
    }
    public void OnDestroy()
    {
        Events.OnEntityMove -= CheckMove;
    }

    public void CheckMove(Entity entity)
    {
        if (!this.target.enabled || !entity.enabled)
            return;

        if (whenSelfMoves && entity == target && HasMoved(entity))
        {
            this.hackyHit = (Hit)null;
            Activate(entity);
        }
        if (whenAllyMoves && IsAlly(this.target, entity) && HasMoved(entity))
        {
            this.hackyHit = new Hit(this.target, entity);
            Activate(entity);
        }
        if (whenEnemyMoves && IsEnemy(this.target, entity) && HasMoved(entity))
        {
            this.hackyHit = new Hit(this.target, entity);
            Activate(entity);
        }
    }

    private void Activate(Entity entity)
    {
        if (!target.enabled)
            return;

        if (contextEqualAmount)
        {
            int amount = contextEqualAmount.Get(entity);
            ActionQueue.Stack(new ActionSequence(this.Run(this.GetTargets(hackyHit), amount)) { note = $"[{entity.name} {name}] {amount}" }, true);
        }
        else
            ActionQueue.Stack(new ActionSequence(this.Run(this.GetTargets(hackyHit))) { note = $"[{entity.name} {name}]" }, true);
    }


    private static bool HasMoved(Entity entity)
    {
        return entity.containers != entity.preContainers;
    }

    private static bool IsAlly(Entity a, Entity b)
    {
        return a != b && a.owner.team == b.owner.team;
    }

    private static bool IsEnemy(Entity a, Entity b) => a.owner.team != b.owner.team;
}


public class StatusEffectInstantSetCounter : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        target.counter.current = GetAmount();
        target.PromptUpdate();
        yield return base.Process();
    }
}

public class StatusEffectInstantIncreaseCounter : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        target.counter.current = Math.Min(target.counter.current + GetAmount(), target.counter.max);
        target.PromptUpdate();
        yield return base.Process();
    }
}

internal class StatusEffectInstantSwapToOtherRow : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        int[] rowIndices = Battle.instance.GetRowIndices(target);
        if (rowIndices.Length == 1)
        {
            CardContainer oldRow = Battle.instance.GetRow(target.owner, rowIndices[0]);
            int index = oldRow.IndexOf(target);

            //First, get a row that isn't the current row.
            List<CardContainer> allyRows = Battle.instance.GetRows(target.owner);
            CardContainer newRow = allyRows.Where(container => !target.containers.Contains(container)).ToArray().RandomItem();

            if (newRow != null)
            {
                bool completed = false;
                Entity swappy = newRow[index];
                int swappyIndex = -1;
                if (swappy != null) //Meet Swappy; The former owner of slot[index] of newRow.
                {
                    swappyIndex = newRow.IndexOf(swappy);
                }

                oldRow.RemoveAt(index);
                if (newRow.Count == newRow.max || swappyIndex == 0) //If the target row is full, or Swappy is in the front of the row, swap the entities and call it a day.
                {
                    newRow.RemoveAt(index);
                    oldRow.Insert(index, swappy);
                    completed = true;
                }
                newRow.Insert(index, target); //Move the target to the new row.


                if (!completed && swappy != null)
                {
                    if (newRow.IndexOf(swappy) != swappyIndex) //If Swappy was forced to move because of the move, it should actually swap rows instead.
                    {
                        newRow.Remove(swappy);
                        oldRow.Insert(index, swappy);
                    }
                }

                oldRow.TweenChildPositions();
                newRow.TweenChildPositions();
            }
        }

        yield return base.Process();
    }
}

public class TargetConstraintHealthHalf : TargetConstraint
{
   


    [SerializeField]


    public override bool Check(Entity target)
    {
        if (target.hp.current <= 0.5f * target.hp.max)
        {
            return true;
        }

        return !true;
    }
}


public class StatusEffectInstantApplyRandom : StatusEffectInstantApplyEffect
{
    public StatusEffectData[] possibleEffects;

    public override IEnumerator Process()
    {
        effectToApply = possibleEffects
            .Where(e => e.targetConstraints.All(tc => tc.Check(target)))
            .ToArray().RandomItem();
        effectToApply ??= possibleEffects[0];
        return base.Process();
    }
}


public class StatusEffectApplyXInstantRandomA : StatusEffectApplyXInstant
{
    public StatusEffectData[] effectsToapply = new StatusEffectData[0];

    public override void Init()
    {
        base.Init();
        Events.OnActionQueued += DetermineEffect;
    }

    private void DetermineEffect(PlayAction arg)
    {
        int r = UnityEngine.Random.Range(0, effectsToapply.Length);
        effectToApply = effectsToapply[r];
    }
}

public class TargetConstraintIsAlly : TargetConstraint
{
    public int teamToCheck;

    public override bool Check(Entity target)
    {
        return not != (target.owner.team == teamToCheck);
    }

    public override bool Check(CardData targetData)
    {
        return false;
    }
}
public class Scriptable<T> where T : ScriptableObject, new()
    {
        readonly Action<T> modifier;
        public Scriptable() { }
        public Scriptable(Action<T> modifier) { this.modifier = modifier; }
        public static implicit operator T(Scriptable<T> scriptable)
        {
            T result = ScriptableObject.CreateInstance<T>();
            scriptable.modifier?.Invoke(result);
            return result;
        }
    }


public class TargetModePierceOld : TargetMode
{


    public override bool TargetRow => true;

    public override Entity[] GetPotentialTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        var entitySet = new HashSet<Entity>();

        TargetModeBasic basic = new Scriptable<TargetModeBasic>();

        var entities = basic.GetPotentialTargets(entity, target, targetContainer);
        entitySet.AddRange(entities ?? []);

        if (entitySet.Count <= 0)
        {
            return null;
        }

        var behind = GetBehind(entities.First());

        if (behind != null)
        {
            entities = basic.GetPotentialTargets(entity, behind, targetContainer);
            entitySet.AddRange(entities ?? []);
        }

        foreach (var entity1 in entitySet)
        {
           
        }

        return entitySet.Count <= 0 ? null : entitySet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }

    private static Entity GetBehind(Entity target)
    {
        //   Entity target = hit.target;
        // CardContainer container = target.containers[0];
        // int index1 = container.IndexOf(target);
        // int index2 = Mathf.Min(index1 + this.GetAmount(), container.max - 1);

        foreach (var cardContainer in target.actualContainers.ToArray())
        {
            if (!(cardContainer is CardSlot cardSlot) || !(cardContainer.Group is CardSlotLane group))
            {
                continue;
            }
            int index = group.slots.IndexOf(cardSlot) + 1;
            if (index >= group.slots.Count) continue;
            var rowEntity = group.slots[group.slots.IndexOf(cardSlot) + 1].GetTop();

            if ((bool)rowEntity)
            {
                return rowEntity;
            }
        }

        return null;
    }
}
public class TargetModePierce : TargetModeBasic
{
    public override Entity[] GetPotentialTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        Debug.LogWarning((entity, target, targetContainer));

        var entitySet = new HashSet<Entity>();

        Entity[] targets = base.GetPotentialTargets(entity, target, targetContainer);
        if (targets == null)
            return null;

        entitySet.AddRange(targets ?? []);

        var possibleBehind = targets?.SelectMany(target => GetBehind(entity, target)) ?? [];
        if (possibleBehind.Any())
            foreach (var behind in targets?.SelectMany(target => GetBehind(entity, target)))
                if (behind != null)
                {
                    entitySet.Add(behind);
                }

        return entitySet.Count <= 0 ? null : entitySet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }

    private static Entity[] GetBehind(Entity attacker, Entity target)
    {
        // Handle 2-tall pierce cards against 2-tall targets. 
        HashSet<Entity> result = [];


        // Handle units differently than items
        foreach (var lane in attacker.containers)
        {
            if (Battle.IsOnBoard(attacker))
            {
                var oppositeLane = Battle.instance.GetOppositeRow(lane as CardSlotLane);
                if (oppositeLane.Contains(target))
                {
                    List<Entity> enemiesInLane = oppositeLane.ToArray().ToList(); // This intermediate .ToArray() is important!
                    if (enemiesInLane.First() != target)
                        continue; // Sketchy way to avoid pic 4 (2-tall pierce)

                    int index = enemiesInLane.IndexOf(target) + 1;
                    if (index >= enemiesInLane.Count) continue;

                    result.Add(enemiesInLane[index]);
                }
                else // The target is not directly opposite our row
                {
                    // If needed eg with 3 rows, we should pierce the nearest part of the enemy
                    // Otherwise we simply hit the target's (only) row

                    var targetLane = target.containers.OfType<CardSlotLane>().FirstOrDefault();
                    if (targetLane == null) continue;

                    List<Entity> enemiesInLane = targetLane.ToArray().ToList();
                    int index = enemiesInLane.IndexOf(target) + 1;
                    if (index >= enemiesInLane.Count) continue;

                    result.Add(enemiesInLane[index]);
                }
            }
            else // Attacker is an item
            {
                // TODO: Taking FirstOrDefault() here means it only targets the row the boss spawned from
                // To change it to attack all rows its on, make this a foreach loop
                var targetLane = target.containers.OfType<CardSlotLane>().FirstOrDefault();
                if (targetLane == null) continue;
                List<Entity> enemiesInLane = targetLane.ToArray().ToList();

                int index = enemiesInLane.IndexOf(target) + 1;
                if (index >= enemiesInLane.Count) continue;

                result.Add(enemiesInLane[index]);
            }

        }

 
        return result.ToArray();
    }
}
public class TargetModePincer : TargetModeRow
{
    public override bool TargetRow => false;

    public override Entity[] GetPotentialTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        Entity[] potentialTargets = base.GetPotentialTargets(entity, target, targetContainer);
        if (potentialTargets == null)
        {
            return null;
        }

        return (potentialTargets.Length < 2) ? potentialTargets : new Entity[2]
        {
            potentialTargets[0],
            potentialTargets[potentialTargets.Length + 1]
        };
    }

    public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }
}


internal class StatusEffectAlternateTrait : StatusEffectTemporaryTrait
{

    public TraitData[] traits;

    public int index = 0;
    public override void Init()
    {
        OnCardPlayed += (_, __) => { return Cycle(); };
        base.Init();
    }

    public IEnumerator Cycle()
    {
        yield return base.EndRoutine();

        index++; //Move to the next trait.
        index %= traits.Length; //Wrap-around if necessary
        trait = traits[index]; //Replace the current trait with the new one

        yield return base.StackRoutine(count);
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        return entity?.data?.cardType?.name == "Leader";
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        return (entity == target && !target.silenced);
    }

}

public class TargetModeSlash2 : TargetMode
{
    public override bool TargetRow => false;

    public override Entity[] GetPotentialTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        var entitySet = new HashSet<Entity>();

        var basic = new TargetModeBasic();

        var entities = basic.GetPotentialTargets(entity, target, targetContainer);
        entitySet.AddRange(entities ?? []);

        if (entitySet.Count <= 0)
        {
            return null;
        }

        var adjacent = GetAdjacent(entities.First());

        if (adjacent != null)
        {
            entities = basic.GetPotentialTargets(entity, adjacent, targetContainer);
            entitySet.AddRange(entities ?? []);
        }

        return entitySet.Count <= 0 ? null : entitySet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(
        Entity entity,
        Entity target,
        CardContainer targetContainer)
    {
        return GetTargets(entity, target, targetContainer);
    }

    private static Entity GetAdjacent(Entity target)
    {
        foreach (var cardContainer in target.actualContainers.ToArray())
        {
            if (!(cardContainer is CardSlot cardSlot) || !(cardContainer.Group is CardSlotLane group))
            {
                continue;
            }

            var slot = group.slots.IndexOf(cardSlot);

            foreach (var row in Battle.instance.GetRows(target.owner))
            {
                var entity = row[slot];

               

                if (entity != null && entity != target)
                {
                    return entity;
                }
            }
        }

        return null;
    }
}


public class StatusEffectAppearOnTopNoMatterWhat : StatusEffectData
{
    public override void Init()
    {
        Events.OnCardDraw += Cheat; //Step 1

    }

    public void OnDestroy()
    {
        Events.OnCardDraw -= Cheat;
    }
    private void Cheat(int _)
    {
        if (target?.containers != null)
        {
            CardContainer original = null;
            if (target.containers.Contains(References.Player.drawContainer)) //Step 2a: in draw
            {
                original = References.Player.drawContainer;
            }
            else if (target.containers.Contains(References.Player.discardContainer)) //Step 2b: in discard
            {
                original = References.Player.discardContainer;
            }

            if (original != null) //Step 3
            {
                original.Remove(target);
                References.Player.drawContainer.Add(target);
            }
        }


    }
}

public class StatusEffectGEM : StatusEffectData
{
    public override bool HasStackRoutine => true;
    public override IEnumerator StackRoutine(int stacks)
    {
        yield return EXPChangedEvent(target, type);
    }
    public override IEnumerator RemoveStacks(int amount, bool removeTemporary)
    {
        yield return base.RemoveStacks(amount, removeTemporary);
        yield return EXPChangedEvent(target, type);
    }

    //Creating a new event protocol, similar to what happens with OnCardMove, etc.
    public static IEnumerator EXPChangedEvent(Entity entity, string type)
    {
        //This code is similar to most X-Event methods in StatusEffectSystem
        StatusEffectSystem.eventRoutineCount++;
        StatusEffectSystem.activeEffects.Freeze();
        int c = StatusEffectSystem.activeEffects.Count;
        for (int i = c - 1; i >= 0; i--)
        {
            int count = StatusEffectSystem.activeEffects.Count;
            if (count < c)
            {
                i -= c - count;
                c = count;
            }

            if (i < 0)
            {
                break;
            }

            StatusEffectData statusEffectData = StatusEffectSystem.activeEffects[i];
            if (statusEffectData is IEXPListener se && statusEffectData.target != null && se.RunEXPChanged(entity, type))
            {
                yield return se.EXPChangedRoutine(entity, type);
            }
        }
        StatusEffectSystem.activeEffects.Thaw();
        StatusEffectSystem.eventRoutineCount--;
        yield return Sequences.Null();
    }
}

//Interfaces!
//Interfaces are contracts that you can assign to classes. Classes implementing interfaces must have the interfaces properties/methods
public interface IEXPListener
{
    bool RunEXPChanged(Entity entity, string type);
    IEnumerator EXPChangedRoutine(Entity entity, string type);

}

public class StatusEffectApplyXWhileHavingY : StatusEffectWhileActiveX, IEXPListener
{
    //Add your changes here as well (boostable scriptable amounts, I think)

    public override int GetAmount(Entity entity, bool equalAmount = false, int equalTo = 0)
    {
        var i = scriptableAmount ? GetAmount() : 1;
        return base.GetAmount(entity, equalAmount, equalTo) * i;
    }

    //-----------------------------------------------------------------------------------------

    bool reverse = false;

    public string targetType; //CHANGE IN BUILDER




    public override void Init()
    {
        base.Init();
        //doPing = false;
    }

    public override bool RunCardMoveEvent(Entity entity)
    {
        if (applyToFlags == ApplyToFlags.Self)
        {
            return false; //Generally, this should be true, but in your case, checking for gaining/losing power is more efficient.
        }
        if (active)
        {
            if (target == entity)
            {
                return true;
            }
            CardContainer[] other = containersToAffect.Select((CardContainer a) => a.Group).ToArray();
            return (entity.containers.ContainsAny(other) || entity.preContainers.ContainsAny(other)
                || containersToAffect.ContainsAny(entity.containers) || containersToAffect.ContainsAny(entity.preContainers));
        }
        return false;
    }

    public override bool CanActivate()
    {
        bool typePresent = target.statusEffects.Any((effect) => effect.type == targetType);
        if (typePresent ^ reverse)
        {
            return base.CanActivate(); //Last minute change. Probably doesn't do anything
        }
        return false;
    }

    public bool RunEXPChanged(Entity entity, string type)
    {
        if (entity == target && type == targetType)
        {
            return true;
        }
        return false;
    }

    public IEnumerator EXPChangedRoutine(Entity entity, string type)
    {
        bool typePresent = entity.statusEffects.Any((effect) => effect.type == type);
        if (active && (!typePresent ^ reverse))
        {
            yield return Deactivate();
        }
        else if (!active && (typePresent ^ reverse))
        {
            yield return Activate();
        }
    }
}


//NEW STATUS EFFECTS--------------------------------------------------------------------------------------------------

public class StatusEffectRage : StatusEffectData
{
    public bool cardPlayed;

    public int current;

    public int amountToClear;

    public override void Init()
    {
        base.OnTurnEnd += ActionPerformed;
    }

    public override bool RunStackEvent(int stacks)
    {
        current += stacks;
        target.tempDamage += stacks;
        return false;
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (!cardPlayed && entity == target && count > 0 && targets != null && targets.Length != 0)
        {
            cardPlayed = true;
            amountToClear = current;
        }

        return false;
    }

    public override bool RunActionPerformedEvent(PlayAction action)
    {
        if (cardPlayed)
        {
            return ActionQueue.Empty;
        }

        return false;
    }

    public IEnumerator ActionPerformed(Entity entity)
    {
        cardPlayed = false;
        yield return Clear(amountToClear);
    }

    public IEnumerator Clear(int amount)
    {
        int amount2 = amount;
        Events.InvokeStatusEffectCountDown(this, ref amount2);
        if (amount2 != 0)
        {
            current -= 1;
            target.tempDamage -= 1;
            yield return CountDown(target,1);
        }
    }

    public override bool RunEndEvent()
    {
        target.tempDamage -= current;
        return false;
    }
}




public class ScriptableCurrentCounter : ScriptableAmount
{
    public override int Get(Entity entity)
    {
        return entity.counter.current;
    }
}

public class StatusEffectWhileActiveXWithBoostableScriptableAmount : StatusEffectWhileActiveX
{
    public override int GetAmount(Entity entity, bool equalAmount = false, int equalTo = 0)
    {
        var i = scriptableAmount ? GetAmount() : 1;
        return base.GetAmount(entity, equalAmount, equalTo) * i;
    }
}
public class ScriptableAlliesWithTrait : ScriptableAmount
{
    public TraitData trait;
    public bool allies;
    public bool enemies;
    public float multiplier = 1;



    public override int Get(Entity entity)
    {

        var result = 0;


        if (allies)
            entity.GetAllAllies().DoIf(a => a?.traits == null,
            a => Debug.LogWarning((a, a?.traits?.Where(t => t != null && t.data != null).Join())));

        if (allies)
            result += entity.GetAllAllies().Count(a => a.traits.Any(t => t.data.name == trait.name));



        if (enemies)
            result += entity.GetAllEnemies().Count(a => a.traits.Any(t => t.data.name == trait.name));


        return Mathf.FloorToInt(result * multiplier);

    }
}



public class StatusEffectApplyXWhenItemPlayed : StatusEffectApplyXOnCardPlayed
{
    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (entity.data.cardType.name == "Item")
        {
            return true;
        }

        return false;
    }
}


public class StatusEffectMikuSupport : StatusEffectData
{
    public ScriptableAmount scriptableAmount;
    public override void Init()
    {
        base.OnCardPlayed += CardPlayed;
    }




    public IEnumerator CardPlayed(Entity entity, Entity[] targets)
    {
        target.damage.current += (1);
        target.PromptUpdate();
        yield return RemoveStacks(1, removeTemporary: false);
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (entity == target && count > 0)
        {
            //cardPlayed = true;

            return !(ActionQueue.GetActions().Any(a => a is ActionTrigger at && at.entity == target));

        }

        return false;
    }
}

public class StatusEffectGuide : StatusEffectData
{
    public enum CountDownType
    {
        OnCounter,
        OnTurnEnd
    }

    [SerializeField]
    public CountDownType countDownType;

    public bool primed;

    public override void Init()
    {
        base.OnHit += Hit;
        base.OnTurnEnd += CustomCountDown;
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (hit.target == target)
        {
            return hit.counterReduction > 0;
        }

        return false;
    }

    public IEnumerator Hit(Hit hit)
    {
        while (hit.counterReduction > 0 && count > 0)
        {
            if (countDownType == CountDownType.OnCounter)
            {
                count--;
            }

            hit.counterReduction--;
        }

        if (count <= 0)
        {
            yield return Remove();
        }
    }

    public override bool RunTurnStartEvent(Entity entity)
    {
        if (!primed && entity == target && countDownType == CountDownType.OnTurnEnd && Battle.IsOnBoard(entity))
        {
            primed = true;
        }

        return false;
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        if (entity == target && primed)
        {
            return countDownType == CountDownType.OnTurnEnd;
        }

        return false;
    }

    public IEnumerator CustomCountDown(Entity entity)
    {
        int amount = 0;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
        }
    }
}

internal class ScriptableMissingHealth : ScriptableAmount
{
    public override int Get(Entity entity)
    {
        if (!entity)
        {
            return 0;
        }

        return entity.hp.max - entity.hp.current;

    }

}

internal class ScriptableHalfHealth : ScriptableAmount
{
    public override int Get(Entity entity)
    {
        if (!entity)
        {
            return 0;
        }

        return entity.hp.current/2;
    }

}


public class StatusEffectNullForItems : StatusEffectData
{
    public bool primed;

    public override void Init()
    {
        OnTurnEnd += Check;
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        if (!target.enabled)
            return false;

        if (entity != target.owner.entity)
            return false;

        return target.InHand();
    }

    private IEnumerator Check(Entity entity)
    {
        yield return Sequences.Wait(0.2f);
        const int amount = 1;
        yield return CountDown(target, amount);
    }

    public override bool RunBeginEvent()
    {
        target.silenceCount++;
        return false;
    }

    public override bool RunEndEvent()
    {
        target.silenceCount--;
        return false;
    }

    public override bool RunTurnStartEvent(Entity entity)
    {
        if (!primed && entity == target)
        {
            primed = true;
        }

        return false;
    }



}

public class StatusEffectStealthy : StatusEffectData
{
    public bool cardPlayed;

    public override void Init()
    {
        base.OnActionPerformed += ActionPerformed;
    }

    public override bool RunBeginEvent()
    {
        target.cannotBeHitCount++;
        return false;
    }

    public override bool RunEndEvent()
    {
        target.cannotBeHitCount--;
        return false;
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (!cardPlayed && entity == target && count > 0)
        {
            cardPlayed = true;
        }

        return false;
    }

    public override bool RunActionPerformedEvent(PlayAction action)
    {
        if (cardPlayed)
        {
            return ActionQueue.Empty;
        }

        return false;
    }

    public IEnumerator ActionPerformed(PlayAction action)
    {
        yield return CountDown();
    }

    public IEnumerator CountDown()
    {
        int amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        cardPlayed = false;
        if (amount != 0)
        {

            yield return CountDown(target, amount);
        }
    }
}

public class ScriptableAllies : ScriptableAmount
{
    public override int Get(Entity entity)
    {
        return entity.GetAllies().Count();
    }
}




public class StatusEffectBone : StatusEffectData
{
    public override void Init()
    {
        base.PostHit += Check;
        base.OnHit += Check2;
    }

    public override bool RunPostHitEvent(Hit hit)
    {
        if (hit.target == target && hit.canRetaliate && hit.Offensive && hit.BasicHit)
        {
            return hit.attacker != target;
        }

        return false;
    }



    public IEnumerator Check2(Hit hit)
    {

        if ((bool)hit.attacker && hit.attacker.canBeHit)
        {
            Hit hit2 = new Hit(target, hit.attacker, count)
            {
                canRetaliate = false,
                damageType = "spikes"
            };
            yield return hit2.Process();
        }
  
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (hit.target == target && hit.canRetaliate && hit.Offensive && hit.BasicHit)
        {
            return hit.target == target;
        }

        return false;
    }

    public IEnumerator Check(Hit hit)
    {
        count -= hit.damageBlocked;
        count -= hit.damage;

        if (count <= 0)
        {
            yield return Remove();
        }

        target.PromptUpdate();
    }

   
}



public class StatusEffectApplyXInstantIGNORE : StatusEffectApplyXInstant
{
 
    public override bool TargetSilenced() => false;
}


public class ScriptableCurrentStatusIgnoreBoost : ScriptableAmount
{
    public string statusType = "shroom";
    private int offset;

    public override int Get(Entity entity)
    {
        int num;
        if (!entity)
        {
            num = offset;
        }
        else
        {
            StatusEffectData statusEffectData = entity.FindStatus(statusType);
            num = (((object)statusEffectData != null) ? (statusEffectData.count + offset) : offset);
        }

        int amount = num;
        return amount; //The only effective change
    }
}

internal class StatusEffectApplyXOnHitBasedOnTarget : StatusEffectApplyXOnHit
{
    /* Note only works for applying scriptable damage factors, not effects */
    public override bool RunPreAttackEvent(Hit hit)
    {
        if (hit.attacker == target && target.alive && target.enabled && (bool)hit.target)
        {
            if (addDamageFactor != 0 || multiplyDamageFactor != 1f)
            {
                bool flag = true;
                TargetConstraint[] array = applyConstraints;
                foreach (TargetConstraint targetConstraint in array)
                {
                    if (!targetConstraint.Check(hit.target) && (!(targetConstraint is TargetConstraintHasStatus targetConstraintHasStatus) || !targetConstraintHasStatus.CheckWillApply(hit)))
                    {
                        flag = false;
                        break;
                    }
                }

                if (flag)
                {
                    int amount = GetAmount(hit.target);
                    if (addDamageFactor != 0)
                    {
                        hit.damage += amount * addDamageFactor;
                    }

                    if (multiplyDamageFactor != 1f)
                    {
                        hit.damage = Mathf.RoundToInt((float)hit.damage * multiplyDamageFactor);
                    }
                }
            }

            if (!hit.Offensive && (hit.damage > 0 || ((bool)effectToApply && effectToApply.offensive)))
            {
                hit.FlagAsOffensive();
            }

            storedHit.Add(hit);
        }

        return false;
    }

}

public class ScriptableAlliesWithStatus : ScriptableAmount
{
    public StatusEffectData status;
    public bool allies;
    public bool enemies;
    public float multiplier = 1;



    public override int Get(Entity entity)
    {

        var result = 0;


        if (allies)
            entity.GetAllAllies().DoIf(a => a?.traits == null,
            a => Debug.LogWarning((a, a?.traits?.Where(t => t != null && t.data != null).Join())));

        if (allies)
            result += entity.GetAllAllies().Count(a => a.statusEffects.Any(s => s.name == status.name));



        if (enemies)
            result += entity.GetAllEnemies().Count(a => a.statusEffects.Any(s => s.name == status.name));


        return Mathf.FloorToInt(result * multiplier);

    }
}


public class StatusEffectHolyMantle : StatusEffectData
{

    public override void Init()
    {
        base.OnHit += Check;
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (hit.target == target && hit.damage > 0)
        {
            return !hit.nullified;
        }

        return false;
    }

    public IEnumerator Check(Hit hit)
    {
        hit.damageBlocked = hit.damage;
        hit.damage = 0;


        yield return hit;

        target.PromptUpdate();
    }
}

public class StatusEffectFracture : StatusEffectData
{
    public override void Init()
    {
        base.OnHit += Hit;
        base.OnTurnEnd += DealDamage2;
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (hit.Offensive && count > 0)
        {
            return hit.target == target;
        }

        return false;
    }

    public IEnumerator Hit(Hit hit)
    {
        hit.damage += count;

        if (count <= 0)
        {
            yield return Remove();
        }

        Hit hit2 = new Hit(target, hit.attacker, count)
        {
            canRetaliate = false,
            damageType = "fracture"
        };
        target.PromptUpdate();
    }
    public IEnumerator DealDamage2(Entity entity)
    {

        int amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
        }
    }
}


namespace YippieCustomeFrame
{
}


internal class StatusEffectRandomBonusDamage : StatusEffectBonusDamageEqualToX
{
    public int lowEnd;

    public override void Init()
    {
        PreCardPlayed += RandomGain;
    }

    public IEnumerator RandomGain(Entity entity, Entity[] targets)
    {
        var amount = Random.Range(lowEnd, GetAmount());
        switch (toReset)
        {
            case true when amount == currentAmount:
                yield break;
            case true:
                LoseCurrentAmount();
                break;
        }

        if (amount > 0)
            yield return GainAmount(amount);
    }
}

namespace Sillies
{

    [HarmonyPatch]
    public class AddressablesHandler
    {
        // Adjust these 3 for different mods
        public const string spriteAtlasPath = "Assets/UNFRIENDLY/SPRITES.spriteatlas";
        static WildfrostMod Instance => UnGooberShop.Instance;
        static SpriteAtlas Sprites => UnGooberShop.Cards;


        public static string CatalogFolder => Path.Combine(Instance.ModDirectory, "Windows");
        public static string CatalogPath => Path.Combine(CatalogFolder, "catalog.json");

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Extensions), nameof(Extensions.ToSprite), typeof(string))]
        static bool PatchPathToSprite(string path, ref Sprite __result)
        {
            Debug.LogWarning("oy you talkin to me? " + new DirectoryInfo(path).FullName.Contains(new DirectoryInfo(Instance.ModDirectory).FullName));
            if (!new DirectoryInfo(path).FullName.Contains(new DirectoryInfo(Instance.ModDirectory).FullName))
                return true; // the path is not a subfolder of this mod directory

            Debug.LogWarning("aye here's some advice");
            string filename = Path.GetFileNameWithoutExtension(path);
            __result = Sprites?.GetSprite(filename);

            Debug.LogWarning((Sprites, __result, path));

            return !__result;
        }
    }


}
internal class StatusEffectBerryGoop : StatusEffectData
{
    public bool subbed;

    public bool primed;

    public override void Init()
    {
        base.OnTurnEnd += DealDamage;
        Events.OnPostProcessUnits += Prime;
        subbed = true;
    }

    public void OnDestroy()
    {
        Unsub();
    }

    public void Unsub()
    {
        if (subbed)
        {
            Events.OnPostProcessUnits -= Prime;
            subbed = false;
        }
    }

    public void Prime(Character character)
    {
        primed = true;
        Unsub();
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        if (primed && target.enabled && target.hp.current < target.hp.max)
        {
            return entity == target;
        }

        return false;
    }

    public IEnumerator DealDamage(Entity entity)
    {
        Hit hit = new Hit(GetDamager(), target, -count);
        target.curveAnimator?.Ping();
        yield return hit.Process();
        yield return Sequences.Wait(0.2f);
        int amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
        }
    }
}

public class TargetConstraintHasAttackStat : TargetConstraint
{
    public override bool Check(Entity target)
    {
        return (target.data != null && target.HasAttackIcon()) ? (!not) : not;
    }

    public override bool Check(CardData targetData)
    {
        return (targetData != null && targetData.hasAttack) ? (!not) : not;
    }
}

//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------
//STATUS EFFECTS NEW-------------------------------------------------------------


internal class StatusEffectEnergyJam : StatusEffectData
{
    public override void Init()
    {
        base.OnHit += Check;
        base.OnTurnEnd += Decrease;
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (target.enabled && target.alive && hit.canRetaliate && hit.BasicHit && hit.Offensive && Battle.IsOnBoard(target) && hit.target == target)
        {
            return true;
        }

        return false;
    }

    public IEnumerator Check(Hit hit)
    {
        yield return Run(GetTarget(hit), 1);
        yield return RemoveStacks(2, removeTemporary: false);
    }



    public Entity GetTarget(Hit hit)
    {
        HashSet<Entity> allUnits = Battle.GetAllUnits(Battle.GetOpponent(target.owner));
        List<Entity> list = new List<Entity>();
        foreach (Entity item in allUnits)
        {
            if ((object)item != null && item.counter.current > 0 && !item.IsSnowed && !item.silenced)
            {
                if (list.Count() == 0)
                {
                    list.Add(item);
                }
                else if (item.counter.current == list[0].counter.current)
                {
                    list.Add(item);
                }
                else if (item.counter.current > list[0].counter.current)
                {
                    list = new List<Entity> { item };
                }
            }
        }

        if (list.Count() == 0)
        {
            return null;
        }

        return list.RandomItem();
    }

    public IEnumerator Run(Entity entity, int amount)
    {
        if (entity != null)
        {
            yield return StatusEffectSystem.Apply(entity, target, UnGooberShop.Instance.TryGet<StatusEffectData>("Reduce Counter"), amount);
        }
    }
    public IEnumerator Decrease(Entity entity)
    {
        int amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
        }
    }
}





public class StatusEffectSucker : StatusEffectApplyXWhenHit
{

    public Hit storedHit;

    public override void Init()
    {
        base.OnTurnEnd += Decrease;
        base.Init();
    }

    public override bool RunHitEvent(Hit hit)
    {

        if (target.enabled && hit.target == target && hit.canRetaliate && (!targetMustBeAlive || (target.alive && Battle.IsOnBoard(target))) && hit.Offensive && hit.BasicHit)
        {

            storedHit = hit;

            return false;
        }

        return false;
    }

    public override bool RunPostHitEvent(Hit hit)
    {
        return hit == storedHit;
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        if (target.enabled)
        {
            return entity == target;
        }

        return false;
    }

    public IEnumerator Decrease(Entity entity)
    {
        int amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
        }
    }

}

internal class StatusEffectToxic : StatusEffectData
{
    public bool subbed;

    public bool primed;

    public override void Init()
    {
        base.OnTurnEnd += DealDamage;
        Events.OnPostProcessUnits += Prime;
        subbed = true;
    }

    public void OnDestroy()
    {
        Unsub();
    }

    public void Unsub()
    {
        if (subbed)
        {
            Events.OnPostProcessUnits -= Prime;
            subbed = false;
        }
    }

    public void Prime(Character character)
    {
        primed = true;
        Unsub();
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        if (primed && target.enabled)
        {
            return entity == target;
        }

        return false;
    }

    public IEnumerator DealDamage(Entity entity)
    {
        Entity entity2 = null;
        CardContainer[] array = target.actualContainers.ToArray();
        CardContainer[] array2 = array;
        CardSlotLane cardSlotLane2 = default(CardSlotLane);
        foreach (CardContainer cardContainer2 in array2)
        {
            CardSlot item2 = cardContainer2 as CardSlot;
            int num;
            if ((object)item2 != null)
            {
                CardContainer group = cardContainer2.Group;
                cardSlotLane2 = group as CardSlotLane;
                num = (((object)cardSlotLane2 != null) ? 1 : 0);
            }
            else
            {
                num = 0;
            }

            if (num != 0)
            {
                for (int i = cardSlotLane2.slots.IndexOf(item2) + 1; i < cardSlotLane2.slots.Count; i++)
                {
                    entity2 = cardSlotLane2.slots[i].GetTop();
                    if ((bool)entity2)
                    {
                        break;
                    }
                }
            }

            cardSlotLane2 = null;
        }

        Hit hit = new Hit(GetDamager(), target, count)
        {
            screenShake = 0.25f,
            damageType = "toxic"
        };
        yield return hit.Process();
        yield return Sequences.Wait(0.2f);
        int amount = count;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount != 0)
        {
            yield return CountDown(entity, amount);
            if ((bool)entity2)
            {
                yield return StatusEffectSystem.Apply(entity2, applier, UnGooberShop.Instance.TryGet<StatusEffectData>("Toxic"), amount);
                yield return Sequences.Wait(0.4f);
            }
        }
    }
}


//SEQUENCE!----------------------------------------------------------------------

public class StatusEffectInstantItemShop : StatusEffectInstant
{
    public override IEnumerator Process()
    {
        ItemShopEncounter._Run(target);
        //References.instance.StartCoroutine(WaitForControl());
        return base.Process();
    }
}





public class TargetModeTrueAll : TargetMode
{
    [SerializeField]
    public TargetConstraint[] constraints;

    public override bool NeedsTarget => false;

    public override Entity[] GetPotentialTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        hashSet.AddRange(from e in entity.GetAllEnemies()
                         where (bool)e && e.enabled && e.alive && e.canBeHit && CheckConstraints(e)
                         select e);
        hashSet.AddRange(from a in entity.GetAllAllies()
                         where (bool)a && a.enabled && a.alive && a.canBeHit && CheckConstraints(a)
                         select a);
        if (hashSet.Count <= 0)
        {
            return null;
        }

        return hashSet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        hashSet.AddRange(Battle.GetCardsOnBoard(target.owner));
        hashSet.Remove(entity);
        if (hashSet.Count <= 0)
        {
            return null;
        }

        return hashSet.ToArray();
    }

    public bool CheckConstraints(Entity target)
    {
        TargetConstraint[] array = constraints;
        if (array != null && array.Length > 0)
        {
            return constraints.All((TargetConstraint c) => c.Check(target));
        }

        return true;
    }
}

public class TargetModeAllAllies : TargetMode
{
    [SerializeField]
    public TargetConstraint[] constraints;

    public override bool NeedsTarget => false;

    public override Entity[] GetPotentialTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        hashSet.AddRange(from e in entity.GetAllAllies()
                         where (bool)e && e.enabled && e.alive && e.canBeHit && CheckConstraints(e)
                         select e);
        if (hashSet.Count <= 0)
        {
            return null;
        }

        return hashSet.ToArray();
    }

    public override Entity[] GetSubsequentTargets(Entity entity, Entity target, CardContainer targetContainer)
    {
        HashSet<Entity> hashSet = new HashSet<Entity>();
        hashSet.AddRange(Battle.GetCardsOnBoard(target.owner));
        hashSet.Remove(entity);
        if (hashSet.Count <= 0)
        {
            return null;
        }

        return hashSet.ToArray();
    }

    public bool CheckConstraints(Entity target)
    {
        TargetConstraint[] array = constraints;
        if (array != null && array.Length > 0)
        {
            return constraints.Any((TargetConstraint c) => c.Check(target));
        }

        return true;
    }
}

public class StatusEffectApplyXWhenItemsAttack : StatusEffectApplyX
{
    public Entity attacker;
    public override void Init()
    {
        base.PreAttack += HitCheck;
    }

    public override bool RunPreAttackEvent(Hit hit)
    {

        if (target.enabled && target.alive && hit.attacker.owner == target.owner && hit.attacker != target && attacker != null)
        {
            attacker = null;
            return hit.Offensive;
        }

        return false;
    }

    public override bool RunPreCardPlayedEvent(Entity entity, Entity[] targets)
    {
        if (entity.data.cardType.name == "Item")
        {
            attacker = entity;
            return true;

        }

        return false;
    }

    public IEnumerator HitCheck(Hit hit)
    {
        return Run(GetTargets(hit));
    }
}


[HarmonyPatch(typeof(Entity), "CanPlayOn", typeof(Entity), typeof(bool))]
internal static class EntityPatches
{
    private static bool Prefix(Entity target)
    {
        return !Battle.IsOnBoard(target) || target.cannotBeHitCount <= 0;
    }
}
public class TargetConstraintInColumn : TargetConstraint
{
    public int targetColumn = 2;
    public override bool Check(CardData targetData) => this.not;
    public override bool Check(Entity target)
    {
        List<CardContainer> rows = Battle.instance.GetRows(target.owner);
        foreach (CardContainer cardContainer in rows)
        {
            if (cardContainer is CardSlotLane cardSlotLane)
            {
                if (targetColumn > cardSlotLane.slots.Count)
                    continue;

                CardSlot slot = cardSlotLane.slots[targetColumn];
                if (target.InContainer(slot))
                    return !this.not;
            }
        }
        return this.not;
    }
}
public class StatusEffectCannotGainDamage : StatusEffectData
{
    public override bool RunApplyStatusEvent(StatusEffectApply apply)
    {
        if (apply.target == this.target && !this.target.silenced && CheckEffectType(apply.effectData))
        {
            apply.count = 0;
        }
        return false;
    }

    public static bool CheckEffectType(StatusEffectData effectData)
    {
        if (effectData)
        {
            string type = effectData.type;
            if (effectData is StatusEffectApplyX) return ((StatusEffectApplyX)effectData).effectToApply.type == "damage up";
            return type == "damage up";
        }
        return false;
    }
}

[HarmonyPatch(typeof(BoardDisplay), "SetUp", new Type[]
    {
        typeof(CampaignNode),
        typeof(CardController)
    })]
internal static class PatchSlots
{
    internal static void Prefix(BoardDisplay __instance)
    {
        __instance.enemyRowLength = 3;
        __instance.playerRowLength = 3;
    }
}

//This patch was changed
[HarmonyPatch(typeof(Battle), "GetCardsOnBoard", new Type[]
    {
        typeof(Character)
    })]
internal static class PatchGetCardsOnBoard
{
    internal static bool Prefix(Character character, ref List<Entity> __result)
    {
        bool breakFlag = false;

        __result = new List<Entity>();
        int num = Battle.instance.rows[character].Count; //rows
        for (int j = 0; j < 99; j++) //It won't reach 99, breakflag should stop that
        {
            breakFlag = true;
            for (int i = 0; i < num; i++)
            {
                if (Battle.instance.GetRow(character, i) is CardSlotLane cardSlotLane)
                {
                    if (cardSlotLane.slots.Count <= j) //Allows the possibility of rows of different sizes
                    {
                        continue;
                    }
                    breakFlag = false;
                    Entity top = cardSlotLane.slots[j].GetTop();
                    if ((object)top != null && !__result.Contains(top))
                    {
                        __result.Add(top);
                    }
                }
            }
            if (breakFlag)
            {
                break;
            }
        }
        return false;
    }
}






public class StatusEffectInstantTutor : StatusEffectInstant
{
    public enum CardSource
    {
        Draw,
        Discard,
        Custom // Use Summon Copy
    }

    public CardSource source = CardSource.Draw;
    public string[] customCardList;
    public int amount;
    public StatusEffectInstantSummon summonCopy;
    public CardData.StatusEffectStacks[] addEffectStacks;
    public LocalizedString title;

    private CardContainer _cardContainer;
    private GameObject _gameObject;
    private GameObject _objectGroup;

    private Entity _selected;
    private CardPocketSequence _sequence;
    public Predicate<CardData> Predicate;

    public override IEnumerator Process()
    {


        _sequence = FindObjectOfType<CardPocketSequence>(true);
        var cc = (CardControllerSelectCard)_sequence.cardController;
        cc.pressEvent.AddListener(ChooseCard);
        cc.canPress = true;
        var container = GetCardContainer();

        if (source == CardSource.Custom)
            foreach (var entity in container)
                yield return entity.GetCard().UpdateData();

        CinemaBarSystem.In();
        CinemaBarSystem.SetSortingLayer("UI2");
        if (!title.IsEmpty)
            CinemaBarSystem.Top.SetPrompt(title.GetLocalizedString(), "Select");
        _sequence.AddCards(container);
        yield return _sequence.Run();

        if (_selected != null) //Card Selected
        {
            Events.InvokeCardDraw(1);
            yield return Sequences.CardMove(_selected, [References.Player.handContainer]);
            References.Player.handContainer.TweenChildPositions();
            Events.InvokeCardDrawEnd();
            _selected.flipper.FlipUp();
            yield return Sequences.WaitForAnimationEnd(_selected);
            yield return new ActionRunEnableEvent(_selected).Run();
            _selected.display.hover.enabled = true;

            foreach (var stack in addEffectStacks)
                ActionQueue.Stack(new ActionApplyStatus(_selected, null, stack.data, stack.count));

            _selected.display.promptUpdateDescription = true;
            _selected.PromptUpdate();

            ActionQueue.Stack(new ActionSequence(_selected.UpdateTraits()) { note = $"[{_selected}] Update Traits" });

            _selected = null;
        }

        _cardContainer?.ClearAndDestroyAllImmediately();

        cc.canPress = false;
        cc.pressEvent.RemoveListener(ChooseCard);

        CinemaBarSystem.Clear();
        CinemaBarSystem.Out();

        yield return Remove();
    }

    private void ChooseCard(Entity entity)
    {
        _selected = entity;
        _sequence.promptEnd = true;

        if (!summonCopy)
            return;

        var cardData = _selected.data;
        summonCopy.targetSummon.summonCard = cardData;
        summonCopy.withEffects = [.. addEffectStacks.Select(s => s.data)];
        ActionQueue.Stack(new ActionApplyStatus(target, target, summonCopy, count));
        _selected = null;
    }

    private CardContainer GetCardContainer()
    {
        switch (source)
        {
            case CardSource.Draw:
                return References.Player.drawContainer;
            case CardSource.Discard:
                return References.Player.discardContainer;
            case CardSource.Custom:
                _objectGroup = new GameObject("SelectCardRoutine");
                _objectGroup.SetActive(false);
                _objectGroup.transform.SetParent(GameObject.Find("Canvas/Padding/HUD/DeckpackLayout").transform.parent
                    .GetChild(0));
                _objectGroup.transform.SetAsFirstSibling();

                _gameObject = new GameObject("SelectCard");
                var rect = _gameObject.AddComponent<RectTransform>();
                rect.sizeDelta = new Vector2(7, 2);

                _cardContainer = CreateCardGrid(_objectGroup.transform, rect);

                FillCardContainer();

                _cardContainer.AssignController(Battle.instance.playerCardController);

                return _cardContainer;
            default:
                return null;
        }
    }

    private void FillCardContainer()
    {
        if (customCardList.Length <= 0)
        {
            PredicateContainer();
            return;
        }

        amount = amount == 0 ? customCardList.Length : amount;
        foreach (var cardName in InPettyRandomOrder(customCardList).Take(amount))
        {
            var cardData = UnGooberShop.Instance.TryGet<CardData>(cardName).Clone();
            var card = CardManager.Get(cardData, Battle.instance.playerCardController, References.Player,
                true,
                true);
            _cardContainer.Add(card.entity);
        }
    }

    private void PredicateContainer()
    {
        var predicate = UnGooberShop.Instance.TryGet<StatusEffectInstantTutor>(name).Predicate;
        if (predicate is null)
            throw new ArgumentException("No predicate found");

        var cards = AddressableLoader.GetGroup<CardData>("CardData")
            .Where(c => predicate.Invoke(c) && c.mainSprite?.name != "Nothing")
            .OrderBy(_ => PettyRandom.Range(0f, 1f)).ToList();
        if (amount != 0)
            cards = cards.Take(amount).ToList();

        cards.Do(cardData =>
        {
            var card = CardManager.Get(cardData.Clone(), Battle.instance.playerCardController, References.Player,
                true,
                true);
            _cardContainer.Add(card.entity);
        });
    }

    // Random Order from Pokefrost StatusEffectChangeData
    private static IOrderedEnumerable<T> InPettyRandomOrder<T>(IEnumerable<T> source)
    {
        return source.OrderBy(_ => Dead.PettyRandom.Range(0f, 1f));
    }

    // Card Grid Code by Phan
    private static CardContainerGrid CreateCardGrid(Transform parent, RectTransform bounds = null)
    {
        return CreateCardGrid(parent, new Vector2(2.25f, 3.375f), 5, bounds);
    }

    private static CardContainerGrid CreateCardGrid(Transform parent, Vector2 cellSize, int columnCount,
        RectTransform bounds = null)
    {
        var gridObj = new GameObject("CardGrid", typeof(RectTransform), typeof(CardContainerGrid));
        gridObj.transform.SetParent(bounds ?? parent);
        gridObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        var grid = gridObj.GetComponent<CardContainerGrid>();
        grid.holder = grid.GetComponent<RectTransform>();
        grid.onAdd = new UnityEventEntity(); // Fix null reference
        grid.onAdd.AddListener(entity =>
            entity.flipper.FlipUp()); // Flip up card when it's time (without waiting for others)
        grid.onRemove = new UnityEventEntity(); // Fix null reference

        grid.cellSize = cellSize;
        grid.columnCount = columnCount;

        AddScrollers(gridObj); // No click-and-drag. That needs Scroll View
        var scroller = gridObj.GetOrAdd<Scroller>();
        scroller.bounds = bounds; // Change scroller.bounds here if it only scrolls partially

        return grid;
    }

    /// <summary>
    ///     Generic way to make scrollable. Click-and-drag uses ScrollView
    /// </summary>
    /// <param name="parentObject"></param>
    private static void AddScrollers(GameObject parentObject)
    {
        var scroller = parentObject.GetOrAdd<Scroller>(); // Scroll with mouse
        parentObject.GetOrAdd<ScrollToNavigation>().scroller = scroller; // Scroll with controllers
        parentObject.GetOrAdd<TouchScroller>().scroller = scroller; // Scroll with touchscreen
    }



}









[HarmonyPatch(typeof(StatusEffectBombard), nameof(StatusEffectBombard.SetTargets))]
    class RemoveBombardTarget
    {
        static bool Prefix(StatusEffectBombard __instance)
        {
            if (!__instance.target.alive) return false;

            return true;
        }
    }

    public class StatusEffectInstantSummonInDeck : StatusEffectInstantSummon
    {
        public new enum Position
        {
            InFrontOf,
            EnemyRow,
            Hand,
            AppliersPosition,
            InFrontOfOrOtherRow,
            DrawPile,
            DiscardPile,
        }

        [SerializeField]
        public new bool canSummonMultiple;

        public new StatusEffectSummon targetSummon;

        [SerializeField]
        public new bool summonCopy;

        [SerializeField]
        public new Position summonPosition;

        [SerializeField]
        public new StatusEffectData[] withEffects;

        [SerializeField]
        public new bool queue = true;

        public new bool buildingToSummon;

        public new Entity toSummon;

        public override IEnumerator Process()
        {
            if (canSummonMultiple)
            {
                Routine.Clump clump = new Routine.Clump();
                int amount = GetAmount();
                for (int i = 0; i < amount; i++)
                {
                    if (summonCopy)
                    {
                        clump.Add(CreateCopyAndTrySummon());
                    }
                    else
                    {
                        clump.Add(TrySummon());
                    }
                }

                yield return clump.WaitForEnd();
            }
            else if (queue)
            {
                if (summonCopy)
                {
                    new Routine(CreateCopy(target, delegate (Entity e)
                    {
                        toSummon = e;
                    }));
                }

                ActionQueue.Stack(new ActionSequence(TrySummon())
                {
                    note = "Instant Summon"
                }, fixedPosition: true);
            }
            else
            {
                yield return TrySummon();
            }

            yield return base.Remove();
        }

        public new IEnumerator CreateCopy(Entity toCopy, UnityAction<Entity> onComplete)
        {
            buildingToSummon = true;
            Card card = null;
            if (CanSummon(out var container, out var _))
            {
                card = targetSummon.CreateCardCopy(target.data, container, applier.display.hover.controller);
                card.entity.startingEffectsApplied = true;
                yield return card.UpdateData();
                yield return targetSummon.CopyStatsAndEffects(card.entity, toCopy);
            }

            buildingToSummon = false;
            onComplete?.Invoke(card ? card.entity : null);
        }

        public new IEnumerator CreateCopyAndTrySummon()
        {
            yield return CreateCopy(target, delegate (Entity e)
            {
                toSummon = e;
            });
            if ((bool)toSummon)
            {
                yield return TrySummon();
            }
        }

        public new IEnumerator TrySummon()
        {
            if (buildingToSummon)
            {
                yield return new WaitUntil(() => toSummon);
            }

            if (CanSummon(out var container, out var shoveData))
            {
                if (shoveData != null)
                {
                    yield return ShoveSystem.DoShove(shoveData, updatePositions: true);
                }

                int amount = GetAmount();
                yield return toSummon ? targetSummon.SummonPreMade(toSummon, container, applier.display.hover.controller, applier, withEffects, amount) : (summonCopy ? targetSummon.SummonCopy(target, container, applier.display.hover.controller, applier, withEffects, amount) : targetSummon.Summon(container, applier.display.hover.controller, applier, withEffects, amount));
            }
            else if (NoTargetTextSystem.Exists())
            {
                if ((bool)toSummon)
                {
                    toSummon.RemoveFromContainers();
                    UnityEngine.Object.Destroy(toSummon);
                }

                yield return NoTargetTextSystem.Run(target, NoTargetType.NoSpaceToSummon);
            }

            yield return null;
        }

        public new static IEnumerator ApplyEffects(Entity applier, Entity entity, IEnumerable<StatusEffectData> effects, int count)
        {
            Hit hit = new Hit(applier, entity, 0)
            {
                countsAsHit = false,
                canRetaliate = false
            };
            foreach (StatusEffectData effect in effects)
            {
                hit.AddStatusEffect(effect, count);
            }

            yield return hit.Process();
        }

        public new bool CanSummon(out CardContainer container, out Dictionary<Entity, List<CardSlot>> shoveData)
        {
            bool result = false;
            container = null;
            shoveData = null;
            switch (summonPosition)
            {
                case Position.InFrontOf:
                    result = CanSummonInFrontOf(target, out container, out shoveData);
                    break;

                case Position.EnemyRow:
                    result = CanSummonInEnemyRow(target, out container, out shoveData);
                    break;

                case Position.Hand:
                    container = References.Player.handContainer;
                    result = true;
                    break;

                case Position.AppliersPosition:
                    result = CanSummonInFrontOf(applier, out container, out shoveData);
                    break;

                case Position.InFrontOfOrOtherRow:
                    if (CanSummonInFrontOf(target, out container, out shoveData))
                    {
                        result = container.owner.team == applier.owner.team || CanSummonInEnemyRow(target, out container, out shoveData);
                    }
                    break;

                case Position.DiscardPile:
                    container = References.Player.discardContainer;
                    result = true;
                    break;

                case Position.DrawPile:
                    container = References.Player.drawContainer;
                    result = true;
                    break;
            }

            return result;
        }

        public new static bool CanSummonInFrontOf(Entity inFrontOf, out CardContainer container, out Dictionary<Entity, List<CardSlot>> shoveData)
        {
            bool flag = false;
            container = null;
            shoveData = null;
            bool flag2 = Battle.IsOnBoard(inFrontOf);
            if (!inFrontOf.alive || !flag2)
            {
                if (inFrontOf.actualContainers.Count > 0)
                {
                    container = inFrontOf.actualContainers.RandomItem();
                    flag = true;
                }
                else if (inFrontOf.preActualContainers.Length != 0)
                {
                    container = inFrontOf.preActualContainers.RandomItem();
                    flag = true;
                }
            }

            if (!flag && flag2)
            {
                CardContainer slotToShove = GetSlotToShove(inFrontOf);
                if ((object)slotToShove != null)
                {
                    Entity top = slotToShove.GetTop();
                    if (!top || ShoveSystem.CanShove(top, top.owner.entity, out shoveData))
                    {
                        container = slotToShove;
                        flag = true;
                    }
                }
            }

            return flag;
        }

        public new static CardContainer GetSlotToShove(Entity entity)
        {
            if (entity.actualContainers.Count <= 0)
            {
                if (entity.preActualContainers.Length == 0)
                {
                    return null;
                }

                return entity.preActualContainers.RandomItem();
            }

            return entity.actualContainers.RandomItem();
        }

        public new static bool CanSummonInEnemyRow(Entity target, out CardContainer container, out Dictionary<Entity, List<CardSlot>> shoveData)
        {
            bool result = false;
            container = null;
            shoveData = null;
            CardContainer[] array = target.containers;
            if (array == null || array.Length == 0)
            {
                array = target.preContainers;
            }

            if (array != null && array.Length != 0)
            {
                array.Shuffle();
                CardContainer[] array2 = array;
                for (int i = 0; i < array2.Length; i++)
                {
                    if (!(array2[i] is CardSlotLane row))
                    {
                        continue;
                    }

                    CardSlotLane oppositeRow = References.Battle.GetOppositeRow(row);
                    if ((object)oppositeRow != null)
                    {
                        CardSlot cardSlot = oppositeRow.slots[0];
                        Entity top = cardSlot.GetTop();
                        if (top == null || ShoveSystem.CanShove(top, target.owner.entity, out shoveData))
                        {
                            container = cardSlot;
                            result = true;
                            break;
                        }
                    }
                }
            }

            return result;
        }

        [HarmonyPatch(typeof(FinalBossGenerationSettings), "ProcessEffects", new Type[]
 {
          typeof(IList<CardData>)
 })]
        internal static class AppendEffectSwapper
        {
            internal static void Prefix(FinalBossGenerationSettings __instance)
            {
                foreach (FinalBossEffectSwapper swapper in __instance.effectSwappers)
                {
                    if (swapper.effect.name.Contains("Buff Card In Deck On Kill")) //If it's already there no need to check further.
                    {
                        return;
                    }
                }

                List<FinalBossEffectSwapper> swappers = new List<FinalBossEffectSwapper>();
     
                __instance.effectSwappers = __instance.effectSwappers.AddRangeToArray(swappers.ToArray()).ToArray();
            }

            internal static FinalBossEffectSwapper CreateSwapper(string effect, string replaceOption = null, string attackOption = null, int minBoost = 0, int maxBoost = 0)
            {
                FinalBossEffectSwapper swapper = ScriptableObject.CreateInstance<FinalBossEffectSwapper>();
                swapper.effect = UnGooberShop.Instance.TryGet<StatusEffectData>(effect);
                swapper.replaceWithOptions = new StatusEffectData[0];
                String s = "";
                if (!replaceOption.IsNullOrEmpty())
                {
                    swapper.replaceWithOptions = swapper.replaceWithOptions.Append(UnGooberShop.Instance.TryGet<StatusEffectData>(replaceOption)).ToArray();
                    s += swapper.replaceWithOptions[0].name;
                }
                if (!attackOption.IsNullOrEmpty())
                {
                    swapper.replaceWithAttackEffect = UnGooberShop.Instance.TryGet<StatusEffectData>(attackOption);
                    s += swapper.replaceWithAttackEffect.name;
                }
                if (s.IsNullOrEmpty())
                {
                    s = "Nothing";
                }
                swapper.boostRange = new Vector2Int(minBoost, maxBoost);
               
                return swapper;
            }
        }

    }


