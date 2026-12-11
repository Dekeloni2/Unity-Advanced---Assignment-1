using UnityEngine;
using UnityEngine.AI;

// Gives this actor its own cost for each custom NavMesh area,
// so different characters prefer different routes
public class ActorAreaCosts : MonoBehaviour
{
    private const string TallGrassArea = "TallGrass";
    private const string FungesArea = "Funges";
    private const string WetArea = "Wet";
    private const string MudArea = "Mud";

    [SerializeField] private NavMeshAgent agent;
    [SerializeField, Min(1f)] private float tallGrassCost = 1.5f;
    [SerializeField, Min(1f)] private float fungesCost = 2f;
    [SerializeField, Min(1f)] private float wetCost = 2.5f;
    [SerializeField, Min(1f)] private float mudCost = 1f;

    private void Awake()
    {
        SetCost(TallGrassArea, tallGrassCost);
        SetCost(FungesArea, fungesCost);
        SetCost(WetArea, wetCost);
        SetCost(MudArea, mudCost);
    }

    private void SetCost(string areaName, float cost)
    {
        agent.SetAreaCost(NavMesh.GetAreaFromName(areaName), cost);
    }
}