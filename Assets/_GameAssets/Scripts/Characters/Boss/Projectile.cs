using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class Projectile : MonoBehaviour, IParryable
{
    public AttackData _attackData;
    private PlayerCombat player;
    public float speed;
    public float disableDelay = 4f;
    public string targetTag;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
    }
    private void OnEnable()
    {
        targetTag = "Player";
        speed = 15f;
        _attackData.damage = 20f;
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
        if (collision.CompareTag(targetTag))
        {
            collision.GetComponent<IDamageable>().TakeDamage(gameObject, _attackData);
            if(collision.TryGetComponent<PostureComponent>(out PostureComponent posture))
            {
                posture.AddToPosture(30f);
                CameraEffectsManager.instance.ShakeCamera(_attackData.cameraShakeForce, 0.3f, collision.GetComponent<CinemachineImpulseSource>(), CinemachineImpulseDefinition.ImpulseShapes.Explosion);
                StartCoroutine(player.HitStop(0.15f));
            }
        }
    }

    public void GetParried(float postureDamage)
    {
        if (player.IsBlockSuccesful(transform))
        {
            speed = 20f;
            _attackData.damage = 40f;
            targetTag = "Enemy";
            transform.up = -transform.up;
        }
    }
}
