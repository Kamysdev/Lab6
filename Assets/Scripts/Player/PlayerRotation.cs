using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    public Camera mainCamera;

    private void Update()
    {
        Vector2 positionOnScreen = mainCamera.WorldToScreenPoint(transform.position);
        Vector2 mouseOnScreen = (Vector2)mainCamera.ScreenToViewportPoint(Input.mousePosition);

        float angle = Vector2.Angle(positionOnScreen, mouseOnScreen);

        transform.rotation = Quaternion.Euler(new Vector3(0f, -angle - 90, 0f));
    }
}
