using UnityEngine;
using UnityEngine.AI;

public class UnitMovementAnimation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    [SerializeField, Min(0f)] private float movementSpeedThreshold = 0.1f;

    private void Update()
    {
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }
}