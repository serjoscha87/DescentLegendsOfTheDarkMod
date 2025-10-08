using System;
using System.Linq;
using System.Reflection;
using FFG.Core;
using FFG.D3;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Doorstop
{
    [HarmonyPatch(typeof(FeatsController), "ShowProgressNotification")]
    public static class Patch_FeatsController_ShowProgressNotification
    {
        /**
         * @see FeatsController.ShowProgressNotification
         */
        static void Postfix(SerializedFeatProgress progress)
        {
            // Zugriff auf private Felder über Reflection:
            //var field = typeof(FeatsController).GetField("_ShowProgressNotification", BindingFlags.NonPublic | BindingFlags.Instance);
            //var value = field?.GetValue(__instance);
            //MelonLogger.Msg($"Private Feldwert: {value}");
            //MelonLogger.Msg($"test........" + progress.);
            
            FeatModel feat = UserCollectionManager.GetFeat(progress.RealFeatId, true);
            //SingletonBehaviour<UIGame>.Instance.ShowNotification($"{feat.GetLocalizedFeatName()} ({FFGTools.GetNumeralString(progress.Count)}/{FFGTools.GetNumeralString(feat.Goal)})");
            Console.WriteLine($"Feat status: {feat.GetLocalizedFeatName()} ({FFGTools.GetNumeralString(progress.Count)}/{FFGTools.GetNumeralString(feat.Goal)})");
            if (progress.Count < feat.Goal)
                return;
            Console.WriteLine("Feat Completed!");
            //SingletonBehaviour<PersistentGameObject>.Instance.Audio.PostEvent("Feat_Complete");
        }
    }
    
    [HarmonyPatch(typeof(FeatsController), "ProgressEnemyAttacked")]
    public static class Patch_FeatsController_ProgressEnemyAttacked
    {
        static void Postfix(
            FeatsController __instance,     
            SerializedEnemy enemy,
            SerializedPlayer player,
            int damageDealt,
            int totalWeaknessDamage,
            int excessWeaknessDamage
        ) {
            Console.WriteLine("Enemy {0} attacked this round by {1} - dmg: {2}", enemy.Model, player.Model, damageDealt);
            SocketServer.Instance?.SendToAll($"Enemy {enemy.Model} attacked this round by {player.Model} - dmg: {damageDealt}");
        }
    }
        
    [HarmonyPatch(typeof(SaveLoadController), "OnLoadFinished")]
    public static class Patch_SaveLoadController_OnLoadFinished
    {
        static void Postfix(
            SaveLoadController __instance,     
            string errorMsg, 
            UnityEngine.Object context = null
        ) {
            Console.WriteLine("Finished loading savegame!");
            Console.WriteLine("Active Scene Name: " + SceneManager.GetActiveScene().name);
            Console.WriteLine("Active Scene Path: " + SceneManager.GetActiveScene().path);
            //Console.WriteLine("Active Scene: " + SceneManager.GetActiveScene().GetRootGameObjects().Select());
            
            Console.WriteLine("Party name: " + Patch_SaveLoadController_CoroutineLoadGame.SerializedSaveData.PartyName);
            Console.WriteLine("Round Number: " + Patch_SaveLoadController_CoroutineLoadGame.SerializedSaveData.RoundNumber);
            Console.WriteLine("Timestamp: " + Patch_SaveLoadController_CoroutineLoadGame.SerializedSaveData.Timestamp);
            Console.WriteLine("StorySlot: " + Patch_SaveLoadController_CoroutineLoadGame.SerializedSaveData.StorySlot);
            Console.WriteLine("Some Player 0 data: " + Patch_SaveLoadController_CoroutineLoadGame.SerializedSaveData.AllPlayers[0].EquippedWeapon.Model.KeyName);
            
            SocketServer.Instance?.SendToAll("Game loaded!");
        }
    }
    
    [HarmonyPatch(typeof(SaveLoadController), "CoroutineLoadGame")]
    [HarmonyPatch(new Type[] { typeof(SerializedSaveData), typeof(int), typeof(bool) })]
    public static class Patch_SaveLoadController_CoroutineLoadGame
    {
        
        public static SerializedSaveData SerializedSaveData;
        
        /**
         * This happens before OnLoadFinished in the moment you hit the "load game" button
         */
        static void Postfix(
            SaveLoadController __instance,     
            SerializedSaveData sg, 
            int slotIndex, 
            bool syncProducts
        ) {
            //Console.WriteLine("Current party name:" + sg.PartyName);
            SerializedSaveData = sg;
        }
    }
    
    //[HarmonyPatch(typeof(PersistentGameObject), "Initialize")]
    //public static class Patch_FeatsController
    //{
    //    static void Postfix(PersistentGameObject __instance)
    //    {
    //        //MelonCoroutines.Start(DelayedSwap(__instance));
    //        
    //        var field = typeof(PersistentGameObject)
    //            .GetField("<FeatController>k__BackingField",
    //                BindingFlags.Instance | BindingFlags.NonPublic);
//
    //        var myFeatController = new MyFeatsController();
//
    //        // evtl. Initialisierung ausführen, falls das Original das auch tut
    //        //myFeatController.InitFrom(__instance.FeatController);
//
    //        field.SetValue(__instance, myFeatController);
    //        
    //        /*var field = typeof(PersistentGameObject)
    //            .GetField("<FeatController>k__BackingField",
    //                BindingFlags.Instance | BindingFlags.NonPublic);
    //        field.SetValue(__instance, new MyFeatsController());*/
    //    }
    //    
    //    private static System.Collections.IEnumerator DelayedSwap(PersistentGameObject instance)
    //    {
    //        // 1 Frame warten, damit Unity fertig ist
    //        yield return null;
//
    //        var field = typeof(PersistentGameObject)
    //            .GetField("<FeatController>k__BackingField",
    //                BindingFlags.Instance | BindingFlags.NonPublic);
//
    //        var myFeatController = new MyFeatsController();
//
    //        field.SetValue(instance, myFeatController);
//
    //        //MelonLogger.Msg("FeatController erfolgreich ersetzt!");
    //    }
    //}
}