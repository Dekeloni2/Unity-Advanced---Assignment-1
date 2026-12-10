using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Sends the actor to the next waypoint each time the Move action is performed,
// and drives the walk animation from the agent's speed
public class ActorMovement : MonoBehaviour
{
    private static readonly int VelocityHash = Animator.StringToHash("Velocity");

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private List<Transform> waypoints;

    private int waypointIndex;

    private void OnEnable()
    {
        moveAction.action.performed += MoveToNextWaypoint;
        moveAction.action.Enable();
    }

    // The action is shared by both actors, so it is not disabled here
    // (disabling it would stop the other actor too)
    private void OnDisable()
    {
        moveAction.action.performed -= MoveToNextWaypoint;
    }

    private void Update()
    {
        animator.SetFloat(VelocityHash, agent.velocity.magnitude);
    }

    private void MoveToNextWaypoint(InputAction.CallbackContext context)
    {
        agent.SetDestination(waypoints[waypointIndex].position);
        waypointIndex = (waypointIndex + 1) % waypoints.Count;
    }
}