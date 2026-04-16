using UnityEngine;
using UnityEngine.InputSystem;
public class FinishRoom : MonoBehaviour
{
   public ObjectEventSO loadMapEvent;
   private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                loadMapEvent.RaiseEvent(null, this);
            }
        }
    }
}
