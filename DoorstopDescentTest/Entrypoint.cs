using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FFG.D3;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scene = UnityEngine.SceneManagement.Scene;
using I2.Loc;

namespace Doorstop
{
    public class Entrypoint
    {
        public static void Start()
        {
            //Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            
            //ConsoleHelper.OpenConsole();
            
            //Console.WriteLine("[MOD] Test test????");
            
            //var go = new GameObject("ConsoleOpener");
            //go.AddComponent<ConsoleOpener>();
            //GameObject.DontDestroyOnLoad(go);
            
            //Task.Run(async () =>
            //{
            //    await Task.Delay(1000);
            //    ConsoleHelper.OpenConsole();
            //    Console.WriteLine("[MOD] Console initialized!");
            //});
            
            //new SocketServer().Start();
            //SingletonBehaviour<SocketServer>.Instance.Start();
            
            //string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "doorstop_hello.log");
            //File.WriteAllText("doorstop_hello.log", "Hello from Unity!");
            
            SceneManager.sceneLoaded += OnSceneLoaded;

            // try to skip intro
           //SingletonBehaviour<LevelLoader>.Instance.LoadTitlescreen(true, false, false);
            
            //var harmony = new Harmony("josch.featscontrollerpatch");
            //harmony.PatchAll();
            
            try
            {
                // Versuche Harmony zu laden
                var harmony = new Harmony("josch.featscontrollerpatch");
                harmony.PatchAll();

                File.WriteAllText("doorstop_harmony.log", "Harmony successfully patched!\n");
            }
            catch (Exception ex)
            {
                File.WriteAllText("doorstop_harmony_error.log", ex.ToString());
            }
        }
        
        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Console.WriteLine($"[MOD] Scene loaded: {scene.name}");
            
            //for(int i=0; i< SceneManager.sceneCount; i++)
            //{
            //    var isLoaded = SceneManager.GetSceneByName("Q" + i).isLoaded;
            //    Console.WriteLine($"Quest Scene {i} (Q{i}) loaded? {0}", isLoaded ? "yes" : "no");
            //}

            if (scene.name == "Start")
            {
                ConsoleHelper.OpenConsole();
                Console.WriteLine("GAME MODIFICATION LOADED!");
                
                new GameObject("SocketServer").AddComponent<SocketServer>();
                new GameObject("MiniWebServer").AddComponent<MiniWebServer>();
            }
            
            //if (scene.name == "Q2") // as the actual level is loaded
            //{
            //    Act currentAct = SingletonBehaviour<GameData>.Instance.Data.CurrentAct;
            //    int currentSaveIndex = SingletonBehaviour<GameData>.Instance.CurrentSaveIndex;
            //    Console.WriteLine($"[MOD] Current Savegame Index: {currentSaveIndex}");
            //    Console.WriteLine($"[MOD] Current Act: {currentAct}");
            //}
            
            if (scene.name == "Titlescene")
            {
                //ConsoleHelper.OpenConsole();
                Console.WriteLine("[MOD] Titlescene is now showing");
            }
        }
    }
    
    //public class ConsoleOpener : MonoBehaviour
    //{
    //    private void Start()
    //    {
    //        StartCoroutine(OpenConsoleDelayed());
    //    }
//
    //    private IEnumerator OpenConsoleDelayed()
    //    {
    //        yield return new WaitForSeconds(1f); // 1 Sekunde warten
    //        ConsoleHelper.OpenConsole();
    //        Console.WriteLine("[MOD] foobar");
    //        //Debug.Log("[MOD] Konsole geöffnet!");
    //    }
    //}
}