using UnityEngine;

public partial class Combatant
{
    public float GetVisualBottomY()
    {
        CalculateVisualBounds();
        return visualBounds.min.y;
    }

    public void AlignVisualBottomTo(float worldY)
    {
        CalculateVisualBounds();

        Vector3 position = transform.position;
        position.y += worldY - visualBounds.min.y;
        transform.position = position;

        CalculateVisualBounds();
    }
}
