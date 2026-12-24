using UnityEngine;

public class BorderCheck : MonoBehaviour
{
    public bool isInBorder;
    void FixedUpdate()
    {
        if (Physics2D.OverlapCircle(transform.position, 0.6f, LayerMask.GetMask("Border")))
        {
            isInBorder = true;
        }
        else
        {
            isInBorder = false;
        }
    }
}
