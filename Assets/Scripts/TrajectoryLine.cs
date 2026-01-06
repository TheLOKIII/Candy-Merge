using UnityEngine;

public class TrajectoryLine : MonoBehaviour
{
    private LineRenderer lr;
    [Header("Line Settings")]
    [Tooltip("Material used for the trajectory line")]
    public float textureTiling = 2.0f;
    private void Awake()
    {
        lr=GetComponent<LineRenderer>();
    }

    public void ShowLine(bool show)
    {
        lr.enabled = show;
    }

    public void UpdateLine(Vector3[] points)
    {
        lr.positionCount = points.Length;
        lr.SetPositions(points);

        
        // Tính độ dài thực tế của sợi dây
        float lineLength = 0f;
        for (int i = 0; i < points.Length - 1; i++)
        {
            lineLength += Vector3.Distance(points[i], points[i + 1]);
        }

        
        float tiles = lineLength * textureTiling;

        // Gán lại vào Material của Line Renderer
        lr.material.mainTextureScale = new Vector2(tiles, 1);
    }
}
