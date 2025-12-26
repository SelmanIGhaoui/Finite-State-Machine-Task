using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    private CapsuleCollider2D col;

    void Start()
    {
        col = GetComponent<CapsuleCollider2D>();
        gameObject.SetActive(false);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().GetHurt();
        }
    }
}
