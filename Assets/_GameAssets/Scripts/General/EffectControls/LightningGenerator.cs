using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LightningGenerator : MonoBehaviour
{
    //This script is written by ai to make a quick line renderer effect between support towers and enemy. Regenerate logic is written by me.
    public Transform start, end;
    public int pointCount = 60;
    public float amplitude = 0.8f;    // ne kadar sapacak
    public float frequency = 6f;      // ne kadar kývrýmlý
    public float speed = 8f;          // ne kadar hýzlý deðiþecek

    public LineRenderer _line;
    float _seed;

    [HideInInspector] public SupportTower _supportTower;
    [HideInInspector] public EnemyAI _enemyAI;

    public HealthComponent bossHealth;

    void Awake()
    {
        _enemyAI = end.GetComponent<EnemyAI>();
        _supportTower = GetComponent<SupportTower>();
        _line = GetComponent<LineRenderer>();
        _seed = Random.value * 100f;  // her kol farklý olsun
        bossHealth = end.GetComponent<HealthComponent>();
    }
    void LateUpdate()
    {
        if (_supportTower._isDead)
        {
            _line.enabled = false;
            return;
        }
        if (_enemyAI.AILoop == null)
        {
            _line.enabled = false;
            return;
        }
        else
        {
            _line.enabled = true;
        }

        _line.positionCount = pointCount;
        Vector3 dir = end.position - start.position;
        Vector3 side = Vector3.Cross(dir, Vector3.forward).normalized;

        for (int i = 0; i < pointCount; i++)
        {
            float t = i / (pointCount - 1f);
            float time = Time.time * speed;

            float big = Mathf.PerlinNoise(t * frequency + _seed, time) - 0.5f;
            float small = Mathf.PerlinNoise(t * frequency * 5f, time * 2f + _seed) - 0.5f;
            float taper = Mathf.Sin(t * Mathf.PI);   // uçlar sabit kalsýn

            float offset = (big * 2f + small * 0.5f) * amplitude * taper;
            _line.SetPosition(i, start.position + dir * t + side * offset);
        }
        bossHealth.Regenerate(Time.deltaTime * 2f);
    }
}