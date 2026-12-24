using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public float startPosX;
    public float lenght;
    public GameObject cam;
    public float parallaxFactor;
    void Start()
    {
        startPosX = transform.position.x;
        lenght = GetComponent<SpriteRenderer>().bounds.size.x;
    }
    void LateUpdate()
    {
        float distance = cam.transform.position.x * parallaxFactor; //0 means move with cam, 1 means don't move.
        float movement = cam.transform.position.x * (1 - parallaxFactor);

        transform.position = new Vector3(startPosX + distance, transform.position.y, transform.position.z);

        float offset = movement - startPosX;

        if (offset > lenght * 1.5f)
        {
            startPosX += lenght * 3f;
        }
        else if (offset < -lenght * 1.5f)
        {
            startPosX -= lenght * 3f;
        }
    }
}
