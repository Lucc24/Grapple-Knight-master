using System.Collections.Generic;
using UnityEngine;

public static class PrefabHolder
{
    // keep copies of these prefabs so other scripts can use them later
    public static GameObject AreaTitleController { get; private set; }
    public static GameObject PlayMakerManager { get; private set; }

    public static void SetPrefabs(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
    {
        Dictionary<string, GameObject> prefabs = preloadedObjects["White_Palace_18"];

        // keep the copies inactive until room needs them
        AreaTitleController = Object.Instantiate(prefabs["Area Title Controller"]);
        AreaTitleController.SetActive(false);
        Object.DontDestroyOnLoad(AreaTitleController);

        PlayMakerManager = Object.Instantiate(prefabs["_Managers/PlayMaker Unity 2D"]);
        PlayMakerManager.SetActive(false);
        Object.DontDestroyOnLoad(PlayMakerManager);
    }
}