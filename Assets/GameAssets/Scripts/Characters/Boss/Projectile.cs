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
    public Vector2 SetPosition()
    {
        float x;
        float y;

        do
        {
            x = Random.Range(-13f, 13f);
            y = Random.Range(-7f, 7f);

        } while (x > -10f && x < 10f && y > -5f && y < 5f);

        return new Vector2(x, y);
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
        GetComponent<BoxCollider2D>().enabled = false;
        transform.up = -transform.up;
    }
}
