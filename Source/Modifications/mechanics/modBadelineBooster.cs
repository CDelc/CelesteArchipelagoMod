using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.CelesteArchipelago.Modifications.mechanics
{
    internal class modBadelineBooster : IGameModification
    {
        public override void Load()
        {
            On.Celeste.BadelineBoost.OnPlayer += modBadelineBoost_OnPlayer;
            On.Celeste.BadelineBoost.Update += modBadelineBoost_Update;
        }

        public override void Unload()
        {
            On.Celeste.BadelineBoost.OnPlayer -= modBadelineBoost_OnPlayer;
            On.Celeste.BadelineBoost.Update -= modBadelineBoost_Update;
        }

        private static void modBadelineBoost_OnPlayer(On.Celeste.BadelineBoost.orig_OnPlayer orig, BadelineBoost self, Player player)
        {
            if (ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.BADELINE_ORB) || !CelesteArchipelagoModule.shouldModMechanics)
            {
                orig(self, player);
            }
        }

        private static void modBadelineBoost_Update(On.Celeste.BadelineBoost.orig_Update orig, BadelineBoost self)
        {
            if(!CelesteArchipelagoModule.SpriteColors.ContainsKey(self))
            {
                CelesteArchipelagoModule.SpriteColors.Add(self, self.sprite.Color);
            }
            if (!ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.BADELINE_ORB) && CelesteArchipelagoModule.shouldModMechanics)
            {
                self.sprite.Color = Color.IndianRed * 0.5f;
            }
            else if(CelesteArchipelagoModule.shouldModMechanics)
            {
                self.sprite.Color = CelesteArchipelagoModule.SpriteColors[self];
                orig(self);
            }
            else if(!CelesteArchipelagoModule.shouldModMechanics)
            {
                orig(self);
            }
        }
    }
}
