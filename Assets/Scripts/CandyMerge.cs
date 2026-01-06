using UnityEngine;

public class CandyMerge : MonoBehaviour
{
    private CandyManager myInfo;
    private bool isMerged = false; 

    private void Awake()
    {
        myInfo = GetComponent<CandyManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerged) return;
        if (!collision.gameObject.CompareTag("Candy")) return;

        CandyMerge otherMergeScript = collision.gameObject.GetComponent<CandyMerge>();
        CandyManager otherInfo = collision.gameObject.GetComponent<CandyManager>();

        if (otherInfo == null || otherMergeScript == null) return;

        
        if (myInfo.level == otherInfo.level && myInfo.isLaunched && otherInfo.isLaunched && !otherMergeScript.isMerged)
        {
            
            if (this.GetInstanceID() > collision.gameObject.GetInstanceID())
            {
                isMerged = true;
                otherMergeScript.isMerged = true;

                PerformMerge(otherInfo);
            }
        }
    }

    void PerformMerge(CandyManager otherInfo)
    {
        Vector3 spawnPos = (transform.position + otherInfo.transform.position) / 2f;

        
        int nextLevel = myInfo.level + 1;
        if (CandySpawn.Instance != null)
        {
            // Nếu hết kẹo trong danh sách thì quay về 0
            if (nextLevel >= CandySpawn.Instance.candyPrefabs.Length)
            {
                nextLevel = 0;
            }

            GameObject nextPrefab = CandySpawn.Instance.candyPrefabs[nextLevel];
            GameObject newCandy = Instantiate(nextPrefab, spawnPos, Quaternion.identity);

            // Setup hiển thị (Z-depth)
            Vector3 p = newCandy.transform.position;
            p.z = -1f;
            newCandy.transform.position = p;

            // Setup Vật lý
            Rigidbody2D rb = newCandy.GetComponent<Rigidbody2D>();
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

            // Setup Thông tin Manager
            CandyManager newManager = newCandy.GetComponent<CandyManager>();
            if (newManager != null)
            {
                newManager.SetLaunched();
                newManager.level = nextLevel;
            }

            
            CandyEffect effect = newCandy.GetComponent<CandyEffect>();
            if (effect != null)
            {
                effect.PlaySpawnEffect();
            }
        }

        // Hủy kẹo cũ
        Destroy(otherInfo.gameObject);
        Destroy(this.gameObject);
    }
}