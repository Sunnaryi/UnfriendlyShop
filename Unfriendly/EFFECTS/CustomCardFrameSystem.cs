using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine;
using UnityEngine.Pool;

/* Change Checklist:
 * - Changed namespace?
 * - Changed TryGetSpecialFrame?
 * - [Optional] Remove Debug.Log in AddFrameToPool()?
 */

//Please change the name of the namespace to reflect your mod
namespace CustomyCards
{
    [HarmonyPatch]
    internal class CustomCardFrameSystem
    {
        #region CHANGEABLE

        static string[] TeethLeader = new string[] { "ugoobers1.???" };
        static string[] TeethUnits = new string[] { "ugoobers1.Eranerra","ugoobers1.Creg","ugoobers1.Isodop","ugoobers1.Defidire","ugoobers1.Magmin","ugoobers1.Duke","ugoobers1.Scaffy","ugoobers1.Tofi and Cronch"
,"ugoobers1.Chogo","ugoobers1.Tifibi","ugoobers1.Dire","ugoobers1.Scotch", "ugoobers1.Puffypuk","ugoobers1.Zavack","ugoobers1.Hoomey","ugoobers1.Fraxa","ugoobers1.Pinecia","ugoobers1.Polisher" };
        static string[] InkLeader = new string[] { "ugoobers1.Ikyia" };
        static string[] InkUnits = new string[] {  "ugoobers1.Inkabomy", "ugoobers1.Ino", "ugoobers1.Gega", "ugoobers1.Dinna", "ugoobers1.Bullzi",
               "ugoobers1.Mosmos", "ugoobers1.Mixminimo", "ugoobers1.Loogeemi", "ugoobers1.Nitoria", "ugoobers1.Blisha", "ugoobers1.Biko", "ugoobers1.Lupo", "ugoobers1.Remos",
               "ugoobers1.Shahom", "ugoobers1.Lichi", "ugoobers1.Grufi", "ugoobers1.Navia", "ugoobers1.Cavybur", "ugoobers1.Paisha", "ugoobers1.Mirsh" };
        static string[] InkItems = new string[] {  "ugoobers1.Giant Ink Bottle", "ugoobers1.Void Hammer", "ugoobers1.Apple", "ugoobers1.Art Supply Protection",
        "ugoobers1.Modified Bink", "ugoobers1.Magic Eraser", "ugoobers1.Unpack", "ugoobers1.Ikyia's Motivation", "ugoobers1.Blindfold", "ugoobers1.Layering", "ugoobers1.Paint Mix",
            "ugoobers1.Scissors", "ugoobers1.Tape", "ugoobers1.Stapler", "ugoobers1.Soda", "ugoobers1.Crayons", "ugoobers1.Ink Brush", "ugoobers1.Sun Brush", "ugoobers1.Takoyaki", "ugoobers1.Snowball!", "ugoobers1.Heavy Ink Bottle", "ugoobers1.Illustration" };
        static string[] BoneItems = new string[] { "ugoobers1.Bone Needle", "ugoobers1.Frost Needle", "ugoobers1.Icy Bone Needle", "ugoobers1.Skele Helmet", "ugoobers1.Sunny Bone Needle", "ugoobers1.Univeral Bone Needle", "ugoobers1.Skeletal Amulet", 
            "ugoobers1.Ankle Shot", "ugoobers1.Milk", "ugoobers1.Force Fracture","ugoobers1.Ritual Bone Knife", "ugoobers1.Dire Pain", "ugoobers1.Rib Heart",
            "ugoobers1.Paralysis Puffs", "ugoobers1.Paralysis Sickle", "ugoobers1.Blessing from the Cursed", "ugoobers1.Weakspot","ugoobers1.MrCoconut","ugoobers1.Bone Whack" };
        static string[] EyeStorm = new string[] { "ugoobers1.EyeStorm" };
        static string[] CherryLeader = new string[] { "ugoobers1.Cherra" };




        //This method is the criteria for which cards get custom frames.
        internal static bool TryGetSpecialFrame2(CardData data, out string frame)
        {
            if (TeethLeader.Contains(data.name)) {frame = "ugoobers1.BoneLeader";return true;}
            else if (TeethUnits.Contains(data.name)){frame = "ugoobers1.BoneUnits";return true;}
            else if (InkLeader.Contains(data.name)){frame = "ugoobers1.InkLeader";return true;}
            else if (InkUnits.Contains(data.name)){frame = "ugoobers1.InkUnits";return true;}
            else if (InkItems.Contains(data.name)){frame = "ugoobers1.InkItems";return true;}
            else if (BoneItems.Contains(data.name)){frame = "ugoobers1.BoneItems";return true;}
            else if (EyeStorm.Contains(data.name)){frame = "ugoobers1.Eyestorm";return true;}
            else if (CherryLeader.Contains(data.name)) { frame = "ugoobers1.CherryLead"; return true; }
            frame = null;
            return false;
        }
        #endregion 

