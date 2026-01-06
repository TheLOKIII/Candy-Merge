using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class CandySpawn : MonoBehaviour
{
    public static CandySpawn Instance;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("Settings Spawn Candy")]
    public GameObject[] candyPrefabs;
    public Transform spawnPoint;
    public Transform nextSpawnPoint;

    public GameObject CurrentCandy { get; private set; } // Kẹo hiện tại đang chờ bắn
    public GameObject NextCandy { get; private set; } // Kẹo tiếp theo sẽ bắn
    private void Start()
    {
        SpawnInitialCandies();
    }
    void SpawnInitialCandies()
    {
        CurrentCandy = SpawnRandomCandyAt(spawnPoint.position, true);

        if(nextSpawnPoint != null)
        {
            NextCandy = SpawnRandomCandyAt(nextSpawnPoint.position,false);
        }
    }

    GameObject SpawnRandomCandyAt(Vector3 position,bool enableCollider)
    {
        if(candyPrefabs == null || candyPrefabs.Length == 0)
        {
            Debug.LogError("Danh sách kẹo trống!");
            return null;
        }

        int randomIndex = Random.Range(0, candyPrefabs.Length);
        GameObject newCandy = Instantiate(candyPrefabs[randomIndex], position, Quaternion.identity);

        Vector3 pos =newCandy.transform.position;
        pos.z = -1f;
        newCandy.transform.position = pos;

        Rigidbody2D rb = newCandy.GetComponent<Rigidbody2D>();
        if(rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        Collider2D col= newCandy.GetComponent<Collider2D>();
        if(col != null)
        {
            col.enabled = enableCollider;
        }
        return newCandy;
    }

    public IEnumerator PrepareNextTurn(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        // Di chuyển kẹo tiếp theo lên vị trí bắn
        if(NextCandy != null)
        {
            CurrentCandy = NextCandy;
            CurrentCandy.transform.position = spawnPoint.position;

            Vector3 p= CurrentCandy.transform.position;
            p.z = -1f;
            CurrentCandy.transform.position = p;

            Collider2D col= CurrentCandy.GetComponent<Collider2D>();
            if(col != null)
            {
                col.enabled = true;
            }
        }
        else
        {
            CurrentCandy = SpawnRandomCandyAt(spawnPoint.position,true);
        }
        if(nextSpawnPoint != null)
        {
            NextCandy = SpawnRandomCandyAt(nextSpawnPoint.position,false);
        }
    }
}
