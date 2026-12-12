using UnityEngine;

public class PatchPlayMakerManager : MonoBehaviour
{
    public Transform ManagerTransform;

    public void Awake()
    {
        if (PrefabHolder.PlayMakerManager == null || ManagerTransform == null)
        {
            return;
        }

        // add  saved manager under this scenes manager object
        GameObject manager = Instantiate(PrefabHolder.PlayMakerManager, ManagerTransform);
        manager.name = "PlayMaker Unity 2D";
        manager.SetActive(true);
    }
}