        //Call this method in the Load() of your main mod class.
        //frameName: The name you will refer to your "CardType".
        //basePrefabName: The name of the CradType most similar to it (it will be copied)
        //dictionary: A dicitonary with the keys being Card elements and the replacement Sprites.
        // - There are 4 keys that will be read: Frame, NameTag, Mask, FrameOutline
        // - Not including a key will make the element default to the basePrefab
        //maxLevel: If the base CardType has multiple frame types (e.g. base, chiseled, golden), this number should match the highest index among them.
        // - Item, Clunker, Friendly: 2 (default)
        // - Leader, Enemy, Miniboss: 0 
        public static void AddCustomFrame(string frameName, string basePrefabName, Dictionary<string, Sprite> dictionary, int maxLevel = 2)
        {
            AddCustomFrame<CardCustomFrameSetter>(frameName, basePrefabName, dictionary, maxLevel);
        }

        //More general version
        public static void AddCustomFrame<T>(string frameName, string basePrefabName, Dictionary<string, Sprite> dictionary, int maxLevel = 2) where T : CardCustomFrameSetter
        {
            References.instance.StartCoroutine(AddFrameToPool<T>(frameName, basePrefabName, dictionary, maxLevel));
        }

        public static IEnumerator AddFrameToPool<T>(string frameName, string basePrefab, Dictionary<string, Sprite> dictionary, int maxLevel = 2) where T : CardCustomFrameSetter
        {
            Transform t = CardManager.instance.transform;
            CardType friendly = UnGooberShop.Instance.TryGet<CardType>(basePrefab); //Replace CustomCardFrames with your main mod class.
            AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(friendly.prefabRef);
            yield return new WaitUntil(() => handle.IsDone);
            GameObject prefab = handle.Result.InstantiateKeepName();
            prefab.name = "(Card) " + frameName;
            CardFrameSetter oldSetter = prefab.GetComponentInChildren<CardFrameSetter>();
            T newSetter = prefab.AddComponent<T>();
            newSetter.Init(dictionary, frameName);


            GameObject.DontDestroyOnLoad(prefab);
            ObjectPool<Card> pool = new ObjectPool<Card>(() =>
            {
                GameObject obj = GameObject.Instantiate(prefab, CardManager.startPos, Quaternion.identity, t);
                obj.GetComponent<T>().Init(dictionary, frameName);
                obj.GetComponent<T>().CreateCallback();
                return obj.GetComponent<Card>();

            },
                delegate (Card card)
                {
                    card.OnGetFromPool();
                    card.entity.OnGetFromPool();
                    card.transform.position = CardManager.startPos;
                    card.transform.localRotation = Quaternion.identity;
                    card.transform.localScale = Vector3.one;
                    card.GetComponent<T>().GetCallback();
                    card.gameObject.SetActive(value: true);
                }, delegate (Card card)
                {
                    card.transform.SetParent(t);
                    card.OnReturnToPool();
                    card.entity.OnReturnToPool();
                    Events.InvokeCardPooled(card);
                    card.gameObject.SetActive(value: false);
                    card.GetComponent<T>().PoolCallback();
                }, delegate (Card card)
                {
                    card.GetComponent<T>().DestroyCallback();
                    UnityEngine.Object.Destroy(card.gameObject);
                }, collectionCheck: false, 10, 20);
            for (int i = 0; i <= maxLevel; i++)
            {
                CardManager.cardPools[frameName + i.ToString()] = pool;
            }

            prefab.SetActive(false);

            Debug.Log($"Custom Card Frame: {frameName}");
        }



        #region PATCHES

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CardManager), nameof(CardManager.Get))]
        static bool PatchGet(CardData data, CardController controller, Character owner, bool inPlay, bool isPlayerCard, ref Card __result)
        {
            int num = (isPlayerCard ? CardFramesSystem.GetFrameLevel(data.name) : 0);
            if (data != null)
            {
                if (TryGetSpecialFrame2(data, out string frame))
                {
                    Card card = CardManager.cardPools[$"{frame}{num}"].Get();
                    card.frameLevel = num;
                    card.entity.data = data;
                    card.entity.inPlay = inPlay;
                    card.hover.controller = controller;
                    card.entity.owner = owner;
                    card.frameSetter.GetComponent<CardCustomFrameSetter>().Load(num);
                    Events.InvokeEntityCreated(card.entity);
                    __result = card;
                    return false;
                }
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CardManager), nameof(CardManager.ReturnToPool), new Type[]
        {
            typeof(Entity),
            typeof(Card)
        })]
        static bool PatchReturnToPool(Entity entity, Card card, ref bool __result)
        {
            if (GameManager.End || entity.inCardPool)
            {
                return true;
            }

            CardCustomFrameSetter setter = card.GetComponent<CardCustomFrameSetter>();
            if (setter == null)
            {
                return true;
            }

            if (!entity.returnToPool)
            {
                UnityEngine.Object.Destroy(entity.gameObject);
            }

            CardManager.cardPools[$"{setter.pool}{card.frameLevel}"].Release(card);
            __result = true;
            return false;
        }

        #endregion
    }
}
