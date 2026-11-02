using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using Celeste.Mod.CelesteArchipelago.UI;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.CelesteArchipelago.Modifications
{
    internal class modLevel : IGameModification
    {

        private static RoomDisplayText roomDisplayText = null;

        public override void Load()
        {
            On.Celeste.Level.CompleteArea_bool_bool_bool += modLevel_CompleteArea_bool_bool_bool;
            On.Celeste.Level.Pause += modPause;
            Everest.Events.Level.OnUnpause += modUnpause;

            On.Celeste.Level.LoadLevel += modLevel_LoadLevel;
            On.Celeste.Level.TransitionTo += modLevel_TransitionTo;
        }

        public override void Unload()
        {
            On.Celeste.Level.CompleteArea_bool_bool_bool -= modLevel_CompleteArea_bool_bool_bool;
            On.Celeste.Level.Pause -= modPause;
            Everest.Events.Level.OnUnpause -= modUnpause;

            On.Celeste.Level.LoadLevel -= modLevel_LoadLevel;
            On.Celeste.Level.TransitionTo -= modLevel_TransitionTo;
        }

        private void modUnpause(Level level)
        {
            if(roomDisplayText != null)
            {
                roomDisplayText.RemoveSelf();
            }
        }

        private void modPause(On.Celeste.Level.orig_Pause orig, Level self, int startIndex, bool minimal, bool quickReset)
        {
            if (CelesteArchipelagoModule.Settings.DisplayRoomName)
            {
                RoomDisplayText text = new RoomDisplayText(SaveData.Instance.CurrentSession_Safe.Level, 0.01f, false);
                if (roomDisplayText != null)
                {
                    self.Remove(roomDisplayText);
                }
                self.Add(text);
                roomDisplayText = text;
            }

            orig(self, startIndex, minimal, quickReset);
        }

        private static ScreenWipe modLevel_CompleteArea_bool_bool_bool(On.Celeste.Level.orig_CompleteArea_bool_bool_bool orig, Level self, bool spotlightWipe, bool skipScreenWipe, bool skipCompleteScreen)
        {
            if(self.Session == null || !CelesteArchipelagoModule.IsInArchipelagoSave)
            {
                return orig(self, spotlightWipe, skipScreenWipe, skipCompleteScreen);
            }
            string SID = self.Session.Area.SID;
            AreaMode mode = self.Session.Area.Mode;
            long LocationID = ArchipelagoMapper.getLevelCompleteLocationID(SID, mode);

            CelesteArchipelagoModule.Log($"Level {SID} | {mode} cleared, mapping to location id {LocationID}");
            CelesteArchipelagoModule.SaveData.LocationsChecked.Add(ArchipelagoMapper.getLevelCompleteLocationID(SID, mode));

            CelesteArchipelagoModule.DeactivatedMechanics.Clear();
            CelesteArchipelagoModule.SpriteColors.Clear();

            return orig(self, spotlightWipe, skipScreenWipe, skipCompleteScreen);
        }

        private static void modLevel_TransitionTo(On.Celeste.Level.orig_TransitionTo orig, Level self, LevelData next, Vector2 direction)
        {
            orig(self, next, direction);

            if (CelesteArchipelagoModule.Settings.DisplayRoomName)
            {
                RoomDisplayText text = new RoomDisplayText(next.Name);
                if (roomDisplayText != null)
                {
                    self.Remove(roomDisplayText);
                }
                self.Add(text);
                roomDisplayText = text;
            }
            if (CelesteArchipelagoModule.IsInArchipelagoSave)
            {
                CheckRoom(self, next.Name);
                CheckCheckpoint(self, next.Name);
            }
            CelesteArchipelagoModule.DeactivatedMechanics.Clear();
            CelesteArchipelagoModule.SpriteColors.Clear();
        }

        private static void modLevel_LoadLevel(On.Celeste.Level.orig_LoadLevel orig, Level self, Player.IntroTypes playerIntro, bool isFromLoader)
        {
            orig(self, playerIntro, isFromLoader);

            Session session = SaveData.Instance.CurrentSession_Safe;


            if (CelesteArchipelagoModule.Settings.DisplayRoomName)
            {
                RoomDisplayText text = new RoomDisplayText(self.Session.Level);
                if (roomDisplayText != null)
                {
                    self.Remove(roomDisplayText);
                }
                self.Add(text);
                roomDisplayText = text;
            }
            if (CelesteArchipelagoModule.IsInArchipelagoSave)
            {
                CheckRoom(self, self.Session.Level);
                CheckCheckpoint(self, self.Session.Level);

                LevelData levelData = SaveData.Instance.CurrentSession_Safe.LevelData;
                foreach (EntityData entity in levelData.Entities)
                {
                    if (entity.Name == "goldenBerry")
                    {
                        Vector2 vector = new Vector2(levelData.Bounds.Left, levelData.Bounds.Top);
                        int ID = entity.ID;
                        EntityID entityID = new EntityID(levelData.Name, ID);
                        self.Add(new Strawberry(entity, vector, entityID));
                    }
                }
            }
            CelesteArchipelagoModule.DeactivatedMechanics.Clear();
            CelesteArchipelagoModule.SpriteColors.Clear();
        }

        private static void CheckRoom(Level level, string room)
        {
            string SID = level.Session.Area.SID;
            AreaMode mode = level.Session.Area.Mode;

            if (!ArchipelagoUtils.roomChecksEnabled(SID, mode)) return;

            long locationID;

            try
            {
                locationID = ArchipelagoMapper.getRoomLocationID(SID, mode, room);
            }
            catch (IndexOutOfRangeException e)
            {
                Logger.Error(Constants.LOG_PREFIX, e.Message);
                return;
            }
            if (!CelesteArchipelagoModule.SaveData.LocationsChecked.Contains(locationID))
            {
                CelesteArchipelagoModule.Log($"Room {room} checked in {SID} {mode}, mapping to location id {locationID}");
                CelesteArchipelagoModule.SaveData.LocationsChecked.Add(locationID);
            }
        }

        private static void CheckCheckpoint(Level level, string room)
        {
            if (!ArchipelagoManager.Instance.Ready || !ArchipelagoManager.Instance.randomize_checkpoints)
            {
                return;
            }

            string SID = level.Session.Area.SID;
            AreaMode mode = level.Session.Area.Mode;

            AreaData areaData = AreaData.Get(SID);
            if (areaData?.Mode[(int)mode]?.Checkpoints == null) return;

            var checkpoints = areaData.Mode[(int)mode].Checkpoints;
            for (int i = 0; i < checkpoints.Length; i++)
            {
                if (checkpoints[i].Level == room)
                {
                    long locationID = ArchipelagoMapper.getCheckpointLocationID(SID, mode, room);
                    CelesteArchipelagoModule.SaveData.LocationsChecked.Add(locationID);
                    CelesteArchipelagoModule.Log($"Checkpoint {room} reached in {SID} {mode}, mapping to location id {locationID}");
                    break;
                }
            }
        }
    }
}
