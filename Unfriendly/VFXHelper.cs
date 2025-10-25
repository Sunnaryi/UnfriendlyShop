using WildfrostHopeMod.VFX;
using WildfrostHopeMod.SFX;
using System.Collections.Generic;



public partial class UnGooberShop//SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS
{
    public class VFXHelper
    {
        public static GIFLoader VFX;
        public static SFXLoader SFX;


        public static Dictionary<string, string> minibossJingles = new Dictionary<string, string>
{
  {"goobers.Koogooloo", "sp"}, //CHANGE

};

        public static void MinibossIntro(Entity target)
        {

            if (minibossJingles.ContainsKey(target.data.name))
            {
                VFXHelper.SFX.TryPlaySound(minibossJingles[target.data.name]);
            }
        }



    }
}


