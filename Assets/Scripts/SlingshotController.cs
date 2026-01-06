using UnityEngine;
using System.Collections;

public class SlingshotController : MonoBehaviour
{
    [Header("Modules")]
    public CandySpawn spawner;
    public SlingshotInput inputHandler;
    public TrajectorySimulator trajectorySim;

    [Header("Settings Launch")]
    public float launchForce = 35f;
    private bool canShoot = true;
    private void Start()
    {
        if(trajectorySim !=null)
            trajectorySim.HideLine();
    }

    private void Update()
    {
        if(!canShoot || spawner.CurrentCandy == null || spawner==null)
        {
            return;
        }

        if(inputHandler.IsAiming)
        {
            // Hiển thị đường bay
            trajectorySim.aimVisual.ShowLine(true);

            float currentMass;
            Rigidbody2D rb = spawner.CurrentCandy.GetComponent<Rigidbody2D>();
            if(rb !=null)
            {
                currentMass = rb.mass;
            }
            else
            {
                currentMass = 1.0f;
            }

            //Tính toán vẫn tốc và vẽ 
            Vector2 launchDirection = -inputHandler.DragVector;
            Vector2 launchVelocity = (launchDirection * launchForce);
            trajectorySim.SimulateAndDraw(spawner.spawnPoint.position, launchVelocity, currentMass);
        }
        else
        {
            // Ẩn đường bay
            trajectorySim.HideLine();
        }

        if(Input.GetMouseButtonUp(0) && inputHandler.DragVector.magnitude >0.1f)
        {
            trajectorySim.HideLine();

            Shoot(-inputHandler.DragVector);
        }
    }

    void Shoot(Vector2 dragVec)
    {
        GameObject candy = spawner.CurrentCandy;
        if(candy !=null)
        {
            Rigidbody2D rb = candy.GetComponent<Rigidbody2D>();
            if(rb != null)
            {
                rb.bodyType =RigidbodyType2D.Dynamic;
                rb.AddForce(dragVec * launchForce, ForceMode2D.Impulse);
            }
            
            CandyManager candyData=candy.GetComponent<CandyManager>();
            if(candyData !=null)
            {
                candyData.SetLaunched();
            }

            canShoot=false;
            StartCoroutine(PrepareNextShot());
        }
    }

    IEnumerator PrepareNextShot()
    {
        yield return spawner.PrepareNextTurn(1.0f);
        canShoot = true;
    }
}