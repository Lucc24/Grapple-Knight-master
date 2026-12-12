using UnityEngine;
using HutongGames.PlayMaker;

public class PatchAreaTitleController : MonoBehaviour
{
    [Range(0, 10)]
    public float Pause = 3f;
    public bool AlwaysVisited;
    public bool DisplayRight;
    public bool OnlyOnRevisit;
    public bool SubArea = true;
    public bool WaitForTrigger;
    public string AreaEvent = "";
    public string VisitedBool = "";

    public void Awake()
    {
        if (PrefabHolder.AreaTitleController == null)
        {
            return;
        }

        // create title object at this objects position
        GameObject areaTitle = Instantiate(PrefabHolder.AreaTitleController);
        areaTitle.transform.position = transform.position;
        areaTitle.transform.rotation = transform.rotation;

        PlayMakerFSM fsm = areaTitle.GetComponentInChildren<PlayMakerFSM>(true);
        if (fsm != null)
        {
            // copy areas title settings into the FSM
            fsm.FsmVariables.GetFsmFloat("Unvisited Pause").Value = Pause;
            fsm.FsmVariables.GetFsmFloat("Visited Pause").Value = Pause;
            fsm.FsmVariables.GetFsmBool("Always Visited").Value = AlwaysVisited;
            fsm.FsmVariables.GetFsmBool("Display Right").Value = DisplayRight;
            fsm.FsmVariables.GetFsmBool("Only On Revisit").Value = OnlyOnRevisit;
            fsm.FsmVariables.GetFsmBool("Sub Area").Value = SubArea;
            fsm.FsmVariables.GetFsmBool("Wait for Trigger").Value = WaitForTrigger;
            fsm.FsmVariables.GetFsmString("Area Event").Value = AreaEvent;
            fsm.FsmVariables.GetFsmString("Visited Bool").Value = VisitedBool;
            fsm.FsmVariables.GetFsmGameObject("Area Title").Value = GameObject.Find("Area Title");
        }

        areaTitle.SetActive(true);
        // the title object is ready, so remove this setup object
        Destroy(gameObject);
    }
}
