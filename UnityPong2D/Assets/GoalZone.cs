using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public bool rightPlayerScoresHere = true; // Left goal increments Right score, and vice versa
    GameManager gm;

    void Start() { gm = FindObjectOfType<GameManager>(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball") || other.GetComponent<Ball>() != null)
        {
            gm?.OnGoalScored(rightPlayerScoresHere);
        }
    }
}
