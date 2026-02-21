using UnityEngine;
using UnityEngine.InputSystem;

public class orbBehavior : MonoBehaviour
{
    public GameObject orb;
    public GameObject arm;
    public Transform lineStart;
    public Color lineColor = Color.cyan;
    public float lineDuration = 2f;

    bool isVisible;

    void Awake()
    {
        isVisible = (orb != null && orb.activeInHierarchy) || (arm != null && arm.activeInHierarchy);
    }

    public void OnMiddleMouseToggle(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        isVisible = !isVisible;

        if (orb != null) orb.SetActive(isVisible);
        if (arm != null) arm.SetActive(isVisible);
    }

    public void OnLeftClickAction(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (isVisible && orb != null)
        {
            Vector3 startPos = lineStart != null ? lineStart.position : transform.position;
            Debug.DrawLine(startPos, orb.transform.position, lineColor, lineDuration);
        }
    }
}
