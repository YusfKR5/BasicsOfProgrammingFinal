using UnityEngine;

public class ClimpableCheck : MonoBehaviour
{
    public bool isClimpable;
    public LayerMask obstacleLayer;
    void Start()
    {
        Vector2 center = (Vector2)transform.position + Vector2.up * (0.2f + 1.26f);
        isClimpable = !Physics2D.OverlapBox(center, new Vector2(1f, 2.52f), 0f, obstacleLayer);
    }
}
