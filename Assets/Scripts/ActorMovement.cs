using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class ActorMovement : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Velocity");
    [SerializeField] private List<Transform> transgenders;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    private int _counter;
    
    // This was necessary to avoid input device exclusivity with the new input system.
    // ========================================
    private InputAction _moveAction;

    private void Awake()
    {
        
        _moveAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/space");
        _moveAction.performed += MoveNext;
    }

    private void OnEnable() => _moveAction.Enable();

    private void OnDisable() => _moveAction.Disable();
    //================================================
    
    public void MoveNext(InputAction.CallbackContext context)
    {
        agent.SetDestination(transgenders[_counter].position);
            
        _counter++;
        if (_counter >= transgenders.Count)
            _counter = 0;
    }

    private void OnAnimatorMove()
    {
        animator.SetFloat(Speed, agent.velocity.magnitude);
    }
}
