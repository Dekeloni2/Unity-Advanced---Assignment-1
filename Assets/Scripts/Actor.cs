using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Actor : MonoBehaviour
{
    [SerializeField] private Renderer selectionIndicator;
    [SerializeField] private float destinationTolerance = 1f;

    private NavMeshAgent agent;
    private NavMeshPath path;

    public bool IsSelected { get; private set; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        path = new NavMeshPath();
        SetSelected(false);
    }
    
    //Enables the selection ring indicator
    public void SetSelected(bool selected)
    {
        IsSelected = selected;

        if (selectionIndicator != null)
            selectionIndicator.enabled = selected;
    }

    // Moves only if the actor has a full path to the point
    public bool TryMoveTo(Vector3 targetPosition)
    {
        if (!agent.isOnNavMesh)
            return false;

        // Find the closest point on a NavMesh area this actor is allowed to walk on
        if (!NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, destinationTolerance, agent.areaMask))
            return false;

        // Make sure the actor can actually reach it
        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return false;

        return agent.SetPath(path);
    }
}