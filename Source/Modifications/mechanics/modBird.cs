using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.CelesteArchipelago.Modifications.mechanics
{
    internal class modBird : IGameModification
    {

        private static Color? color = null;

        public override void Load()
        {
            On.Celeste.FlingBird.OnPlayer += modFlingBird_OnPlayer;
            On.Celeste.FlingBird.Render += modFlingBird_Render;
            On.Celeste.FlingBird.Update += modFlingBird_Update;
            On.Celeste.FlingBirdIntro.OnPlayer += modFlingBirdIntro_OnPlayer;
            On.Celeste.FlingBirdIntro.Update += modFlingBirdIntro_Update;
            
        }

        public override void Unload()
        {
            On.Celeste.FlingBird.OnPlayer -= modFlingBird_OnPlayer;
            On.Celeste.FlingBird.Render -= modFlingBird_Render;
            On.Celeste.FlingBird.Update -= modFlingBird_Update;
            On.Celeste.FlingBirdIntro.OnPlayer -= modFlingBirdIntro_OnPlayer;
            On.Celeste.FlingBirdIntro.Update -= modFlingBirdIntro_Update;
        }

        private void modFlingBird_Update(On.Celeste.FlingBird.orig_Update orig, FlingBird self)
        {
            if(!CelesteArchipelagoModule.shouldModMechanics || ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLYING_BIRD))
            {
                orig(self);
                return;
            }
        }

        private void modFlingBird_OnPlayer(On.Celeste.FlingBird.orig_OnPlayer orig, FlingBird self, Player player)
        {
            if(!CelesteArchipelagoModule.shouldModMechanics || ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLYING_BIRD))
            {
                orig(self, player);
            }
        }

        private static void modFlingBird_Render(On.Celeste.FlingBird.orig_Render orig, FlingBird self)
        {
            orig(self);

            if (!CelesteArchipelagoModule.shouldModMechanics) return;

            if (!CelesteArchipelagoModule.SpriteColors.ContainsKey(self))
            {
                CelesteArchipelagoModule.SpriteColors.Add(self, self.sprite.Color);
            }

            if (!ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLYING_BIRD))
            {
                self.sprite.Color = Color.IndianRed * 0.5f;
            }
            else
            {
                self.sprite.Color = CelesteArchipelagoModule.SpriteColors[self];
            }
        }

        private void modFlingBirdIntro_OnPlayer(On.Celeste.FlingBirdIntro.orig_OnPlayer orig, FlingBirdIntro self, Player player)
        {
            if (!CelesteArchipelagoModule.shouldModMechanics || ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLYING_BIRD))
            {
                orig(self, player);
            }
        }

        private static void modFlingBirdIntro_Update(On.Celeste.FlingBirdIntro.orig_Update orig, FlingBirdIntro self)
        {

            if (!CelesteArchipelagoModule.shouldModMechanics)
            {
                orig(self);
                return;
            }

            if (!CelesteArchipelagoModule.SpriteColors.ContainsKey(self))
            {
                CelesteArchipelagoModule.SpriteColors.Add(self, self.Sprite.Color);
            }

            if (!ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLYING_BIRD))
            {
                self.Sprite.Color = Color.IndianRed * 0.5f;
            }
            else
            {
                self.Sprite.Color = CelesteArchipelagoModule.SpriteColors[self];
                orig(self);
            }
        }
    }
}
