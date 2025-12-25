using UnityEngine;

public class AggroRange : MonoBehaviour
{
    public bool inRange;

    private void Start()
    {
        inRange = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inRange = true;
            Debug.Log("In range!");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inRange = false;
            Debug.Log("Out of range...");
        }
    }
}
