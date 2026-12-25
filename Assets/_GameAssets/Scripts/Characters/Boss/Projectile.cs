using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour, IParryable
{
    private GameObject player;
    public float speed;
    public float damage;
    public float disableDelay = 4f;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void OnEnable()
    {
        speed = 15f;
        StartCoroutine(SetDisabled(disableDelay));
        transform.position = SetPosition();
        SetRotation();
    }
    private void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }
    public void SetRotation()
    {
        transform.up = -(transform.position - player.transform.position);
    }
    public Vector2 SetPosition(float distance = 3f)
    {
        //This function is changed by ai to set the position close to the camera viewpoint borders. It's structure is still same as old version. 
        Camera cam = Camera.main;
        Vector2 center = cam.transform.position;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float x;
        float y;

        do
        {
            x = Random.Range(-halfW - distance, halfW + distance);
            y = Random.Range(-halfH - distance, halfH + distance);

        } while (Mathf.Abs(x) < halfW && Mathf.Abs(y) < halfH);

        return center + new Vector2(x, y);
    }
    public IEnumerator SetDisabled(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.GetComponent<IDamageable>().TakeDamage(damage, 0f, gameObject);
        }
    }

    public void GetParried(float postureDamage)
    {
        speed = 20f;
        GetComponent<BoxCollider2D>().enabled = false;
        transform.up = -transform.up;
    }
}
