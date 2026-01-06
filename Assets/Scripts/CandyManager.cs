using UnityEngine;

public class CandyManager : MonoBehaviour
{
    [Header("Candy Setting")]

    public int level;

    public bool isLaunched = false;

    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetLaunched()
    {
        isLaunched = true;
    }
}
