using Unity.VisualScripting;
using UnityEngine;

public class SlingshotInput: MonoBehaviour
{
    [Header("Settings Input")]
    public float maxDragDistance = 3.5f;

    public bool IsAiming { get; private set; }
    public Vector2 DragVector { get; private set; }

    private Vector2 startDragPos;
    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            // 1. Bắt đầu bấm
            IsAiming = true;
            startDragPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        // 2. Đang giữ chuột
        if(IsAiming && Input.GetMouseButton(0))
        {
            Vector2 currentMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 rawVector = currentMousePos - startDragPos;
            if(rawVector.magnitude > maxDragDistance)
            {
                DragVector = rawVector.normalized * maxDragDistance;
            }
            else
            {
                DragVector = rawVector;
            }
        }

        // 3. Thả chuột
        if(IsAiming && Input.GetMouseButtonUp(0))
        {
            IsAiming = false;
        }
    }
}
