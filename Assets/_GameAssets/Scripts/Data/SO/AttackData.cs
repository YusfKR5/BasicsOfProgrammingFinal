using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    public float damage;
    public string animation;
    public float knockbackForce;
    public float knockbackDuration;
    public float hitStop;
    public float staminaCost;
    public float postureDamage;
    public float cameraShakeForce;

    public GameObject AttackVFX;
    public AudioClip AttackSFX;
}
