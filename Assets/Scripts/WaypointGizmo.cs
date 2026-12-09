using System;
using UnityEngine;

public class WaypointGizmo : MonoBehaviour
{
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float height = 2f;
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.DrawLine(transform.position, transform.position + transform.up * height);
    }
}
