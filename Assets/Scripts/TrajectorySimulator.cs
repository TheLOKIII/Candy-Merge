using UnityEngine;

public class TrajectorySimulator : MonoBehaviour
{
    [Header("References")]
    public TrajectoryLine aimVisual;
    public GravityController gravitySystem;

    [Header("Settings")]
    public int stepCount = 25; 
    public float timeStep = 0.02f; 

    public void SimulateAndDraw(Vector2 startPosition, Vector2 initialVelocity, float mass)
    {
        if (gravitySystem == null || aimVisual == null) return;

        Vector3[] points = new Vector3[stepCount];
        Vector2 currentPosition = startPosition;
        Vector2 currentVelocity = initialVelocity;

        // Lấy thông số từ GravityController
        Vector2 centerPos = gravitySystem.transform.position;
        float stableRadius = gravitySystem.stableRadius;
        float pullForce = gravitySystem.pullForce;
        float lowDrag = gravitySystem.lowDrag;
        float holdingForce = gravitySystem.holdingForce;
        float highDrag = gravitySystem.highDrag;

        if (mass < 0.01f) mass = 1f;

        for (int i = 0; i < stepCount; i++)
        {
            
            points[i] = new Vector3(currentPosition.x, currentPosition.y, -2f);

            Vector2 directionToCenter = centerPos - currentPosition;
            float distance = directionToCenter.magnitude;
            Vector2 forceDir = directionToCenter.normalized;

            float currentForce;
            float currentDrag;

            
            if (distance <= stableRadius)
            {
                currentForce = holdingForce;
                currentDrag = highDrag;
            }
            else
            {
                currentForce = pullForce;
                currentDrag = lowDrag;
            }

            
            Vector2 acceleration = (forceDir * currentForce * Time.fixedDeltaTime);
            currentVelocity += acceleration;

            // Áp dụng ma sát (Linear Damping)
            currentVelocity *= (1f - currentDrag * Time.fixedDeltaTime);

            // Cập nhật vị trí
            currentPosition += currentVelocity * Time.fixedDeltaTime;
        }
        aimVisual.UpdateLine(points);
    }

    public void HideLine() => aimVisual.ShowLine(false);
}