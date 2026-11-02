using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using Celeste.Mod.MaxHelpingHand.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.CelesteArchipelago.Modifications.mechanics
{
    internal class modSeekerBarrier : IGameModification
    {
        public override void Load()
        {
            On.Celeste.SeekerBarrier.Render += modRender;
            On.Celeste.SeekerBarrier.Update += modUpdate;
        }

        public override void Unload()
        {
            On.Celeste.SeekerBarrier.Render -= modRender;
            On.Celeste.SeekerBarrier.Update -= modUpdate;
        }

        private void modUpdate(On.Celeste.SeekerBarrier.orig_Update orig, SeekerBarrier self)
        {
            if (CelesteArchipelagoModule.shouldModMechanics && modVertigo.isInVertigo() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.VERTIGO_LINKED_TELEPORT))
            {
                Disable(self);
            }
            else if (CelesteArchipelagoModule.shouldModMechanics && (isInPotential() || isInRightsideDown()) && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.GRAVITY_FIELD))
            {
                Disable(self);
            }
            else if (CelesteArchipelagoModule.shouldModMechanics && isInCMB() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.INFINITE_DASH_FIELD))
            {
                Disable(self);
            }
            else if (CelesteArchipelagoModule.shouldModMechanics && isMadelineTheBubble() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLOATING_BUBBLE_EMITTERS))
            {
                Disable(self);
            }
            else
            {
                Enable(self);
                orig(self);
            }
        }

        private static void modRender(On.Celeste.SeekerBarrier.orig_Render orig, SeekerBarrier self)
        {
            orig(self);
            if (CelesteArchipelagoModule.shouldModMechanics && modVertigo.isInVertigo() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.VERTIGO_LINKED_TELEPORT))
            {
                Constants.DrawDisabledRect(self.Collider, Color.DarkGray * 0.5f);
            }
            else if(CelesteArchipelagoModule.shouldModMechanics && (isInPotential() || isInRightsideDown()) && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.GRAVITY_FIELD))
            {
                Constants.DrawDisabledRect(self.Collider, Color.IndianRed * 0.5f);
            }
            else if (CelesteArchipelagoModule.shouldModMechanics && isInCMB() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.INFINITE_DASH_FIELD))
            {
                Constants.DrawDisabledRect(self.Collider, Color.IndianRed * 0.5f);
            }
            else if (CelesteArchipelagoModule.shouldModMechanics && isMadelineTheBubble() && !ArchipelagoMapper.mechanicEnabled(ArchipelagoMapper.Mechanic.FLOATING_BUBBLE_EMITTERS))
            {
                Constants.DrawDisabledRect(self.Collider, Color.IndianRed * 0.4f);
            }
        }

        private static void Disable(SeekerBarrier self)
        {
            CelesteArchipelagoModule.DeactivatedMechanics.Add(self);
            if(self.GetType() == typeof(CustomSeekerBarrier))
            {
                SeekerBarrierRenderer renderer = new DynamicData(self).Get<SeekerBarrierRenderer>("renderer");
                if (renderer != null)
                {
                    renderer.Untrack(self);
                }
            }
            else
            {
                SeekerBarrierRenderer renderer = self.Scene?.Tracker.GetEntity<SeekerBarrierRenderer>();
                if (renderer != null)
                {
                    renderer.Untrack(self);
                }
            }
        }

        private static void Enable(SeekerBarrier self)
        {
            if(CelesteArchipelagoModule.DeactivatedMechanics.Contains(self))
            {
                CelesteArchipelagoModule.DeactivatedMechanics.Remove(self);
                if (self.GetType() == typeof(CustomSeekerBarrier))
                {
                    SeekerBarrierRenderer renderer = new DynamicData(self).Get<SeekerBarrierRenderer>("renderer");
                    if (renderer != null)
                    {
                        renderer.Track(self);
                    }
                }
                else
                {
                    SeekerBarrierRenderer renderer = self.Scene?.Tracker.GetEntity<SeekerBarrierRenderer>();
                    if (renderer != null)
                    {
                        renderer.Track(self);
                    }
                }
            }
        }

        private static bool isInPotential()
        {
            return SaveData.Instance.CurrentSession_Safe.Area.SID.Equals("StrawberryJam2021/1-Beginner/frozenflygone") ||
                SaveData.Instance.CurrentSession_Safe.Level.StartsWith("cp2_15_heartside_frozenflygone_");
        }

        private static bool isInRightsideDown()
        {
            return SaveData.Instance.CurrentSession_Safe.Area.SID.Equals("StrawberryJam2021/3-Advanced/Vamp") ||
                SaveData.Instance.CurrentSession_Safe.Level.Equals("heartside_Vamp");
        }

        private static bool isInCMB()
        {
            return SaveData.Instance.CurrentSession_Safe.Area.SID.Equals("StrawberryJam2021/5-Grandmaster/DeathKontrol") ||
                SaveData.Instance.CurrentSession_Safe.Level.Equals("c2_11-DeathKontrol");
        }

        private static bool isMadelineTheBubble()
        {
            return SaveData.Instance.CurrentSession_Safe.Area.SID.Equals("StrawberryJam2021/4-Expert/Vina") ||
                SaveData.Instance.CurrentSession_Safe.Level.StartsWith("b05_vina");
        }
    }
}
