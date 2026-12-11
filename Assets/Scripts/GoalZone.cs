using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Shows a message on screen each time an actor reaches the goal
public class GoalZone : MonoBehaviour
{
    [SerializeField] private Transform[] actors;
    [SerializeField] private TMP_Text message;
    [SerializeField] private float reachRadius = 2f;
    [SerializeField] private float messageDuration = 3f;

    // Actors currently inside the goal, so the message shows once per arrival
    private readonly HashSet<Transform> actorsAtGoal = new HashSet<Transform>();
    private float hideTime;

    private void Start()
    {
        message.gameObject.SetActive(false);
    }

    private void Update()
    {
        foreach (Transform actor in actors)
        {
            bool isAtGoal = Vector3.Distance(actor.position, transform.position) <= reachRadius;

            if (isAtGoal && actorsAtGoal.Add(actor))
                ShowMessage($"{actor.name} reached the goal!");
            else if (!isAtGoal)
                actorsAtGoal.Remove(actor);
        }

        if (message.gameObject.activeSelf && Time.time >= hideTime)
            message.gameObject.SetActive(false);
    }

    private void ShowMessage(string text)
    {
        message.text = text;
        message.gameObject.SetActive(true);
        hideTime = Time.time + messageDuration;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, reachRadius);
    }
}