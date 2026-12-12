extern alias GameAssembly;

using System;
using System.Collections.Generic;
using System.IO;
using HutongGames.PlayMaker;
using Modding;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyFirstMod
{
    public class MyFirstMod : Mod
    {
        private AssetBundle customSceneBundle;

        public MyFirstMod() : base("Grapple-Knight")
        {
        }

        // i added back the fast running speed
        public void OnHeroUpdate()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                Log("Key Pressedwow");
                HeroController.instance.RUN_SPEED = 50f;
            }
        }

        public override string GetVersion()
        {
            return "v0.1.1";
        }

        //  custom room preloads and uses these two objects from White_Palace_18
        public override List<ValueTuple<string, string>> GetPreloadNames()
        {
            return new List<ValueTuple<string, string>>
            {
                new ValueTuple<string, string>("White_Palace_18", "Area Title Controller"),
                new ValueTuple<string, string>("White_Palace_18", "_Managers/PlayMaker Unity 2D")
            };
        }

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            // keep the prefabs and watch for changes to the current scene
            PrefabHolder.SetPrefabs(preloadedObjects);

            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += OnSceneChanged;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;

            LoadCustomSceneBundle();
        }

        // sets up the room after unity loads it
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Grapple_Knight_TestRoom")
            {
                SetupCustomScene();
                SetCustomSceneTransitions();
            }
        }

        //  custom room data is packaged with mod dll
        private void LoadCustomSceneBundle()
        {
            using (Stream stream = GetType().Assembly.GetManifestResourceStream("Grapple_Knight.Resources.grapple_knight_scenes"))
            {
                customSceneBundle = AssetBundle.LoadFromStream(stream);
            }

            if (customSceneBundle == null)
            {
                Log("room bundle noot loaded");
            }
            else
            {
                Log("Room bundle loaded.");
            }
        }

        // change the dirtmouth and crossroads exits to custom room
        private void OnSceneChanged(Scene from, Scene to)
        {
            // in case the room doesnt load, dont set transitions
            if (customSceneBundle == null)
            {
                return;
            }

            if (to.name == "Town")
            {
                SetTransition("bot1", "left1", "Grapple_Knight_TestRoom");
            }
            else if (to.name == "Crossroads_01")
            {
                SetTransition("top2", "right1", "Grapple_Knight_TestRoom");
                SetTransition("door1", "right1", "Grapple_Knight_TestRoom");
            }
        }

        // sets the custom room exits to go to dirtmouth and crossroads.
        private void SetCustomSceneTransitions()
        {
            SetTransition("left1", "bot1", "Town");
            SetTransition("right1", "top1", "Crossroads_01");
        }

        // add manager and respawn links that are missing from the scene file
        private void SetupCustomScene()
        {
            GameObject leftGate = GameObject.Find("left1");
            if (leftGate != null)
            {
                BoxCollider2D leftCollider = leftGate.GetComponent<BoxCollider2D>();
                // disable the left wall so the player can exit room from left side
                if (leftCollider != null)
                {
                    leftCollider.enabled = false;
                }
            }

            GameObject managers = GameObject.Find("_Managers");
            if (managers != null && GameObject.Find("PlayMaker Unity 2D") == null)
            {
                if (PrefabHolder.PlayMakerManager != null)
                {
                    //  manager is needed for hollow knigth rooms logic.
                    GameObject playMakerManager = UnityEngine.Object.Instantiate(PrefabHolder.PlayMakerManager, managers.transform);
                    playMakerManager.name = "PlayMaker Unity 2D";
                    playMakerManager.SetActive(true);
                }
            }

            SetRespawnMarker("left1", "hazard respawn left");
            SetRespawnMarker("right1", "hazard respawn right");
        }

        // add  hazard respawn marker to gate transition
        private void SetRespawnMarker(string gateName, string markerName)
        {
            GameObject gate = GameObject.Find(gateName);
            GameObject marker = GameObject.Find(markerName);
            if (gate == null || marker == null)
            {
                return;
            }

            GameAssembly::TransitionPoint transition = gate.GetComponent<GameAssembly::TransitionPoint>();
            if (transition == null)
            {
                return;
            }

            GameAssembly::HazardRespawnMarker respawnMarker = marker.GetComponent<GameAssembly::HazardRespawnMarker>();
            if (respawnMarker == null)
            {
                respawnMarker = marker.AddComponent<GameAssembly::HazardRespawnMarker>();
            }

            transition.respawnMarker = respawnMarker;
        }

        // Set the scene and arrival gate for a transition
        private void SetTransition(string transitionName, string entryPoint, string targetScene)
        {
            GameObject transitionObject = GameObject.Find(transitionName);

            GameAssembly::TransitionPoint transition = transitionObject.GetComponent<GameAssembly::TransitionPoint>();

            transition.targetScene = targetScene;
            transition.entryPoint = entryPoint;
            if (transitionName == "door1")
            {
                PlayMakerFSM doorControl = transitionObject.LocateMyFSM("Door Control");
                if (doorControl != null)
                {
                    // keep transitions synced with hk doors control
                    doorControl.FsmVariables.GetFsmString("New Scene").Value = targetScene;
                    doorControl.FsmVariables.GetFsmString("Entry Gate").Value = entryPoint;
                }
            }
        }
    }
}

