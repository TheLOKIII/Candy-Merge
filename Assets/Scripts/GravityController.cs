using UnityEngine;

public class GravityController : MonoBehaviour
{
    [Header("Zone 1")]     
    public float detectionRadius = 15f;
    public float pullForce = 200f;
    public float lowDrag = 1f;

    [Header("Zone 2 - Center")]
    public float stableRadius = 4f;
    public float holdingForce = 50f;
    public float highDrag = 10f;
    void FixedUpdate()
    {
        ApplyGravity();
    }

    void ApplyGravity()
    {
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (var col in objectsInRange)
        {
            if (col.CompareTag("Candy"))
            {
                Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    Debug.LogWarning("Vật thể tên: " + col.name + " có Tag Candy nhưng thiếu Rigidbody!");
                    continue;
                }

                Vector2 direction = transform.position - rb.transform.position;
                float distance = direction.magnitude;

                Vector2 forceDir = direction.normalized;

                if(distance<=stableRadius)
                {
                    rb.linearDamping = highDrag;
                    rb.AddForce(forceDir * holdingForce );
                }
                else
                {
                    rb.linearDamping = lowDrag;
                    rb.AddForce(forceDir * pullForce );
                }
            }
        }
    }
    private void OnDrawGizmos()
    {
        // Vùng Hút (Đỏ)
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        // Màu Cyan
        Gizmos.color = new Color(0, 1, 1, 0.5f); 
        Gizmos.DrawWireSphere(transform.position, stableRadius);
    }

}