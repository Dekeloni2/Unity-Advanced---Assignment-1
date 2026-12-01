using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class ActorMovement : MonoBehaviour
{
    [SerializeField] private List<Transform> transgenders;
    [SerializeField] private NavMeshAgent agent;
    private int _counter;

    public void MoveNext(InputAction.CallbackContext context)
    {
        Debug.Log(transgenders.Count == 1);
        if (context.performed)
        {
            agent.SetDestination(transgenders[_counter].position);
            if (_counter >= transgenders.Count)
                _counter = 0;
            else
                _counter++;
        }
        
        
    }
}
